using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class MyDatacenterProjectLite
    {
        public int ProjectId { get; set; }
        public string ProjectName { get; set; }
        public bool AutoRenewEnabled { get; set; }

        public MyDatacenterProjectLite() { }

        public MyDatacenterProjectLite(int projectId, string projectName, bool autorenewEnabled) 
        {
            ProjectId = projectId;
            ProjectName = projectName;
            AutoRenewEnabled = autorenewEnabled;
        }
    }
}
