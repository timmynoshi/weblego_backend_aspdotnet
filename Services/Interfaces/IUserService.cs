using weblego_backend_aspdotnet.Models.Auth;
using weblego_backend_aspdotnet.Models.DTOs;

namespace weblego_backend_aspdotnet.Services.Interfaces
{
    public interface IUserService
    {
        Task<UserProfileResponseDto?> GetUserProfileAsync(int userId);
        Task<bool> UpdateUserProfileAsync(int userId, UpdateUserProfileRequestDto request);
        Task<IEnumerable<AdminUserDto>> GetAdminUsersAsync();
        Task<bool> CreateAdminUserAsync(CreateAdminUserRequestDto request);
        Task<bool> UpdateAdminUserAsync(int accountId, UpdateAdminUserRequestDto request);
        Task<bool> ToggleAdminUserStatusAsync(int accountId, bool isActive);
    }
}
