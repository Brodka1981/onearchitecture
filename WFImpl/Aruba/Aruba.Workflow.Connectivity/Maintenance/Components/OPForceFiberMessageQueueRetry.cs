using Aruba.MessageBrokerSystem.DAL;
using Aruba.MessageBrokerSystem.Entities;
using System;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class OPForceFiberMessageQueueRetry : OperationBase<DTO.ForceFiberMessageQueueRetryRequest, ReadModel.ForceFiberMessageQueueRetryResult, NullWorkflowOperationValidator<DTO.ForceFiberMessageQueueRetryRequest>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        private const string FiberWorkflowsNamespace = "Aruba.Workflow.Connectivity";

        public OPForceFiberMessageQueueRetry(DTO.ForceFiberMessageQueueRetryRequest parameter) : base(parameter) { }

        public override void Run()
        {
            Result = new ReadModel.ForceFiberMessageQueueRetryResult();

            MessageQueue message;
            try
            {
                message = ArubaMessageBrokerDal.GetMessageQueue(Parameter.MessageId);
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_MAINTENANCE_MESSAGEQUEUERETRY_OPERATIONFAILURE.AddPar("reading Message data from the MessageQueue table"), ex);
            }

            EnsureCanRetryMessage(message);

            MessageBrokerRequest wfRequest;
            try
            {
                wfRequest = JsonSerializer.StringToObject<MessageBrokerRequest>(message.MessageBrokerRequest);
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_MAINTENANCE_MESSAGEQUEUERETRY_OPERATIONFAILURE.AddPar("deserializing MessageBrokerRequest"), ex);
            }

            EnsureWorkflowRequestIsValid(wfRequest);

            MessageBrokerResponse wfResponse;
            try
            {
                wfResponse = ExecuteWorkflow(wfRequest.WorkflowClassAssembly, wfRequest.WorkflowClassName, wfRequest.WorkflowParameters[0].Value, false);
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_MAINTENANCE_MESSAGEQUEUERETRY_OPERATIONFAILURE.AddPar("enqueueing new workflow execution"), ex);
            }

            Result.NewMessageId = wfResponse.MessageId;

            try
            {
                Result.NewExecutionResult = JsonSerializer.ObjectToString(wfResponse);
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_MAINTENANCE_MESSAGEQUEUERETRY_OPERATIONFAILURE.AddPar("serializing new execution result"), ex);
            }

            if (!wfResponse.Success)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_MAINTENANCE_MESSAGEQUEUERETRY_EXECUTIONFAILURE);
            }
        }

        private void EnsureCanRetryMessage(MessageQueue message)
        {
            if (message == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_MAINTENANCE_MESSAGEQUEUERETRY_MESSAGENOTVALID.AddPar("specified message should exist in MessageQueue table"));
            }

            if (!string.Equals(message.WorkflowClassAssembly, FiberWorkflowsNamespace, StringComparison.InvariantCultureIgnoreCase))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_MAINTENANCE_MESSAGEQUEUERETRY_MESSAGENOTVALID.AddPar($"WorkflowClassAssembly should be {FiberWorkflowsNamespace}"));
            }

            if (message.WorkflowClassName?.StartsWith($"{FiberWorkflowsNamespace}.", StringComparison.InvariantCultureIgnoreCase) != true)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_MAINTENANCE_MESSAGEQUEUERETRY_MESSAGENOTVALID.AddPar($"WorkflowClassName should start with {FiberWorkflowsNamespace}"));
            }

            if (!message.IsProcessed)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_MAINTENANCE_MESSAGEQUEUERETRY_MESSAGENOTVALID.AddPar("IsProcessed should be 1"));
            }

            if (!message.IsAsync)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_MAINTENANCE_MESSAGEQUEUERETRY_MESSAGENOTVALID.AddPar("IsAsync should be 1"));
            }

            if (message?.IsSuccess == true)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_MAINTENANCE_MESSAGEQUEUERETRY_MESSAGENOTVALID.AddPar("IsSuccess should not be 1"));
            }

            if (message?.IsToRetry == true)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_MAINTENANCE_MESSAGEQUEUERETRY_MESSAGENOTVALID.AddPar("IsToRetry should not be 1"));
            }

            if (message.CurrentAttemp != message.MaxAttemps)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_MAINTENANCE_MESSAGEQUEUERETRY_MESSAGENOTVALID.AddPar("retry limit should be reached (CurrentAttemp should be same as MaxAttemps)"));
            }
        }

        private void EnsureWorkflowRequestIsValid(MessageBrokerRequest request)
        {
            if (request == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_MAINTENANCE_MESSAGEQUEUERETRY_MESSAGENOTVALID.AddPar("MessageBrokerRequest should not be null"));
            }

            if (!string.Equals(request.WorkflowClassAssembly, FiberWorkflowsNamespace, StringComparison.InvariantCultureIgnoreCase))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_MAINTENANCE_MESSAGEQUEUERETRY_MESSAGENOTVALID.AddPar($"WorkflowClassAssembly should be {FiberWorkflowsNamespace}"));
            }

            if (request.WorkflowClassName?.StartsWith($"{FiberWorkflowsNamespace}.", StringComparison.InvariantCultureIgnoreCase) != true)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_MAINTENANCE_MESSAGEQUEUERETRY_MESSAGENOTVALID.AddPar($"WorkflowClassName should start with {FiberWorkflowsNamespace}"));
            }

            if (request.WorkflowParameters?.Count != 1)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_MAINTENANCE_MESSAGEQUEUERETRY_MESSAGENOTVALID.AddPar("WorkflowParameters count should be 1"));
            }

            if (request.WorkflowParameters[0] == null || request.WorkflowParameters[0].Value == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_MAINTENANCE_MESSAGEQUEUERETRY_MESSAGENOTVALID.AddPar("WorkflowParameter should not be null"));
            }
        }

        public override void Reverse()
        {
        }
    }
}