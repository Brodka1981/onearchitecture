using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Workflow.ESecurity.ExternalProviders.DocFly
{
    public class DocFlyInternalErrorResponse
    {
        public long     timestamp { get; set; }
        public int      status { get; set; }
        public string   error { get; set; }
        public string   exception { get; set; }
        public string   message { get; set; }
        public string   trace { get; set; }
        public string   path { get; set; }
    }

}
