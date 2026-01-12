using Aruba.Business.DTO;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Workflow.Office365.Management
{
    public class WFCreateOffice365Dns : WorkflowBase<CreateOffice365DnsRequest, bool, WFCreateOffice365DnsValidator>
    {
        public override bool CanReverse
        {
            get { return false; }
        }

        public override bool CanRetry
        {
            get { return true; }
        }

        public WFCreateOffice365Dns(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            
            var operationPar = Parameter;

            steps.Add(new OPCreateOffice365Dns(this.Parameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }

        public override void ExecuteNextWorkflowAsync()
        {
        }
    }
}
