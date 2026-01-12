using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Workflow.ESecurity.ExternalProviders.Exentrica
{
    public class AllocateAidpIdentityRequest
    {
        public AidpDeVisuType           DeVisuType { get; set; }
        public AidpCustomerData         Customer { get; set; }
        public string                   IdpCode { get; set; }
        public string                   Domain { get; set; }
        public string                   ExternalId { get; set; }
        public int                      DurataContrattuale { get; set; }
        public int                      serviceId { get; set; }
        public int                      duration { get; set; }
    }
}
