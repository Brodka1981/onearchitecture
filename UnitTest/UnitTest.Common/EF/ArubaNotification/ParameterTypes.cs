namespace UnitTest.Common.EF.ArubaNotification
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class ParameterTypes
    {
        public ParameterTypes()
        {
            Parameters = new HashSet<Parameters>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int ParameterTypeID { get; set; }

        [Required]
        public string Description { get; set; }

        public DateTime? CreatedOnUtc { get; set; }

        [StringLength(64)]
        public string CreatedBy { get; set; }

        public DateTime? ModifiedOnUtc { get; set; }

        [StringLength(64)]
        public string ModifiedBy { get; set; }

        public virtual ICollection<Parameters> Parameters { get; set; }
    }
}
