namespace UnitTest.Common.EF.ArubaCommSys
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class SYST_Numerators
    {
        public SYST_Numerators()
        {
            SYST_NumeratorComponents = new HashSet<SYST_NumeratorComponents>();
            SYST_NumeratorSequences = new HashSet<SYST_NumeratorSequences>();
        }

        [Key]
        public int NumeratorID { get; set; }

        public int? CompanyID { get; set; }

        public int? BrandId { get; set; }

        [Required]
        [StringLength(50)]
        public string NumeratorCode { get; set; }

        public bool IsEnabled { get; set; }

        public virtual COMM_Brands COMM_Brands { get; set; }

        public virtual ICollection<SYST_NumeratorComponents> SYST_NumeratorComponents { get; set; }

        public virtual ICollection<SYST_NumeratorSequences> SYST_NumeratorSequences { get; set; }
    }
}
