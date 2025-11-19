using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using weblego_backend_aspdotnet.Models.DTOs;
using weblego_backend_aspdotnet.Services.Interfaces;

namespace weblego_backend_aspdotnet.Controllers
{
    [Route("api/payment/momo")]
    [ApiController]
    public class PaymentController : ControllerBase
    {
        private readonly IMomoPaymentService _momoPaymentService;

        public PaymentController(IMomoPaymentService momoPaymentService)
        {
            _momoPaymentService = momoPaymentService;
        }

        [HttpPost("create")]
        [Authorize]
        public async Task<IActionResult> CreatePayment([FromBody] CreateMomoPaymentRequestDto request)
        {
            if (request == null || request.OrderId <= 0)
            {
                return BadRequest(new { success = false, message = "Thiếu thông tin orderId" });
            }

            try
            {
                var result = await _momoPaymentService.CreatePaymentAsync(request, User);
                return Ok(new { success = true, data = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        [HttpGet("return")]
        [AllowAnonymous]
        public async Task<IActionResult> HandleReturn([FromQuery] MomoReturnQueryDto query)
        {
            var result = await _momoPaymentService.HandleReturnAsync(query);
            return Redirect(result.RedirectUrl);
        }

        [HttpPost("notify")]
        [AllowAnonymous]
        public async Task<IActionResult> HandleIpn([FromBody] MomoIpnRequestDto request)
        {
            var result = await _momoPaymentService.HandleIpnAsync(request);
            return Ok(result);
        }
    }
}
