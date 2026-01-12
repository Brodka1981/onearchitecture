using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.Billing.DTO
{
    public class OrderElementProvisioningParInfo
    {
        public int ProvisioningTypeID { get; set; }
        public string ParameterName { get; set; }
        public string ParameterValue { get; set; }
    }
}
