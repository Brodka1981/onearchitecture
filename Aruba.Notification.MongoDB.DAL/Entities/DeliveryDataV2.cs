using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;

namespace Aruba.Notification.MongoDB.DAL.Entities
{
    [BsonIgnoreExtraElements]
    public class DeliveryDataV2Base
    {
        [BsonId]
        public long DeliveryDataID { get; set; }
        public Guid? V1_DeliveryDataID { get; set; }
        public long NotificationEventID { get; set; }
        public int StatusID { get; set; }
        public int ChannelID { get; set; }
        public int FormatID { get; set; }
        public int LanguageID { get; set; }
        public string LanguageIsoCode { get; set; }
        public string Sender { get; set; }
        public string Recipient { get; set; }
        public SentAttachmentV2[] Attachments { get; set; }
        public int Retries { get; set; }
        public int ParentMessageID { get; set; }
        public DateTime CreatedOnUtc { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? ModifiedOnUtc { get; set; }
        public string ModifiedBy { get; set; }
        public string ServiceTypeCode { get; set; }
        public string NotificationTypeCode { get; set; }
        public int Priority { get; set; }
        public int? QueueID { get; set; }
        public int MaxRetries { get; set; }
        public int? CompanyID { get; set; }
        public int? CustomerID { get; set; }
        public string OrderID { get; set; }
        public int? ServiceID { get; set; }
        public string ContractCode { get; set; }
        public string UniqueContextCode { get; set; }
        public string TemplatedTitle { get; set; }
        public int CertificationTypeID { get; set; }
        public string Error { get; set; }
        public string ReplyTo { get; set; }
    }

    [BsonIgnoreExtraElements]
    public class DeliveryDataV2 : DeliveryDataV2Base
    {
        public string TemplatedContent { get; set; }
        public BsonValue CustomInfo { get; set; }
    }

    [BsonIgnoreExtraElements]
    public class SentAttachmentV2
    {
        public int SentAttachmentType { get; set; }
        public string FilePath { get; set; }
    }
}
