using Aruba.Business.DTO.Enums;
using System.Collections.Generic;

namespace Aruba.Business.DTO.CONNECTIVITY.PassiveInvoice
{
    public class PassiveInvoiceCreateTemplateEntryRequest
    {
        public int TemplateId { get; set; }
        public PassiveInvoiceEntryType EntryTypeId { get; set; }
        public int EntryId { get; set; }
        public int Priority { get; set; }
        public List<int> MatchCriteriaIds { get; set; }
        public List<int> ExclusionIds { get; set; }
        public List<PassiveInvoiceTemplateEntryCheckCriteria> CheckCriterias { get; set; }
        public string OperatorName { get; set; }
    }
}
