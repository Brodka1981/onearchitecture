namespace UnitTest.Common.EF.ArubaNotification
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Parameters
    {
        public Parameters()
        {
            NotificationEventParameters = new HashSet<NotificationEventParameters>();
        }

        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int NotificationID { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(50)]
        public string ParameterName { get; set; }

        public int ParameterTypeID { get; set; }

        public bool IsMandatory { get; set; }

        public DateTime? CreatedOnUtc { get; set; }

        [StringLength(64)]
        public string CreatedBy { get; set; }

        public DateTime? ModifiedOnUtc { get; set; }

        [StringLength(64)]
        public string ModifiedBy { get; set; }

        public virtual Notification Notification { get; set; }

        public virtual ICollection<NotificationEventParameters> NotificationEventParameters { get; set; }

        public virtual ParameterTypes ParameterTypes { get; set; }
    }
}
