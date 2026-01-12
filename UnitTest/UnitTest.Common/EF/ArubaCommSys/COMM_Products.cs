namespace UnitTest.Common.EF.ArubaCommSys
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class COMM_Products
    {
        public COMM_Products()
        {
            COMM_BaseConfigurationsProducts = new HashSet<COMM_BaseConfigurationsProducts>();
            COMM_CatalogRules = new HashSet<COMM_CatalogRules>();
            COMM_CatalogRules1 = new HashSet<COMM_CatalogRules>();
            COMM_ContractElements = new HashSet<COMM_ContractElements>();
            COMM_InternalProvisioningParameters = new HashSet<COMM_InternalProvisioningParameters>();
            COMM_OrderElements = new HashSet<COMM_OrderElements>();
            COMM_PriceListElements = new HashSet<COMM_PriceListElements>();
            COMM_PriceModifierRules = new HashSet<COMM_PriceModifierRules>();
            COMM_PriceModifierRules1 = new HashSet<COMM_PriceModifierRules>();
            COMM_ProductBrandOrderIndex = new HashSet<COMM_ProductBrandOrderIndex>();
            COMM_ProductFeatures = new HashSet<COMM_ProductFeatures>();
            COMM_ProductBillingMapping = new HashSet<COMM_ProductBillingMapping>();
            COMM_ProductsPrevisioningTypes = new HashSet<COMM_ProductsPrevisioningTypes>();
            COMM_ProductTechnorailBundleMappings = new HashSet<COMM_ProductTechnorailBundleMappings>();
            COMM_ProductTechnorailBundleMappings1 = new HashSet<COMM_ProductTechnorailBundleMappings>();
            COMM_ProductTechnorailBundleMappings2 = new HashSet<COMM_ProductTechnorailBundleMappings>();
            COMM_ProductTechnorailSingleMappings = new HashSet<COMM_ProductTechnorailSingleMappings>();
            COMM_ProductVariant = new HashSet<COMM_ProductVariant>();
            LEGL_ProductContracts = new HashSet<LEGL_ProductContracts>();
        }

        [Key]
        public int ProductID { get; set; }

        [Required]
        [StringLength(50)]
        public string ProductCode { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        public int VatRateID { get; set; }

        public int SellerSubjectID { get; set; }

        public int ProductCategoryID { get; set; }

        [StringLength(64)]
        public string DisplayName { get; set; }

        public virtual ICollection<COMM_BaseConfigurationsProducts> COMM_BaseConfigurationsProducts { get; set; }

        public virtual ICollection<COMM_CatalogRules> COMM_CatalogRules { get; set; }

        public virtual ICollection<COMM_CatalogRules> COMM_CatalogRules1 { get; set; }

        public virtual ICollection<COMM_ContractElements> COMM_ContractElements { get; set; }

        public virtual ICollection<COMM_InternalProvisioningParameters> COMM_InternalProvisioningParameters { get; set; }

        public virtual ICollection<COMM_OrderElements> COMM_OrderElements { get; set; }

        public virtual ICollection<COMM_PriceListElements> COMM_PriceListElements { get; set; }

        public virtual ICollection<COMM_PriceModifierRules> COMM_PriceModifierRules { get; set; }

        public virtual ICollection<COMM_PriceModifierRules> COMM_PriceModifierRules1 { get; set; }

        public virtual ICollection<COMM_ProductBrandOrderIndex> COMM_ProductBrandOrderIndex { get; set; }

        public virtual COMM_ProductCategories COMM_ProductCategories { get; set; }

        public virtual ICollection<COMM_ProductFeatures> COMM_ProductFeatures { get; set; }

        public virtual ICollection<COMM_ProductBillingMapping> COMM_ProductBillingMapping { get; set; }

        public virtual COMM_VatRate COMM_VatRate { get; set; }

        public virtual CUST_Subjects CUST_Subjects { get; set; }

        public virtual ICollection<COMM_ProductsPrevisioningTypes> COMM_ProductsPrevisioningTypes { get; set; }

        public virtual ICollection<COMM_ProductTechnorailBundleMappings> COMM_ProductTechnorailBundleMappings { get; set; }

        public virtual ICollection<COMM_ProductTechnorailBundleMappings> COMM_ProductTechnorailBundleMappings1 { get; set; }

        public virtual ICollection<COMM_ProductTechnorailBundleMappings> COMM_ProductTechnorailBundleMappings2 { get; set; }

        public virtual ICollection<COMM_ProductTechnorailSingleMappings> COMM_ProductTechnorailSingleMappings { get; set; }

        public virtual ICollection<COMM_ProductVariant> COMM_ProductVariant { get; set; }

        public virtual ICollection<LEGL_ProductContracts> LEGL_ProductContracts { get; set; }
    }
}
