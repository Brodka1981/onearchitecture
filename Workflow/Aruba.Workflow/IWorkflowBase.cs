using Aruba.Interfaces.Common;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Workflow
{
    public interface IWorkflowBase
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
        bool IsToRetry { get; }
        int NextAttempDelaySec { get; }
        double WaitForRetrySec { get; }
        int CurrentAttemp { get; }
        int MaxAttemps { get; }

        bool IsAsync { get; }
        bool IsSync { get; }

        ObservableCollection<IOperationBase> Steps { get; }
        IOperationBase CurrentStep { get; }
        IOperationBase PreviousStep { get; }
        int TotalSteps { get; }
        int CurrentStepNumber { get; }

        MessageBrokerRequest Message { get; }

        string ContextUserName { get; }
        int? CompanyID { get; }
        string CompanyCode { get; }
        string ClientIP { get; set; }
        UserContext UserContext { get; set; }

        object GetResultObject();
        string GetResultJson();

        Action<IOperationBase, enNotifyType> OnStepNotify { get; set; }
        Func<MessageBrokerRequest, MessageBrokerResponse> OnExecuteWorkflow { get; set; }

        void Validate();

        void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation);

        T GetStepOperation<T>() where T : class, IOperationBase;
        T GetStepOperation<T>(int stepNumber) where T : class, IOperationBase;

        void Run();

        //void Reverse();

        Tpar GetWorkflowParameterValue<Tpar>(string name);

        void LoadStateFromMessageQueue(MessageQueue messageQueue, List<WorkflowOperationOption> workflowOperationOptions);

        MessageBrokerResponse ExecuteWorkflow<T>(string workflowClassAssembly, string workflowClassName, T par, bool isAsync, bool? isVolatile);
        MessageBrokerResponse ExecuteWorkflowAsync<T>(string workflowClassAssembly, string workflowClassName, T par, bool? isVolatile);

        MessageBrokerResponse ExecuteWorkflow<T>(string workflowClassAssembly, string workflowClassName, T par, bool isAsync);
        MessageBrokerResponse ExecuteWorkflowAsync<T>(string workflowClassAssembly, string workflowClassName, T par);

        EventResultInfo SendEvent(EventBase evt, bool isAsync, bool? isVolatile);
        EventResultInfo SendEventAsync(EventBase evt, bool? isVolatile);

        EventResultInfo SendEvent(EventBase evt, bool isAsync);
        EventResultInfo SendEventAsync(EventBase evt);

        string GetErrorJson();

        string GetReverseErrorJson();

        string GetErrorDescription();

        string GetReverseErrorDescription();
    }
}
