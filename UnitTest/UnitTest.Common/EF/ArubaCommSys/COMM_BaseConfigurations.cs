namespace UnitTest.Common.EF.ArubaCommSys
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class COMM_BaseConfigurations
    {
        public COMM_BaseConfigurations()
        {
            COMM_BaseConfigurationsProducts = new HashSet<COMM_BaseConfigurationsProducts>();
        }

        [Key]
        public int BaseConfigurationID { get; set; }

        public int BrandID { get; set; }

        public int CategoryID { get; set; }

        [Required]
        [StringLength(64)]
        public string Name { get; set; }

        [StringLength(64)]
        public string DisplayName { get; set; }

        [StringLength(64)]
        public string MainProductCode { get; set; }

        public virtual COMM_Brands COMM_Brands { get; set; }

        public virtual COMM_ProductCategories COMM_ProductCategories { get; set; }

        public virtual ICollection<COMM_BaseConfigurationsProducts> COMM_BaseConfigurationsProducts { get; set; }
    }
}
