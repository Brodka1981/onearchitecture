using System;

namespace Aruba.Business.ReadModel
{
    public class ContractElementProvisioningParameter
    {
        public int ContractElementID { get; set; }
        public int ContractID { get; set; }
        public int ProductID { get; set; }
        public int ProvisioningTypeID { get; set; }
        public string ParameterName { get; set; }
        public string ParameterValue { get; set; }
        public int Quantity { get; set; }
        public DateTime? ActivatedOnUtc { get; set; }
        public DateTime? ExpiresOnUtc { get; set; }
        public DateTime? DeactivatedOnUtc { get; set; }
        public int CustomerID { get; set; }
        public int CompanyID { get; set; }
    }
}