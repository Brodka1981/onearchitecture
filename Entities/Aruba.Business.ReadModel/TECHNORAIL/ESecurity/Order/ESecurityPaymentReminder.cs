using System;

namespace Aruba.Business.ReadModel
{
    public class ESecurityPaymentReminder
    {
        public string MultiOrderId { get; set; }
        public int OrderId { get; set; }
        public decimal? OrderArticleId { get; set; }
        public int AnagraficId { get; set; }
        public DateTime? OrderDate { get; set; }
        public bool Renew { get; set; }
        public int? SalesTypeId { get; set; }
        public int? ServiceId { get; set; }
        public DateTime? ExpirationOrderDate { get; set; }
        public string Email { get; set; }
        public int DaysFromOrder { get; set; }
    }

    public class SubConservationPaymentReminder : ESecurityPaymentReminder
    {
        public decimal? Cost { get; set; }
        public decimal? CostVoucherOrder { get; set; }
        public int? Duration { get; set; }
    }

    public class SpidPaymentReminder : ESecurityPaymentReminder
    {
        // Qui viene riportato il costo dell'identità, quando l'id articolo è 3880, 3881, 5678 o 5857
        public decimal? OtpCost { get; set; }
        public int? OtpDuration { get; set; }
        public int? OtpOrderId { get; set; }
        public int? OtpServiceId { get; set; }
        public int? OtpQuantity { get; set; }
        public decimal? OtpDisplayCost { get; set; }
        public int? OtpDisplayDuration { get; set; }
        public int? OtpDisplayOrderId { get; set; }
        public int? OtpDisplayServiceId { get; set; }
        public int? OtpDisplayQuantity { get; set; }
        public decimal? OtpUsbCost { get; set; }
        public int? OtpUsbDuration { get; set; }
        public int? OtpUsbOrderId { get; set; }
        public int? OtpUsbServiceId { get; set; }
        public int? OtpUsbQuantity { get; set; }
        public decimal? OtpDisplayCardCost { get; set; }
        public int? OtpDisplayCardDuration { get; set; }
        public int? OtpDisplayCardOrderId { get; set; }
        public int? OtpDisplayCardServiceId { get; set; }
        public int? OtpDisplayCardQuantity { get; set; }
        public decimal? DeVisuCost { get; set; }
        public int? DeVisuDuration { get; set; }
        public int? DeVisuOrderId { get; set; }
        public int? DeVisuServiceId { get; set; }
        public int? DeVisuQuantity { get; set; }
        public decimal? DeliveryCost { get; set; }
        public decimal? CredentialL3Cost { get; set; }
        public int? CredentialL3Duration { get; set; }
        public int? CredentialL3OrderId { get; set; }
        public int? CredentialL3ServiceId { get; set; }
        public int? CredentialL3Quantity { get; set; }
        public decimal? TotalDiscount { get; set; }
    }
}
