using weblego_backend_aspdotnet.Models.Auth;

namespace weblego_backend_aspdotnet.Services.Interfaces
{
    public interface IUserService
    {
        Task<UserProfileResponseDto?> GetUserProfileAsync(int userId);
        Task<bool> UpdateUserProfileAsync(int userId, UpdateUserProfileRequestDto request);
    }
}
