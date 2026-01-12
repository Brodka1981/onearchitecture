namespace UnitTest.Common.EF.ArubaCommSys
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class COMM_Orders
    {
        public COMM_Orders()
        {
            COMM_OrderCustomerIdentities = new HashSet<COMM_OrderCustomerIdentities>();
            COMM_OrderElements = new HashSet<COMM_OrderElements>();
            COMM_PaymentOrders = new HashSet<COMM_PaymentOrders>();
            COMM_SignalledPayments = new HashSet<COMM_SignalledPayments>();
            LEGL_ContractSignatures = new HashSet<LEGL_ContractSignatures>();
            COMM_Contracts = new HashSet<COMM_Contracts>();
        }

        [Key]
        public int OrderID { get; set; }

        public int PurchaserSubjectID { get; set; }

        public int SellerSubjectID { get; set; }

        public int SellerBrandID { get; set; }

        [StringLength(250)]
        public string Description { get; set; }

        public int? MainCategoryID { get; set; }

        public int StatusID { get; set; }

        public int BillingStatusID { get; set; }

        public DateTime? ProcessedOnUct { get; set; }

        public int? CurrencyID { get; set; }

        public decimal TotalPriceBeforeVat { get; set; }

        public decimal TotalPriceWithVat { get; set; }

        public DateTime? CreatedOnUtc { get; set; }

        [StringLength(64)]
        public string CreatedBy { get; set; }

        public DateTime? ModifiedOnUct { get; set; }

        [StringLength(64)]
        public string ModifiedBy { get; set; }

        [StringLength(64)]
        public string OrderCode { get; set; }

        public int? OrderPaymentStatusID { get; set; }

        public int CompanyPaymentConditionID { get; set; }

        public virtual COMM_Brands COMM_Brands { get; set; }

        public virtual COMM_CompanyPaymentConditions COMM_CompanyPaymentConditions { get; set; }

        public virtual COMM_Currencies COMM_Currencies { get; set; }

        public virtual COMM_OrderBillingStatus COMM_OrderBillingStatus { get; set; }

        public virtual ICollection<COMM_OrderCustomerIdentities> COMM_OrderCustomerIdentities { get; set; }

        public virtual ICollection<COMM_OrderElements> COMM_OrderElements { get; set; }

        public virtual COMM_OrderPaymentStatus COMM_OrderPaymentStatus { get; set; }

        public virtual COMM_OrderStatus COMM_OrderStatus { get; set; }

        public virtual COMM_ProductCategories COMM_ProductCategories { get; set; }

        public virtual CUST_Subjects CUST_Subjects { get; set; }

        public virtual CUST_Subjects CUST_Subjects1 { get; set; }

        public virtual ICollection<COMM_PaymentOrders> COMM_PaymentOrders { get; set; }

        public virtual ICollection<COMM_SignalledPayments> COMM_SignalledPayments { get; set; }

        public virtual ICollection<LEGL_ContractSignatures> LEGL_ContractSignatures { get; set; }

        public virtual ICollection<COMM_Contracts> COMM_Contracts { get; set; }
    }
}
