using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.ArubaWF.WFCustomer
{
    public class WFDeleteUserServiceNote : WorkflowBase<DTO.DeleteUserServiceNoteRequest, bool, NullWorkflowOperationValidator<DTO.DeleteUserServiceNoteRequest>>
    {
        public WFDeleteUserServiceNote(MessageBrokerRequest message) : base(message) { }

        public override bool CanReverse => false;

        public override bool CanRetry => false;

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            var operationPar = Parameter;
            steps.Add(new OPDeleteUserServiceNote(operationPar));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {

        }
    }
}
