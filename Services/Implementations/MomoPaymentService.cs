using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using weblego_backend_aspdotnet.Configurations;
using weblego_backend_aspdotnet.Data;
using weblego_backend_aspdotnet.Models.Constants;
using weblego_backend_aspdotnet.Models.DTOs;
using weblego_backend_aspdotnet.Models.Entities;
using weblego_backend_aspdotnet.Services.Interfaces;

namespace weblego_backend_aspdotnet.Services.Implementations
{
    public class MomoPaymentService : IMomoPaymentService
    {
        private readonly WebLegoContext _context;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly MomoApiOptions _options;
        private readonly ILogger<MomoPaymentService> _logger;

        private static readonly JsonSerializerOptions _jsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        public MomoPaymentService(
            WebLegoContext context,
            IHttpClientFactory httpClientFactory,
            IOptions<MomoApiOptions> options,
            ILogger<MomoPaymentService> logger)
        {
            _context = context;
            _httpClientFactory = httpClientFactory;
            _options = options.Value;
            _logger = logger;
        }

        public async Task<MomoCreatePaymentResponseDto> CreatePaymentAsync(CreateMomoPaymentRequestDto request, ClaimsPrincipal user)
        {
            if (request == null)
            {
                throw new ArgumentNullException(nameof(request));
            }

            var userIdClaim = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out var userId))
            {
                throw new UnauthorizedAccessException("Người dùng chưa đăng nhập");
            }

            var order = await _context.HoaDons
                .Include(h => h.ChiTietThanhToans)
                .FirstOrDefaultAsync(h => h.IdHd == request.OrderId && h.IdNd == userId);

            if (order == null)
            {
                throw new InvalidOperationException("Không tìm thấy đơn hàng hoặc bạn không có quyền truy cập");
            }

            var amount = order.TongTien ?? 0;
            if (amount <= 0)
            {
                throw new InvalidOperationException("Giá trị đơn hàng không hợp lệ để thanh toán MoMo");
            }

            var amountString = Convert.ToInt64(Math.Round(amount)).ToString();
            var momoOrderId = BuildMomoOrderId(order.IdHd);
            var requestId = $"{momoOrderId}_{Guid.NewGuid():N}";
            var orderInfo = $"Thanh toán đơn hàng #{order.IdHd} tại WebLEGO";
            var extraData = _options.ExtraData ?? string.Empty;

            await EnsurePaymentDetailAsync(order, amount, PaymentMethods.Online);

            var signatureRaw = string.Join('&', new[]
            {
                $"partnerCode={_options.PartnerCode}",
                $"accessKey={_options.AccessKey}",
                $"requestId={requestId}",
                $"amount={amountString}",
                $"orderId={momoOrderId}",
                $"orderInfo={orderInfo}",
                $"returnUrl={_options.ReturnUrl}",
                $"notifyUrl={_options.NotifyUrl}",
                $"extraData={extraData}"
            });

            var signature = ComputeHmacSha256(signatureRaw, _options.SecretKey);

            var payload = new
            {
                partnerCode = _options.PartnerCode,
                accessKey = _options.AccessKey,
                requestId,
                amount = amountString,
                orderId = momoOrderId,
                orderInfo,
                returnUrl = _options.ReturnUrl,
                notifyUrl = _options.NotifyUrl,
                requestType = _options.RequestType,
                extraData,
                signature,
                lang = "vi",
                autoCapture = true
            };

            var httpClient = _httpClientFactory.CreateClient();
            using var httpRequest = new HttpRequestMessage(HttpMethod.Post, _options.ApiUrl)
            {
                Content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json")
            };

            var response = await httpClient.SendAsync(httpRequest);
            var content = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogError("MoMo API trả về lỗi {StatusCode}: {Content}", response.StatusCode, content);
                throw new InvalidOperationException("Không thể kết nối tới cổng thanh toán MoMo");
            }

            var momoResponse = JsonSerializer.Deserialize<MomoCreatePaymentResponseInternal>(content, _jsonOptions)
                ?? throw new InvalidOperationException("Không đọc được phản hồi từ MoMo");

            if (momoResponse.ResultCode != 0)
            {
                _logger.LogWarning("MoMo trả về lỗi {ResultCode}: {Message}", momoResponse.ResultCode, momoResponse.Message);
                throw new InvalidOperationException(momoResponse.Message ?? "Tạo giao dịch MoMo thất bại");
            }

            return new MomoCreatePaymentResponseDto
            {
                PayUrl = momoResponse.PayUrl ?? string.Empty,
                QrCodeUrl = momoResponse.QrCodeUrl,
                Deeplink = momoResponse.Deeplink,
                Message = momoResponse.Message,
                OrderId = momoResponse.OrderId,
                RequestId = momoResponse.RequestId
            };
        }

        public async Task<MomoPaymentStatusResultDto> HandleReturnAsync(MomoReturnQueryDto query)
        {
            if (query == null)
            {
                throw new ArgumentNullException(nameof(query));
            }

            if (!ValidateReturnSignature(query))
            {
                var invalidSignatureUrl = BuildRedirectUrl(false, "Chữ ký MoMo không hợp lệ", null);
                return new MomoPaymentStatusResultDto
                {
                    Success = false,
                    Message = "Chữ ký MoMo không hợp lệ",
                    RedirectUrl = invalidSignatureUrl
                };
            }

            var updateResult = await UpdatePaymentStatusAsync(query.OrderId, query.ResultCode, query.Message, query.TransId);
            updateResult.RedirectUrl = BuildRedirectUrl(updateResult.Success, updateResult.Message, updateResult.OrderId);
            return updateResult;
        }

        public async Task<MomoIpnResponseDto> HandleIpnAsync(MomoIpnRequestDto request)
        {
            if (request == null)
            {
                throw new ArgumentNullException(nameof(request));
            }

            if (!ValidateIpnSignature(request))
            {
                _logger.LogWarning("IPN MoMo có chữ ký không hợp lệ cho order {OrderId}", request.OrderId);
                return new MomoIpnResponseDto
                {
                    ResultCode = 5,
                    Message = "Signature mismatch"
                };
            }

            var updateResult = await UpdatePaymentStatusAsync(request.OrderId, request.ResultCode, request.Message, request.TransId);
            return new MomoIpnResponseDto
            {
                ResultCode = updateResult.Success ? 0 : 1,
                Message = updateResult.Message
            };
        }

        private async Task EnsurePaymentDetailAsync(HoaDon order, decimal amount, string method)
        {
            var payment = order.ChiTietThanhToans
                .OrderByDescending(tt => tt.NgayThanhToan ?? DateTime.MinValue)
                .FirstOrDefault();

            if (payment == null)
            {
                payment = new ChiTietThanhToan
                {
                    IdHd = order.IdHd,
                    SoTien = amount,
                    PhuongThuc = method,
                    TrangThai = PaymentStatuses.Pending
                };
                order.ChiTietThanhToans.Add(payment);
            }
            else
            {
                payment.SoTien = amount;
                payment.PhuongThuc = method;
                payment.TrangThai = PaymentStatuses.Pending;
                payment.NgayThanhToan = null;
                payment.MaGiaoDich = null;
            }

            await _context.SaveChangesAsync();
        }

        private async Task<MomoPaymentStatusResultDto> UpdatePaymentStatusAsync(string? momoOrderId, string? resultCode, string? message, string? transactionId)
        {
            if (!TryExtractOrderId(momoOrderId, out var orderId))
            {
                return new MomoPaymentStatusResultDto
                {
                    Success = false,
                    Message = "Mã đơn hàng trả về từ MoMo không hợp lệ"
                };
            }

            var order = await _context.HoaDons
                .Include(h => h.ChiTietThanhToans)
                .FirstOrDefaultAsync(h => h.IdHd == orderId);

            if (order == null)
            {
                return new MomoPaymentStatusResultDto
                {
                    Success = false,
                    Message = "Không tìm thấy đơn hàng tương ứng với giao dịch MoMo"
                };
            }

            var payment = order.ChiTietThanhToans
                .OrderByDescending(tt => tt.NgayThanhToan ?? DateTime.MinValue)
                .FirstOrDefault();

            if (payment == null)
            {
                payment = new ChiTietThanhToan
                {
                    IdHd = order.IdHd,
                    SoTien = order.TongTien,
                    PhuongThuc = PaymentMethods.Online
                };
                order.ChiTietThanhToans.Add(payment);
            }

            var isSuccess = string.Equals(resultCode, "0", StringComparison.OrdinalIgnoreCase);
            payment.TrangThai = isSuccess ? PaymentStatuses.Success : PaymentStatuses.Failed;
            payment.PhuongThuc = PaymentMethods.Online;
            payment.MaGiaoDich = transactionId;
            payment.NgayThanhToan = isSuccess ? DateTime.Now : payment.NgayThanhToan;

            await _context.SaveChangesAsync();

            return new MomoPaymentStatusResultDto
            {
                Success = isSuccess,
                Message = isSuccess ? "Thanh toán MoMo thành công" : (message ?? "Thanh toán MoMo thất bại"),
                OrderId = order.IdHd
            };
        }

        private bool ValidateReturnSignature(MomoReturnQueryDto query)
        {
            var raw = string.Join('&', new[]
            {
                $"partnerCode={query.PartnerCode}",
                $"orderId={query.OrderId}",
                $"requestId={query.RequestId}",
                $"amount={query.Amount}",
                $"orderInfo={query.OrderInfo}",
                $"orderType={query.OrderType}",
                $"transId={query.TransId}",
                $"resultCode={query.ResultCode}",
                $"message={query.Message}",
                $"payType={query.PayType}",
                $"responseTime={query.ResponseTime}",
                $"extraData={query.ExtraData}"
            });

            var computed = ComputeHmacSha256(raw, _options.SecretKey);
            return string.Equals(computed, query.Signature, StringComparison.OrdinalIgnoreCase);
        }

        private bool ValidateIpnSignature(MomoIpnRequestDto request)
        {
            var raw = string.Join('&', new[]
            {
                $"partnerCode={request.PartnerCode}",
                $"orderId={request.OrderId}",
                $"requestId={request.RequestId}",
                $"amount={request.Amount}",
                $"orderInfo={request.OrderInfo}",
                $"orderType={request.OrderType}",
                $"transId={request.TransId}",
                $"resultCode={request.ResultCode}",
                $"message={request.Message}",
                $"payType={request.PayType}",
                $"responseTime={request.ResponseTime}",
                $"extraData={request.ExtraData}"
            });

            var computed = ComputeHmacSha256(raw, _options.SecretKey);
            return string.Equals(computed, request.Signature, StringComparison.OrdinalIgnoreCase);
        }

        private static bool TryExtractOrderId(string? momoOrderId, out int orderId)
        {
            orderId = 0;
            if (string.IsNullOrWhiteSpace(momoOrderId))
            {
                return false;
            }

            var parts = momoOrderId.Split('-', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 0)
            {
                return false;
            }

            return int.TryParse(parts[0], out orderId);
        }

        private static string BuildMomoOrderId(int orderId)
        {
            return $"{orderId}-{DateTimeOffset.UtcNow.ToUnixTimeSeconds()}";
        }

        private string BuildRedirectUrl(bool success, string message, int? orderId)
        {
            if (string.IsNullOrWhiteSpace(_options.FrontendRedirectUrl))
            {
                return "/";
            }

            var builder = new StringBuilder(_options.FrontendRedirectUrl);
            builder.Append(builder.ToString().Contains('?') ? '&' : '?');
            builder.Append("status=").Append(success ? "success" : "failed");

            if (orderId.HasValue)
            {
                builder.Append("&orderId=").Append(orderId.Value);
            }

            if (!string.IsNullOrWhiteSpace(message))
            {
                builder.Append("&message=").Append(Uri.EscapeDataString(message));
            }

            return builder.ToString();
        }

        private static string ComputeHmacSha256(string data, string secretKey)
        {
            using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(secretKey));
            var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(data));
            return BitConverter.ToString(hash).Replace("-", string.Empty).ToLowerInvariant();
        }

        private class MomoCreatePaymentResponseInternal
        {
            public int ResultCode { get; set; }
            public string? Message { get; set; }
            public string? PayUrl { get; set; }
            public string? QrCodeUrl { get; set; }
            public string? Deeplink { get; set; }
            public string? OrderId { get; set; }
            public string? RequestId { get; set; }
        }
    }
}
