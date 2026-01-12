using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using OP = Aruba.Workflow.Cloud.SetFlexibleContractOperations;
using RM = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Cloud
{
    [Obsolete("WFSetFlexibleContract_DurationExtension workflow is deprecated since QA-26798.")]
    public class WFSetFlexibleContract_DurationExtension :
                WorkflowBase<DTO.SetFlexibleContractRequest, RM.SetFlexibleContractResult, NullWorkflowOperationValidator<DTO.SetFlexibleContractRequest>>

    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }
        
        public WFSetFlexibleContract_DurationExtension(MessageBrokerRequest message) : base(message)
        { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            return new ObservableCollection<IOperationBase>()
            {
                new OP.OP01_DurationExtension_FlexibleContractDurationExtension(Parameter)
            };
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }

        public override RM.SetFlexibleContractResult GetResult()
        {
            var currentResult = CurrentStep.GetResult<RM.SetFlexibleContractResult>();
            return new RM.SetFlexibleContractResult() { SysIntCallback = currentResult.SysIntCallback };
        }

    }
}
