using Aruba.Business.DTO;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Workflow.Office365.Schedulers
{
    public class  WFSendAuthorizationOffice365Email : WorkflowBase<SendAuthorizationOffice365EmailInfo, bool, NullWorkflowOperationValidator<SendAuthorizationOffice365EmailInfo>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public WFSendAuthorizationOffice365Email(MessageBrokerRequest message) : base(message) { }
        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            steps.Add(new OPSendAuthorizationOffice365Email(this.Parameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}
