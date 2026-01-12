using System;

namespace Aruba.Business.Infrastructure.Model.ReadModel.Notification
{
    public class DeliveryData
    {
        public Guid ID { get; set; }
        public int NotificationEventID { get; set; }
        public int StatusID { get; set; }
        public int ChannelID { get; set; }
        public string[] Recipient { get; set; }
        public string[] Sender { get; set; }
        public DateTime? CreatedOnUtc { get; set; }
        public DateTime? ModifiedOnUtc { get; set; }
        public bool? IsCopy { get; set; }
        public int LanguageID { get; set; }
        public int? OrderID { get; set; }
        public int? ServiceID { get; set; }
        public string Title { get; set; }
        public int? ServiceTypeID { get; set; }
    }
}
