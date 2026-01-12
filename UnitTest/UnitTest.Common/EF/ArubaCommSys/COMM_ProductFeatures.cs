namespace UnitTest.Common.EF.ArubaCommSys
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class COMM_ProductFeatures
    {
        [Key]
        public int ProductFeatureID { get; set; }

        public int? ProductID { get; set; }

        public int? ProductVariantID { get; set; }

        [Required]
        [StringLength(50)]
        public string ProductFeatureCode { get; set; }

        [Required]
        [StringLength(128)]
        public string Name { get; set; }

        [Required]
        [StringLength(128)]
        public string Value { get; set; }

        public int UnitOfMeasurementID { get; set; }

        public virtual COMM_Products COMM_Products { get; set; }

        public virtual COMM_ProductVariant COMM_ProductVariant { get; set; }

        public virtual COMM_UnitsOfMeasurement COMM_UnitsOfMeasurement { get; set; }
    }
}
