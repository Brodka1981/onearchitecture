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
    public class WFAbuseCloudPostAskmeCommentAsync : WorkflowBase<DTO.AskmeCommentPostDTO, bool, NullWorkflowOperationValidator<DTO.AskmeCommentPostDTO>>
    {
        public WFAbuseCloudPostAskmeCommentAsync(MessageBrokerRequest message) : base(message)
        {
        }

        public override bool CanReverse => false;

        public override bool CanRetry => true;

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            var operationPar = Parameter;
            steps.Add(new OPAbuseCloudPostAskmeComment(new DTO.AbuseAskmeTicketInsertComment()
            {
                AbuseCloud = new DTO.AbuseCloud { IDSegnalazione = operationPar.IDSegnalazione },
                AskmeTicketComment = operationPar.Text,
                AskmeTicketId = operationPar.AskmeTicketId
            }));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {

        }
    }
}
