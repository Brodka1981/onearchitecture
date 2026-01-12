using Aruba.Business.ReadModel;
using System.Collections.Generic;
using System.Linq;

namespace Aruba.Workflow.Connectivity.PassiveInvoice.Etl.Models
{
    public static class ExclusionIds
    {
        public static readonly int ItemPriceCheck = 1;
        public static readonly int ExcludeItemPriceFromInvoice = 2;
        public static readonly int CheckCriteria = 3;

        public static bool IsExcluded(this IEnumerable<PassiveInvoiceGetExclusionsByTemplateEntryId> source, int exclusionId)
        {
            return source.Any(x => x.PassiveInvoiceReconciliationExclusionId == exclusionId);
        }
    }
}
