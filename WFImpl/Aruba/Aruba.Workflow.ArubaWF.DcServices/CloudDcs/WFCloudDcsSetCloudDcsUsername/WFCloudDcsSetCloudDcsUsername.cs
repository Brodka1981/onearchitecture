using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;


namespace Aruba.Workflow.ArubaWF.DcServices.CloudDcs
{
    public class WFCloudDcsSetCloudDcsUsername : WorkflowBase<DTO.CloudDcsSetCloudDcsUsernameParameter, bool, NullWorkflowOperationValidator<DTO.CloudDcsSetCloudDcsUsernameParameter>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public WFCloudDcsSetCloudDcsUsername(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {

            var steps = new ObservableCollection<IOperationBase>();
            var operationPar = Parameter;
            steps.Add(new OPCloudDcsSetCloudDcsUsername(operationPar));
            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {

        }
    }
}
