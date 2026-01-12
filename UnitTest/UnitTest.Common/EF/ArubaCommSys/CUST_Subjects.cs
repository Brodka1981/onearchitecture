namespace UnitTest.Common.EF.ArubaCommSys
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class CUST_Subjects
    {
        public CUST_Subjects()
        {
            COMM_Brands = new HashSet<COMM_Brands>();
            COMM_CompanyPaymentConditions = new HashSet<COMM_CompanyPaymentConditions>();
            COMM_CompanyPaymentTypes = new HashSet<COMM_CompanyPaymentTypes>();
            COMM_Contracts = new HashSet<COMM_Contracts>();
            COMM_Contracts1 = new HashSet<COMM_Contracts>();
            COMM_Orders = new HashSet<COMM_Orders>();
            COMM_Orders1 = new HashSet<COMM_Orders>();
            COMM_PriceLists = new HashSet<COMM_PriceLists>();
            COMM_PriceModifierRules = new HashSet<COMM_PriceModifierRules>();
            COMM_ProductCategories = new HashSet<COMM_ProductCategories>();
            COMM_Products = new HashSet<COMM_Products>();
            CUST_CustomerNotes = new HashSet<CUST_CustomerNotes>();
            CUST_SubjectIdentities = new HashSet<CUST_SubjectIdentities>();
            COMM_ProductBillingMapping = new HashSet<COMM_ProductBillingMapping>();
            CUST_Subjects1 = new HashSet<CUST_Subjects>();
            LEGL_Contracts = new HashSet<LEGL_Contracts>();
            LEGL_ContractSignatures = new HashSet<LEGL_ContractSignatures>();
        }

        [Key]
        public int SubjectId { get; set; }

        [Required]
        [StringLength(64)]
        public string SubjectCode { get; set; }

        public int SubjectTypeId { get; set; }

        public int? ParentSubjectId { get; set; }

        public int? ParentSubjectBrandId { get; set; }

        public int StatusId { get; set; }

        public int? PaymentTypeId { get; set; }

        public bool AutomaticRenew { get; set; }

        public bool FullFillmentAutomaticRenew { get; set; }

        public int? PriceListID { get; set; }

        public int? UserId { get; set; }

        [StringLength(50)]
        public string UserName { get; set; }

        public DateTime CreatedOnUtc { get; set; }

        [Required]
        [StringLength(64)]
        public string CreatedBy { get; set; }

        public DateTime ModifyOnUtc { get; set; }

        [Required]
        [StringLength(64)]
        public string ModifiedBy { get; set; }

        public virtual ICollection<COMM_Brands> COMM_Brands { get; set; }

        public virtual COMM_Brands COMM_Brands1 { get; set; }

        public virtual ICollection<COMM_CompanyPaymentConditions> COMM_CompanyPaymentConditions { get; set; }

        public virtual ICollection<COMM_CompanyPaymentTypes> COMM_CompanyPaymentTypes { get; set; }

        public virtual ICollection<COMM_Contracts> COMM_Contracts { get; set; }

        public virtual ICollection<COMM_Contracts> COMM_Contracts1 { get; set; }

        public virtual ICollection<COMM_Orders> COMM_Orders { get; set; }

        public virtual ICollection<COMM_Orders> COMM_Orders1 { get; set; }

        public virtual ICollection<COMM_PriceLists> COMM_PriceLists { get; set; }

        public virtual COMM_PriceLists COMM_PriceLists1 { get; set; }

        public virtual ICollection<COMM_PriceModifierRules> COMM_PriceModifierRules { get; set; }

        public virtual ICollection<COMM_ProductCategories> COMM_ProductCategories { get; set; }

        public virtual ICollection<COMM_Products> COMM_Products { get; set; }

        public virtual ICollection<CUST_CustomerNotes> CUST_CustomerNotes { get; set; }

        public virtual ICollection<CUST_SubjectIdentities> CUST_SubjectIdentities { get; set; }

        public virtual ICollection<COMM_ProductBillingMapping> COMM_ProductBillingMapping { get; set; }

        public virtual ICollection<CUST_Subjects> CUST_Subjects1 { get; set; }

        public virtual CUST_Subjects CUST_Subjects2 { get; set; }

        public virtual CUST_SubjectsStatus CUST_SubjectsStatus { get; set; }

        public virtual CUST_SubjectTypes CUST_SubjectTypes { get; set; }

        public virtual CUST_SubjectsCompanyOptions CUST_SubjectsCompanyOptions { get; set; }

        public virtual ICollection<LEGL_Contracts> LEGL_Contracts { get; set; }

        public virtual ICollection<LEGL_ContractSignatures> LEGL_ContractSignatures { get; set; }
    }
}
