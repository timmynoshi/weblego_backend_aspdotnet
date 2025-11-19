namespace weblego_backend_aspdotnet.Models.DTOs
{
    public class CreateMomoPaymentRequestDto
    {
        public int OrderId { get; set; }
    }

    public class MomoCreatePaymentResponseDto
    {
        public string PayUrl { get; set; } = string.Empty;
        public string? QrCodeUrl { get; set; }
        public string? Deeplink { get; set; }
        public string? Message { get; set; }
        public string? RequestId { get; set; }
        public string? OrderId { get; set; }
    }

    public class MomoReturnQueryDto
    {
        public string? PartnerCode { get; set; }
        public string? OrderId { get; set; }
        public string? RequestId { get; set; }
        public string? Amount { get; set; }
        public string? OrderInfo { get; set; }
        public string? OrderType { get; set; }
        public string? TransId { get; set; }
        public string? ResultCode { get; set; }
        public string? Message { get; set; }
        public string? PayType { get; set; }
        public string? ResponseTime { get; set; }
        public string? ExtraData { get; set; }
        public string? Signature { get; set; }
    }

    public class MomoIpnRequestDto
    {
        public string? PartnerCode { get; set; }
        public string? OrderId { get; set; }
        public string? RequestId { get; set; }
        public string? Amount { get; set; }
        public string? OrderInfo { get; set; }
        public string? OrderType { get; set; }
        public string? TransId { get; set; }
        public string? ResultCode { get; set; }
        public string? Message { get; set; }
        public string? PayType { get; set; }
        public string? ResponseTime { get; set; }
        public string? ExtraData { get; set; }
        public string? Signature { get; set; }
    }

    public class MomoIpnResponseDto
    {
        public int ResultCode { get; set; }
        public string Message { get; set; } = string.Empty;
    }

    public class MomoPaymentStatusResultDto
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public string RedirectUrl { get; set; } = string.Empty;
        public int? OrderId { get; set; }
    }
}
