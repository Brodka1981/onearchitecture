using System.Collections.ObjectModel;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.Cloud
{
    public class WFAbuseCloudPostSupportRequestAsync : WorkflowBase<DTO.AbuseCloud, DTO.OPAbuseCloudPostSupportRequestResult, NullWorkflowOperationValidator<DTO.AbuseCloud>>
    {
        public WFAbuseCloudPostSupportRequestAsync(MessageBrokerRequest message) : base(message)
        {
        }

        public override bool CanReverse => false;

        public override bool CanRetry => true;

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            var operationPar = Parameter;
            steps.Add(new OPAbuseCloudPostSupportRequest(operationPar));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}
