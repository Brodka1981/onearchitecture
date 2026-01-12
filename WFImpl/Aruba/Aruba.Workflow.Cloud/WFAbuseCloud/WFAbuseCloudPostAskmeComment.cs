using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.Cloud
{
    public class WFAbuseCloudPostAskmeComment : WorkflowBase<DTO.AskmeCommentPostDTO, bool, NullWorkflowOperationValidator<DTO.AskmeCommentPostDTO>>
    {
        public WFAbuseCloudPostAskmeComment(MessageBrokerRequest message) : base(message)
        {

        }

        public override bool CanReverse => false;

        public override bool CanRetry => false;

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {

        }

        public override void ExecuteNextWorkflowAsync()
        {
            ExecuteWorkflowAsync("Aruba.Workflow.Cloud",
                "Aruba.Workflow.Cloud.WFAbuseCloudPostAskmeCommentAsync",
                this.Parameter);
        }
    }
}
