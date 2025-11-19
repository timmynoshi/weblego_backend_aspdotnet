namespace weblego_backend_aspdotnet.Configurations
{
    public class MomoApiOptions
    {
        public string ApiUrl { get; set; } = string.Empty;
        public string SecretKey { get; set; } = string.Empty;
        public string AccessKey { get; set; } = string.Empty;
        public string PartnerCode { get; set; } = string.Empty;
        public string RequestType { get; set; } = "captureMoMoWallet";
        public string ReturnUrl { get; set; } = string.Empty;
        public string NotifyUrl { get; set; } = string.Empty;
        public string FrontendRedirectUrl { get; set; } = string.Empty;
        public string ExtraData { get; set; } = string.Empty;
    }
}
