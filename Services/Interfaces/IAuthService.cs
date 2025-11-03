using weblego_backend_aspdotnet.Models.Auth;

namespace weblego_backend_aspdotnet.Services.Interfaces
{
    public interface IAuthService
    {
        Task<LoginResponseDto?> LoginAsync(LoginRequestDto request);
        Task<bool> RegisterAsync(RegisterRequestDto request);
    }
}
