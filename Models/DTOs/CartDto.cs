namespace weblego_backend_aspdotnet.Models.DTOs
{
    public class CartDto
    {
        public List<CartItemDto> Items { get; set; } = new List<CartItemDto>();
        public decimal GrandTotal { get; set; }
    }
}
