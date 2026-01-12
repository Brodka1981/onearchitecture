using Aruba.Business.ReadModel;
using Aruba.Business.ReadModel.Enums;
using System.Collections.Generic;

namespace Aruba.Workflow.Connectivity.PassiveInvoice.CheckCriterias.Models
{
    public class InvoiceItemContext
    {
        public PassiveInvoiceGetTemplate Template { get; }
        public PassiveInvoiceGetInvoiceItem Item { get; }
        public int FiberServiceId { get; }

        private readonly Dictionary<PassiveInvoiceCheckCriteriaParameterType, ParameterInfo> parameters;

        public InvoiceItemContext(PassiveInvoiceGetTemplate template, PassiveInvoiceGetInvoiceItem item, int fiberServiceId, Dictionary<PassiveInvoiceCheckCriteriaParameterType, ParameterInfo> parameters)
        {
            Template = template;
            Item = item;
            FiberServiceId = fiberServiceId;
            this.parameters = parameters;
        }

        public ParameterInfo GetParameter(PassiveInvoiceCheckCriteriaParameterType parameterType)
        {
            ParameterInfo parameter;
            if (parameters.TryGetValue(parameterType, out parameter))
                return parameter;

            return null;
        }
    }
}
