using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class WFProcessFiberDocumentUploadReminders : WorkflowBase<DTO.ProcessFiberDocumentUploadRemindersParameter, ReadModel.ProcessFiberDocumentUploadRemindersResult, NullWorkflowOperationValidator<DTO.ProcessFiberDocumentUploadRemindersParameter>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public WFProcessFiberDocumentUploadReminders(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            DTO.ProcessFiberDocumentUploadRemindersParameter operationParameter = Parameter;

            steps.Add(new OPProcessFiberDocumentUploadReminders(operationParameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}