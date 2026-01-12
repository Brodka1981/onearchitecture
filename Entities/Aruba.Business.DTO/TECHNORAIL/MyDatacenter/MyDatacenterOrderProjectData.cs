using Aruba.Business.ReadModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class MyDatacenterOrderProjectData
    {
        public string ProjectName { get; set; }
        public int? ProjectID { get; set; }
        public int? RenewProjectId { get; set; }
        public string BundleCode { get; set; } = "";
        public List<MyDatacenterModuleOrderIdentifier> Modules { get; set; }                
    }

}
