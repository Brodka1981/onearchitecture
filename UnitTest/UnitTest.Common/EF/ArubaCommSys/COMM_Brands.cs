namespace UnitTest.Common.EF.ArubaCommSys
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class COMM_Brands
    {
        public COMM_Brands()
        {
            COMM_BaseConfigurations = new HashSet<COMM_BaseConfigurations>();
            COMM_BrandProductFamily = new HashSet<COMM_BrandProductFamily>();
            COMM_CatalogRules = new HashSet<COMM_CatalogRules>();
            COMM_Contracts = new HashSet<COMM_Contracts>();
            COMM_Orders = new HashSet<COMM_Orders>();
            COMM_PriceLists1 = new HashSet<COMM_PriceLists>();
            COMM_PriceModifierRules = new HashSet<COMM_PriceModifierRules>();
            COMM_ProductBrandOrderIndex = new HashSet<COMM_ProductBrandOrderIndex>();
            COMM_ProductCategoryBrandOrderIndex = new HashSet<COMM_ProductCategoryBrandOrderIndex>();
            CUST_Subjects1 = new HashSet<CUST_Subjects>();
            SYST_Numerators = new HashSet<SYST_Numerators>();
        }

        [Key]
        public int BrandId { get; set; }

        [Required]
        [StringLength(50)]
        public string BrandCode { get; set; }

        public int OwnerSubjectID { get; set; }

        [Required]
        [StringLength(50)]
        public string Name { get; set; }

        public int StatusId { get; set; }

        public int? PriceListID { get; set; }

        [StringLength(2)]
        public string DefaultLanguage { get; set; }

        public DateTime CreatedOnUtc { get; set; }

        [Required]
        [StringLength(64)]
        public string CreatedBy { get; set; }

        public DateTime ModifyOnUtc { get; set; }

        [Required]
        [StringLength(64)]
        public string ModifiedBy { get; set; }

        public virtual ICollection<COMM_BaseConfigurations> COMM_BaseConfigurations { get; set; }

        public virtual ICollection<COMM_BrandProductFamily> COMM_BrandProductFamily { get; set; }

        public virtual COMM_BrandStatus COMM_BrandStatus { get; set; }

        public virtual COMM_PriceLists COMM_PriceLists { get; set; }

        public virtual CUST_Subjects CUST_Subjects { get; set; }

        public virtual ICollection<COMM_CatalogRules> COMM_CatalogRules { get; set; }

        public virtual ICollection<COMM_Contracts> COMM_Contracts { get; set; }

        public virtual ICollection<COMM_Orders> COMM_Orders { get; set; }

        public virtual ICollection<COMM_PriceLists> COMM_PriceLists1 { get; set; }

        public virtual ICollection<COMM_PriceModifierRules> COMM_PriceModifierRules { get; set; }

        public virtual ICollection<COMM_ProductBrandOrderIndex> COMM_ProductBrandOrderIndex { get; set; }

        public virtual ICollection<COMM_ProductCategoryBrandOrderIndex> COMM_ProductCategoryBrandOrderIndex { get; set; }

        public virtual ICollection<CUST_Subjects> CUST_Subjects1 { get; set; }

        public virtual ICollection<SYST_Numerators> SYST_Numerators { get; set; }
    }
}
