using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using Aruba.Workflow.Connectivity.EndContractCommunication.Operations;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity.EndContractCommunication
{
    public class WFUpdateContractEndDate : WorkflowBase<DTO.EndContractCommunicationUpdateContractEndDateParameters, ReadModel.EndContractCommunicationUpdateContractEndDateResponse, NullWorkflowOperationValidator<DTO.EndContractCommunicationUpdateContractEndDateParameters>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        public WFUpdateContractEndDate(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            return new ObservableCollection<IOperationBase>
            {
                new OPUpdateContractEndDate(Parameter)
            };
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}
