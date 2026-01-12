using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class CommercialContractServiceMetadataDefinition
    {
        public int ContractsMetadataDefinitionId { get; set; }
        public int? ServiceTypeId { get; set; }
        public int? CategoryId { get; set; }
        public int? SubCategoryId { get; set; }
        public int? ServiceArticleId { get; set; }
        public string Key { get; set; }
        public string Label { get; set; }
        public string Type { get; set; }
        public bool Required { get; set; }
        public bool IsHiddenKey { get; set; }
        public bool Disabled { get; set; }
        public List<CommercialContractServiceMetadataDefinitionValue> Values { get; set; }
    }
}
