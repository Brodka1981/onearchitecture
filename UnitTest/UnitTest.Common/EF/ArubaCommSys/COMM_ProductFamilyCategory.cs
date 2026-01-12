namespace UnitTest.Common.EF.ArubaCommSys
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class COMM_ProductFamilyCategory
    {
        [Key]
        public int ProductFamilyCategoryID { get; set; }

        public int ProductFamilyID { get; set; }

        public int ProductCategoryID { get; set; }

        public bool IsSecondary { get; set; }

        public virtual COMM_ProductCategories COMM_ProductCategories { get; set; }

        public virtual COMM_ProductFamily COMM_ProductFamily { get; set; }
    }
}
