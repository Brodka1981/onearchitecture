using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;


namespace Aruba.Workflow.Connectivity
{
    public class WFProcessRadiusProvisioningForStopGo : WorkflowBase<DTO.RadiusProvisioningStopGoParameter, ReadModel.RadiusProvisioningStopGoResult, NullWorkflowOperationValidator<DTO.RadiusProvisioningStopGoParameter>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public WFProcessRadiusProvisioningForStopGo(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            steps.Add(new OPProcessRadiusProvisioningForStopGo(Parameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }


    }
}
