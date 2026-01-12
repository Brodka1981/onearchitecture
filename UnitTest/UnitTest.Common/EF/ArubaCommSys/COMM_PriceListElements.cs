namespace UnitTest.Common.EF.ArubaCommSys
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class COMM_PriceListElements
    {
        public COMM_PriceListElements()
        {
            COMM_OrderElementPrices = new HashSet<COMM_OrderElementPrices>();
        }

        [Key]
        public int PriceListElementID { get; set; }

        public decimal Price { get; set; }

        public int? MaxDurationPeriods { get; set; }

        public int DurationPeriods { get; set; }

        public int PeriodTypeID { get; set; }

        public int PricingTypeID { get; set; }

        public int ProductID { get; set; }

        public int StatusID { get; set; }

        public int PriceListID { get; set; }

        public DateTime? CreatedOnUtc { get; set; }

        [StringLength(64)]
        public string CreatedBy { get; set; }

        public DateTime? ModifyOnUtc { get; set; }

        [StringLength(64)]
        public string ModifiedBy { get; set; }

        [StringLength(256)]
        public string ModifierCallback { get; set; }

        public virtual ICollection<COMM_OrderElementPrices> COMM_OrderElementPrices { get; set; }

        public virtual COMM_PeriodTypes COMM_PeriodTypes { get; set; }

        public virtual COMM_PriceListElementStatus COMM_PriceListElementStatus { get; set; }

        public virtual COMM_PriceLists COMM_PriceLists { get; set; }

        public virtual COMM_PricingTypes COMM_PricingTypes { get; set; }

        public virtual COMM_Products COMM_Products { get; set; }
    }
}
