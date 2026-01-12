using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using RM = Aruba.Business.ReadModel;
using OP = Aruba.Workflow.Cloud.SetFlexibleContractOperations;
using Aruba.Business.ReadModel;
using Aruba.Business.DTO;

namespace Aruba.Workflow.Cloud
{
    public class WFSetFlexibleContract_InsertUpdate :
        WorkflowBase<DTO.SetFlexibleContractRequest, RM.SetFlexibleContractResult, NullWorkflowOperationValidator<DTO.SetFlexibleContractRequest>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        DTO.SetFlexibleContract_InsertUpdateContext OperationsContext { get; }

        public WFSetFlexibleContract_InsertUpdate(MessageBrokerRequest message) : base(message)
        {
            OperationsContext = new DTO.SetFlexibleContract_InsertUpdateContext
            {
                Request = Parameter
            };
            Steps.Add(new OP.OP01_InsertUpdate_Bootstrapping(OperationsContext));
            Steps.Add(new OP.OP02_InsertUpdate_CloudUserCreation(OperationsContext));
            Steps.Add(new OP.OP03_InsertUpdate_ActivateCloudUser(OperationsContext));
            Steps.Add(new OP.OP04_InsertUpdate_CreateFlexibleContract(OperationsContext));
            Steps.Add(new OP.OP05_InsertUpdate_SendMailToDeliveryManager(OperationsContext));
            Steps.Add(new OP.OP06_InsertUpdate_SaveUserContacts(OperationsContext));
        }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            return null;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
            if (previousOperation != null)
            {
                var currentOp = (OP.InsertUpdate_StepBase)operation;
                var prevOp = (OP.InsertUpdate_StepBase)previousOperation;
                currentOp.Context = prevOp.Context;
            }
        }

        public override SetFlexibleContractResult GetResult()
        {
            var currentResult = CurrentStep.GetResult<SetFlexibleContract_InsertUpdateContext>();
            return new SetFlexibleContractResult() { SysIntCallback = currentResult.SysIntCallback };
        }
    }
}