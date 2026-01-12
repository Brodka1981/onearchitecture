using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class OPPrepareConnectivityAutoRenew : OperationBase<DTO.MakeConnectivityAutoRenewParameter, DTO.ConnectivityOrder, NullWorkflowOperationValidator<DTO.MakeConnectivityAutoRenewParameter>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        public OPPrepareConnectivityAutoRenew(DTO.MakeConnectivityAutoRenewParameter parameter) : base(parameter) { }

        public override void Run()
        {
            var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            var deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);

            bool canProcess = deliveryModelInterface.SetFiberServiceRenewJobStarted(Parameter.RenewJobId, ParentWorkflow.Message?.MessageId, DateTime.UtcNow);
            if (!canProcess)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_AUTORENEW_JOBNOTVALID);
            }

            ReadModel.FiberService fiberService = deliveryReadModelInterface.GetFiberService(Parameter.ServiceId);
            if (fiberService == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_AUTORENEW_SERVICE_NOTFOUND.AddPar(DTO.Enums.ConnectivityType.Fiber, Parameter.ServiceId));
            }

            DateTime currentExpirationDate = fiberService.ExpiresOnUtc.Value.Date;

            bool isJobValid = (Parameter.IsProlongationOnly || Parameter.OrderIdRenew == fiberService.PendingRenewOrderId) && currentExpirationDate <= DateTime.Today
                || Parameter.EInvoicingOrderQueueItemId.HasValue;

            if (!isJobValid)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_AUTORENEW_JOBNOTVALID);
            }

            deliveryModelInterface.SetFiberServiceRenewJobType(Parameter.RenewJobId, GetRenewJobType());
            if (Parameter.OrderIdRenew.HasValue)
            {
                deliveryModelInterface.SetFiberServiceRenewJobOrderId(Parameter.RenewJobId, Parameter.OrderIdRenew);
            }

            if (Parameter.IsProlongationOnly)
            {
                DateTime newExpirationDate = currentExpirationDate.AddMonths(fiberService.Duration).Date;

                deliveryModelInterface.SetServiceExpirationDate(fiberService.ServiceID, newExpirationDate);
            }

            Result = new DTO.ConnectivityOrder
            {
                ConnectivityType = DTO.Enums.ConnectivityType.Fiber,
                ServiceId = Parameter.ServiceId,
                ProductCode = fiberService.FiberServiceTypeCode,
                RouterProductCode = fiberService.RouterTypeCode,
                Duration = fiberService.Duration,
                CustomerId = fiberService.CustomerID,
                LoginId = fiberService.LoginID
            };
        }

        private string GetRenewJobType()
        {
            if (Parameter.IsProlongationOnly)
                return "PROLONGATION_ONLY";

            if (Parameter.EInvoicingOrderQueueItemId.HasValue)
                return "EINVOICING_RETRY";

            if (!Parameter.OrderIdRenew.HasValue && Parameter.AutoPayOrder)
                return "ORDER_WITH_AUTOPAY";

            if (!Parameter.OrderIdRenew.HasValue && !Parameter.AutoPayOrder)
                return "ORDER_WITHOUT_AUTOPAY";

            if (Parameter.OrderIdRenew.HasValue && Parameter.AutoPayOrder)
                return "AUTOPAY_RETRY";

            return "UNKNOWN";
        }

        public override void Reverse()
        {
        }
    }
}
