using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Workflow.ESecurity.ExternalProviders.DocFly3.Entities
{
    class BaseUserArchivesRequest
    {
        public User user { get; set; }
        public Archive archive { get; set; }
    }      

    public class Archive
    {
        public string id { get; set; }
        public string name { get; set; }
    }

}
