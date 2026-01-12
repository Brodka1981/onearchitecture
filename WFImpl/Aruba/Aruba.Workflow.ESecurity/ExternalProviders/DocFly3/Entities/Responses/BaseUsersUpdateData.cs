using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Workflow.ESecurity.ExternalProviders.DocFly3.Entities
{
    class BaseUsersUpdateData
    {
        public string userId { get; set; }
        public string serviceId { get; set; }
        public Owner owner { get; set; }
        public Responsible producerResp { get; set; }
        public Responsible preservationResp { get; set; }
        public BaseUsersUpdateArchive[] archives { get; set; }
        public ServiceResponse service { get; set; }
        public PlusOffer plusOffer { get; set; }
    }

    public class BaseUsersUpdateArchive
    {
        public string id { get; set; }
        public string name { get; set; }
        public string vatNumber { get; set; }
        public string taxCode { get; set; }
        public string cap { get; set; }
        public string address { get; set; }
        public string city { get; set; }
        public string district { get; set; }
        public string country { get; set; }
        public int usedQuota { get; set; }
        public string type { get; set; }
        public Responsible archiveResp { get; set; }
        public string status { get; set; }
    }
}
