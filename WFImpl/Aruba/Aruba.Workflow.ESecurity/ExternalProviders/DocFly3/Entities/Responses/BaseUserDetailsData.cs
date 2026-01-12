using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Workflow.ESecurity.ExternalProviders.DocFly3.Entities
{
    class BaseUserDetailsData
    {
        public Owner owner { get; set; }
        public Responsible producerResp { get; set; }
        public Responsible preservationResp { get; set; }
        public ServiceResponse service { get; set; }
        public PlusOffer plusOffer { get; set; }
    }
}
