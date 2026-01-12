using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class ContractVersionWaitForPayment
    {
        public string ContractCode { get; set; }
        public int Version { get; set; }
    }
}
