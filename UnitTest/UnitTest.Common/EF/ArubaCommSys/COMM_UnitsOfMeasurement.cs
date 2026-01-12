namespace UnitTest.Common.EF.ArubaCommSys
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class COMM_UnitsOfMeasurement
    {
        public COMM_UnitsOfMeasurement()
        {
            COMM_ProductFeatures = new HashSet<COMM_ProductFeatures>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int UnitOfMeasurementID { get; set; }

        [Required]
        [StringLength(50)]
        public string Abbreviation { get; set; }

        [StringLength(50)]
        public string EnglishName { get; set; }

        public virtual ICollection<COMM_ProductFeatures> COMM_ProductFeatures { get; set; }
    }
}
