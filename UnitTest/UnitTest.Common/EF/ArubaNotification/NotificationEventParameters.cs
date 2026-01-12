namespace UnitTest.Common.EF.ArubaNotification
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class NotificationEventParameters
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int NotificationEventID { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int NotificationID { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(50)]
        public string ParameterName { get; set; }

        [Key]
        [Column(Order = 3)]
        [StringLength(50)]
        public string ParameterValue { get; set; }

        public DateTime? CreatedOnUtc { get; set; }

        [StringLength(64)]
        public string CreatedBy { get; set; }

        public DateTime? ModifiedOnUtc { get; set; }

        [StringLength(64)]
        public string ModifiedBy { get; set; }

        public virtual NotificationEvent NotificationEvent { get; set; }

        public virtual Parameters Parameters { get; set; }
    }
}
