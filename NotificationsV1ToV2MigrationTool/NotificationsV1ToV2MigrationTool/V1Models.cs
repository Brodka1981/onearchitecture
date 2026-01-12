using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NotificationsV1ToV2MigrationTool
{
    public class MongoDeliveryDataV1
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
        public string Content { get; set; }
    }
}
