using Aruba.Business.DTO;
using Aruba.Business.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;

namespace Aruba.Workflow.ArubaWF.WFCustomer
{
    public class WFProcessDisconoscimentoQueue : WorkflowBase<ProcessDisconoscimentoQueueRequest, ProcessDisconoscimentoQueueResponse, NullWorkflowOperationValidator<ProcessDisconoscimentoQueueRequest>>
    {
        public override bool CanRetry
        {
            get
            {
                return true;
            }
        }

        public override bool CanReverse
        {
            get
            {
                return true;
            }
        }

        public WFProcessDisconoscimentoQueue(MessageBrokerRequest request) : base(request) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            steps.Add(new OPProcessDisconoscimentoQueue(Parameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
            
        }
    }
}
