namespace UnitTest.Common.EF.ArubaCommSys
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class SYST_NumeratorSequences
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int NumeratorID { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(64)]
        public string Number { get; set; }

        public byte? State { get; set; }

        public DateTime? GenerationDate { get; set; }

        public virtual SYST_Numerators SYST_Numerators { get; set; }
    }
}
