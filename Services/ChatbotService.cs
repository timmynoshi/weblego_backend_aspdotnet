using System.Net.Http.Json;
using Microsoft.Extensions.Configuration;

namespace weblego_backend_aspdotnet.Services
{
    public class ChatbotService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _config;
        private readonly ILogger<ChatbotService> _logger;

        public ChatbotService(HttpClient httpClient, IConfiguration config, ILogger<ChatbotService> logger)
        {
            _httpClient = httpClient;
            _config = config;
            _logger = logger;
            
            var baseUrl = _config["ChatbotApi:BaseUrl"] ?? "http://localhost:8000";
            var apiKey = _config["ChatbotApi:ApiKey"] ?? "Bearer lego-chatbot-2024";
            
            _httpClient.BaseAddress = new Uri(baseUrl);
            _httpClient.DefaultRequestHeaders.Authorization = 
                System.Net.Http.Headers.AuthenticationHeaderValue.Parse(apiKey);
        }

        public async Task NotifyProductUpdated(string eventType, int? productId = null, object? data = null)
        {
            try
            {
                var payload = new
                {
                    event_type = eventType,
                    product_id = productId,
                    data = data
                };

                _logger.LogInformation($"Sending webhook: {eventType} for product {productId}");
                
                var response = await _httpClient.PostAsJsonAsync("/api/admin/webhook/product-updated", payload);
                
                if (response.IsSuccessStatusCode)
                {
                    _logger.LogInformation($"Webhook sent successfully for {eventType}");
                }
                else
                {
                    _logger.LogWarning($"Webhook failed: {response.StatusCode} - {await response.Content.ReadAsStringAsync()}");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error sending webhook for {eventType}");
                // Don't throw - webhook failures shouldn't break main operations
            }
        }

        public async Task<bool> RefreshProductsAsync()
        {
            try
            {
                _logger.LogInformation("Manual refresh triggered");
                
                var response = await _httpClient.PostAsync("/api/admin/refresh-products", null);
                
                if (response.IsSuccessStatusCode)
                {
                    _logger.LogInformation("Manual refresh successful");
                    return true;
                }
                else
                {
                    _logger.LogWarning($"Manual refresh failed: {response.StatusCode}");
                    return false;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during manual refresh");
                return false;
            }
        }

        public async Task<ChatbotStatus?> GetStatusAsync()
        {
            try
            {
                var response = await _httpClient.GetFromJsonAsync<ChatbotStatus>("/api/admin/status");
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting chatbot status");
                return null;
            }
        }
    }

    public class ChatbotStatus
    {
        public int products_count { get; set; }
        public int faq_count { get; set; }
        public string qdrant_url { get; set; } = string.Empty;
        public string last_updated { get; set; } = string.Empty;
    }
}
