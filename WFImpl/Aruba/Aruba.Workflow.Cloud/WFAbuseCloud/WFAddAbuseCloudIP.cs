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
    public class WFAddAbuseCloudIP : WorkflowBase<DTO.AbuseIPAddress, bool, NullWorkflowOperationValidator<DTO.AbuseIPAddress>>
    {
        public WFAddAbuseCloudIP(MessageBrokerRequest message) : base(message)
        {
        }

        public override bool CanReverse => false;

        public override bool CanRetry => false;

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            var operationPar = Parameter;
            steps.Add(new OPAddAbuseCloudIP(operationPar));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
            
        }
    }
}
