namespace UnitTest.Common.EF.ArubaCommSys
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class COMM_ContractNotes
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int ContractID { get; set; }

        public int? ContractElementID { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(2014)]
        public string Text { get; set; }

        public DateTime? CreatedOnUtc { get; set; }

        [StringLength(64)]
        public string CreatedBy { get; set; }

        public DateTime? ModifiedOnUct { get; set; }

        [StringLength(64)]
        public string ModifiedBy { get; set; }

        public virtual COMM_ContractElements COMM_ContractElements { get; set; }

        public virtual COMM_Contracts COMM_Contracts { get; set; }
    }
}
