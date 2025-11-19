using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using weblego_backend_aspdotnet.Models.DTOs;
using weblego_backend_aspdotnet.Services.Interfaces;

namespace weblego_backend_aspdotnet.Controllers
{
    [ApiController]
    [Route("api/admin/orders")]
    [Authorize]
    public class AdminOrdersController : ControllerBase
    {
        private readonly IAdminOrderService _adminOrderService;

        public AdminOrdersController(IAdminOrderService adminOrderService)
        {
            _adminOrderService = adminOrderService;
        }

        [HttpGet]
        public async Task<IActionResult> GetOrders([FromQuery] AdminOrderQueryParameters parameters)
        {
            var orders = await _adminOrderService.GetOrdersAsync(parameters);
            return Ok(orders);
        }

        [HttpGet("{orderId:int}")]
        public async Task<IActionResult> GetOrderDetail(int orderId)
        {
            var order = await _adminOrderService.GetOrderDetailAsync(orderId);
            if (order == null)
            {
                return NotFound();
            }

            return Ok(order);
        }

        [HttpPatch("{orderId:int}/status")]
        public async Task<IActionResult> UpdateOrderStatus(int orderId, [FromBody] UpdateAdminOrderStatusRequestDto request)
        {
            if (request == null)
            {
                return BadRequest();
            }

            var success = await _adminOrderService.UpdateOrderStatusAsync(orderId, request);
            if (!success)
            {
                return NotFound();
            }

            return NoContent();
        }

        [HttpPatch("{orderId:int}/payment")]
        public async Task<IActionResult> UpdateOrderPayment(int orderId, [FromBody] UpdateAdminOrderPaymentRequestDto request)
        {
            if (request == null)
            {
                return BadRequest();
            }

            var success = await _adminOrderService.UpdateOrderPaymentAsync(orderId, request);
            if (!success)
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}
