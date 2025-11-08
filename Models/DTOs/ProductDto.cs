namespace weblego_backend_aspdotnet.Models.DTOs
{
    public class ProductDto
    {
        public int Id { get; set; }
        public string MaSP { get; set; }
        public string TenSP { get; set; }
        public string TenChuDe { get; set; }
        public int? DoTuoi { get; set; }
        public decimal DonGia { get; set; }
        public string HinhAnhChinh { get; set; }
        public string? MoTa { get; set; }
        public int? SoLuong { get; set; }
        public int? SoLuongGach { get; set; }
        public List<string> HinhAnhPhu { get; set; }
    }
}