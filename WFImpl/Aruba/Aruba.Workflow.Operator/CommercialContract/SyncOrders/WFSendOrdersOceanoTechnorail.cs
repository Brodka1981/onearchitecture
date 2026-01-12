using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Operator
{
    public class WFSendOrdersOceanoTechnorail : WorkflowBase<DTO.WFSendOrdersOceanoTechnorail_Request, ReadModel.WFSendOrdersOceanoTechnorail_Response, NullWorkflowOperationValidator<DTO.WFSendOrdersOceanoTechnorail_Request>>
    {
        public override bool CanReverse { get { return true; } }

        public override bool CanRetry { get { return true; } }

        public WFSendOrdersOceanoTechnorail(MessageBrokerRequest message) : base(message)
        {
        }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            steps.Add(new OPSendOrdersOceanoTechnorail(Parameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}