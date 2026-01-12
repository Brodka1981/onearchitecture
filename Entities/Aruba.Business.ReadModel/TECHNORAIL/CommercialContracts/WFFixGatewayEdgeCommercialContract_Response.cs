using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class WFFixGatewayEdgeCommercialContract_Response
    {

        public List<WFFixGatewayEdgeCommercialContract_Response_DataProcessed> DataProcessed { get; set; }

        public WFFixGatewayEdgeCommercialContract_Response()
        {
            DataProcessed = new List<WFFixGatewayEdgeCommercialContract_Response_DataProcessed>();
        }
    }
    public class WFFixGatewayEdgeCommercialContract_Response_DataProcessed
    {
        public string ContractCode { get; set; }
        public bool Success { get; set; }
        public string Error { get; set; }
    }
}
