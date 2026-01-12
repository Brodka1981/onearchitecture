namespace UnitTest.Common.EF.ArubaNotification
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Notification")]
    public partial class Notification
    {
        public Notification()
        {
            NotificationEvent = new HashSet<NotificationEvent>();
            NotificationTemplate = new HashSet<NotificationTemplate>();
            Parameters = new HashSet<Parameters>();
        }

        public int NotificationID { get; set; }

        [Required]
        public string Description { get; set; }

        public int? CompanyID { get; set; }

        public int NotificationTypeID { get; set; }

        public int? ProductFamilyID { get; set; }

        public int? ProductID { get; set; }

        public DateTime? CreatedOnUtc { get; set; }

        [StringLength(64)]
        public string CreatedBy { get; set; }

        public DateTime? ModifiedOnUtc { get; set; }

        [StringLength(64)]
        public string ModifiedBy { get; set; }

        public int? ServiceTypeID { get; set; }

        public int BrandID { get; set; }

        public virtual NotificationTypes NotificationTypes { get; set; }

        public virtual ICollection<NotificationEvent> NotificationEvent { get; set; }

        public virtual ICollection<NotificationTemplate> NotificationTemplate { get; set; }

        public virtual ICollection<Parameters> Parameters { get; set; }
    }
}
