using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Workflow.Cloud
{
    public class WFCloudPleskAutomationController : WorkflowBase<int, int, NullWorkflowOperationValidator<int>>
    {
        public override bool CanReverse => false;

        public override bool CanRetry => true;

        public WFCloudPleskAutomationController(MessageBrokerRequest message) : base(message)
        {

        }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            steps.Add(new OPCloudPleskAutomationController(Parameter));
            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
            
        }
    }
}
