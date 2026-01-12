using Aruba.Business.ReadModel.Enums;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel.CONNECTIVITY.PassiveInvoice
{
    public class PassiveInvoiceGetCheckCriteriasParameter
    {
        public int ParameterId { get; set; }
        public int ProviderId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public PassiveInvoiceCheckCriteriasParameterKind? Kind { get; set; }
        public List<PassiveInvoiceIdNamePair> Values { get; set; }
    }

}