namespace UnitTest.Common.EF.ArubaCommSys
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class LEGL_Contracts
    {
        public LEGL_Contracts()
        {
            LEGL_ContractContents = new HashSet<LEGL_ContractContents>();
            LEGL_ContractSignatures = new HashSet<LEGL_ContractSignatures>();
            LEGL_ProductContracts = new HashSet<LEGL_ProductContracts>();
            LEGL_OperationContracts = new HashSet<LEGL_OperationContracts>();
        }

        [Key]
        public int ContractID { get; set; }

        [Required]
        [StringLength(32)]
        public string ContractCode { get; set; }

        public int CompanyID { get; set; }

        public virtual CUST_Subjects CUST_Subjects { get; set; }

        public virtual ICollection<LEGL_ContractContents> LEGL_ContractContents { get; set; }

        public virtual ICollection<LEGL_ContractSignatures> LEGL_ContractSignatures { get; set; }

        public virtual ICollection<LEGL_ProductContracts> LEGL_ProductContracts { get; set; }

        public virtual ICollection<LEGL_OperationContracts> LEGL_OperationContracts { get; set; }
    }
}
