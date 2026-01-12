using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class ProductPricing
    {
        public int? MaxDurationPeriods { get; set; }

        public int DurationPeriods { get; set; }

        public int PeriodTypeID { get; set; }

        public decimal Price { get; set; }

        public int PricingTypeID { get; set; }

        public int StatusID { get; set; }

        public DateTime? ValidityBeginUtc { get; set; }

        public DateTime? ValidityEndUtc { get; set; }
    }
}
