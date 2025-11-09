namespace weblego_backend_aspdotnet.Models.DTOs
{
    public class CartItemDto
    {
        public int ProductId { get; set; }
        public string? ProductName { get; set; }
        public string? ProductImage { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public decimal Total { get; set; }
        public string? ProductCode { get; set; }
        public string? ThemeName { get; set; }
    }
}
