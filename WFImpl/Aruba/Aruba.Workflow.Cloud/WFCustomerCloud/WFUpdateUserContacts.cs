using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.Cloud
{
    public class WFUpdateUserContacts : WorkflowBase<DTO.CloudUserContacts, bool, NullWorkflowOperationValidator<DTO.CloudUserContacts>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public WFUpdateUserContacts(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            var operationPar = Parameter;
            steps.Add(new OPUpdateUserContacts(operationPar));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {

        }
    }
}
