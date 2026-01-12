using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class CheckMyDatacenterOwnerResult
    {
        public bool Success { get; set; }

        public MyDatacenterModuleIdentifier ErrorModule { get; set; }

        public CheckMyDatacenterOwnerResult()
        {
            this.Success = false;
            this.ErrorModule = null;
        }
    }
}
