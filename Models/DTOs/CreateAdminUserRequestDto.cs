namespace weblego_backend_aspdotnet.Models.DTOs
{
    public class CreateAdminUserRequestDto
    {
        public string Username { get; set; } = null!;
        public string Password { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string? FullName { get; set; }
        public DateOnly? DateOfBirth { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Address { get; set; }
        public string? WardCode { get; set; }
        public string? Role { get; set; }
        public string? AccountType { get; set; }
    }
}
