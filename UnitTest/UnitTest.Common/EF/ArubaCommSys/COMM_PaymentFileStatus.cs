namespace UnitTest.Common.EF.ArubaCommSys
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class COMM_PaymentFileStatus
    {
        public COMM_PaymentFileStatus()
        {
            COMM_PaymentFile = new HashSet<COMM_PaymentFile>();
        }

        [Key]
        public int PaymentFileStatusID { get; set; }

        [Required]
        [StringLength(50)]
        public string Description { get; set; }

        public virtual ICollection<COMM_PaymentFile> COMM_PaymentFile { get; set; }
    }
}
