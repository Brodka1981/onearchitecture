using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class WFChangeFiberActivationAppointmentDate : WorkflowBase<DTO.ChangeFiberActivationAppointmentDateRequest, ReadModel.FiberProvisioningOperationResult, WFChangeFiberActivationAppointmentDateValidator>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        public WFChangeFiberActivationAppointmentDate(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            DTO.ChangeFiberActivationAppointmentDateRequest operationParameter = Parameter;

            steps.Add(new OPChangeFiberActivationAppointmentDate(operationParameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}