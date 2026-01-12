namespace UnitTest.Common.EF.ArubaCommSys
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class LEGL_ContractSignatureRelations
    {
        [Key]
        public int ContractSignatureRelationID { get; set; }

        public int ContractSignatureID { get; set; }

        public int? ProductContractID { get; set; }

        public int? OperationContractID { get; set; }

        public virtual LEGL_ContractSignatures LEGL_ContractSignatures { get; set; }

        public virtual LEGL_OperationContracts LEGL_OperationContracts { get; set; }

        public virtual LEGL_ProductContracts LEGL_ProductContracts { get; set; }
    }
}
