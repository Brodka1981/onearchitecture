namespace UnitTest.Common.EF.ArubaCommSys
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class COMM_SignalledPayments
    {
        [Key]
        public int SignalledPaymentID { get; set; }

        public int CompanyID { get; set; }

        public int CompanyPaymentTypeID { get; set; }

        public int SignalledPaymentStatusID { get; set; }

        public int OrderID { get; set; }

        [Required]
        [StringLength(50)]
        public string Description { get; set; }

        public int CurrencyID { get; set; }

        public decimal Amount { get; set; }

        [Required]
        [StringLength(50)]
        public string ShopCode { get; set; }

        [StringLength(50)]
        public string AuthorizationCode { get; set; }

        [StringLength(50)]
        public string PayerName { get; set; }

        [StringLength(50)]
        public string PayerEmail { get; set; }

        [Column(TypeName = "date")]
        public DateTime PaymentDate { get; set; }

        public DateTime CreatedOnUtc { get; set; }

        [StringLength(64)]
        public string CreatedBy { get; set; }

        public DateTime? ModifiedOnUct { get; set; }

        [StringLength(64)]
        public string ModifiedBy { get; set; }

        public virtual COMM_CompanyPaymentTypes COMM_CompanyPaymentTypes { get; set; }

        public virtual COMM_Currencies COMM_Currencies { get; set; }

        public virtual COMM_Orders COMM_Orders { get; set; }

        public virtual COMM_SignalledPaymentStatus COMM_SignalledPaymentStatus { get; set; }
    }
}
