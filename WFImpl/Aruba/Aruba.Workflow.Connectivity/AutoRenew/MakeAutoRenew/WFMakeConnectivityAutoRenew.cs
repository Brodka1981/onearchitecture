using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class WFMakeConnectivityAutoRenew : WorkflowBase<DTO.MakeConnectivityAutoRenewParameter, ReadModel.MakeConnectivityAutoRenewResult, NullWorkflowOperationValidator<DTO.MakeConnectivityAutoRenewParameter>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        public WFMakeConnectivityAutoRenew(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            steps.Add(new OPPrepareConnectivityAutoRenew(Parameter));

            if (Parameter.IsProlongationOnly)
            {
                return steps;
            }

            if (Parameter.EInvoicingOrderQueueItemId.HasValue)
            {
                steps.Add(new OPProcessFiberRenewEInvoicing(new DTO.ProcessFiberRenewEInvoicingRequest()));
                return steps;
            }

            if (!Parameter.OrderIdRenew.HasValue)
            {
                steps.Add(new OPSaveOrderConnectivityFiber(new DTO.ConnectivityOrder()));
                steps.Add(new OPProcessFiberRenewEInvoicing(new DTO.ProcessFiberRenewEInvoicingRequest()));
            }

            if (Parameter.AutoPayOrder)
            {
                steps.Add(new OPPayConnectivityAutoRenew(new DTO.PayConnectivityAutoRenewParameter()));
            }

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
            if (operation is OPSaveOrderConnectivityFiber)
            {
                var currentStep = operation as OPSaveOrderConnectivityFiber;
                var prepareOrderStepResult = GetStepOperation<OPPrepareConnectivityAutoRenew>().Result;

                currentStep.Parameter.ConnectivityType = prepareOrderStepResult.ConnectivityType;
                currentStep.Parameter.ServiceId = Parameter.ServiceId;
                currentStep.Parameter.Duration = prepareOrderStepResult.Duration;
                currentStep.Parameter.CustomerId = prepareOrderStepResult.CustomerId;
                currentStep.Parameter.LoginId = prepareOrderStepResult.LoginId;
                currentStep.Parameter.ProductCode = prepareOrderStepResult.ProductCode;
                currentStep.Parameter.RouterProductCode = prepareOrderStepResult.RouterProductCode;
                currentStep.Parameter.RenewJobId = Parameter.RenewJobId;
            }
            else if (operation is OPPayConnectivityAutoRenew)
            {
                var currentStep = operation as OPPayConnectivityAutoRenew;
                var prepareOrderStepResult = GetStepOperation<OPPrepareConnectivityAutoRenew>().Result;

                currentStep.Parameter.ServiceId = Parameter.ServiceId;
                currentStep.Parameter.ConnectivityType = DTO.Enums.ConnectivityType.Fiber;
                currentStep.Parameter.CustomerId = prepareOrderStepResult.CustomerId;
                currentStep.Parameter.LoginId = prepareOrderStepResult.LoginId;
                currentStep.Parameter.NextRenewDate = Parameter.NextRenewDate;
                currentStep.Parameter.AutoPayRetryUntilDate = Parameter.AutoPayRetryUntilDate;
                currentStep.Parameter.IsRetry = Parameter.OrderIdRenew.HasValue;

                if (Parameter.OrderIdRenew.HasValue)
                {
                    currentStep.Parameter.OrderId = Parameter.OrderIdRenew.Value;
                }
                else
                {
                    var orderStepResult = GetStepOperation<OPSaveOrderConnectivityFiber>().Result;
                    currentStep.Parameter.OrderId = orderStepResult.OrderId;
                }
            }
            else if (operation is OPProcessFiberRenewEInvoicing)
            {
                var currentStep = operation as OPProcessFiberRenewEInvoicing;

                if (Parameter.EInvoicingOrderQueueItemId.HasValue)
                {
                    currentStep.Parameter.IsRetry = true;
                    currentStep.Parameter.EInvoicingOrderQueueItemId = Parameter.EInvoicingOrderQueueItemId.Value;
                    currentStep.Parameter.ServiceId = Parameter.ServiceId;
                    currentStep.Parameter.OrderId = Parameter.OrderIdRenew.Value;
                }
                else
                {
                    ReadModel.ConnectivityOrderResult orderStepResult = GetStepOperation<OPSaveOrderConnectivityFiber>().Result;

                    currentStep.Parameter.IsRetry = false;
                    currentStep.Parameter.EInvoicingOrderQueueItemId = orderStepResult.EInvoicingOrderQueueItemId;
                    currentStep.Parameter.ServiceId = Parameter.ServiceId;
                    currentStep.Parameter.OrderId = orderStepResult.OrderId;
                }
            }
        }

        public override ReadModel.MakeConnectivityAutoRenewResult GetResult()
        {
            ReadModel.ConnectivityOrderResult orderStepResult = GetStepOperation<OPSaveOrderConnectivityFiber>()?.Result;
            ReadModel.ProcessFiberRenewEInvoicingResult eInvoicingStepResult = GetStepOperation<OPProcessFiberRenewEInvoicing>()?.Result;
            ReadModel.MakeConnectivityAutoRenewResult payStepResult = GetStepOperation<OPPayConnectivityAutoRenew>()?.Result;

            return new ReadModel.MakeConnectivityAutoRenewResult
            {
                OrderId = Parameter.OrderIdRenew ?? orderStepResult?.OrderId ?? -1,
                IsAutoPayEnqueued = payStepResult?.IsAutoPayEnqueued ?? false,
                AutoPayRetryUntil = payStepResult?.AutoPayRetryUntil,
                IsEInvoicingProcessed = eInvoicingStepResult?.IsCompleted ?? false
            };
        }

        public override void ExecuteNextWorkflowAsync()
        {
            ReadModel.ProcessFiberRenewEInvoicingResult eInvoicingStepResult = GetStepOperation<OPProcessFiberRenewEInvoicing>()?.Result;

            if (IsSuccess && eInvoicingStepResult?.IsCompleted != false)
            {
                SetRenewJobProcessingSuccess();
            }
        }

        private void SetRenewJobProcessingSuccess()
        {
            try
            {
                var deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
                deliveryModelInterface.SetFiberServiceRenewJobSuccess(Parameter.RenewJobId, isSuccess: true);
            }
            catch
            {
                // this flag is just for info purposes, so do nothing
            }
        }
    }
}
