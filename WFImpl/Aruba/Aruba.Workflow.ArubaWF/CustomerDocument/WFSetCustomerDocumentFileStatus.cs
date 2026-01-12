using Aruba.Business.DTO;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Workflow.ArubaWF.CustomerDocument
{
    public class WFSetCustomerDocumentFileStatus : WorkflowBase<SetCustomerDocumentFileStatus, bool, WFSetCustomerDocumentFileStatusValidator>
    {
        public override bool CanRetry { get { return true; } }
        public override bool CanReverse { get { return true; } }

        public WFSetCustomerDocumentFileStatus(MessageBrokerRequest request) : base(request)
        {
        }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            steps.Add(new OPSetCustomerDocumentFileStatus(Parameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}
