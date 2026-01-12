using Aruba.Business.DTO;
using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.CustomerDocument
{
    public class WFProcessDocumentRemoval : WorkflowBase<ProcessDocumentRemovalRequest, ReadModel.ProcessDocumentRemovalResult, NullWorkflowOperationValidator<ProcessDocumentRemovalRequest>>
    {
        public override bool CanRetry { get { return true; } }
        public override bool CanReverse { get { return true; } }

        public WFProcessDocumentRemoval(MessageBrokerRequest request) : base(request)
        {
        }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            steps.Add(new OPProcessDocumentRemoval(Parameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}