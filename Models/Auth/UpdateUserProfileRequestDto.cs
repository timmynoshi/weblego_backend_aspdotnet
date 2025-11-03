using System.ComponentModel.DataAnnotations;

namespace weblego_backend_aspdotnet.Models.Auth
{
    public class UpdateUserProfileRequestDto
    {
        [Required]
        [EmailAddress]
        public string? Email { get; set; }

        public string? FullName { get; set; }

        public DateOnly? DateOfBirth { get; set; }

        public string? PhoneNumber { get; set; }

        public string? Address { get; set; }

        public string? Ward { get; set; }

        // Optional: For changing password. Leave empty or null if not changing.
        public string? NewPassword { get; set; }
    }
}
