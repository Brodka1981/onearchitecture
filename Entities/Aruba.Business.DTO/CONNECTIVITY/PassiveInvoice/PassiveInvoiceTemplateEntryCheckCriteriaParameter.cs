using System.Collections.Generic;

namespace Aruba.Business.DTO.CONNECTIVITY.PassiveInvoice
{
    public class PassiveInvoiceTemplateEntryCheckCriteriaParameter
    {
        public int ParameterId { get; set; }
        public List<int> Values { get; set; }
    }
}