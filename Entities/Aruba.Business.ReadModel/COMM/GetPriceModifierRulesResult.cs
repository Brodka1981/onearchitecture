using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class GetPriceModifierRulesResult
    {
        public int? CurrentPage { get; set; }
        public int TotRec { get; set; }

        public List<PriceModifierRuleInfo> PriceModifierRules { get; set; }
    }
}
