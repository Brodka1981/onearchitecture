using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Provisioning.Gateway.DTO
{
    public class PECDomainCertificationAvailabilityResponse
    {
        public string DomainName { get; set; }
        public bool IsAvailable { get; set; }
    }
}
