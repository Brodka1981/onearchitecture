using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Workflow.ArubaWF.WFMonitor
{
    public class WFPing : WorkflowBase<string, bool, NullWorkflowOperationValidator<string>>
    {

        public override bool CanReverse
        {
            get { return false; }
        }

        public override bool CanRetry
        {
            get { return false; }
        }

        public WFPing(MessageBrokerRequest message) : base(message) { }

        public override System.Collections.ObjectModel.ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            var operationPar = Parameter;
            steps.Add(new OPPing(operationPar));

            return steps;

        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
            

        }
    }
}
