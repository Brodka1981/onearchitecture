using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;


namespace Aruba.Workflow.ArubaWF.DcServices.MyDatacenter
{
    public class WFSchedulerMyDatacenterAutoRenew : WorkflowBase<DTO.SchedulerMyDatacenterAutoRenewParameter, ReadModel.SchedulerMyDatacenterAutoRenewResult, NullWorkflowOperationValidator<DTO.SchedulerMyDatacenterAutoRenewParameter>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public WFSchedulerMyDatacenterAutoRenew(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            var operationPar = Parameter;
            steps.Add(new OPSearchAndQueueMyDatacenterAutoRenew(operationPar));
            steps.Add(new OPSearchAndNotifyMyDatacenterAutoRenew(operationPar));
            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
            if (operation is OPSearchAndNotifyMyDatacenterAutoRenew)
            {
                var currentStep = operation as OPSearchAndNotifyMyDatacenterAutoRenew;
                var resultFromPreviousStep = GetStepOperation<OPSearchAndQueueMyDatacenterAutoRenew>().Result;
                currentStep.Result = resultFromPreviousStep;
            }
        }
    }
}
