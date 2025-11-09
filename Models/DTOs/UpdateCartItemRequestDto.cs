using System.ComponentModel.DataAnnotations;

namespace weblego_backend_aspdotnet.Models.DTOs
{
    public class UpdateCartItemRequestDto
    {
        [Required]
        public int ProductId { get; set; }
        [Required]
        [Range(0, int.MaxValue, ErrorMessage = "Quantity must be a non-negative number")]
        public int Quantity { get; set; }
    }
}
