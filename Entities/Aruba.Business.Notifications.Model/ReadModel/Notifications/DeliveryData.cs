using System;

namespace Aruba.Business.Notifications.Model.ReadModel
{
    public class DeliveryData
    {
        public long NotificationEventID { get; set; }
        public long DeliveryDataID { get; set; }
        public string ServiceTypeCode { get; set; }
        public string NotificationTypeCode { get; set; }
        public int Priority { get; set; }
        public int? QueueID { get; set; }
        public int StatusID { get; set; }
        public int ChannelID { get; set; }
        public int FormatID { get; set; }
        public int LanguageID { get; set; }
        public string LanguageIsoCode { get; set; }
        public int? CustomerID { get; set; }
        public int? CompanyID { get; set; }
        public string OrderID { get; set; }
        public int? ServiceID { get; set; }
        public string ContractCode { get; set; }
        public string UniqueContextCode { get; set; }
        public string ECom_SubscriptionID { get; set; }
        public string ECom_BillingContainerID { get; set; }
        public string ECom_ServiceGroupID { get; set; }
        public string ECom_ServiceID { get; set; }
        public string Sender { get; set; }
        public string Recipient { get; set; }
        public SentAttachment[] Attachments { get; set; }
        public int MaxRetries { get; set; }
        public int Retries { get; set; }
        public int ParentMessageID { get; set; }
        public string TemplatedTitle { get; set; }
        public int CertificationTypeID { get; set; }
        public DateTime CreatedOnUtc { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? ModifiedOnUtc { get; set; }
        public string ModifiedBy { get; set; }
        public string ReplyTo { get; set; }
        public string ProviderCode { get; set; }
        public int CategoryID { get; set; }
        public string IdentityID { get; set; }
    }
}
