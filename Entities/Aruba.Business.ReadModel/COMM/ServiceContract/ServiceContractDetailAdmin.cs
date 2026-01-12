using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class ServiceContractDetailAdmin : ServiceContractAdmin
    {
        public List<ServiceContractElementAdmin> ContractElements { get; set; }
        public List<OrderInfo> Orders { get; set; }
        public List<ServiceContractNote> Notes { get; set; }
    }
}
