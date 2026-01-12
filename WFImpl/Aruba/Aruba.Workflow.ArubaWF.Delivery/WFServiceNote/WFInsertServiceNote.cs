using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.Delivery.WFServiceNote
{
    public class WFInsertServiceNote : WorkflowBase<DTO.DeliveryServiceNote, ReadModel.DeliveryServiceInsertResult, NullWorkflowOperationValidator<DTO.DeliveryServiceNote>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public WFInsertServiceNote(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            steps.Add(new OPInsertServiceNote(Parameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}