namespace UnitTest.Common.EF.ArubaCommSys
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class COMM_ProductCategoryBrandOrderIndex
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int ProductCategoryID { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int BrandID { get; set; }

        public int Index { get; set; }

        public virtual COMM_Brands COMM_Brands { get; set; }

        public virtual COMM_ProductCategories COMM_ProductCategories { get; set; }

        public virtual COMM_ProductCategories COMM_ProductCategories1 { get; set; }
    }
}
