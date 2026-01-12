namespace UnitTest.Common.EF.ArubaCommSys
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class CUST_CompatibilityLevels
    {
        public CUST_CompatibilityLevels()
        {
            CUST_SubjectsCompanyOptions = new HashSet<CUST_SubjectsCompanyOptions>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int CompatibilityLevelId { get; set; }

        [Required]
        [StringLength(50)]
        public string Description { get; set; }

        public virtual ICollection<CUST_SubjectsCompanyOptions> CUST_SubjectsCompanyOptions { get; set; }
    }
}
