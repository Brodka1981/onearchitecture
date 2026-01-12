using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class WFChangeServicesActivationStatuses_Response
    {
        public List<WFChangeServicesActivationStatuses_Response_ResourceProcessed> ResourcesProcessed { get; set; }

        public WFChangeServicesActivationStatuses_Response()
        {
            ResourcesProcessed = new List<WFChangeServicesActivationStatuses_Response_ResourceProcessed>();
        }
    }

    public class WFChangeServicesActivationStatuses_Response_ResourceProcessed
    {
        public string ResourceCode { get; set; }

        public bool Success { get; set; }

        public string Error { get; set; }
    }
}