using System.Collections.ObjectModel;
using Aruba.Business.DTO.ESecurity;
using Aruba.MessageBrokerSystem.Entities;

namespace Aruba.Workflow.ESecurity.Spid
{
    public class WFInsertSpidShipmentPI : WorkflowBase<SpidShipmentPIRequest, SpidShipmentPIResponse,  NullWorkflowOperationValidator<SpidShipmentPIRequest>>
    {
        public override bool CanReverse { get { return false; } }

        public override bool CanRetry { get { return false; } }

        public WFInsertSpidShipmentPI(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            // Create list of steps
            ObservableCollection<IOperationBase> listStep = new ObservableCollection<IOperationBase>();

            // Create first step
            OPInsertSpidShipmentServicesPI firstStep = new OPInsertSpidShipmentServicesPI(Parameter);

            // Add step to list
            listStep.Add(firstStep);

            return listStep;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        { }
    }
}
