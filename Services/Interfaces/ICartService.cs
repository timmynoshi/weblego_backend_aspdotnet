using System.Security.Claims;
using weblego_backend_aspdotnet.Models.DTOs;

namespace weblego_backend_aspdotnet.Services.Interfaces
{
    public interface ICartService
    {
        Task<CartDto> GetCartAsync(ClaimsPrincipal user);
        Task AddToCartAsync(AddToCartRequestDto request, ClaimsPrincipal user);
        Task UpdateCartItemAsync(UpdateCartItemRequestDto request, ClaimsPrincipal user);
        Task RemoveFromCartAsync(int productId, ClaimsPrincipal user);
    }
}
