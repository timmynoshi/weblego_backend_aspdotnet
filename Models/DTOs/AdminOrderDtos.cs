namespace weblego_backend_aspdotnet.Models.DTOs
{
    public class AdminOrderQueryParameters
    {
        public string? Search { get; set; }
        public string? Status { get; set; }
        public string? PaymentStatus { get; set; }
        public string? PaymentMethod { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
    }

    public class AdminOrderSummaryDto
    {
        public int OrderId { get; set; }
        public int? CustomerId { get; set; }
        public string? CustomerName { get; set; }
        public string? Email { get; set; }
        public string? Username { get; set; }
        public string? PhoneNumber { get; set; }
        public string? ShippingAddress { get; set; }
        public string? TrackingCode { get; set; }
        public DateTime? OrderDate { get; set; }
        public string? Status { get; set; }
        public decimal? TotalAmount { get; set; }
        public string? PaymentMethod { get; set; }
        public string? PaymentStatus { get; set; }
    }

    public class AdminOrderDetailDto : AdminOrderSummaryDto
    {
        public List<AdminOrderItemDto> Items { get; set; } = new();
        public AdminPaymentDetailDto? PaymentDetail { get; set; }
    }

    public class AdminOrderItemDto
    {
        public int ProductId { get; set; }
        public string? ProductCode { get; set; }
        public string? ProductName { get; set; }
        public int? Quantity { get; set; }
        public decimal? UnitPrice { get; set; }
        public decimal? TotalPrice { get; set; }
        public string? ThemeName { get; set; }
        public string? Thumbnail { get; set; }
    }

    public class AdminPaymentDetailDto
    {
        public int PaymentId { get; set; }
        public decimal? Amount { get; set; }
        public string? Method { get; set; }
        public string? Status { get; set; }
        public string? TransactionCode { get; set; }
        public DateTime? PaidAt { get; set; }
    }

    public class UpdateAdminOrderStatusRequestDto
    {
        public string Status { get; set; } = string.Empty;
        public string? TrackingCode { get; set; }
    }

    public class UpdateAdminOrderPaymentRequestDto
    {
        public string PaymentStatus { get; set; } = string.Empty;
        public string? PaymentMethod { get; set; }
        public string? TransactionCode { get; set; }
    }
}
