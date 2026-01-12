namespace UnitTest.Common.EF.ArubaNotification
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class NotificationTypes
    {
        public NotificationTypes()
        {
            Notification = new HashSet<Notification>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int NotificationTypeID { get; set; }

        [Required]
        public string NotificationTypeDescription { get; set; }

        public virtual ICollection<Notification> Notification { get; set; }
    }
}
