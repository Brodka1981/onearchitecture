using System.Collections.Generic;

namespace Aruba.Common.Extensions.DTO
{
    public class CatalogRuleOutput : BaseOutput
    {
        public Dictionary<string, bool> RuleApplicability { get; set; }
    }
}