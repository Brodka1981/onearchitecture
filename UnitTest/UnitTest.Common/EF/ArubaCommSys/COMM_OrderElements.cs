namespace UnitTest.Common.EF.ArubaCommSys
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class COMM_OrderElements
    {
        public COMM_OrderElements()
        {
            COMM_OrderElementPrices = new HashSet<COMM_OrderElementPrices>();
            COMM_OrderElementProvisioningParameters = new HashSet<COMM_OrderElementProvisioningParameters>();
        }

        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int OrderID { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int ElementNumber { get; set; }

        public int? ParentElementNumber { get; set; }

        public int? ContractID { get; set; }

        public int? ContractElementID { get; set; }

        public int ProductID { get; set; }

        public int Quantity { get; set; }

        public int Periods { get; set; }

        public DateTime? CreatedOnUtc { get; set; }

        [StringLength(64)]
        public string CreatedBy { get; set; }

        public DateTime? ModifyOnUtc { get; set; }

        [StringLength(64)]
        public string ModifiedBy { get; set; }

        [StringLength(250)]
        public string Description { get; set; }

        public int? ProductVariantID { get; set; }

        public virtual COMM_ContractElements COMM_ContractElements { get; set; }

        public virtual COMM_Contracts COMM_Contracts { get; set; }

        public virtual ICollection<COMM_OrderElementPrices> COMM_OrderElementPrices { get; set; }

        public virtual ICollection<COMM_OrderElementProvisioningParameters> COMM_OrderElementProvisioningParameters { get; set; }

        public virtual COMM_Products COMM_Products { get; set; }

        public virtual COMM_Orders COMM_Orders { get; set; }

        public virtual COMM_ProductVariant COMM_ProductVariant { get; set; }
    }
}
