using MongoDB.Bson.Serialization.Attributes;
using System;

namespace Aruba.Notification.MongoDB.DAL.Entities
{
    public class DeliveryDataBase
    {
        [BsonId]
        public System.Guid ID { get; set; }
        public int NotificationEventID { get; set; }
        public int StatusID { get; set; }
        public int? OrderID { get; set; }
        public int? ServiceID { get; set; }
        public int? ServiceTypeID { get; set; }
        public int ChannelID { get; set; }
        public string[] Recipient { get; set; }
        public string[] Sender { get; set; }
        public DateTime? CreatedOnUtc { get; set; }
        public DateTime? ModifiedOnUtc { get; set; }
        public bool? IsCopy { get; set; }
        public int LanguageID { get; set; }
        public string Title { get; set; }
    }

    public class DeliveryData : DeliveryDataBase
    {
        public string Content { get; set; }
    }
}
