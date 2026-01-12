using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class ProvisioningType
    {
        public int ProvisioningTypeID { get; set; }
        public string Description { get; set; }

        public List<ProvisioningParameter> ProvisioningParameters { get; set; }
    }
}
