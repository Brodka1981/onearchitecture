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
    public class WFAbuseCloseSupportRequestAsync : WorkflowBase<DTO.AbuseCloseSupportRequest, DTO.OPAbuseCloseSupportRequestResult, NullWorkflowOperationValidator<DTO.AbuseCloseSupportRequest>>
    {
        public WFAbuseCloseSupportRequestAsync(MessageBrokerRequest message) : base(message)
        {

        }

        public override bool CanReverse => false;

        public override bool CanRetry => true;

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            var operationPar = Parameter;
            steps.Add(new OPAbuseCloseSupportRequest(operationPar));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {

        }
    }
}
