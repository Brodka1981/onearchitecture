using System;

namespace Aruba.Business.ReadModel
{
    public class CommercialContractServiceMetadata
    {
        public int ContractServicesId { get; set; }
        public int ContractServicesMetadataDefinitionId { get; set; }
        public string Type { get; set; }
        public string Key { get; set; }
        public string Value { get; set; }
        public bool Required { get; set; }
        public bool IsHiddenKey { get; set; }
        public bool Disabled { get; set; }
    }
}