using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.ArubaWF.WFCustomer
{
    public class WFCreateUserServiceNote : WorkflowBase<DTO.CreateUserServiceNoteRequest, int, NullWorkflowOperationValidator<DTO.CreateUserServiceNoteRequest>>
    {
        public WFCreateUserServiceNote(MessageBrokerRequest message) : base(message) { }

        public override bool CanReverse => false;

        public override bool CanRetry => false;

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            var operationPar = Parameter;
            steps.Add(new OPCreateUserServiceNote(operationPar));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {

        }
    }
}
