namespace UnitTest.Common.EF.ArubaCommSys
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class COMM_PaymentFile
    {
        [Key]
        public int PaymentFileID { get; set; }

        public int CompanyID { get; set; }

        public int PaymentFileTypeID { get; set; }

        [Required]
        public string Filename { get; set; }

        public long Size { get; set; }

        public int PaymentFileStatusID { get; set; }

        public decimal? TotalAmount { get; set; }

        public DateTime? CreatedOnUtc { get; set; }

        [StringLength(64)]
        public string CreatedBy { get; set; }

        public DateTime? ModifiedOnUct { get; set; }

        [StringLength(64)]
        public string ModifiedBy { get; set; }

        public virtual COMM_PaymentFileStatus COMM_PaymentFileStatus { get; set; }

        public virtual COMM_PaymentFileType COMM_PaymentFileType { get; set; }
    }
}
