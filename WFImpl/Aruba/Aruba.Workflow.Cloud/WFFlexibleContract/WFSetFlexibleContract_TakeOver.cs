using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using RM = Aruba.Business.ReadModel;
using OP = Aruba.Workflow.Cloud.SetFlexibleContractOperations;
using Aruba.Business.ReadModel;

namespace Aruba.Workflow.Cloud
{
    public class WFSetFlexibleContract_TakeOver :
        WorkflowBase<DTO.SetFlexibleContractRequest, RM.SetFlexibleContractResult, NullWorkflowOperationValidator<DTO.SetFlexibleContractRequest>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public WFSetFlexibleContract_TakeOver(MessageBrokerRequest message) : base(message)
        { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            return new ObservableCollection<IOperationBase>()
            {
                new OP.OP01_TakeOver_FlexibleContractTakeOver(Parameter),
                new OP.OP02_TakeOver_FlexibleContractTakeOver(Parameter)
            };
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }

        public override SetFlexibleContractResult GetResult()
        {
            return GetStepOperation<OP.OP01_TakeOver_FlexibleContractTakeOver>().Result;
        }
    }
}