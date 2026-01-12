namespace UnitTest.Common.EF.ArubaCommSys
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class SYST_NumeratorComponents
    {
        [Key]
        public int NumeratorComponentID { get; set; }

        public int NumeratorID { get; set; }

        [Required]
        [StringLength(50)]
        public string Code { get; set; }

        [Required]
        [StringLength(250)]
        public string Description { get; set; }

        public string Sql { get; set; }

        [StringLength(100)]
        public string Text { get; set; }

        public int? SequenceNumber { get; set; }

        public int? AbsoluteSequenceNumber { get; set; }

        [StringLength(5)]
        public string ResetSequenceBy { get; set; }

        public DateTime? LastDateUsed { get; set; }

        [StringLength(64)]
        public string PaddingString { get; set; }

        public int SortIndex { get; set; }

        public virtual SYST_Numerators SYST_Numerators { get; set; }
    }
}
