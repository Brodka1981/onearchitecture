using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;


namespace Aruba.Workflow.ArubaWF.DcServices.MyDatacenter
{

    public class WFMyDatacenterRemoveServerPasswords : WorkflowBase<DTO.MyDatacenterRemoveServerPasswordsParameters, bool, NullWorkflowOperationValidator<DTO.MyDatacenterRemoveServerPasswordsParameters>>
    {
        public override bool CanReverse
        {
            get { return true; }
        }

        public override bool CanRetry
        {
            get { return true; }
        }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            var operationPar = Parameter;
            steps.Add(new OPMyDatacenterRemoveServerPasswords(operationPar));
            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }

        public WFMyDatacenterRemoveServerPasswords(MessageBrokerRequest message) : base(message) { }

    }
}
