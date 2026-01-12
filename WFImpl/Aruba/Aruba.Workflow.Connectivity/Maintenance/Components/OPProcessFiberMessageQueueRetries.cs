using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class OPProcessFiberMessageQueueRetries : OperationBase<DTO.ProcessFiberMessageQueueRetriesParameter, ReadModel.ProcessFiberMessageQueueRetriesResult, NullWorkflowOperationValidator<DTO.ProcessFiberMessageQueueRetriesParameter>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public OPProcessFiberMessageQueueRetries(DTO.ProcessFiberMessageQueueRetriesParameter parameter) : base(parameter) { }

        public override void Run()
        {
            bool enqueueAsyncRetries = Parameter.EnqueueAsyncRetries;
            List<int> messageIdsToRetry = Parameter.MessageIds?.Distinct().OrderBy(id => id).ToList() ?? new List<int>();

            Result = new ReadModel.ProcessFiberMessageQueueRetriesResult
            {
                MessagesToRetry = messageIdsToRetry.Count,
                EnqueuedRetries = 0,
                FailedEnqueues = new Dictionary<int, string>()
            };

            foreach (int messageId in messageIdsToRetry)
            {
                MessageBrokerResponse response;
                try
                {
                    response = ExecuteWorkflow("Aruba.Workflow.Connectivity", "Aruba.Workflow.Connectivity.WFForceFiberMessageQueueRetry", new DTO.ForceFiberMessageQueueRetryRequest
                    {
                        MessageId = messageId
                    }, enqueueAsyncRetries);
                }
                catch (Exception ex)
                {
                    response = null;

                    Result.FailedEnqueues[messageId] = ex.ToString();
                }

                if (response != null)
                {
                    if (enqueueAsyncRetries && response.Success || !enqueueAsyncRetries && response.GetResultValue<ReadModel.ForceFiberMessageQueueRetryResult>() != null)
                    {
                        Result.EnqueuedRetries++;
                    }
                    else
                    {
                        string serializedResponse;
                        try
                        {
                            serializedResponse = JsonSerializer.ObjectToString(response);
                        }
                        catch
                        {
                            serializedResponse = "unable to serialize MessageBrokerResponse";
                        }

                        Result.FailedEnqueues[messageId] = serializedResponse;
                    }
                }
            }
        }

        public override void Reverse()
        {
        }
    }
}