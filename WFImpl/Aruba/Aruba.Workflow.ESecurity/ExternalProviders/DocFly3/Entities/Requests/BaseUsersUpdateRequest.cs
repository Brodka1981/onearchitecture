using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Workflow.ESecurity.ExternalProviders.DocFly3.Entities
{
    class BaseUsersUpdateRequest
    {
        public string userId { get; set; }
        public string serviceId { get; set; }
        public Owner owner { get; set; }
        public Responsible producerResp { get; set; }
        public Responsible preservationResp { get; set; }
        public ArchiveRequest[] archives { get; set; }
        public ServiceRequest service { get; set; }
        public string[] channels { get; set; }
        public string plusOffer { get; set; }
    }
}