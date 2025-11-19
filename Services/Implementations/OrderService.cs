using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using weblego_backend_aspdotnet.Data;
using weblego_backend_aspdotnet.Models.Constants;
using weblego_backend_aspdotnet.Models.DTOs;
using weblego_backend_aspdotnet.Models.Entities;
using weblego_backend_aspdotnet.Services.Interfaces;

namespace weblego_backend_aspdotnet.Services.Implementations
{
    public class OrderService : IOrderService
    {
        private readonly WebLegoContext _context;
        private readonly ICartService _cartService;

        public OrderService(WebLegoContext context, ICartService cartService)
        {
            _context = context;
            _cartService = cartService;
        }

        public async Task<OrderDto> CreateOrderAsync(CreateOrderRequestDto request, ClaimsPrincipal user)
        {
            var userIdClaim = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out var userId))
            {
                throw new UnauthorizedAccessException("User not authenticated");
            }

            // Lấy giỏ hàng của user
            var cart = await _cartService.GetCartAsync(user);
            if (cart == null || cart.Items.Count == 0)
            {
                throw new InvalidOperationException("Giỏ hàng trống");
            }

            // Tạo hóa đơn
            var hoaDon = new HoaDon
            {
                IdNd = userId,
                DiaChiGiaoHang = request.DiaChiGiaoHang,
                NgayDatHang = DateTime.Now,
                TrangThaiDonHang = OrderStatuses.PendingConfirmation,
                TongTien = cart.GrandTotal
            };

            _context.HoaDons.Add(hoaDon);
            await _context.SaveChangesAsync();

            // Tạo chi tiết hóa đơn
            foreach (var item in cart.Items)
            {
                var chiTiet = new ChiTietHoaDon
                {
                    IdHd = hoaDon.IdHd,
                    IdSp = item.ProductId,
                    SoLuongSp = item.Quantity,
                    DonGia = item.Price
                };
                _context.ChiTietHoaDons.Add(chiTiet);

                // Cập nhật tồn kho
                var sanPham = await _context.SanPhams.FindAsync(item.ProductId);
                if (sanPham != null)
                {
                    sanPham.SltonKho -= item.Quantity;
                }
            }

            // Tạo chi tiết thanh toán (COD hoặc ONLINE - MoMo)
            var phuongThucThanhToan = string.IsNullOrWhiteSpace(request.PhuongThucThanhToan)
                ? PaymentMethods.Cod
                : request.PhuongThucThanhToan;

            var chiTietThanhToan = new ChiTietThanhToan
            {
                IdHd = hoaDon.IdHd,
                SoTien = cart.GrandTotal,
                PhuongThuc = phuongThucThanhToan,
                TrangThai = phuongThucThanhToan == PaymentMethods.Cod
                    ? PaymentStatuses.Success
                    : PaymentStatuses.Pending,
                NgayThanhToan = phuongThucThanhToan == PaymentMethods.Cod
                    ? DateTime.Now
                    : null
            };
            _context.ChiTietThanhToans.Add(chiTietThanhToan);

            await _context.SaveChangesAsync();

            // Xóa giỏ hàng sau khi đặt hàng
            var gioHang = await _context.GioHangs
                .Include(g => g.ChiTietGioHangs)
                .FirstOrDefaultAsync(g => g.IdNd == userId);

            if (gioHang != null)
            {
                _context.ChiTietGioHangs.RemoveRange(gioHang.ChiTietGioHangs);
                await _context.SaveChangesAsync();
            }

            return await GetOrderByIdAsync(hoaDon.IdHd, user) ?? throw new Exception("Không thể lấy thông tin đơn hàng");
        }

        public async Task<OrderDto?> GetOrderByIdAsync(int orderId, ClaimsPrincipal user)
        {
            var userIdClaim = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out var userId))
            {
                throw new UnauthorizedAccessException("User not authenticated");
            }

            var hoaDon = await _context.HoaDons
                .Include(h => h.ChiTietHoaDons)
                    .ThenInclude(ct => ct.IdSpNavigation)
                        .ThenInclude(sp => sp.ChuDeNavigation)
                .Include(h => h.ChiTietThanhToans)
                .FirstOrDefaultAsync(h => h.IdHd == orderId && h.IdNd == userId);

            if (hoaDon == null) return null;

            var chiTietThanhToan = hoaDon.ChiTietThanhToans.FirstOrDefault();

            return new OrderDto
            {
                IdHd = hoaDon.IdHd,
                IdNd = hoaDon.IdNd,
                DiaChiGiaoHang = hoaDon.DiaChiGiaoHang,
                NgayDatHang = hoaDon.NgayDatHang,
                TrangThaiDonHang = hoaDon.TrangThaiDonHang,
                TongTien = hoaDon.TongTien,
                MaVanDon = hoaDon.MaVanDon,
                ChiTietHoaDon = hoaDon.ChiTietHoaDons.Select(ct => new OrderItemDto
                {
                    IdSp = ct.IdSp,
                    TenSp = ct.IdSpNavigation?.TenSp,
                    SoLuongSp = ct.SoLuongSp,
                    DonGia = ct.DonGia,
                    ThanhTien = ct.ThanhTien,
                    ProductCode = ct.IdSpNavigation?.MaSp,
                    ProductImage = ct.IdSpNavigation?.HinhAnhSp,
                    ThemeName = ct.IdSpNavigation?.ChuDeNavigation?.TenChuDe
                }).ToList(),
                ThongTinThanhToan = chiTietThanhToan != null ? new PaymentDetailDto
                {
                    IdTt = chiTietThanhToan.IdTt,
                    SoTien = chiTietThanhToan.SoTien,
                    PhuongThuc = chiTietThanhToan.PhuongThuc,
                    TrangThai = chiTietThanhToan.TrangThai,
                    MaGiaoDich = chiTietThanhToan.MaGiaoDich,
                    NgayThanhToan = chiTietThanhToan.NgayThanhToan
                } : null
            };
        }

        public async Task<List<OrderDto>> GetUserOrdersAsync(ClaimsPrincipal user)
        {
            var userIdClaim = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out var userId))
            {
                throw new UnauthorizedAccessException("User not authenticated");
            }

            var hoaDons = await _context.HoaDons
                .Include(h => h.ChiTietHoaDons)
                    .ThenInclude(ct => ct.IdSpNavigation)
                        .ThenInclude(sp => sp.ChuDeNavigation)
                .Include(h => h.ChiTietThanhToans)
                .Where(h => h.IdNd == userId)
                .OrderByDescending(h => h.NgayDatHang)
                .ToListAsync();

            return hoaDons.Select(hoaDon =>
            {
                var chiTietThanhToan = hoaDon.ChiTietThanhToans.FirstOrDefault();
                return new OrderDto
                {
                    IdHd = hoaDon.IdHd,
                    IdNd = hoaDon.IdNd,
                    DiaChiGiaoHang = hoaDon.DiaChiGiaoHang,
                    NgayDatHang = hoaDon.NgayDatHang,
                    TrangThaiDonHang = hoaDon.TrangThaiDonHang,
                    TongTien = hoaDon.TongTien,
                    MaVanDon = hoaDon.MaVanDon,
                    ChiTietHoaDon = hoaDon.ChiTietHoaDons.Select(ct => new OrderItemDto
                    {
                        IdSp = ct.IdSp,
                        TenSp = ct.IdSpNavigation?.TenSp,
                        SoLuongSp = ct.SoLuongSp,
                        DonGia = ct.DonGia,
                        ThanhTien = ct.ThanhTien,
                        ProductCode = ct.IdSpNavigation?.MaSp,
                        ProductImage = ct.IdSpNavigation?.HinhAnhSp,
                        ThemeName = ct.IdSpNavigation?.ChuDeNavigation?.TenChuDe
                    }).ToList(),
                    ThongTinThanhToan = chiTietThanhToan != null ? new PaymentDetailDto
                    {
                        IdTt = chiTietThanhToan.IdTt,
                        SoTien = chiTietThanhToan.SoTien,
                        PhuongThuc = chiTietThanhToan.PhuongThuc,
                        TrangThai = chiTietThanhToan.TrangThai,
                        MaGiaoDich = chiTietThanhToan.MaGiaoDich,
                        NgayThanhToan = chiTietThanhToan.NgayThanhToan
                    } : null
                };
            }).ToList();
        }

        public async Task<bool> UpdateOrderStatusAsync(int orderId, string status)
        {
            if (string.IsNullOrWhiteSpace(status) || !OrderStatuses.All.Contains(status))
            {
                throw new ArgumentException("Trạng thái đơn hàng không hợp lệ", nameof(status));
            }

            var hoaDon = await _context.HoaDons.FindAsync(orderId);
            if (hoaDon == null) return false;

            hoaDon.TrangThaiDonHang = status;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
