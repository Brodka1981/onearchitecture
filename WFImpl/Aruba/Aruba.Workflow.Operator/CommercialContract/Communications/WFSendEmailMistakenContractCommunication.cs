using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
namespace Aruba.Workflow.Operator
{
    public class WFSendEmailMistakenContractCommunication : WorkflowBase<DTO.WFSendEmailMistakenContractCommunication_Request, ReadModel.WFSendEmailMistakenContractCommunication_Response, NullWorkflowOperationValidator<DTO.WFSendEmailMistakenContractCommunication_Request>>
    {
        public override bool CanReverse { get { return true; } }

        public override bool CanRetry { get { return true; } }

        public WFSendEmailMistakenContractCommunication(MessageBrokerRequest message) : base(message)
        {
        }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            steps.Add(new OPSendEmailMistakenContractCommunication(Parameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}