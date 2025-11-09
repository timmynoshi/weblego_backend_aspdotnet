using System.Security.Claims;
using weblego_backend_aspdotnet.Models.DTOs;

namespace weblego_backend_aspdotnet.Services.Interfaces
{
    public interface IWishlistService
    {
        Task<IEnumerable<WishlistProductDto>> GetWishlistAsync(ClaimsPrincipal user);
        Task<bool> ToggleWishlistAsync(int productId, ClaimsPrincipal user);
        Task<IEnumerable<int>> GetWishlistIdsAsync(ClaimsPrincipal user);
    }
}
