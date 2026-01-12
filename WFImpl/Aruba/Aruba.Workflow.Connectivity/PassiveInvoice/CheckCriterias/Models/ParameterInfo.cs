using Aruba.Business.ReadModel.Enums;
using System.Collections.Generic;

namespace Aruba.Workflow.Connectivity.PassiveInvoice.CheckCriterias.Models
{
    public class ParameterInfo
    {
        public int ParameterId { get; }
        public PassiveInvoiceProvider ProviderId { get; }
        public PassiveInvoiceCheckCriteriaParameterType ParameterType { get; }
        public string Name { get; }
        public PassiveInvoiceCheckCriteriasParameterKind? Kind { get; }
        public IReadOnlyList<PassiveInvoiceCheckCriteriaValue> Values { get; }

        public ParameterInfo(int parameterId, PassiveInvoiceProvider providerId, PassiveInvoiceCheckCriteriaParameterType parameterType, string name, PassiveInvoiceCheckCriteriasParameterKind? kind, IReadOnlyList<PassiveInvoiceCheckCriteriaValue> values)
        {
            ParameterId = parameterId;
            ProviderId = providerId;
            ParameterType = parameterType;
            Name = name;
            Kind = kind;
            Values = values;
        }
    }
}
