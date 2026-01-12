using Aruba.Business.ReadModel;
using Aruba.Business.ReadModel.Enums;
using Aruba.Workflow.Connectivity.PassiveInvoice.CheckCriterias.Models;
using Aruba.Workflow.Connectivity.PassiveInvoice.Etl.Models;
using System.Collections.Generic;
using System.Linq;

namespace Aruba.Workflow.Connectivity.PassiveInvoice.CheckCriterias.Checkers
{
    public class AdditionalServiceChecker : ICheckCriteriaChecker
    {
        private Dictionary<PassiveInvoiceCheckCriteriaValue, FiberServiceAdditionalServiceType> FiberAdditionalServiceMap = new Dictionary<PassiveInvoiceCheckCriteriaValue, FiberServiceAdditionalServiceType>
        {
            { PassiveInvoiceCheckCriteriaValue.AdditionalService_Upload500, FiberServiceAdditionalServiceType.Upload500 },
            { PassiveInvoiceCheckCriteriaValue.AdditionalService_Profile2500_500, FiberServiceAdditionalServiceType.Download2500 },
            { PassiveInvoiceCheckCriteriaValue.AdditionalService_Profile2500_500_AB, FiberServiceAdditionalServiceType.Download2500WhiteArea },
            { PassiveInvoiceCheckCriteriaValue.AdditionalService_Upload1000, FiberServiceAdditionalServiceType.Upload1000 },
            { PassiveInvoiceCheckCriteriaValue.AdditionalService_Profile2500_1000, FiberServiceAdditionalServiceType.Download2500Upload1000 },
        };

        private Dictionary<PassiveInvoiceCheckCriteriaValue, FiberServiceAdditionalServiceType> VoiceAdditionalServiceMap = new Dictionary<PassiveInvoiceCheckCriteriaValue, FiberServiceAdditionalServiceType>
        {
            { PassiveInvoiceCheckCriteriaValue.AdditionalService_Voip, FiberServiceAdditionalServiceType.Voice },
        };

        private readonly WorkContext workContext;
        private readonly Dictionary<PassiveInvoiceCheckCriteriaValue, PassiveInvoiceGetCheckCriteriaValue> checkCriteriaValues;

        public AdditionalServiceChecker(WorkContext workContext)
        {
            this.workContext = workContext;
            checkCriteriaValues = workContext.DeliveryReadModelInterface.PassiveInvoiceGetCheckCriteriaValues()
                .ToDictionary(k => (PassiveInvoiceCheckCriteriaValue)k.PassiveInvoiceCheckCriteriaValueId, v => v);
        }

        public ReconciliateRowResult Check(InvoiceItemContext invoiceItemContext)
        {
            List<string> additionalServicesNotFound;

            switch (invoiceItemContext.Template.PassiveInvoiceProviderId)
            {
                case PassiveInvoiceProvider.OpenFiber:
                case PassiveInvoiceProvider.Fastweb:
                    additionalServicesNotFound = GetFiberAdditionalService(invoiceItemContext);
                    break;

                case PassiveInvoiceProvider.MessageNet:
                    additionalServicesNotFound = GetVoiceAdditionalServices(invoiceItemContext);
                    break;

                default:
                    throw new PassiveInvoiceCheckCriteriaCheckerException($"Provider {invoiceItemContext.Template.PassiveInvoiceProviderId} not expected.", invoiceItemContext);
            }

            if (additionalServicesNotFound.Count > 0)
            {
                return ReconciliateRowResult.AsError(invoiceItemContext.Item.PassiveInvoiceItemId, ErrorCodes.R3_AdditionalServiceNotFound.AddArgs(string.Join(",", additionalServicesNotFound)));
            }

            return ReconciliateRowResult.AsSuccess(invoiceItemContext.Item.PassiveInvoiceItemId);
        }

        private List<string> GetFiberAdditionalService(InvoiceItemContext invoiceItemContext)
        {
            var additionalServicesToFind = invoiceItemContext.GetParameter(PassiveInvoiceCheckCriteriaParameterType.AdditionalService).Values;
            var additionalServicesNotFound = new List<string>();
            var additionalServices = workContext.DeliveryReadModelInterface.GetFiberServiceAdditionalServices(invoiceItemContext.FiberServiceId);

            foreach (var additionalService in additionalServicesToFind)
            {
                FiberServiceAdditionalServiceType additionalServiceType;
                if (FiberAdditionalServiceMap.TryGetValue(additionalService, out additionalServiceType))
                {
                    if (!additionalServices.Any(x => x.AdditionalServiceType == additionalServiceType))
                    {
                        additionalServicesNotFound.Add(checkCriteriaValues[additionalService].Name);
                    }
                }
                else if (additionalService == PassiveInvoiceCheckCriteriaValue.AdditionalService_RentModem)
                {
                    var fiberService = workContext.DeliveryReadModelInterface.GetFiberService(invoiceItemContext.FiberServiceId);
                    if (string.IsNullOrEmpty(fiberService.OFRouterId))
                    {
                        additionalServicesNotFound.Add(checkCriteriaValues[additionalService].Name);
                    }
                }
                else
                {
                    throw new PassiveInvoiceCheckCriteriaCheckerException($"AdditionalServiceType {additionalService} not expected for this Provider {invoiceItemContext.Template.PassiveInvoiceProviderId}.", invoiceItemContext);
                }
            }

            return additionalServicesNotFound;
        }

        private List<string> GetVoiceAdditionalServices(InvoiceItemContext invoiceItemContext)
        {
            var additionalServicesToFind = invoiceItemContext.GetParameter(PassiveInvoiceCheckCriteriaParameterType.AdditionalService).Values;
            var additionalServicesNotFound = new List<string>();
            var additionalServices = workContext.DeliveryReadModelInterface.GetFiberServiceAdditionalServices(invoiceItemContext.FiberServiceId);

            foreach (var additionalService in additionalServicesToFind)
            {
                FiberServiceAdditionalServiceType additionalServiceType;
                if (VoiceAdditionalServiceMap.TryGetValue(additionalService, out additionalServiceType))
                {
                    if (!additionalServices.Any(x => x.AdditionalServiceType == additionalServiceType))
                    {
                        additionalServicesNotFound.Add(checkCriteriaValues[additionalService].Name);
                    }
                }
                else
                {
                    throw new PassiveInvoiceCheckCriteriaCheckerException($"AdditionalServiceType {additionalService} not expected for this Provider {invoiceItemContext.Template.PassiveInvoiceProviderId}.", invoiceItemContext);
                }
            }

            return additionalServicesNotFound;
        }
    }
}
