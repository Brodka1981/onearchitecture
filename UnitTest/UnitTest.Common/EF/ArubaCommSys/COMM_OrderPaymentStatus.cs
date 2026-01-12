namespace UnitTest.Common.EF.ArubaCommSys
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class COMM_OrderPaymentStatus
    {
        public COMM_OrderPaymentStatus()
        {
            COMM_Orders = new HashSet<COMM_Orders>();
        }

        [Key]
        public int OrderPaymentStatusID { get; set; }

        [Required]
        [StringLength(50)]
        public string Description { get; set; }

        public virtual ICollection<COMM_Orders> COMM_Orders { get; set; }
    }
}
