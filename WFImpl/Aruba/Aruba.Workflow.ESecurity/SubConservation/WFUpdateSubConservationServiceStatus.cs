using Aruba.Business.DTO.ESecurity;
using Aruba.Business.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;

namespace Aruba.Workflow.ESecurity.SubConservation
{
    public class WFUpdateSubConservationServiceStatus : WorkflowBase<UpdateSubConservationServiceStatusRequest, ManageSubConservationServices, NullWorkflowOperationValidator<UpdateSubConservationServiceStatusRequest>>
    {
        public override bool CanReverse => false;

        public override bool CanRetry => false;

        public WFUpdateSubConservationServiceStatus(MessageBrokerRequest message) : base(message) { }
        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            return new ObservableCollection<IOperationBase>
            {
                new OPUpdateSubConservationServiceStatus(Parameter)
            };
        }
    }
}
