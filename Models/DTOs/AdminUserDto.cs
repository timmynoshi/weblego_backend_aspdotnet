namespace weblego_backend_aspdotnet.Models.DTOs
{
    public class AdminUserDto
    {
        public int AccountId { get; set; }
        public int? UserId { get; set; }
        public string? Username { get; set; }
        public string? Email { get; set; }
        public string? FullName { get; set; }
        public DateOnly? DateOfBirth { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Address { get; set; }
        public string? WardCode { get; set; }
        public string? WardName { get; set; }
        public string? ProvinceId { get; set; }
        public string? ProvinceName { get; set; }
        public string? Role { get; set; }
        public string? AccountType { get; set; }
        public bool IsActive { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? LastLoginAt { get; set; }
    }
}
