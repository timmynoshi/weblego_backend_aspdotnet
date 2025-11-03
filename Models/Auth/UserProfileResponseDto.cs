namespace weblego_backend_aspdotnet.Models.Auth
{
    public class UserProfileResponseDto
    {
        public int Id { get; set; }
        public string? Username { get; set; }
        public string? Email { get; set; }
        public string? FullName { get; set; }
        public DateOnly? DateOfBirth { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Address { get; set; }
        public string? Ward { get; set; }
        public string? Role { get; set; }
        public string? ProvinceId { get; set; }
    }
}
