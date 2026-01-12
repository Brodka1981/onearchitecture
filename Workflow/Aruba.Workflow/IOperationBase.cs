using Aruba.Interfaces.Common;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Workflow
{
    public interface IOperationBase
    {
        bool IsRunning { get; }
        bool IsReversing { get; }
        bool IsSuccess { get; }
        bool IsReversed { get; }
        bool HasError { get; }
        WorkflowOperationException Error { get; }
        bool HasReverseError { get; }
        WorkflowOperationException ReverseError { get; }
        bool CanReverse { get; }

        bool CanRetry { get; }
        bool IsToRetry { get; set; }
        int NextAttempDelaySec { get; }
        int CurrentAttemp { get; }
        int MaxAttemps { get; }
        //string ObjectState { get; }

        IWorkflowBase ParentWorkflow { get; set; }
        int StepNumber { get; set; }

        string ContextUserName { get; }
        int? CompanyID { get; }
        string CompanyCode { get; }
        string ClientIP { get; set; }
        UserContext UserContext { get; set; }

        void LoadStateFromMessageQueueDetail(MessageQueueDetail messageQueueDetail, WorkflowOperationOption workflowOperationOption);

        Tresult GetResult<Tresult>();
        string GetResultJson();

        void Validate();

        void RunInternal();

        void Run();

        void ReverseInternal();

        void Reverse();

        MessageBrokerResponse ExecuteWorkflow<T>(string workflowClassAssembly, string workflowClassName, T par, bool isAsync, bool? isVolatile);
        MessageBrokerResponse ExecuteWorkflowAsync<T>(string workflowClassAssembly, string workflowClassName, T par, bool? isVolatile);

        MessageBrokerResponse ExecuteWorkflow<T>(string workflowClassAssembly, string workflowClassName, T par, bool isAsync);
        MessageBrokerResponse ExecuteWorkflowAsync<T>(string workflowClassAssembly, string workflowClassName, T par);

        EventResultInfo SendEvent(EventBase evt, bool isAsync, bool? isVolatile);
        EventResultInfo SendEventAsync(EventBase evt, bool? isVolatile);

        EventResultInfo SendEvent(EventBase evt, bool isAsync);
        EventResultInfo SendEventAsync(EventBase evt);

        string GetOperationParametersJson();

        string GetObjectStateJson();

        string GetErrorJson();

        string GetReverseErrorJson();

        string GetErrorDescription();

        string GetReverseErrorDescription();
    }
}
