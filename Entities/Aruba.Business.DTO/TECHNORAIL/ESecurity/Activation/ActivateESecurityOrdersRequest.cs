using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class ActivateESecurityOrdersRequest
    {
        public ActivateSpidOrdersRequest SpidOrdersActivation { get; set; }
        public ActivateSubConservationOrdersRequest SubConservationOrdersActivation { get; set; }
    }
}
