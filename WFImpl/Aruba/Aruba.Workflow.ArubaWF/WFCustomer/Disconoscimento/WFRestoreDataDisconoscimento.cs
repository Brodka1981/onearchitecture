using Aruba.Business.DTO;
using Aruba.Business.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;

namespace Aruba.Workflow.ArubaWF.WFCustomer
{
    public class WFRestoreDataDisconoscimento : WorkflowBase<RestoreDataDisconoscimentoRequest, RestoreDataDisconoscimentoResponse, NullWorkflowOperationValidator<RestoreDataDisconoscimentoRequest>>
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

        public WFRestoreDataDisconoscimento(MessageBrokerRequest request) : base(request) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            steps.Add(new OPRestoreDataDisconoscimento(Parameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
            
        }
    }
}
