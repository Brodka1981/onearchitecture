namespace UnitTest.Common.EF.ArubaCommSys
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class COMM_BrandProductFamily
    {
        [Key]
        public int BrandProductFamilyID { get; set; }

        public int ProductFamilyID { get; set; }

        public int BrandID { get; set; }

        public virtual COMM_Brands COMM_Brands { get; set; }

        public virtual COMM_ProductFamily COMM_ProductFamily { get; set; }
    }
}
