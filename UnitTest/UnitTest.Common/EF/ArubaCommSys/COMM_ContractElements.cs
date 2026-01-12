namespace UnitTest.Common.EF.ArubaCommSys
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class COMM_ContractElements
    {
        public COMM_ContractElements()
        {
            COMM_ContractElements1 = new HashSet<COMM_ContractElements>();
            COMM_ContractElementsServices = new HashSet<COMM_ContractElementsServices>();
            COMM_ContractNotes = new HashSet<COMM_ContractNotes>();
            COMM_OrderElements = new HashSet<COMM_OrderElements>();
        }

        [Key]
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

        public bool? IsManuallyProvisioned { get; set; }

        public bool? IsProcessing { get; set; }

        public virtual ICollection<COMM_ContractElements> COMM_ContractElements1 { get; set; }

        public virtual COMM_ContractElements COMM_ContractElements2 { get; set; }

        public virtual COMM_ContractElementStatus COMM_ContractElementStatus { get; set; }

        public virtual COMM_Contracts COMM_Contracts { get; set; }

        public virtual COMM_Products COMM_Products { get; set; }

        public virtual ICollection<COMM_ContractElementsServices> COMM_ContractElementsServices { get; set; }

        public virtual ICollection<COMM_ContractNotes> COMM_ContractNotes { get; set; }

        public virtual ICollection<COMM_OrderElements> COMM_OrderElements { get; set; }

        public virtual COMM_ProductVariant COMM_ProductVariant { get; set; }
    }
}
