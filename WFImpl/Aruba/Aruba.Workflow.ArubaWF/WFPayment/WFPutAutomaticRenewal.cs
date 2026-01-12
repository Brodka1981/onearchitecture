using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.ArubaWF.WFPayment
{
    public class WFPutAutomaticRenewal : WorkflowBase<DTO.AutomaticRenewal, bool, NullWorkflowOperationValidator<DTO.AutomaticRenewal>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } } 

        public WFPutAutomaticRenewal(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            steps.Add(new OPUpdateAutomaticRenewal(Parameter));
            return steps;
        }


        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
       
        }
    }
}


