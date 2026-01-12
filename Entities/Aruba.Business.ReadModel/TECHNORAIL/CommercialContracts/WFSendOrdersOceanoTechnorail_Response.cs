using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class WFSendOrdersOceanoTechnorail_Response
    {
        public List<WFSendOrdersOceanoTechnorail_Response_OrderProcessed> OrdersProcessed { get; set; }

        public WFSendOrdersOceanoTechnorail_Response()
        {
            OrdersProcessed = new List<WFSendOrdersOceanoTechnorail_Response_OrderProcessed>();
        }
    }

    public class WFSendOrdersOceanoTechnorail_Response_OrderProcessed
    {
        public string ContractCode { get; set; }
        public int OrderId { get; set; }
        public List<int> ItemsId { get; set; }
        public bool Success { get; set; }
        public string Error { get; set; }
    }
}
