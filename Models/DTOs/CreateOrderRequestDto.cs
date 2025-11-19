namespace weblego_backend_aspdotnet.Models.DTOs
{
    public class CreateOrderRequestDto
    {
        public string DiaChiGiaoHang { get; set; } = string.Empty;
        public string? GhiChu { get; set; }
        public string PhuongThucThanhToan { get; set; } = "COD"; // COD hoặc ONLINE (MoMo)
    }
}
