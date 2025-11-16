namespace weblego_backend_aspdotnet.Models.DTOs
{
    public class AdminProductUpsertRequestDto
    {
        public string ProductCode { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public int ThemeId { get; set; }
        public int? Age { get; set; }
        public decimal Price { get; set; }
        public int? BrickCount { get; set; }
        public int? Stock { get; set; }
        public string? Description { get; set; }
    }
}
