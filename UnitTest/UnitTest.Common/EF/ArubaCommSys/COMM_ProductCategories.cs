namespace UnitTest.Common.EF.ArubaCommSys
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class COMM_ProductCategories
    {
        public COMM_ProductCategories()
        {
            COMM_BaseConfigurations = new HashSet<COMM_BaseConfigurations>();
            COMM_CatalogRules = new HashSet<COMM_CatalogRules>();
            COMM_CatalogRules1 = new HashSet<COMM_CatalogRules>();
            COMM_Contracts = new HashSet<COMM_Contracts>();
            COMM_Orders = new HashSet<COMM_Orders>();
            COMM_PriceModifierRules = new HashSet<COMM_PriceModifierRules>();
            COMM_PriceModifierRules1 = new HashSet<COMM_PriceModifierRules>();
            COMM_ProductCategoryBrandOrderIndex = new HashSet<COMM_ProductCategoryBrandOrderIndex>();
            COMM_ProductCategories1 = new HashSet<COMM_ProductCategories>();
            COMM_ProductCategoryBrandOrderIndex1 = new HashSet<COMM_ProductCategoryBrandOrderIndex>();
            COMM_ProductFamilyCategory = new HashSet<COMM_ProductFamilyCategory>();
            COMM_Products = new HashSet<COMM_Products>();
            COMM_ProductVariant = new HashSet<COMM_ProductVariant>();
            LEGL_ProductContracts = new HashSet<LEGL_ProductContracts>();
        }

        [Key]
        public int ProductCategoryID { get; set; }

        [Required]
        [StringLength(50)]
        public string ProductCategoryCode { get; set; }

        [StringLength(50)]
        public string Name { get; set; }

        public int? ParentCategoryID { get; set; }

        public int SellerSubjectID { get; set; }

        public virtual ICollection<COMM_BaseConfigurations> COMM_BaseConfigurations { get; set; }

        public virtual ICollection<COMM_CatalogRules> COMM_CatalogRules { get; set; }

        public virtual ICollection<COMM_CatalogRules> COMM_CatalogRules1 { get; set; }

        public virtual ICollection<COMM_Contracts> COMM_Contracts { get; set; }

        public virtual ICollection<COMM_Orders> COMM_Orders { get; set; }

        public virtual ICollection<COMM_PriceModifierRules> COMM_PriceModifierRules { get; set; }

        public virtual ICollection<COMM_PriceModifierRules> COMM_PriceModifierRules1 { get; set; }

        public virtual ICollection<COMM_ProductCategoryBrandOrderIndex> COMM_ProductCategoryBrandOrderIndex { get; set; }

        public virtual ICollection<COMM_ProductCategories> COMM_ProductCategories1 { get; set; }

        public virtual COMM_ProductCategories COMM_ProductCategories2 { get; set; }

        public virtual CUST_Subjects CUST_Subjects { get; set; }

        public virtual ICollection<COMM_ProductCategoryBrandOrderIndex> COMM_ProductCategoryBrandOrderIndex1 { get; set; }

        public virtual ICollection<COMM_ProductFamilyCategory> COMM_ProductFamilyCategory { get; set; }

        public virtual ICollection<COMM_Products> COMM_Products { get; set; }

        public virtual ICollection<COMM_ProductVariant> COMM_ProductVariant { get; set; }

        public virtual ICollection<LEGL_ProductContracts> LEGL_ProductContracts { get; set; }
    }
}
