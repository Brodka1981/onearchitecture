namespace UnitTest.Common.EF.ArubaCommSys
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class COMM_Contracts
    {
        public COMM_Contracts()
        {
            COMM_ContractElements = new HashSet<COMM_ContractElements>();
            COMM_ContractNotes = new HashSet<COMM_ContractNotes>();
            COMM_OrderElements = new HashSet<COMM_OrderElements>();
            COMM_Orders = new HashSet<COMM_Orders>();
        }

        [Key]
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

        public DateTime? RenewedOnUtc { get; set; }

        public bool? IsProcessing { get; set; }

        public virtual COMM_Brands COMM_Brands { get; set; }

        public virtual ICollection<COMM_ContractElements> COMM_ContractElements { get; set; }

        public virtual ICollection<COMM_ContractNotes> COMM_ContractNotes { get; set; }

        public virtual COMM_ContractStatus COMM_ContractStatus { get; set; }

        public virtual COMM_ProductCategories COMM_ProductCategories { get; set; }

        public virtual CUST_Subjects CUST_Subjects { get; set; }

        public virtual CUST_Subjects CUST_Subjects1 { get; set; }

        public virtual ICollection<COMM_OrderElements> COMM_OrderElements { get; set; }

        public virtual ICollection<COMM_Orders> COMM_Orders { get; set; }
    }
}
