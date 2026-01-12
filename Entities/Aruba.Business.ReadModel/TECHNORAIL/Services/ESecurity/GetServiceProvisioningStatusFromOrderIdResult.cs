using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class GetServiceProvisioningStatusResult
    {
        public int NotProcessed { get; set; }
        public int OrderId { get; set; }
        public int Processed { get; set; }
        public int ServiceCount { get; set; }
        public bool Success { get; set; }
    }
}
