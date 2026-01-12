using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.Cloud
{
    public class WFInsertAbuseCloud : WorkflowBase<DTO.AbuseCloud, int, NullWorkflowOperationValidator<DTO.AbuseCloud>>
    {
        public override bool CanReverse => false;
        public override bool CanRetry => false;

        public WFInsertAbuseCloud(MessageBrokerRequest message) : base(message)
        {

        }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            var operationPar = Parameter;
            steps.Add(new OPInsertAbuseCloud(operationPar));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
            
        }
    }
}
