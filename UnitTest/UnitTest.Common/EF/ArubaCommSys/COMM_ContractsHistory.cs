namespace UnitTest.Common.EF.ArubaCommSys
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class COMM_ContractsHistory
    {
        [Key]
        public int ContractHistoryID { get; set; }

        public int ContractID { get; set; }

        public int CustomerSubjectID { get; set; }

        public int SupplierSubjectID { get; set; }

        public int SupplierBrandID { get; set; }

        [StringLength(250)]
        public string Description { get; set; }

        public int MainCategoryID { get; set; }

        public int StatusID { get; set; }

        public DateTime? ActivatedOnUtc { get; set; }

        public DateTime? ExpiresOnUtc { get; set; }

        public DateTime? DeactivatedOnUtc { get; set; }

        [Required]
        [StringLength(64)]
        public string ContractCode { get; set; }

        public int Version { get; set; }
    }
}
