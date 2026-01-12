using Aruba.Business.ReadModel.Enums;
using Aruba.Workflow.Connectivity.PassiveInvoice.CheckCriterias.Models;
using System.Linq;

namespace Aruba.Workflow.Connectivity.PassiveInvoice.CheckCriterias.Checkers
{
    internal static class CheckerHelpers
    {
        public static int? GetFiberServiceId(WorkContext workContext, InvoiceItemContext invoiceItemContext)
        {
            switch (invoiceItemContext.Template.PassiveInvoiceProviderId)
            {
                case PassiveInvoiceProvider.OpenFiber:
                    return workContext.DeliveryReadModelInterface.GetFiberServices(ofResourceId: invoiceItemContext.Item.ResourceId)
                        .FirstOrDefault()
                        ?.ServiceId;

                case PassiveInvoiceProvider.Fastweb:
                    return workContext.DeliveryReadModelInterface.GetFiberServices(fwE2eId: invoiceItemContext.Item.ResourceId)
                        .FirstOrDefault()
                        ?.ServiceId;

                case PassiveInvoiceProvider.MessageNet:
                    return workContext.DeliveryReadModelInterface.GetFiberServiceVoices(assignedPhoneNumber: invoiceItemContext.Item.ResourceId)
                        .FirstOrDefault()
                        ?.FiberServiceId;

                default:
                    throw new PassiveInvoiceCheckCriteriaCheckerException($"Provider {invoiceItemContext.Template.PassiveInvoiceProviderId} not expected.", invoiceItemContext);
            }
        }
    }
}
