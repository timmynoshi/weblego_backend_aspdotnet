using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace weblego_backend_aspdotnet.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ChatbotController : ControllerBase
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;
        private readonly ILogger<ChatbotController> _logger;
        private readonly string _chatbotApiUrl;

        public ChatbotController(
            IHttpClientFactory httpClientFactory,
            IConfiguration configuration,
            ILogger<ChatbotController> logger)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
            _logger = logger;
            
            // Get chatbot API URL from configuration
            _chatbotApiUrl = _configuration["ChatbotApi:BaseUrl"] ?? "http://localhost:8000/api/chat";
        }

        [HttpPost("message")]
        public async Task<IActionResult> SendMessage([FromBody] ChatMessageRequest request)
        {
            try
            {
                var httpClient = _httpClientFactory.CreateClient();
                
                // Forward request to chatbot microservice
                var chatbotRequest = new
                {
                    message = request.Message,
                    session_id = request.SessionId
                };

                var jsonContent = JsonSerializer.Serialize(chatbotRequest);
                var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");
                
                var response = await httpClient.PostAsync($"{_chatbotApiUrl}/message", content);
                
                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError("Chatbot API returned status: {StatusCode}", response.StatusCode);
                    return StatusCode((int)response.StatusCode, new { 
                        error = "Chatbot service unavailable" 
                    });
                }

                var responseContent = await response.Content.ReadAsStringAsync();
                var chatbotResponse = JsonSerializer.Deserialize<JsonElement>(responseContent);
                
                return Ok(chatbotResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error forwarding message to chatbot service");
                return StatusCode(500, new { 
                    error = "Internal server error",
                    message = "Failed to process chat message"
                });
            }
        }

        [HttpGet("history/{sessionId}")]
        public async Task<IActionResult> GetChatHistory(string sessionId)
        {
            try
            {
                var httpClient = _httpClientFactory.CreateClient();
                
                var response = await httpClient.GetAsync($"{_chatbotApiUrl}/history/{sessionId}");
                
                if (!response.IsSuccessStatusCode)
                {
                    return StatusCode((int)response.StatusCode, new { 
                        error = "Failed to retrieve chat history" 
                    });
                }

                var responseContent = await response.Content.ReadAsStringAsync();
                var chatbotResponse = JsonSerializer.Deserialize<JsonElement>(responseContent);
                
                return Ok(chatbotResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving chat history");
                return StatusCode(500, new { 
                    error = "Internal server error",
                    message = "Failed to retrieve chat history"
                });
            }
        }

        [HttpDelete("session/{sessionId}")]
        public async Task<IActionResult> ClearSession(string sessionId)
        {
            try
            {
                var httpClient = _httpClientFactory.CreateClient();
                
                var response = await httpClient.DeleteAsync($"{_chatbotApiUrl}/session/{sessionId}");
                
                if (!response.IsSuccessStatusCode)
                {
                    return StatusCode((int)response.StatusCode, new { 
                        error = "Failed to clear session" 
                    });
                }

                var responseContent = await response.Content.ReadAsStringAsync();
                var chatbotResponse = JsonSerializer.Deserialize<JsonElement>(responseContent);
                
                return Ok(chatbotResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error clearing chat session");
                return StatusCode(500, new { 
                    error = "Internal server error",
                    message = "Failed to clear session"
                });
            }
        }

        [HttpGet("health")]
        public async Task<IActionResult> HealthCheck()
        {
            try
            {
                var httpClient = _httpClientFactory.CreateClient();
                
                var response = await httpClient.GetAsync($"{_chatbotApiUrl}/health");
                
                if (!response.IsSuccessStatusCode)
                {
                    return StatusCode((int)response.StatusCode, new { 
                        status = "unhealthy",
                        chatbotService = "down"
                    });
                }

                var responseContent = await response.Content.ReadAsStringAsync();
                var chatbotResponse = JsonSerializer.Deserialize<JsonElement>(responseContent);
                
                return Ok(new { 
                    status = "healthy",
                    chatbotService = "up",
                    chatbotDetails = chatbotResponse
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Chatbot health check failed");
                return StatusCode(503, new { 
                    status = "unhealthy",
                    chatbotService = "down",
                    error = ex.Message
                });
            }
        }
    }

    // Request/Response DTOs
    public class ChatMessageRequest
    {
        public string Message { get; set; } = string.Empty;
        public string? SessionId { get; set; }
    }

    public class ChatMessageResponse
    {
        public string Response { get; set; } = string.Empty;
        public string Intent { get; set; } = string.Empty;
        public object? Context { get; set; }
        public bool NeedsHuman { get; set; }
        public string SessionId { get; set; } = string.Empty;
    }
}
