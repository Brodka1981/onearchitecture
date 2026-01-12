using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ArubaWF.WFPayment;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.DcServices.WFAutoRenewSD
{
    public class WFSetDcServiceAutoRenew : WorkflowBase<DTO.SetDcServiceAutoRenewParameter, ReadModel.SetDcServiceAutoRenewResult, NullWorkflowOperationValidator<DTO.SetDcServiceAutoRenewParameter>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public WFSetDcServiceAutoRenew(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();            
            var operationPar = Parameter;
            steps.Add(new OPSetDcServiceAutoRenew(operationPar));
            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {

        }

    }
}
