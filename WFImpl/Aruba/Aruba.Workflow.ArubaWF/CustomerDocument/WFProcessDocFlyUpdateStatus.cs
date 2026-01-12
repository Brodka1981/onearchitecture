using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.CustomerDocument
{
    public class WFProcessDocFlyUpdateStatus : WorkflowBase<DTO.DocFlyStatusUpdateRequest, ReadModel.DocFlyNoticeProcessingResult, NullWorkflowOperationValidator<DTO.DocFlyStatusUpdateRequest>>
    {
        public override bool CanRetry { get { return true; } }
        public override bool CanReverse { get { return true; } }

        public WFProcessDocFlyUpdateStatus(MessageBrokerRequest request) : base(request)
        {
        }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            steps.Add(new OPProcessDocFlyUpdateStatus(Parameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}