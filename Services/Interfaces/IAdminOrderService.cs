using weblego_backend_aspdotnet.Models.DTOs;

namespace weblego_backend_aspdotnet.Services.Interfaces
{
    public interface IAdminOrderService
    {
        Task<IReadOnlyList<AdminOrderSummaryDto>> GetOrdersAsync(AdminOrderQueryParameters parameters);
        Task<AdminOrderDetailDto?> GetOrderDetailAsync(int orderId);
        Task<bool> UpdateOrderStatusAsync(int orderId, UpdateAdminOrderStatusRequestDto request);
        Task<bool> UpdateOrderPaymentAsync(int orderId, UpdateAdminOrderPaymentRequestDto request);
    }
}
