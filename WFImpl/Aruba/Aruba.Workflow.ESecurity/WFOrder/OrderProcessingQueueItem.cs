using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.ESecurity.WFOrder
{
    public sealed class OrderProcessingQueueItem
    {
        public ReadModel.ServiceOrderToProcess  ServiceReference { get; set; }
        public ReadModel.DeliveryServiceOrder   ServiceOrder { get; set; }
    }
}
