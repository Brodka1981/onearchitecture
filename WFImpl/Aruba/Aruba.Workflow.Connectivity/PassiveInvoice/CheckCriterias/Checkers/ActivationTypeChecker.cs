using Aruba.Business.ReadModel;
using Aruba.Business.ReadModel.Enums;
using Aruba.Workflow.Connectivity.Common;
using Aruba.Workflow.Connectivity.PassiveInvoice.CheckCriterias.Models;
using Aruba.Workflow.Connectivity.PassiveInvoice.Etl.Models;
using System.Collections.Generic;
using System.Linq;
using DTOEnums = Aruba.Business.DTO.Enums;

namespace Aruba.Workflow.Connectivity.PassiveInvoice.CheckCriterias.Checkers
{
    public class ActivationTypeChecker : ICheckCriteriaChecker
    {
        private readonly WorkContext workContext;
        private readonly Dictionary<PassiveInvoiceCheckCriteriaValue, PassiveInvoiceGetCheckCriteriaValue> checkCriteriaValues;

        public ActivationTypeChecker(WorkContext workContext)
        {
            this.workContext = workContext;
            checkCriteriaValues = workContext.DeliveryReadModelInterface.PassiveInvoiceGetCheckCriteriaValues()
                .ToDictionary(k => (PassiveInvoiceCheckCriteriaValue)k.PassiveInvoiceCheckCriteriaValueId, v => v);
        }

        public ReconciliateRowResult Check(InvoiceItemContext invoiceItemContext)
        {
            var activationTypeParameter = invoiceItemContext.GetParameter(PassiveInvoiceCheckCriteriaParameterType.Typology);
            var activationType = activationTypeParameter.Values.First();

            switch (invoiceItemContext.Template.PassiveInvoiceProviderId)
            {
                case PassiveInvoiceProvider.OpenFiber:
                case PassiveInvoiceProvider.Fastweb:
                    return CheckFiberService(invoiceItemContext, activationType);
                case PassiveInvoiceProvider.MessageNet:
                    return CheckMessageNetService(invoiceItemContext, activationType);
            }

            throw new PassiveInvoiceCheckCriteriaCheckerException($"Provider {invoiceItemContext.Template.PassiveInvoiceProviderId} not expected.", invoiceItemContext);
        }

        private ReconciliateRowResult CheckFiberService(InvoiceItemContext invoiceItemContext, PassiveInvoiceCheckCriteriaValue activationType)
        {
            var workOrders = workContext.DeliveryReadModelInterface.GetFiberServiceWorkOrders(invoiceItemContext.FiberServiceId).WorkOrders;

            if (activationType == PassiveInvoiceCheckCriteriaValue.Provisioning_NewLine)
            {
                if (workOrders.Any(x => x.Type == FiberServiceWorkOrderType.Activation) &&
                   !workOrders.Any(x => x.Type == FiberServiceWorkOrderType.MigrationInO2o))
                {
                    return ReconciliateRowResult.AsSuccess(invoiceItemContext.Item.PassiveInvoiceItemId);
                }
            }
            else if (activationType == PassiveInvoiceCheckCriteriaValue.Provisioning_MigrationIncoming)
            {
                if (workOrders.Any(x => x.Type == FiberServiceWorkOrderType.MigrationInO2o))
                {
                    return ReconciliateRowResult.AsSuccess(invoiceItemContext.Item.PassiveInvoiceItemId);
                }
            }
            else
            {
                throw new PassiveInvoiceCheckCriteriaCheckerException($"Activation {activationType} not expected for this Provider {invoiceItemContext.Template.PassiveInvoiceProviderId}.", invoiceItemContext);
            }

            var parameterValueName = checkCriteriaValues[activationType].Name;
            return ReconciliateRowResult.AsError(invoiceItemContext.Item.PassiveInvoiceItemId, ErrorCodes.R3_ProvisioningTypeNotFound.AddArgs(parameterValueName));
        }

        private ReconciliateRowResult CheckMessageNetService(InvoiceItemContext invoiceItemContext, PassiveInvoiceCheckCriteriaValue activationType)
        {
            var voiceService = workContext.DeliveryReadModelInterface.GetFiberServiceVoice(invoiceItemContext.FiberServiceId);
            if (voiceService == null)
            {
                return ReconciliateRowResult.AsError(invoiceItemContext.Item.PassiveInvoiceItemId, ErrorCodes.R3_ServiceNotFound);
            }

            FiberServiceVoiceActivationType fiberServiceVoiceActivationType;

            if (activationType == PassiveInvoiceCheckCriteriaValue.Provisioning_NewLine)
            {
                fiberServiceVoiceActivationType = FiberServiceVoiceActivationType.NewActivation;
            }
            else if (activationType == PassiveInvoiceCheckCriteriaValue.Provisioning_MigrationIncoming)
            {
                fiberServiceVoiceActivationType = FiberServiceVoiceActivationType.Migration;
            }
            else
            {
                throw new PassiveInvoiceCheckCriteriaCheckerException($"Activation {activationType} not expected for this Provider {invoiceItemContext.Template.PassiveInvoiceProviderId}.", invoiceItemContext);
            }

            if (voiceService.VoiceServiceActivationType == fiberServiceVoiceActivationType)
            {
                return ReconciliateRowResult.AsSuccess(invoiceItemContext.Item.PassiveInvoiceItemId);
            }

            var parameterValueName = checkCriteriaValues[activationType].Name;
            return ReconciliateRowResult.AsError(invoiceItemContext.Item.PassiveInvoiceItemId, ErrorCodes.R3_ProvisioningTypeNotFound.AddArgs(parameterValueName));
        }
    }
}
