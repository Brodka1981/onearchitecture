using Aruba.Business.DTO;
using Aruba.Business.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;

namespace Aruba.Workflow.Office365.Management
{
    public class WFCreateOffice365ServiceNote : WorkflowBase<CreateOffice365Note, CreateOffice365NoteResult, WFCreateOffice365ServiceNoteValidator>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public WFCreateOffice365ServiceNote(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            
            steps.Add(new OPCreateOffice365Note(this.Parameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}
