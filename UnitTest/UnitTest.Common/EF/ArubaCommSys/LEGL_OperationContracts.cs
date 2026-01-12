namespace UnitTest.Common.EF.ArubaCommSys
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class LEGL_OperationContracts
    {
        public LEGL_OperationContracts()
        {
            LEGL_ContractSignatureRelations = new HashSet<LEGL_ContractSignatureRelations>();
        }

        [Key]
        public int OperationContractID { get; set; }

        public int ContractID { get; set; }

        [Required]
        [StringLength(64)]
        public string ServiceName { get; set; }

        [Required]
        [StringLength(64)]
        public string OperationName { get; set; }

        public int RelativeIndex { get; set; }

        public bool IsMandatory { get; set; }

        public bool? IsPreselected { get; set; }

        public bool? IsLinkOnly { get; set; }

        public int AvailableOptions { get; set; }

        public virtual LEGL_Contracts LEGL_Contracts { get; set; }

        public virtual ICollection<LEGL_ContractSignatureRelations> LEGL_ContractSignatureRelations { get; set; }
    }
}
