using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class CorrelationServiceData
    {
        public int? ServiceTabId { get; set; }
        public string ServiceTabName { get; set; }
        public int? ServiceOwnerDataId { get; set; }
        public int? ServiceBillingDataId { get; set; }
    }
}
