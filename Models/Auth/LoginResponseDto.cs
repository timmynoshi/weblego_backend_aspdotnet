namespace weblego_backend_aspdotnet.Models.Auth
{
    public class LoginResponseDto
    {
        public string? Token { get; set; }
        public UserProfileResponseDto? UserProfile { get; set; }
    }
}
