using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
namespace Aruba.Workflow.Operator
{
    public class WFFixGatewayEdgeCommercialContract : WorkflowBase<DTO.WFFixGatewayEdgeCommercialContract_Request, ReadModel.WFFixGatewayEdgeCommercialContract_Response, NullWorkflowOperationValidator<DTO.WFFixGatewayEdgeCommercialContract_Request>>
    {
        public override bool CanReverse { get { return true; } }

        public override bool CanRetry { get { return true; } }

        public WFFixGatewayEdgeCommercialContract(MessageBrokerRequest message) : base(message)
        {
        }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            steps.Add(new OPFixGatewayEdgeCommercialContract(Parameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}