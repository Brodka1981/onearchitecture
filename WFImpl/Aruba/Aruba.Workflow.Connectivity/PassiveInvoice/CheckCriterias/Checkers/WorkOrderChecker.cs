using Aruba.Workflow.Connectivity.PassiveInvoice.CheckCriterias.Models;
using Aruba.Workflow.Connectivity.PassiveInvoice.Etl.Models;
using System.Linq;
using DTOEnums = Aruba.Business.DTO.Enums;
using ReadModelEnums = Aruba.Business.ReadModel.Enums;

namespace Aruba.Workflow.Connectivity.PassiveInvoice.CheckCriterias.Checkers
{
    public class WorkOrderChecker : ICheckCriteriaChecker
    {
        private readonly WorkContext workContext;

        public WorkOrderChecker(WorkContext workContext)
        {
            this.workContext = workContext;
        }

        public ReconciliateRowResult Check(InvoiceItemContext invoiceItemContext)
        {
            var workOrderTypeParameter = invoiceItemContext.GetParameter(ReadModelEnums.PassiveInvoiceCheckCriteriaParameterType.Typology);
            var value = workOrderTypeParameter.Values.First();

            return CheckWorkOrder(invoiceItemContext, value);
        }

        private ReconciliateRowResult CheckWorkOrder(InvoiceItemContext invoiceItemContext, ReadModelEnums.PassiveInvoiceCheckCriteriaValue checkCriteriaValue)
        {
            var expectedWorkOrderType = default(DTOEnums.FiberServiceWorkOrderType?);
            var expectedWorkOrderStatus = default(ReadModelEnums.FiberServiceWorkOrderStatus?);

            switch (invoiceItemContext.Template.PassiveInvoiceProviderId)
            {
                case ReadModelEnums.PassiveInvoiceProvider.OpenFiber:
                    if (checkCriteriaValue == ReadModelEnums.PassiveInvoiceCheckCriteriaValue.Provisioning_MigrationKit)
                    {
                        expectedWorkOrderType = DTOEnums.FiberServiceWorkOrderType.MigrationKit;
                        expectedWorkOrderStatus = ReadModelEnums.FiberServiceWorkOrderStatus.MigrationKitCompleted;
                    }
                    else if (checkCriteriaValue == ReadModelEnums.PassiveInvoiceCheckCriteriaValue.Provisioning_Deactivating)
                    {
                        expectedWorkOrderType = DTOEnums.FiberServiceWorkOrderType.Deactivation;
                        expectedWorkOrderStatus = ReadModelEnums.FiberServiceWorkOrderStatus.DeactivationCompleted;
                    }
                    break;

                case ReadModelEnums.PassiveInvoiceProvider.Fastweb:
                    if (checkCriteriaValue == ReadModelEnums.PassiveInvoiceCheckCriteriaValue.Provisioning_Deactivating)
                    {
                        expectedWorkOrderType = DTOEnums.FiberServiceWorkOrderType.Deactivation;
                        expectedWorkOrderStatus = ReadModelEnums.FiberServiceWorkOrderStatus.DeactivationCompleted;
                    }
                    break;

                case ReadModelEnums.PassiveInvoiceProvider.MessageNet:
                    if (checkCriteriaValue == ReadModelEnums.PassiveInvoiceCheckCriteriaValue.Provisioning_Deactivating)
                    {
                        expectedWorkOrderType = DTOEnums.FiberServiceWorkOrderType.VoiceDeactivation;
                        expectedWorkOrderStatus = ReadModelEnums.FiberServiceWorkOrderStatus.VoiceDeactivationCompleted;
                    }
                    break;
            }

            if (!expectedWorkOrderType.HasValue || !expectedWorkOrderStatus.HasValue)
            {
                throw new PassiveInvoiceCheckCriteriaCheckerException($"WorkOrderType {checkCriteriaValue} not expected for this Provider {invoiceItemContext.Template.PassiveInvoiceProviderId}.", invoiceItemContext);
            }

            return GetWorkOrder(invoiceItemContext, expectedWorkOrderType.Value, expectedWorkOrderStatus.Value);
        }

        private ReconciliateRowResult GetWorkOrder(InvoiceItemContext invoiceItemContext, DTOEnums.FiberServiceWorkOrderType workOrderType, ReadModelEnums.FiberServiceWorkOrderStatus workOrderStatus)
        {
            var workOrders = workContext.DeliveryReadModelInterface.GetFiberServiceWorkOrders(invoiceItemContext.FiberServiceId, workOrderType).WorkOrders;
            if (!workOrders.Any())
            {
                return ReconciliateRowResult.AsError(invoiceItemContext.Item.PassiveInvoiceItemId, ErrorCodes.R3_WorkOrderNotCorrectType.AddArgs(workOrderType));
            }

            var expectedWorkOrder = workOrders.FirstOrDefault(wo => wo.Status == workOrderStatus);
            if (expectedWorkOrder == null)
            {
                return ReconciliateRowResult.AsError(invoiceItemContext.Item.PassiveInvoiceItemId, ErrorCodes.R3_WorkOrderNotCorrectStatus.AddArgs(workOrderStatus));
            }

            return ReconciliateRowResult.AsSuccess(invoiceItemContext.Item.PassiveInvoiceItemId);
        }
    }
}
