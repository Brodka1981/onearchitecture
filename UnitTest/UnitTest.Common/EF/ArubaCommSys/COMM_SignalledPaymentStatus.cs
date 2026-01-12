namespace UnitTest.Common.EF.ArubaCommSys
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class COMM_SignalledPaymentStatus
    {
        public COMM_SignalledPaymentStatus()
        {
            COMM_SignalledPayments = new HashSet<COMM_SignalledPayments>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int SignalledPaymentStatusID { get; set; }

        [Required]
        [StringLength(50)]
        public string Description { get; set; }

        public virtual ICollection<COMM_SignalledPayments> COMM_SignalledPayments { get; set; }
    }
}
