namespace UnitTest.Common.EF.ArubaCommSys
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class COMM_ProductVariant
    {
        public COMM_ProductVariant()
        {
            COMM_ContractElements = new HashSet<COMM_ContractElements>();
            COMM_OrderElements = new HashSet<COMM_OrderElements>();
            COMM_ProductFeatures = new HashSet<COMM_ProductFeatures>();
        }

        [Key]
        public int ProductVariantID { get; set; }

        [Required]
        [StringLength(50)]
        public string ProductVariantCode { get; set; }

        public int ProductID { get; set; }

        [Required]
        [StringLength(50)]
        public string Name { get; set; }

        [StringLength(64)]
        public string DisplayName { get; set; }

        public int ProductCategoryID { get; set; }

        public virtual ICollection<COMM_ContractElements> COMM_ContractElements { get; set; }

        public virtual ICollection<COMM_OrderElements> COMM_OrderElements { get; set; }

        public virtual COMM_ProductCategories COMM_ProductCategories { get; set; }

        public virtual ICollection<COMM_ProductFeatures> COMM_ProductFeatures { get; set; }

        public virtual COMM_Products COMM_Products { get; set; }
    }
}
