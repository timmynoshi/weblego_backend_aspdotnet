namespace weblego_backend_aspdotnet.Models.DTOs
{
    public class ProductImageDto
    {
        public int? Id { get; set; }
        public string? Url { get; set; }
        public int Order { get; set; }
        public bool IsPrimary { get; set; }
    }
}
