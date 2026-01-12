using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class PostSetMyDatacenterProjectParameter
    {
        public int? ProjectId { get; set; }

        public string ProjectName { get; set; }

        public string BundleCode { get; set; } = "";

        public List<MyDatacenterModuleIdentifier> ModuleList { get; set; }
    }
}
