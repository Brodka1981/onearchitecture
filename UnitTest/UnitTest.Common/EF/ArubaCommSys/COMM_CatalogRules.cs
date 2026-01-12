namespace UnitTest.Common.EF.ArubaCommSys
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class COMM_CatalogRules
    {
        [Key]
        public int CatalogRuleID { get; set; }

        public int? ProductAID { get; set; }

        public int? ProductBID { get; set; }

        public int CatalogRuleTypeID { get; set; }

        public int BrandID { get; set; }

        public int? ProductCategoryAID { get; set; }

        public int? ProductCategoryBID { get; set; }

        public int? MinQuantity { get; set; }

        public int? MaxQuantity { get; set; }

        [StringLength(256)]
        public string ApplicabilityVerifier { get; set; }

        public bool Locked { get; set; }

        public virtual COMM_Brands COMM_Brands { get; set; }

        public virtual COMM_CatalogRuleTypes COMM_CatalogRuleTypes { get; set; }

        public virtual COMM_ProductCategories COMM_ProductCategories { get; set; }

        public virtual COMM_ProductCategories COMM_ProductCategories1 { get; set; }

        public virtual COMM_Products COMM_Products { get; set; }

        public virtual COMM_Products COMM_Products1 { get; set; }
    }
}
