namespace UnitTest.Common.EF.ArubaCommSys
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class COMM_PaymentFileType
    {
        public COMM_PaymentFileType()
        {
            COMM_PaymentFile = new HashSet<COMM_PaymentFile>();
        }

        [Key]
        public int PaymentFileTypeID { get; set; }

        [Required]
        [StringLength(50)]
        public string Description { get; set; }

        [Required]
        [StringLength(50)]
        public string Extension { get; set; }

        public long MaxSize { get; set; }

        [StringLength(1000)]
        public string ImportPaymentProviderType { get; set; }

        public virtual ICollection<COMM_PaymentFile> COMM_PaymentFile { get; set; }
    }
}
