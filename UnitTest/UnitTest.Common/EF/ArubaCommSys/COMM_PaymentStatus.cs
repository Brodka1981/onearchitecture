namespace UnitTest.Common.EF.ArubaCommSys
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class COMM_PaymentStatus
    {
        public COMM_PaymentStatus()
        {
            COMM_Payments = new HashSet<COMM_Payments>();
        }

        [Key]
        public int PaymentStatusID { get; set; }

        [Required]
        [StringLength(50)]
        public string Description { get; set; }

        public virtual ICollection<COMM_Payments> COMM_Payments { get; set; }
    }
}
