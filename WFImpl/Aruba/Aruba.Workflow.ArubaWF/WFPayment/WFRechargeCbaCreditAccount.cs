using System.Linq;
using System.Collections.ObjectModel;
using Aruba.Business.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ArubaWF.WFNotification;
using DTO = Aruba.Business.DTO;
using Aruba.Business.DTO;
using System.Collections.Generic;

namespace Aruba.Workflow.ArubaWF.WFPayment
{
    public class WFRechargeCbaCreditAccount : WorkflowBase<DTO.CreditRecharge, bool, NullWorkflowOperationValidator<DTO.CreditRecharge>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } } 

        public WFRechargeCbaCreditAccount(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            steps.Add(new OPRechargeCbaCreditAccount(Parameter));
            return steps;
        }


        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
       
        }
    }
}


