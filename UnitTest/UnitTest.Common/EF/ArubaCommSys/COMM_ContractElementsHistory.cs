namespace UnitTest.Common.EF.ArubaCommSys
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class COMM_ContractElementsHistory
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int ContractHistoryID { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int ContractElementID { get; set; }

        public int ContractID { get; set; }

        public int StatusID { get; set; }

        public DateTime? ActivatedOnUtc { get; set; }

        public DateTime? ExpiresOnUtc { get; set; }

        public DateTime? DeactivatedOnUtc { get; set; }

        public int ProductID { get; set; }

        public int Quantity { get; set; }

        public int? ParentContractElementID { get; set; }

        [StringLength(250)]
        public string Description { get; set; }

        public int? ProductVariantID { get; set; }
    }
}
