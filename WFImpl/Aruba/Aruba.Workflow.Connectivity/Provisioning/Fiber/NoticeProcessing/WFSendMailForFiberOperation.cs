using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class WFSendMailForFiberOperation : WorkflowBase<DTO.SendMailForFiberOperationInfo, ReadModel.SendMailForFiberOperationResult, NullWorkflowOperationValidator<DTO.SendMailForFiberOperationInfo>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public WFSendMailForFiberOperation(MessageBrokerSystem.Entities.MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            DTO.SendMailForFiberOperationInfo operationParameter = Parameter;

            steps.Add(new OPSendMailForFiberOperation(operationParameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}