namespace UnitTest.Common.EF.ArubaNotification
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("NotificationEvent")]
    public partial class NotificationEvent
    {
        public NotificationEvent()
        {
            DeliverData = new HashSet<DeliverData>();
            NotificationEventParameters = new HashSet<NotificationEventParameters>();
        }

        public int NotificationEventID { get; set; }

        public int NotificationID { get; set; }

        public int? CompanyID { get; set; }

        public int CustomerID { get; set; }

        public DateTime NotifiedOnUtc { get; set; }

        public bool IsRead { get; set; }

        public bool IsExpired { get; set; }

        public int? OrderID { get; set; }

        public int? ServiceID { get; set; }

        public DateTime? ReadOnUtc { get; set; }

        public DateTime? CreatedOnUtc { get; set; }

        [StringLength(64)]
        public string CreatedBy { get; set; }

        public DateTime? ModifiedOnUtc { get; set; }

        [StringLength(64)]
        public string ModifiedBy { get; set; }

        public virtual ICollection<DeliverData> DeliverData { get; set; }

        public virtual Notification Notification { get; set; }

        public virtual ICollection<NotificationEventParameters> NotificationEventParameters { get; set; }
    }
}
