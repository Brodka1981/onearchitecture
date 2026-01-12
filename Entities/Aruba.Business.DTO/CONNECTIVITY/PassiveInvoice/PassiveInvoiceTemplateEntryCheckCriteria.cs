using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO.CONNECTIVITY.PassiveInvoice
{
    public class PassiveInvoiceTemplateEntryCheckCriteria
    {
        public int CheckCriteriaId { get; set; }
        public List<PassiveInvoiceTemplateEntryCheckCriteriaParameter> Parameters { get; set; }
    }
}
