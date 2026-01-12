namespace UnitTest.Common.EF.ArubaCommSys
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class COMM_PeriodTypes
    {
        public COMM_PeriodTypes()
        {
            COMM_PriceListElements = new HashSet<COMM_PriceListElements>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int PeriodTypeID { get; set; }

        [Required]
        [StringLength(50)]
        public string Description { get; set; }

        public virtual ICollection<COMM_PriceListElements> COMM_PriceListElements { get; set; }
    }
}
