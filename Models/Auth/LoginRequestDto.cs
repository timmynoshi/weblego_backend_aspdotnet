using System.ComponentModel.DataAnnotations;

namespace weblego_backend_aspdotnet.Models.Auth
{
    public class LoginRequestDto
    {
        [Required]
        public string? Username { get; set; }

        [Required]
        public string? Password { get; set; }
    }
}
