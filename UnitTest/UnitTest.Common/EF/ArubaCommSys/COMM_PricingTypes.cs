namespace UnitTest.Common.EF.ArubaCommSys
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class COMM_PricingTypes
    {
        public COMM_PricingTypes()
        {
            COMM_PriceListElements = new HashSet<COMM_PriceListElements>();
            COMM_PriceModifierRules = new HashSet<COMM_PriceModifierRules>();
            COMM_ProductBillingMapping = new HashSet<COMM_ProductBillingMapping>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int PricingTypeID { get; set; }

        [Required]
        [StringLength(50)]
        public string Description { get; set; }

        public virtual ICollection<COMM_PriceListElements> COMM_PriceListElements { get; set; }

        public virtual ICollection<COMM_PriceModifierRules> COMM_PriceModifierRules { get; set; }

        public virtual ICollection<COMM_ProductBillingMapping> COMM_ProductBillingMapping { get; set; }
    }
}
