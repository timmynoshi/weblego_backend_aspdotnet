using System.Security.Claims;
using weblego_backend_aspdotnet.Models.DTOs;

namespace weblego_backend_aspdotnet.Services.Interfaces
{
    public interface IMomoPaymentService
    {
        Task<MomoCreatePaymentResponseDto> CreatePaymentAsync(CreateMomoPaymentRequestDto request, ClaimsPrincipal user);
        Task<MomoPaymentStatusResultDto> HandleReturnAsync(MomoReturnQueryDto query);
        Task<MomoIpnResponseDto> HandleIpnAsync(MomoIpnRequestDto request);
    }
}
