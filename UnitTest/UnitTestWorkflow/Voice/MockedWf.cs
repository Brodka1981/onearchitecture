using Aruba.Interfaces.Common;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace UnitTestWorkflow.Voice
{
    public class MockedWf : IWorkflowBase
    {
        public bool IsRunning {get; set;}

        public bool IsReversing {get; set;}

        public bool IsSuccess {get; set;}

        public bool IsReversed {get; set;}

        public bool HasError {get; set;}

        public WorkflowOperationException Error {get; set;}

        public bool HasReverseError {get; set;}

        public WorkflowOperationException ReverseError {get; set;}

        public bool CanReverse {get; set;}

        public bool CanRetry {get; set;}

        public bool IsToRetry {get; set;}

        public int NextAttempDelaySec {get; set;}

        public double WaitForRetrySec {get; set;}

        public int CurrentAttemp {get; set;}

        public int MaxAttemps {get; set;}

        public bool IsAsync {get; set;}

        public bool IsSync {get; set;}

        public ObservableCollection<IOperationBase> Steps {get; set;}

        public IOperationBase CurrentStep {get; set;}

        public IOperationBase PreviousStep {get; set;}

        public int TotalSteps {get; set;}

        public int CurrentStepNumber {get; set;}

        public MessageBrokerRequest Message {get; set;} = new MessageBrokerRequest();

        public string ContextUserName {get; set;}

        public int? CompanyID {get; set;}

        public string CompanyCode {get; set;}

        public string ClientIP { get; set; }
        public UserContext UserContext {get; set;}
        public Action<IOperationBase, enNotifyType> OnStepNotify {get; set;}
        public Func<MessageBrokerRequest, MessageBrokerResponse> OnExecuteWorkflow {get; set;}

        public MessageBrokerResponse ExecuteWorkflow<T>(string workflowClassAssembly, string workflowClassName, T par, bool isAsync, bool? isVolatile)
        {
            return null;
        }

        public MessageBrokerResponse ExecuteWorkflow<T>(string workflowClassAssembly, string workflowClassName, T par, bool isAsync)
        {
            return null;
        }

        public MessageBrokerResponse ExecuteWorkflowAsync<T>(string workflowClassAssembly, string workflowClassName, T par, bool? isVolatile)
        {
            return null;
        }

        public MessageBrokerResponse ExecuteWorkflowAsync<T>(string workflowClassAssembly, string workflowClassName, T par)
        {
            return null;
        }

        public string GetErrorDescription()
        {
            return null;
        }

        public string GetErrorJson()
        {
            return null;
        }

        public string GetResultJson()
        {
            return null;
        }

        public object GetResultObject()
        {
            return null;
        }

        public string GetReverseErrorDescription()
        {
            return null;
        }

        public string GetReverseErrorJson()
        {
            return null;
        }

        public Tpar GetWorkflowParameterValue<Tpar>(string name)
        {
            throw new NotImplementedException();
        }

        public void LoadStateFromMessageQueue(MessageQueue messageQueue, List<WorkflowOperationOption> workflowOperationOptions)
        {
            return;
        }

        public void Run()
        {
            return;
        }

        public EventResultInfo SendEvent(EventBase evt, bool isAsync, bool? isVolatile)
        {
            return null;
        }

        public EventResultInfo SendEvent(EventBase evt, bool isAsync)
        {
            return null;
        }

        public EventResultInfo SendEventAsync(EventBase evt, bool? isVolatile)
        {
            return null;
        }

        public EventResultInfo SendEventAsync(EventBase evt)
        {
            return null;
        }

        public void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
            return;
        }

        public void Validate()
        {
            return;
        }

        T IWorkflowBase.GetStepOperation<T>()
        {
            return null;
        }

        T IWorkflowBase.GetStepOperation<T>(int stepNumber)
        {
            return null;
        }
    }
}
