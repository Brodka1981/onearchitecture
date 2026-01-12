using System;

namespace Aruba.Business.ReadModel
{
    public class ProvisioningParameterInternal
    {
        public int ProvisioningTypeID { get; set; }
        public string ParameterName { get; set; }
        public int ParameterTypeID { get; set; }
        public bool IsUserSpecified { get; set; }
        public bool IsDescriptive { get; set; }
        public bool IsMandatory { get; set; }
        public string UnitOfMeasureID { get; set; }
        public bool CopyEverywhere { get; set; }
        public string ParameterTypeName { get; set; } 
    }
}