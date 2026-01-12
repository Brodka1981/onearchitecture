namespace UnitTest.Common.EF.ArubaCommSys
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class LEGL_ProductContracts
    {
        public LEGL_ProductContracts()
        {
            LEGL_ContractSignatureRelations = new HashSet<LEGL_ContractSignatureRelations>();
        }

        [Key]
        public int ProductContractID { get; set; }

        public int ContractID { get; set; }

        public int? ProductID { get; set; }

        public int? ProductCategoryID { get; set; }

        public int RelativeIndex { get; set; }

        public bool IsMandatory { get; set; }

        public bool? IsPreselected { get; set; }

        public bool IsLinkOnly { get; set; }

        public int AvailableOptions { get; set; }

        public virtual COMM_ProductCategories COMM_ProductCategories { get; set; }

        public virtual COMM_Products COMM_Products { get; set; }

        public virtual LEGL_Contracts LEGL_Contracts { get; set; }

        public virtual ICollection<LEGL_ContractSignatureRelations> LEGL_ContractSignatureRelations { get; set; }
    }
}
