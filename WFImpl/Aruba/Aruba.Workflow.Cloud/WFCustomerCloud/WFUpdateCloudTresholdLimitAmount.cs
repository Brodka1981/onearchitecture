using Aruba.Business.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.Cloud
{
    public class WFUpdateCloudTresholdLimitAmount : WorkflowBase<DTO.CloudTresholdLimitAmount, bool, NullWorkflowOperationValidator<DTO.CloudTresholdLimitAmount>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public WFUpdateCloudTresholdLimitAmount(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            var operationPar = Parameter;
            steps.Add(new OPUpdateCloudTresholdLimitAmount(operationPar));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {

        }
    }
}
