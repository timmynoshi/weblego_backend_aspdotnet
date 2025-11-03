using System.ComponentModel.DataAnnotations;

namespace weblego_backend_aspdotnet.Models.Auth
{
    public class RegisterRequestDto
    {
        [Required]
        public string? Username { get; set; }

        [Required]
        [EmailAddress]
        public string? Email { get; set; }

        [Required]
        public string? Password { get; set; }

        [Required]
        public string? FullName { get; set; }

        public DateOnly? DateOfBirth { get; set; }

        public string? PhoneNumber { get; set; }

        public string? Address { get; set; }

        public string? Ward { get; set; }
    }
}
