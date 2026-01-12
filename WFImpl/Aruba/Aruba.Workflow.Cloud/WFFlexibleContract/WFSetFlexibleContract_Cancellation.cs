using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using RM = Aruba.Business.ReadModel;
using OP = Aruba.Workflow.Cloud.SetFlexibleContractOperations;

namespace Aruba.Workflow.Cloud
{
    public class WFSetFlexibleContract_Cancellation :
        WorkflowBase<DTO.SetFlexibleContractRequest, RM.SetFlexibleContractResult, NullWorkflowOperationValidator<DTO.SetFlexibleContractRequest>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public WFSetFlexibleContract_Cancellation(MessageBrokerRequest message) : base(message)
        { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            return new ObservableCollection<IOperationBase>()
            {
                new OP.OP01_Cancellation_FlexibleContractCancellation(Parameter)
            };
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}