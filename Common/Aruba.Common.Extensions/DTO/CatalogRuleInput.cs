using System;
using System.Collections.Generic;
using Aruba.Business.ReadModel;

namespace Aruba.Common.Extensions.DTO
{
    public class CatalogRuleInput : BaseInput
    {
        public List<CatalogRuleInfo> Rules { get; set; }
        public List<string> EvaluatedProductCodes { get; set; }
    }
}