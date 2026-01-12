using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class ProductPrevisioningParameters
    {
        public string ProductCode { get; set; }
        public List<ProvisioningParameterInternal> ProvisioningParameters { get; set; }
    }
}
