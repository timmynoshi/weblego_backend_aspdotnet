namespace weblego_backend_aspdotnet.Models.DTOs
{
    public class OrderDto
    {
        public int IdHd { get; set; }
        public int? IdNd { get; set; }
        public string? DiaChiGiaoHang { get; set; }
        public DateTime? NgayDatHang { get; set; }
        public string? TrangThaiDonHang { get; set; }
        public decimal? TongTien { get; set; }
        public string? MaVanDon { get; set; }
        public List<OrderItemDto> ChiTietHoaDon { get; set; } = new List<OrderItemDto>();
        public PaymentDetailDto? ThongTinThanhToan { get; set; }
    }

    public class OrderItemDto
    {
        public int IdSp { get; set; }
        public string? TenSp { get; set; }
        public int? SoLuongSp { get; set; }
        public decimal? DonGia { get; set; }
        public decimal? ThanhTien { get; set; }
        public string? ProductCode { get; set; }
        public string? ProductImage { get; set; }
        public string? ThemeName { get; set; }
    }

    public class PaymentDetailDto
    {
        public int IdTt { get; set; }
        public decimal? SoTien { get; set; }
        public string? PhuongThuc { get; set; }
        public string? TrangThai { get; set; }
        public string? MaGiaoDich { get; set; }
        public DateTime? NgayThanhToan { get; set; }
    }
}
