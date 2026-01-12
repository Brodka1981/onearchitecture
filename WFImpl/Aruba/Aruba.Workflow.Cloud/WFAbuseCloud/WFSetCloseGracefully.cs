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
    public class WFSetCloseGracefully : WorkflowBase<DTO.AbuseCloud, int, NullWorkflowOperationValidator<DTO.AbuseCloud>>
    {
        public WFSetCloseGracefully(MessageBrokerRequest message) : base(message)
        {
        }

        public override bool CanReverse => false;

        public override bool CanRetry => false;

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            var operationPar = Parameter;
            steps.Add(new OPSetCloseGracefully(operationPar));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
            
        }

        public override void ExecuteNextWorkflowAsync()
        {
            var parameter = new DTO.AbuseCloseSupportRequest()
            {
                AbuseId = this.Parameter.IDSegnalazione.Value,
                AskmeTicketID = this.Parameter.AskmeTicketID.Value,
                EsitoChiusuraRichiesta = false,
                EsitoInvioEmail = false
            };
            base.ExecuteWorkflowAsync("Aruba.Workflow.Cloud", "Aruba.Workflow.Cloud.WFAbuseCloseSupportRequestAsync", parameter);
        }
    }
}
