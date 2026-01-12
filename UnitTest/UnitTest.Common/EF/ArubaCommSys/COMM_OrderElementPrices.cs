namespace UnitTest.Common.EF.ArubaCommSys
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class COMM_OrderElementPrices
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int OrderID { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int OrderElementNumber { get; set; }

        [Key]
        [Column(Order = 2)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int Prg { get; set; }

        public int PriceListElementID { get; set; }

        public int? PriceModifierRuleID { get; set; }

        public int VatRateID { get; set; }

        public decimal PriceBeforeVAT { get; set; }

        public decimal PriceWithVAT { get; set; }

        public DateTime CreatedOnUtc { get; set; }

        [Required]
        [StringLength(64)]
        public string CreatedBy { get; set; }

        public DateTime ModifyOnUtc { get; set; }

        [Required]
        [StringLength(64)]
        public string ModiefiedBy { get; set; }

        public virtual COMM_OrderElements COMM_OrderElements { get; set; }

        public virtual COMM_PriceListElements COMM_PriceListElements { get; set; }

        public virtual COMM_PriceModifierRules COMM_PriceModifierRules { get; set; }

        public virtual COMM_VatRate COMM_VatRate { get; set; }
    }
}
