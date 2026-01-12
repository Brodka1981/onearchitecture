namespace UnitTest.Common.EF.ArubaCommSys
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class LEGL_ContractSignatures
    {
        public LEGL_ContractSignatures()
        {
            LEGL_ContractSignatureRelations = new HashSet<LEGL_ContractSignatureRelations>();
        }

        [Key]
        public int ContractSignatureID { get; set; }

        public int ContractID { get; set; }

        public int ContractContentID { get; set; }

        public int SubjectID { get; set; }

        public int? OrderID { get; set; }

        public DateTime SignedOnUtc { get; set; }

        public bool IsSigned { get; set; }

        [Required]
        [StringLength(48)]
        public string SignatureIPAddress { get; set; }

        [Required]
        [StringLength(256)]
        public string SignatureName { get; set; }

        [Required]
        [StringLength(256)]
        public string SignatureEmail { get; set; }

        public DateTime CreatedOnUtc { get; set; }

        [Required]
        [StringLength(64)]
        public string CreatedBy { get; set; }

        public DateTime? ModifiedOnUtc { get; set; }

        [StringLength(64)]
        public string ModifiedBy { get; set; }

        public virtual COMM_Orders COMM_Orders { get; set; }

        public virtual CUST_Subjects CUST_Subjects { get; set; }

        public virtual LEGL_ContractContents LEGL_ContractContents { get; set; }

        public virtual LEGL_Contracts LEGL_Contracts { get; set; }

        public virtual ICollection<LEGL_ContractSignatureRelations> LEGL_ContractSignatureRelations { get; set; }
    }
}
