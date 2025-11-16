using System.Security.Claims;
using weblego_backend_aspdotnet.Models.DTOs;

namespace weblego_backend_aspdotnet.Services.Interfaces
{
    public interface IOrderService
    {
        Task<OrderDto> CreateOrderAsync(CreateOrderRequestDto request, ClaimsPrincipal user);
        Task<OrderDto?> GetOrderByIdAsync(int orderId, ClaimsPrincipal user);
        Task<List<OrderDto>> GetUserOrdersAsync(ClaimsPrincipal user);
        Task<bool> UpdateOrderStatusAsync(int orderId, string status);
    }
}
