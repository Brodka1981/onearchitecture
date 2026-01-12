namespace UnitTest.Common.EF.ArubaCommSys
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class COMM_PriceModifierRules
    {
        public COMM_PriceModifierRules()
        {
            COMM_OrderElementPrices = new HashSet<COMM_OrderElementPrices>();
        }

        [Key]
        public int PriceModifierRuleID { get; set; }

        public int BrandID { get; set; }

        public int? CustomerID { get; set; }

        public int? PriceListID { get; set; }

        public int? ProductID { get; set; }

        public int? CategoryID { get; set; }

        public int? ParentProductID { get; set; }

        public int? ParentCategoryID { get; set; }

        [StringLength(50)]
        public string ProvisioningParameterName { get; set; }

        [StringLength(50)]
        public string ProvisioningParameterValueExpression { get; set; }

        public int? PricingTypeID { get; set; }

        public decimal? DiscountRate { get; set; }

        public decimal? Price { get; set; }

        [StringLength(256)]
        public string CustomModifier { get; set; }

        public virtual COMM_Brands COMM_Brands { get; set; }

        public virtual ICollection<COMM_OrderElementPrices> COMM_OrderElementPrices { get; set; }

        public virtual COMM_PriceLists COMM_PriceLists { get; set; }

        public virtual COMM_PricingTypes COMM_PricingTypes { get; set; }

        public virtual COMM_ProductCategories COMM_ProductCategories { get; set; }

        public virtual COMM_ProductCategories COMM_ProductCategories1 { get; set; }

        public virtual COMM_Products COMM_Products { get; set; }

        public virtual COMM_Products COMM_Products1 { get; set; }

        public virtual CUST_Subjects CUST_Subjects { get; set; }
    }
}
