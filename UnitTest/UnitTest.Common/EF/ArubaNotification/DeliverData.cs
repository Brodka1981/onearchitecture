namespace UnitTest.Common.EF.ArubaNotification
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("DeliverData")]
    public partial class DeliverData
    {
        public Guid ID { get; set; }

        public int NotificationEventID { get; set; }

        public int StatusID { get; set; }

        public int ChannelID { get; set; }

        [Required]
        [StringLength(254)]
        public string Recipient { get; set; }

        public virtual DeliveryChannels DeliveryChannels { get; set; }

        public virtual DeliveryStatus DeliveryStatus { get; set; }

        public virtual NotificationEvent NotificationEvent { get; set; }
    }
}
