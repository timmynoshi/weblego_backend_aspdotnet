using Microsoft.AspNetCore.Mvc;
using weblego_backend_aspdotnet.Services;

namespace weblego_backend_aspdotnet.Controllers.Admin
{
    [ApiController]
    [Route("api/admin/[controller]")]
    public class ChatbotController : ControllerBase
    {
        private readonly ChatbotService _chatbotService;
        private readonly ILogger<ChatbotController> _logger;

        public ChatbotController(ChatbotService chatbotService, ILogger<ChatbotController> logger)
        {
            _chatbotService = chatbotService;
            _logger = logger;
        }

        [HttpPost("refresh-products")]
        public async Task<IActionResult> RefreshProducts()
        {
            try
            {
                var result = await _chatbotService.RefreshProductsAsync();
                
                if (result)
                {
                    return Ok(new { success = true, message = "Chatbot refresh triggered successfully" });
                }
                else
                {
                    return BadRequest(new { success = false, message = "Failed to trigger chatbot refresh" });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error refreshing chatbot products");
                return StatusCode(500, new { success = false, message = "Internal server error" });
            }
        }

        [HttpGet("status")]
        public async Task<IActionResult> GetStatus()
        {
            try
            {
                var status = await _chatbotService.GetStatusAsync();
                
                if (status != null)
                {
                    return Ok(new 
                    { 
                        success = true, 
                        data = new
                        {
                            products_count = status.products_count,
                            faq_count = status.faq_count,
                            qdrant_url = status.qdrant_url,
                            last_updated = status.last_updated
                        }
                    });
                }
                else
                {
                    return BadRequest(new { success = false, message = "Failed to get chatbot status" });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting chatbot status");
                return StatusCode(500, new { success = false, message = "Internal server error" });
            }
        }

        [HttpPost("test-webhook")]
        public async Task<IActionResult> TestWebhook([FromBody] TestWebhookRequest request)
        {
            try
            {
                await _chatbotService.NotifyProductUpdated(
                    request.EventType, 
                    request.ProductId, 
                    request.Data
                );

                return Ok(new { success = true, message = $"Test webhook sent for {request.EventType}" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error testing webhook");
                return StatusCode(500, new { success = false, message = "Internal server error" });
            }
        }
    }

    public class TestWebhookRequest
    {
        public string EventType { get; set; } = "product_updated";
        public int? ProductId { get; set; }
        public object? Data { get; set; }
    }
}
