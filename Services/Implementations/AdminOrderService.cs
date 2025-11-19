using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using weblego_backend_aspdotnet.Data;
using weblego_backend_aspdotnet.Models.Constants;
using weblego_backend_aspdotnet.Models.DTOs;
using weblego_backend_aspdotnet.Models.Entities;
using weblego_backend_aspdotnet.Services.Interfaces;

namespace weblego_backend_aspdotnet.Services.Implementations
{
    public class AdminOrderService : IAdminOrderService
    {
        private readonly WebLegoContext _context;

        public AdminOrderService(WebLegoContext context)
        {
            _context = context;
        }

        public async Task<IReadOnlyList<AdminOrderSummaryDto>> GetOrdersAsync(AdminOrderQueryParameters parameters)
        {
            parameters ??= new AdminOrderQueryParameters();

            var query = _context.HoaDons
                .AsNoTracking()
                .Include(h => h.IdNdNavigation!)
                    .ThenInclude(nd => nd.TaiKhoans)
                .Include(h => h.ChiTietThanhToans)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(parameters.Status))
            {
                if (!OrderStatuses.All.Contains(parameters.Status))
                {
                    throw new ArgumentException("Trạng thái đơn hàng không hợp lệ", nameof(parameters.Status));
                }
                query = query.Where(h => h.TrangThaiDonHang == parameters.Status);
            }

            if (!string.IsNullOrWhiteSpace(parameters.PaymentStatus))
            {
                if (!PaymentStatuses.All.Contains(parameters.PaymentStatus))
                {
                    throw new ArgumentException("Trạng thái thanh toán không hợp lệ", nameof(parameters.PaymentStatus));
                }

                query = query.Where(h => h.ChiTietThanhToans.Any(tt => tt.TrangThai == parameters.PaymentStatus));
            }

            if (!string.IsNullOrWhiteSpace(parameters.PaymentMethod))
            {
                if (parameters.PaymentMethod != PaymentMethods.Cod && parameters.PaymentMethod != PaymentMethods.Online)
                {
                    throw new ArgumentException("Phương thức thanh toán không hợp lệ", nameof(parameters.PaymentMethod));
                }

                query = query.Where(h => h.ChiTietThanhToans.Any(tt => tt.PhuongThuc == parameters.PaymentMethod));
            }

            if (parameters.FromDate.HasValue)
            {
                var fromDate = parameters.FromDate.Value.Date;
                query = query.Where(h => h.NgayDatHang >= fromDate);
            }

            if (parameters.ToDate.HasValue)
            {
                var toDateExclusive = parameters.ToDate.Value.Date.AddDays(1);
                query = query.Where(h => h.NgayDatHang < toDateExclusive);
            }

            if (!string.IsNullOrWhiteSpace(parameters.Search))
            {
                var keyword = $"%{parameters.Search.Trim()}%";
                query = query.Where(h =>
                    EF.Functions.Like(h.MaVanDon ?? string.Empty, keyword) ||
                    EF.Functions.Like(h.DiaChiGiaoHang ?? string.Empty, keyword) ||
                    (h.IdNdNavigation != null && (
                        EF.Functions.Like(h.IdNdNavigation.HoTen ?? string.Empty, keyword) ||
                        EF.Functions.Like(h.IdNdNavigation.SoDienThoai ?? string.Empty, keyword) ||
                        EF.Functions.Like(h.IdNdNavigation.DiaChi ?? string.Empty, keyword) ||
                        h.IdNdNavigation.TaiKhoans.Any(tk =>
                            EF.Functions.Like(tk.Email ?? string.Empty, keyword) ||
                            EF.Functions.Like(tk.TenDangNhap ?? string.Empty, keyword)
                        )
                    ))
                );
            }

            var orders = await query
                .OrderByDescending(h => h.NgayDatHang)
                .ToListAsync();

            return orders.Select(MapOrderSummary).ToList();
        }

        public async Task<AdminOrderDetailDto?> GetOrderDetailAsync(int orderId)
        {
            var order = await _context.HoaDons
                .AsNoTracking()
                .Include(h => h.IdNdNavigation!)
                    .ThenInclude(nd => nd.TaiKhoans)
                .Include(h => h.ChiTietThanhToans)
                .Include(h => h.ChiTietHoaDons)
                    .ThenInclude(ct => ct.IdSpNavigation!)
                        .ThenInclude(sp => sp.ChuDeNavigation)
                .FirstOrDefaultAsync(h => h.IdHd == orderId);

            if (order == null)
            {
                return null;
            }

            var summary = MapOrderSummary(order);
            var detail = new AdminOrderDetailDto
            {
                OrderId = summary.OrderId,
                CustomerId = summary.CustomerId,
                CustomerName = summary.CustomerName,
                Email = summary.Email,
                Username = summary.Username,
                PhoneNumber = summary.PhoneNumber,
                ShippingAddress = summary.ShippingAddress,
                TrackingCode = summary.TrackingCode,
                OrderDate = summary.OrderDate,
                Status = summary.Status,
                TotalAmount = summary.TotalAmount,
                PaymentMethod = summary.PaymentMethod,
                PaymentStatus = summary.PaymentStatus
            };

            var payment = GetLatestPayment(order);
            if (payment != null)
            {
                detail.PaymentDetail = new AdminPaymentDetailDto
                {
                    PaymentId = payment.IdTt,
                    Amount = payment.SoTien,
                    Method = payment.PhuongThuc,
                    Status = payment.TrangThai,
                    TransactionCode = payment.MaGiaoDich,
                    PaidAt = payment.NgayThanhToan
                };
            }

            detail.Items = order.ChiTietHoaDons.Select(item => new AdminOrderItemDto
            {
                ProductId = item.IdSp,
                ProductCode = item.IdSpNavigation?.MaSp,
                ProductName = item.IdSpNavigation?.TenSp,
                Quantity = item.SoLuongSp,
                UnitPrice = item.DonGia,
                TotalPrice = item.ThanhTien ?? (item.DonGia ?? 0) * (item.SoLuongSp ?? 0),
                ThemeName = item.IdSpNavigation?.ChuDeNavigation?.TenChuDe,
                Thumbnail = item.IdSpNavigation?.HinhAnhSp
            }).ToList();

            return detail;
        }

        public async Task<bool> UpdateOrderStatusAsync(int orderId, UpdateAdminOrderStatusRequestDto request)
        {
            if (string.IsNullOrWhiteSpace(request.Status) || !OrderStatuses.All.Contains(request.Status))
            {
                throw new ArgumentException("Trạng thái đơn hàng không hợp lệ", nameof(request.Status));
            }

            var order = await _context.HoaDons.FirstOrDefaultAsync(h => h.IdHd == orderId);
            if (order == null)
            {
                return false;
            }

            order.TrangThaiDonHang = request.Status;
            if (!string.IsNullOrWhiteSpace(request.TrackingCode))
            {
                order.MaVanDon = request.TrackingCode?.Trim();
            }

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateOrderPaymentAsync(int orderId, UpdateAdminOrderPaymentRequestDto request)
        {
            if (string.IsNullOrWhiteSpace(request.PaymentStatus) || !PaymentStatuses.All.Contains(request.PaymentStatus))
            {
                throw new ArgumentException("Trạng thái thanh toán không hợp lệ", nameof(request.PaymentStatus));
            }

            if (!string.IsNullOrWhiteSpace(request.PaymentMethod) &&
                request.PaymentMethod != PaymentMethods.Cod &&
                request.PaymentMethod != PaymentMethods.Online)
            {
                throw new ArgumentException("Phương thức thanh toán không hợp lệ", nameof(request.PaymentMethod));
            }

            var order = await _context.HoaDons
                .Include(h => h.ChiTietThanhToans)
                .FirstOrDefaultAsync(h => h.IdHd == orderId);

            if (order == null)
            {
                return false;
            }

            var payment = order.ChiTietThanhToans
                .OrderByDescending(tt => tt.NgayThanhToan)
                .FirstOrDefault();

            if (payment == null)
            {
                payment = new ChiTietThanhToan
                {
                    IdHd = order.IdHd,
                    SoTien = order.TongTien,
                    NgayThanhToan = DateTime.Now
                };
                order.ChiTietThanhToans.Add(payment);
            }

            payment.TrangThai = request.PaymentStatus;

            if (!string.IsNullOrWhiteSpace(request.PaymentMethod))
            {
                payment.PhuongThuc = request.PaymentMethod;
            }

            if (!string.IsNullOrWhiteSpace(request.TransactionCode))
            {
                payment.MaGiaoDich = request.TransactionCode?.Trim();
            }

            var isPaymentSuccessful = payment.TrangThai == PaymentStatuses.Success;
            if (isPaymentSuccessful && string.IsNullOrWhiteSpace(order.MaVanDon))
            {
                order.MaVanDon = GenerateCode("MVD");
            }

            var effectiveMethod = payment.PhuongThuc ?? request.PaymentMethod;
            if (string.Equals(effectiveMethod, PaymentMethods.Online, StringComparison.OrdinalIgnoreCase) && string.IsNullOrWhiteSpace(payment.MaGiaoDich))
            {
                payment.MaGiaoDich = GenerateCode("MGD");
            }

            if (payment.TrangThai == PaymentStatuses.Success && payment.NgayThanhToan == null)
            {
                payment.NgayThanhToan = DateTime.Now;
            }

            await _context.SaveChangesAsync();
            return true;
        }

        private static AdminOrderSummaryDto MapOrderSummary(HoaDon order)
        {
            var customer = order.IdNdNavigation;
            var account = customer?.TaiKhoans?.OrderByDescending(tk => tk.NgayTao).FirstOrDefault();
            var payment = GetLatestPayment(order);

            return new AdminOrderSummaryDto
            {
                OrderId = order.IdHd,
                CustomerId = order.IdNd,
                CustomerName = customer?.HoTen,
                Email = account?.Email,
                Username = account?.TenDangNhap,
                PhoneNumber = customer?.SoDienThoai,
                ShippingAddress = order.DiaChiGiaoHang,
                TrackingCode = order.MaVanDon,
                OrderDate = order.NgayDatHang,
                Status = order.TrangThaiDonHang,
                TotalAmount = order.TongTien,
                PaymentMethod = payment?.PhuongThuc,
                PaymentStatus = payment?.TrangThai
            };
        }

        private static ChiTietThanhToan? GetLatestPayment(HoaDon order)
        {
            return order.ChiTietThanhToans
                .OrderByDescending(tt => tt.NgayThanhToan ?? DateTime.MinValue)
                .FirstOrDefault();
        }

        private static string GenerateCode(string prefix)
        {
            Span<char> digits = stackalloc char[5];
            for (var i = 0; i < digits.Length; i++)
            {
                var value = RandomNumberGenerator.GetInt32(1, 10);
                digits[i] = (char)('0' + value);
            }

            return prefix + new string(digits);
        }
    }
}
