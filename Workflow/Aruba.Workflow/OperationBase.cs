using Aruba.Interfaces.Common;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Workflow
{
    public abstract class OperationBase<Tin, Tout, Tvalidator> : IOperationBase
        where Tvalidator : WorkflowOperationValidatorBase<Tin>, new()
    {
        public bool IsRunning { get; private set; }
        public bool IsReversing { get; private set; }
        public bool IsSuccess { get; private set; }
        public bool IsReversed { get; private set; }
        public bool HasError { get; private set; }
        public WorkflowOperationException Error { get; private set; }
        public bool HasReverseError { get; private set; }
        public WorkflowOperationException ReverseError { get; private set; }
        public abstract bool CanReverse { get; }

        public abstract bool CanRetry { get; }
        public bool IsToRetry { get; set; }
        public int NextAttempDelaySec { get; private set; }
        public int CurrentAttemp { get; private set; }
        public int MaxAttemps { get; private set; }
        private string _objectStateJson { get; set; }

        public IWorkflowBase ParentWorkflow { get; set; }
        public int StepNumber { get; set; }

        public Tin Parameter { get; private set; }
        public Tout Result { get; set; }
        public Tvalidator Validator { get; set; }

        public string ContextUserName 
        {
            get
            {
                if (UserContext != null)
                    return UserContext.UserName;
                else
                    return null;
            }
        }
        public int? CompanyID
        {
            get
            {
                if (UserContext != null)
                    return UserContext.CompanyID;
                else
                    return null;
            }
        }
        public string CompanyCode
        {
            get
            {
                if (UserContext != null)
                    return UserContext.CompanyCode;
                else
                    return null;
            }
        }
        public string ClientIP { get; set; }
        public UserContext UserContext { get; set; }

        public OperationBase(Tin parameter)
        {
            Parameter = parameter;
            Validator = new Tvalidator();
            Validator.UserContext = UserContext;
            Validator.ClientIP = ClientIP;
        }

        public void LoadStateFromMessageQueueDetail(MessageQueueDetail messageQueueDetail, WorkflowOperationOption workflowOperationOption)
        {
            if (messageQueueDetail != null)
            {
                IsRunning = messageQueueDetail.IsRunning;
                IsReversing = messageQueueDetail.IsReversing;
                IsSuccess = messageQueueDetail.IsSuccess.GetValueOrDefault();
                IsReversed = messageQueueDetail.IsReversed.GetValueOrDefault();
                IsToRetry = messageQueueDetail.IsToRetry.GetValueOrDefault();
                _objectStateJson = messageQueueDetail.ObjectState;
                Result = JsonSerializer.StringToObject<Tout>(messageQueueDetail.Result);

                CurrentAttemp = messageQueueDetail.CurrentAttemp.GetValueOrDefault() + 1;
                MaxAttemps = messageQueueDetail.MaxAttemps.GetValueOrDefault();
                NextAttempDelaySec = messageQueueDetail.NextAttempDelaySec.GetValueOrDefault();
            }
            else
            {
                CurrentAttemp = 1;
            }

            if (workflowOperationOption != null)
            {
                MaxAttemps = workflowOperationOption.MaxAttemps;
                NextAttempDelaySec = workflowOperationOption.NextAttempDelaySec;
            }
        }

        public void SetObjectState<Tobj>(Tobj obj)
        {
            _objectStateJson = JsonSerializer.ObjectToString(obj);
        }

        public Tobj GetObjectState<Tobj>()
        {
            return JsonSerializer.StringToObject<Tobj>(_objectStateJson);
        }

        public Tresult GetResult<Tresult>()
        {
            return (Tresult)(object)Result;
        }
        public string GetResultJson()
        {
            return JsonSerializer.ObjectToString(Result);
        }

        public virtual void Validate()
        {
            if (Validator != null)
            {
                Validator.UserContext = UserContext;
                Validator.ClientIP = ClientIP;
                Validator.SessionID = ParentWorkflow.Message.SessionID;
                Validator.Validate(Parameter);
            }
        }

        public void RunInternal()
        {
            try
            {
                IsRunning = true;
                if (ParentWorkflow != null)
                    if (ParentWorkflow.OnStepNotify != null)
                        ParentWorkflow.OnStepNotify(this, enNotifyType.Start);
                
                Validate();
                Run();
                HasError = false;
                IsSuccess = true;
                IsToRetry = false;
            }
            catch (WorkflowOperationException ex)
            {
                IsSuccess = false;
                HasError = true;
                Error = ex;
            }
            catch (Exception ex)
            {
                IsSuccess = false;
                HasError = true;
                Error = new WorkflowOperationException(MessageCodesSystem.ERR_SYS_SERVER_TEMPORAL_PROBLEM, ex);
            }
            finally
            {
                IsRunning = false;
                if (ParentWorkflow != null)
                    if (ParentWorkflow.OnStepNotify != null)
                        ParentWorkflow.OnStepNotify(this, enNotifyType.Finish);
            }
        }

        public abstract void Run();

        public void ReverseInternal()
        {
            try
            {
                IsRunning = true;
                IsReversing = true;
                if (ParentWorkflow != null)
                    if (ParentWorkflow.OnStepNotify != null)
                        ParentWorkflow.OnStepNotify(this, enNotifyType.StartReverse);
                Reverse();
                IsReversed = true;
            }
            catch (WorkflowOperationException ex)
            {
                HasReverseError = true;
                ReverseError = ex;
            }
            catch (Exception ex)
            {
                HasReverseError = true;
                ReverseError = new WorkflowOperationException(MessageCodesSystem.ERR_SYS_SERVER_TEMPORAL_PROBLEM, ex);
            }
            finally
            {
                IsReversing = false;
                IsRunning = false;
                if (ParentWorkflow != null)
                    if (ParentWorkflow.OnStepNotify != null)
                        ParentWorkflow.OnStepNotify(this, enNotifyType.FinishReverse);
            }
        }

        public abstract void Reverse();

        public MessageBrokerResponse ExecuteWorkflow<T>(string workflowClassAssembly, string workflowClassName, T par, bool isAsync, bool? isVolatile)
        {
            if (ParentWorkflow != null)
                return ParentWorkflow.ExecuteWorkflow(workflowClassAssembly, workflowClassName, par, isAsync, isVolatile);
            return null;
        }
        public MessageBrokerResponse ExecuteWorkflowAsync<T>(string workflowClassAssembly, string workflowClassName, T par, bool? isVolatile)
        {
            return ExecuteWorkflow(workflowClassAssembly, workflowClassName, par, true, isVolatile);
        }

        public MessageBrokerResponse ExecuteWorkflow<T>(string workflowClassAssembly, string workflowClassName, T par, bool isAsync)
        {
            return ExecuteWorkflow(workflowClassAssembly, workflowClassName, par, isAsync, null);
        }
        public MessageBrokerResponse ExecuteWorkflowAsync<T>(string workflowClassAssembly, string workflowClassName, T par)
        {
            return ExecuteWorkflow(workflowClassAssembly, workflowClassName, par, true);
        }

        public EventResultInfo SendEvent(EventBase evt, bool isAsync, bool? isVolatile)
        {
            if (ParentWorkflow != null)
                return ParentWorkflow.SendEvent(evt, isAsync, isVolatile);
            return null;
        }
        public EventResultInfo SendEventAsync(EventBase evt, bool? isVolatile)
        {
            return SendEvent(evt, true, isVolatile);
        }

        public EventResultInfo SendEvent(EventBase evt, bool isAsync)
        {
            return SendEvent(evt, isAsync, null);
        }
        public EventResultInfo SendEventAsync(EventBase evt)
        {
            return SendEvent(evt, true);
        }

        public string GetOperationParametersJson()
        {
            return JsonSerializer.ObjectToString(Parameter);
        }

        public string GetObjectStateJson()
        {
            return _objectStateJson;
        }

        public string GetErrorJson()
        {
            if (Error != null)
                return Error.GetJson();
            return null;
        }

        public string GetReverseErrorJson()
        {
            if (ReverseError != null)
                return ReverseError.GetJson();
            return null;
        }

        public string GetErrorDescription()
        {
            if (Error != null)
                return Error.GetDescription();
            return null;
        }

        public string GetReverseErrorDescription()
        {
            if (ReverseError != null)
                return ReverseError.GetDescription();
            return null;
        }

        public void TryGetParentWorkflowMessageId(out int messageId)
        {
            messageId = 0;
            if (this.ParentWorkflow != null
                && this.ParentWorkflow.Message != null
                && this.ParentWorkflow.Message.MessageId.HasValue)
            {
                messageId = this.ParentWorkflow.Message.MessageId.Value;
            }
        }
    }
}
