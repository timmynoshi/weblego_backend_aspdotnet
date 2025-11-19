using System.Collections.Generic;

namespace weblego_backend_aspdotnet.Models.Constants
{
    public static class OrderStatuses
    {
        public const string PendingConfirmation = "ChoXacNhan";
        public const string Confirmed = "DaXacNhan";
        public const string Shipping = "DangGiaoHang";
        public const string Completed = "HoanTat";
        public const string Cancelled = "DaHuy";

        public static readonly HashSet<string> All = new()
        {
            PendingConfirmation,
            Confirmed,
            Shipping,
            Completed,
            Cancelled
        };
    }

    public static class PaymentStatuses
    {
        public const string Pending = "ChoXuLy";
        public const string Success = "ThanhCong";
        public const string Failed = "ThatBai";
        public const string Refunded = "HoanTien";

        public static readonly HashSet<string> All = new()
        {
            Pending,
            Success,
            Failed,
            Refunded
        };
    }

    public static class PaymentMethods
    {
        public const string Cod = "COD";
        public const string Online = "ONLINE";
    }
}
