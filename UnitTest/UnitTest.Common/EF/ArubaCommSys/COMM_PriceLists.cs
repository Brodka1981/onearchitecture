namespace UnitTest.Common.EF.ArubaCommSys
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class COMM_PriceLists
    {
        public COMM_PriceLists()
        {
            COMM_Brands = new HashSet<COMM_Brands>();
            COMM_PriceListElements = new HashSet<COMM_PriceListElements>();
            COMM_PriceModifierRules = new HashSet<COMM_PriceModifierRules>();
            CUST_Subjects1 = new HashSet<CUST_Subjects>();
        }

        [Key]
        public int PriceListID { get; set; }

        [Required]
        [StringLength(50)]
        public string PriceListCode { get; set; }

        [Required]
        [StringLength(50)]
        public string Name { get; set; }

        public int CurrencyID { get; set; }

        public int BrandID { get; set; }

        public int CompanyID { get; set; }

        public DateTime? CreatedOnUtc { get; set; }

        [StringLength(64)]
        public string CreatedBy { get; set; }

        public DateTime? ModifyOnUtc { get; set; }

        [StringLength(64)]
        public string ModifiedBy { get; set; }

        public virtual ICollection<COMM_Brands> COMM_Brands { get; set; }

        public virtual COMM_Brands COMM_Brands1 { get; set; }

        public virtual COMM_Currencies COMM_Currencies { get; set; }

        public virtual ICollection<COMM_PriceListElements> COMM_PriceListElements { get; set; }

        public virtual CUST_Subjects CUST_Subjects { get; set; }

        public virtual ICollection<COMM_PriceModifierRules> COMM_PriceModifierRules { get; set; }

        public virtual ICollection<CUST_Subjects> CUST_Subjects1 { get; set; }
    }
}
