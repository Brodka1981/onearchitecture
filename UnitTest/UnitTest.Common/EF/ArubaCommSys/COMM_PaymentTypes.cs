namespace UnitTest.Common.EF.ArubaCommSys
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class COMM_PaymentTypes
    {
        public COMM_PaymentTypes()
        {
            COMM_CompanyPaymentTypes = new HashSet<COMM_CompanyPaymentTypes>();
            COMM_CompanyPaymentTypes1 = new HashSet<COMM_CompanyPaymentTypes>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int PaymentTypeID { get; set; }

        [Required]
        [StringLength(50)]
        public string PaymentTypeCode { get; set; }

        [Required]
        [StringLength(50)]
        public string Description { get; set; }

        public bool RequiresRedirect { get; set; }

        public bool IsSynchronous { get; set; }

        public virtual ICollection<COMM_CompanyPaymentTypes> COMM_CompanyPaymentTypes { get; set; }

        public virtual ICollection<COMM_CompanyPaymentTypes> COMM_CompanyPaymentTypes1 { get; set; }
    }
}
