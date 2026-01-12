using System;

namespace Aruba.Business.ReadModel.COMM
{
    public class InternalProvisioningParameter
    {
        public int ProductID { get; set; }
        public int ProvisioningTypeID { get; set; }
        public string ParameterName { get; set; }
        public string ParameterValue { get; set; }
    }
}
