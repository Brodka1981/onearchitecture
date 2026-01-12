using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Workflow.ESecurity.ExternalProviders.DocFly3.Entities
{
    class BaseServiceContractdataRequest
    {

        public User user { get; set; }
        public ServiceRequest service { get; set; }        
    }
}
