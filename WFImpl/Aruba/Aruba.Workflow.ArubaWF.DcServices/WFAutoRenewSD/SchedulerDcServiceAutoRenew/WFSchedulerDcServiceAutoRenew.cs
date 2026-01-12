using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ArubaWF.DcServices.WFOrder;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.DcServices.WFAutoRenewSD
{
    public class WFSchedulerDcServiceAutoRenew : WorkflowBase<DTO.SchedulerDcServiceAutoRenewParameter, ReadModel.SchedulerDcServiceAutoRenewResult, NullWorkflowOperationValidator<DTO.SchedulerDcServiceAutoRenewParameter>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public WFSchedulerDcServiceAutoRenew(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            var operationPar = Parameter;
            steps.Add(new OPSearchAndQueueDcServiceAutoRenew(operationPar));
            steps.Add(new OPSearchAndNotifyDcServiceAutoRenew(operationPar));
            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
            if (operation is OPSearchAndNotifyDcServiceAutoRenew)
            {
                var currentStep = operation as OPSearchAndNotifyDcServiceAutoRenew;
                var resultFromPreviousStep = GetStepOperation<OPSearchAndQueueDcServiceAutoRenew>().Result;
                currentStep.Result = resultFromPreviousStep;
            }
        }
    }
}
