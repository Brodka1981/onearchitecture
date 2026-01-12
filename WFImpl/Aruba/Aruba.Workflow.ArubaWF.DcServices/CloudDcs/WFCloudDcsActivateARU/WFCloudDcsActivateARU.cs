using Aruba.Business.DTO;
using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;


namespace Aruba.Workflow.ArubaWF.DcServices.CloudDcs
{
    public class WFCloudDcsActivateARU : WorkflowBase<DTO.CloudDcsActivateARU, CloudDcsActivationResult, NullWorkflowOperationValidator<DTO.CloudDcsActivateARU>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public WFCloudDcsActivateARU(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {

            var steps = new ObservableCollection<IOperationBase>();
            var operationPar = Parameter;
            steps.Add(new OPCloudDcsActivateARU(operationPar));
            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {

        }
    }
}
