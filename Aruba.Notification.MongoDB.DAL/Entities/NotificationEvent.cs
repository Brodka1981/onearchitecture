using System;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Aruba.Notification.MongoDB.DAL.Entities
{
    [BsonIgnoreExtraElements]
    public class NotificationEvent
    {
        [BsonId]
        public long NotificationEventID { get; set; }
        public int? V1_NotificationEventID { get; set; }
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
        public BsonValue CustomInfo { get; set; }
        public DateTime CreatedOnUtc { get; set; }
        public string CreatedBy { get; set; }
        public NotificationEventParameter[] Parameters { get; set; }
        public string LanguageIsoCode { get; set; }
    }
}
