using Aruba.Business.DTO;
using Aruba.Business.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Office365.Schedulers
{
    public class WFProcessQuadratureOffice365 : WorkflowBase<ProcessQuadraturaOffice365Request, ProcessQuadraturaOffice365Result, NullWorkflowOperationValidator<ProcessQuadraturaOffice365Request>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public WFProcessQuadratureOffice365(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            steps.Add(new OProcessQuadratureOffice365(this.Parameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        { }
    }
}
