using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class GetCloudInfoRequest
    {
        public string VirtualMachineUniqueName { get; set; }
        public string Username { get; set; }
        public int UserID { get; set; }
    }
}
