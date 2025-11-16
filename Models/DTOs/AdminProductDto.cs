using System.Collections.Generic;

namespace weblego_backend_aspdotnet.Models.DTOs
{
    public class AdminProductDto
    {
        public int Id { get; set; }
        public string? ProductCode { get; set; }
        public string? Name { get; set; }
        public int? ThemeId { get; set; }
        public string? ThemeName { get; set; }
        public int? Age { get; set; }
        public decimal? Price { get; set; }
        public int? BrickCount { get; set; }
        public int? Stock { get; set; }
        public string Status { get; set; } = "available";
        public string? PrimaryImage { get; set; }
        public List<ProductImageDto> Images { get; set; } = new();
    }
}
