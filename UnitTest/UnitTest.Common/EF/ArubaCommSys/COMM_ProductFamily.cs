namespace UnitTest.Common.EF.ArubaCommSys
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class COMM_ProductFamily
    {
        public COMM_ProductFamily()
        {
            COMM_ProductFamilyCategory = new HashSet<COMM_ProductFamilyCategory>();
        }

        [Key]
        public int ProductFamilyID { get; set; }

        [Required]
        [StringLength(50)]
        public string ProductFamilyCode { get; set; }

        [StringLength(50)]
        public string Name { get; set; }

        public virtual COMM_BrandProductFamily COMM_BrandProductFamily { get; set; }

        public virtual ICollection<COMM_ProductFamilyCategory> COMM_ProductFamilyCategory { get; set; }
    }
}
