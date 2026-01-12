using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Workflow.Connectivity.Provisioning.Fiber.Voice.Common
{
    internal class OrderParams
    {
        public string ProductCode { get; set; }
        public decimal Price { get; set; }
        public int Duration { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime AdjustementEndDate { get; set; }
        public DateTime EndDate { get; set; }
        public string VatRateCode { get; set; }
    }
}
