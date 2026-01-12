namespace UnitTest.Common.EF.ArubaCommSys
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class COMM_Payments
    {
        public COMM_Payments()
        {
            COMM_PaymentOrders = new HashSet<COMM_PaymentOrders>();
        }

        [Key]
        public int PaymentID { get; set; }

        public int CompanyID { get; set; }

        public int CompanyPaymentTypeID { get; set; }

        public int PaymentStatusID { get; set; }

        [StringLength(250)]
        public string Description { get; set; }

        public int CurrencyID { get; set; }

        public decimal Amount { get; set; }

        public DateTime CreditDate { get; set; }

        [StringLength(250)]
        public string InvoiceReference { get; set; }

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

        [StringLength(35)]
        public string BankTransactionCode { get; set; }

        [StringLength(50)]
        public string PaymentReason { get; set; }

        [StringLength(4)]
        public string VCC { get; set; }

        [StringLength(5)]
        public string PostOffice { get; set; }

        [StringLength(16)]
        public string PostalSlipRef { get; set; }

        [StringLength(2)]
        public string PostalSlipCheck { get; set; }

        [StringLength(255)]
        public string TransactionID { get; set; }

        public bool ExportedToBilling { get; set; }

        public DateTime CreatedOnUtc { get; set; }

        [StringLength(64)]
        public string CreatedBy { get; set; }

        public DateTime? ModifiedOnUct { get; set; }

        [StringLength(64)]
        public string ModifiedBy { get; set; }

        public virtual COMM_CompanyPaymentTypes COMM_CompanyPaymentTypes { get; set; }

        public virtual COMM_Currencies COMM_Currencies { get; set; }

        public virtual ICollection<COMM_PaymentOrders> COMM_PaymentOrders { get; set; }

        public virtual COMM_PaymentStatus COMM_PaymentStatus { get; set; }
    }
}
