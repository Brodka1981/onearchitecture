using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class FiberServiceFastwebBulkOrders
    {
        public int ServiceId { get; set; }
        public string OLORequestId { get; set; }
        public int WorkOrderId { get; set; }
        public int? FiberServiceFastwebBulkRequestFileId { get; set; }
        public int? FiberServiceFastwebBulkResponseFileId { get; set; }
        public string RequestFileName { get; set; }
        public string RequestFileNamePrefix { get; set; }
        public string ResponseFileName { get; set; }
        public string ResponseFileNamePrefix { get; set; }
        public int? FiberServiceFastwebBulkFileTypeId { get; set; }

    }
}
