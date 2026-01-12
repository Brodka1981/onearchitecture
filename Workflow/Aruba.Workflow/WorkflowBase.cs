using Aruba.Business.DTO.Enums;
using Aruba.Interfaces.Common;
using Aruba.Managment.DAL.FullDAL;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences.CloudWsEndUser;
using Aruba.Workflow.WFEvent;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Runtime.Remoting.Contexts;
using System.Security.Policy;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Timers;

namespace Aruba.Workflow
{
    public static class WorkflowTimerManager
    {
        static WorkflowTimerManager()
        {
            StartChecking();
        }

        public static Stopwatch CreateTimer(string name, string id, bool run = true)
        {
            var clock = new Stopwatch();
            if (hsProvidedToDB.Contains(id))
                return clock;
            else if(dcTimerName.ContainsKey(id))
            {
                lock (lockDic)
                {
                    if(!dcStartTimeName.ContainsKey(id))
                        dcStartTimeName.Add(id, DateTime.Now);
                    else
                        dcStartTimeName[id] = DateTime.Now;
                    if (!dcTimerName[id].ContainsKey(name))
                        dcTimerName[id].Add(name, clock);
                }
            }
            else
            {
                lock (lockDic)
                {
                    dcTimerName.Add(id, new Dictionary<string, Stopwatch> { { name, clock } });
                    dcStartTimeName.Add(id, DateTime.Now);
                }
            }
            clock.Start();
            return clock;
        }

        public static void SetDomainName(string id, string domainName)
        {
            if (hsProvidedToDB.Contains(id))
                return;
            if (dcDomainName.ContainsKey(id) && !string.IsNullOrEmpty(domainName))
                dcDomainName[id] = domainName;
            else if(!dcDomainName.ContainsKey(id) && !string.IsNullOrEmpty(domainName))
                dcDomainName.Add(id, domainName); 
        }
        
        public static string GetDomainName(string id)
        {
            if (hsProvidedToDB.Contains(id))
                return "";
            return dcDomainName.ContainsKey(id) ? dcDomainName[id] : "";
        }

        public static void RemoveTimers(string id)
        {
            lock (lockDic)
            {
                dcTimerName.Remove(id);
                dcDomainName.Remove(id); 
                hsProvidedToDB.Remove(id);
                dcStartTimeName.Remove(id); 
            }
        }

        public static void MarkAsInserted(string id)
        {
            lock (lockDic)
            {
                hsProvidedToDB.Add(id);
            }
        }

        private static object lockDic = new object();   

        private static void StartChecking()
        {
            Task.Run(() => 
            {
                while(true)
                {
                    Thread.Sleep(30000);
                    try
                    {
                        List<string> deletionIdList;
                        lock (lockDic)
                        {
                            deletionIdList = dcStartTimeName.Where(a => a.Value.AddMinutes(30) < DateTime.Now).ToList().Select(a => a.Key).ToList();
                            deletionIdList.Concat(hsProvidedToDB.Select(a => a).ToList());
                        }
                        foreach (var id in deletionIdList)
                        {
                                try { RemoveTimers(id); } catch { }
                        }
                        deletionIdList.Clear();
                    }
                    catch { }
                }
            });
        }

        private static Dictionary<string, Dictionary<string, Stopwatch>> dcTimerName = new Dictionary<string, Dictionary<string, Stopwatch>>();

        private static Dictionary<string, DateTime> dcStartTimeName = new Dictionary<string, DateTime>();

        private static Dictionary<string, string> dcDomainName = new Dictionary<string, string>();

        private static HashSet<string> hsProvidedToDB = new HashSet<string>();

        public static List<string> GetStatistics(string id)
        {
            if (!dcTimerName.ContainsKey(id) || hsProvidedToDB.Contains(id))
                return new List<string>();
            Dictionary<string, Stopwatch> timers;
            lock (lockDic)
            {
                timers = dcTimerName[id];
            }
            // summ all exept main flow timer
            var totalSeconds = timers.Where(a => a.Key != "WorkflowBase Global").Sum(a => a.Value.Elapsed.TotalSeconds);
            return timers.OrderByDescending(a => a.Value.Elapsed.TotalMilliseconds).Where(a => a.Key != "WorkflowBase Global")
                .Select(tm => $"{tm.Key} - {tm.Value.Elapsed.TotalSeconds.ToString("F2")} sec - {(tm.Value.Elapsed.TotalSeconds / totalSeconds * 100.0).ToString("F2")}%")
                .ToList();
        }
    }

    public abstract class WorkflowBase<Tin, Tout, Tvalidator> : IWorkflowBase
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
        public bool IsToRetry { get; private set; }
        public int NextAttempDelaySec { get; private set; }
        public double WaitForRetrySec { get; private set; }
        public int CurrentAttemp { get; private set; }
        public int MaxAttemps { get; private set; }

        public bool IsAsync { get; private set; }
        public bool IsSync {
            get
            {
                return !IsAsync;
            }
        }

        public ObservableCollection<IOperationBase> Steps { get; private set; }
        public IOperationBase CurrentStep { get; private set; }
        public IOperationBase PreviousStep
        {
            get
            {
                if (CurrentStepNumber > 1)
                {
                    return Steps[CurrentStepNumber - 1 - 1];
                }
                return null;
            }
        }
        public int TotalSteps
        {
            get
            {
                if (Steps != null)
                    return Steps.Count();
                return 0;
            }
        }
        public int CurrentStepNumber {
            get
            {
                if (CurrentStep != null)
                    return CurrentStep.StepNumber;
                return 0;
            }
            private set
            {
                var currentStepNumber = value;
                if (currentStepNumber <= 0)
                    currentStepNumber = 1;
                if (currentStepNumber > Steps.Count)
                    currentStepNumber = Steps.Count;
                if (Steps.Count > 0)
                    CurrentStep = Steps[currentStepNumber - 1];
            }
        }

        public Tin Parameter { get; private set; }
        public Tout Result { get; set; }
        public Tvalidator Validator { get; set; }

        public MessageBrokerRequest Message { get; private set; }
        public Action<IOperationBase, enNotifyType> OnStepNotify { get; set; }
        public Func<MessageBrokerRequest, MessageBrokerResponse> OnExecuteWorkflow { get; set; }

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

        public Guid WorckflowId { get; set; }

        public WorkflowBase(MessageBrokerRequest message)
        {
            Message = message;
            UserContext = message.UserContext;
            ClientIP = message.ClientIP;
            Parameter = message.GetWorkflowParameterValue<Tin>();
            Steps = new ObservableCollection<IOperationBase>();
            Steps.CollectionChanged += Steps_CollectionChanged;
            InternalSetSteps();
            Validator = new Tvalidator();
            Validator.UserContext = UserContext;
            Validator.ClientIP = ClientIP;
            WorckflowId = Guid.NewGuid();
        }

        public abstract ObservableCollection<IOperationBase> GetSteps();
        private void InternalSetSteps()
        {
            var steps = GetSteps();
            if (steps != null)
            {
                foreach (var step in steps)
                {
                    Steps.Add(step);
                }
            }
        }

        public virtual Tout GetResult()
        {
            if (CurrentStep != null)
                return CurrentStep.GetResult<Tout>();
            else
                return default(Tout);
        }
        public string GetResultJson()
        {
            return JsonSerializer.ObjectToString(Result);
        }
        public object GetResultObject()
        {
            return Result;
        }
        private void InternalSetResult()
        {
            Result = GetResult();
        }

        void Steps_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            var newItems = e.NewItems;
            if (newItems != null)
            {
                foreach (var item in newItems)
                {
                    var step = item as IOperationBase;
                    if (step != null)
                    {
                        step.ParentWorkflow = this;
                        step.UserContext = UserContext;
                        step.ClientIP = ClientIP;
                        step.StepNumber = Steps.Count;
                    }
                }
            }
        }

        public Tpar GetWorkflowParameterValue<Tpar>(string name)
        {
            if (Message != null)
            {
                return Message.GetWorkflowParameterValue<Tpar>(name);
            }
            return default(Tpar);
        }

        public Tpar GetWorkflowParameterValue<Tpar>()
        {
            return GetWorkflowParameterValue<Tpar>(typeof(Tpar).Name);
        }

        public void LoadStateFromMessageQueue(MessageQueue messageQueue, List<WorkflowOperationOption> workflowOperationOptions)
        {
            IsRunning = messageQueue.IsRunning;
            IsReversing = messageQueue.IsReversing;
            IsSuccess = messageQueue.IsSuccess.GetValueOrDefault();
            IsReversed = messageQueue.IsReversed.GetValueOrDefault();
            IsToRetry = messageQueue.IsToRetry.GetValueOrDefault();
            NextAttempDelaySec = messageQueue.NextAttempDelaySec.GetValueOrDefault();

            CurrentAttemp = messageQueue.CurrentAttemp.HasValue ? messageQueue.CurrentAttemp.Value : 1;
            MaxAttemps = messageQueue.MaxAttemps.GetValueOrDefault();

            CurrentStepNumber = messageQueue.CurrentStep.HasValue ? messageQueue.CurrentStep.Value : 1;

            IsAsync = messageQueue.IsAsync;

            foreach (var step in Steps)
            {
                MessageQueueDetail messageQueueDetail = null;
                if (messageQueue.MessageQueueDetails != null)
                    messageQueueDetail = messageQueue.MessageQueueDetails.Where(x => x.Step == step.StepNumber).FirstOrDefault();

                var workflowOperationOption = GetWorkflowOperationOption(workflowOperationOptions, this.GetType().FullName, step.GetType().FullName, Message.CompanyID);
                step.LoadStateFromMessageQueueDetail(messageQueueDetail, workflowOperationOption);
            }

            if (IsToRetry)
            {
                var endDate = messageQueue.EndDate;
                var nextAttempDelaySec = messageQueue.NextAttempDelaySec.GetValueOrDefault(0);

                if (endDate.HasValue)
                {
                    var previousExecutionSec = (DateTime.Now - endDate.Value).TotalSeconds;
                    if (previousExecutionSec < nextAttempDelaySec)
                    {
                        WaitForRetrySec = nextAttempDelaySec - previousExecutionSec;
                    }
                }
            }
        }

        private WorkflowOperationOption GetWorkflowOperationOption(List<WorkflowOperationOption> workflowOperationOptions, string workflowClassName, string operationClassName, int? companyID)
        {
            var query = from workflowOperationOption in workflowOperationOptions
                        where (workflowOperationOption.WorkflowClassName.Equals(workflowClassName, StringComparison.InvariantCultureIgnoreCase) || string.IsNullOrEmpty(workflowOperationOption.WorkflowClassName))
                        && (workflowOperationOption.OperationClassName.Equals(operationClassName, StringComparison.InvariantCultureIgnoreCase) || string.IsNullOrEmpty(workflowOperationOption.OperationClassName))
                        && (workflowOperationOption.CompanyID == companyID || workflowOperationOption.CompanyID == null)
                        select workflowOperationOption;

            query = query.OrderBy(x => string.IsNullOrEmpty(x.WorkflowClassName)).ThenBy(x => x.WorkflowClassName).ThenBy(x => string.IsNullOrEmpty(x.OperationClassName)).ThenBy(x => x.OperationClassName).ThenByDescending(x => x.CompanyID.HasValue).ThenBy(x => x.CompanyID);

            return query.FirstOrDefault();
        }

        public virtual void Validate()
        {
            if (Validator != null)
            {
                Validator.UserContext = UserContext;
                Validator.ClientIP = ClientIP;
                Validator.SessionID = Message.SessionID;
                Validator.Validate(Parameter);
            }
        }

        public abstract void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation);

        public T GetStepOperation<T>() where T : class, IOperationBase
        {
            foreach (var step in Steps)
            {
                if (step is T)
                    return step as T;
            }
            return null;
        }
        public T GetStepOperation<T>(int stepNumber) where T : class, IOperationBase
        {
            if (Steps.Count >= stepNumber)
                return Steps[stepNumber - 1] as T;
            return null;
        }

        public virtual void ExecuteNextWorkflowAsync()
        { }

        public MessageBrokerResponse ExecuteWorkflow<T>(string workflowClassAssembly, string workflowClassName, T par, bool isAsync, bool? isVolatile)
        {
            

            var messageBrokerRequest = new MessageBrokerRequest();
            messageBrokerRequest.Controller = Message.Controller;
            messageBrokerRequest.Action = Message.Action;
            messageBrokerRequest.UserContext = Message.UserContext;

            messageBrokerRequest.AppName = Message.AppName;
            messageBrokerRequest.ClientIP = Message.ClientIP;
            messageBrokerRequest.RequestID = Message.RequestID;
            messageBrokerRequest.SessionID = Message.SessionID;
            messageBrokerRequest.Version = Message.Version;
            messageBrokerRequest.ReferenceId = Message.ReferenceId;
            messageBrokerRequest.ReferenceValue = Message.ReferenceValue;
            messageBrokerRequest.WorkflowClassAssembly = workflowClassAssembly;
            messageBrokerRequest.WorkflowClassName = workflowClassName;

            messageBrokerRequest.AddWorkflowParameter(par);

            messageBrokerRequest.ParentMessageId = Message.MessageId;

            messageBrokerRequest.IsAsync = isAsync;

            messageBrokerRequest.IsVolatile = isVolatile;

            if (OnExecuteWorkflow != null)
            {
                var messageBrokerResponse = OnExecuteWorkflow(messageBrokerRequest);
                return messageBrokerResponse;
            }

            return null;
        }
        public MessageBrokerResponse ExecuteWorkflowAsync<T>(string workflowClassAssembly, string workflowClassName, T par, bool? isVolatile)
        {
            return ExecuteWorkflow<T>(workflowClassAssembly, workflowClassName, par, true, isVolatile);
        }

        public MessageBrokerResponse ExecuteWorkflow<T>(string workflowClassAssembly, string workflowClassName, T par, bool isAsync)
        {
            return ExecuteWorkflow<T>(workflowClassAssembly, workflowClassName, par, isAsync, null);
        }
        public MessageBrokerResponse ExecuteWorkflowAsync<T>(string workflowClassAssembly, string workflowClassName, T par)
        {
            return ExecuteWorkflow<T>(workflowClassAssembly, workflowClassName, par, true);
        }

        public EventResultInfo SendEvent(EventBase evt, bool isAsync, bool? isVolatile)
        {
            string workflowClassAssembly = "Aruba.Workflow";
            string workflowClassName = "Aruba.Workflow.WFEvent.WFSendEvent";

            evt.IsAsync = isAsync;
            evt.IsVolatile = isVolatile;
            var messageBrokerResponse = ExecuteWorkflow(workflowClassAssembly, workflowClassName, evt, false, isVolatile);
            return messageBrokerResponse.GetResultValue<EventResultInfo>();
        }
        public EventResultInfo SendEventAsync(EventBase evt, bool? isVolatile)
        {
            evt.IsAsync = true;
            return SendEvent(evt, true, isVolatile);
        }

        public EventResultInfo SendEvent(EventBase evt, bool isAsync)
        {
            evt.IsAsync = isAsync;
            return SendEvent(evt, isAsync, null);
        }
        public EventResultInfo SendEventAsync(EventBase evt)
        {
            evt.IsAsync = true;
            return SendEvent(evt, true);
        }

        public void Run()
        {
            IsRunning = true;
            try
            {
                Validate();
                foreach (var step in Steps)
                {
                    if (step.StepNumber < CurrentStepNumber)
                        continue;

                    CurrentStep = step;
                    SetOperationParameter(CurrentStep, PreviousStep);
                    step.RunInternal();

                    if (step.HasError)
                    {
                        HasError = true;
                        Error = step.Error;
                        break;
                    }
                }
            }
            catch (WorkflowOperationException wex)
            {
                HasError = true;
                Error = wex;
            }
            catch (Exception ex)
            {
                HasError = true;
                Error = new WorkflowOperationException(MessageCodesSystem.ERR_SYS_SERVER_TEMPORAL_PROBLEM, new Exception(string.Format("Error during workflow execution: {0}", ex.ToString())));
            }

            if (HasError)
            {
                try
                {
                    InternalSetResult();
                }
                catch { }

                IsSuccess = false;
                if (IsSync)
                {
                    IsToRetry = false;
                    if (CanReverse)
                    {
                        Reverse();
                    }
                }
                else
                {
                    if (CanRetry && CurrentStep.CanRetry)
                    {
                        if ((CurrentStep.MaxAttemps <= 0 || CurrentStep.CurrentAttemp < CurrentStep.MaxAttemps) && (MaxAttemps <= 0 || CurrentAttemp < MaxAttemps))
                        {
                            IsToRetry = true;
                            CurrentStep.IsToRetry = true;
                            NextAttempDelaySec = CurrentStep.NextAttempDelaySec;

                            if (OnStepNotify != null)
                                OnStepNotify(CurrentStep, enNotifyType.Notify);
                        }
                        else
                        {
                            IsToRetry = false;
                            CurrentStep.IsToRetry = false;

                            if (OnStepNotify != null)
                                OnStepNotify(CurrentStep, enNotifyType.Notify);

                            if (CanReverse)
                            {
                                Reverse();
                            }
                        }
                    }
                    else
                    {
                        IsToRetry = false;
                        if (CanReverse)
                        {
                            Reverse();
                        }
                    }
                }
            }
            else
            {
                IsSuccess = true;
                IsToRetry = false;

                try
                {
                    InternalSetResult();
                }
                catch (Exception ex)
                {
                    Error = new WorkflowOperationException(MessageCodesSystem.ERR_SYS_MSGBROKER_SERVER, ex);
                }

                try
                {
                    ExecuteNextWorkflowAsync();
                }
                catch (Exception ex)
                {
                    Error = new WorkflowOperationException(MessageCodesSystem.ERR_SYS_MSGBROKER_SERVER, ex);
                }
            }

            IsRunning = false;
        }

        private void Reverse()
        {
            if (CanReverse)
            {
                IsReversing = true;
                for (int i = Steps.Count; i > 0; i--)
                {
                    var step = Steps[i - 1];
                    if (step.StepNumber > CurrentStepNumber)
                        continue;

                    if (step.CanReverse)
                    {
                        step.ReverseInternal();
                        if (step.HasReverseError)
                        {
                            HasReverseError = true;
                            ReverseError = step.ReverseError;
                            break;
                        }
                    }
                }
                IsReversing = false;
                IsReversed = true;
            }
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
            var strSystemException = (Error != null && Error.SystemException != null ? Error.SystemException.ToString() : string.Empty);
            if (Error != null)
                return Error.GetDescription() + "\n\r Error.SystemException:" + strSystemException;

            //return Error.GetDescription() + "\n\r Error.SystemException:" + Error.SystemException.ToString();

            return null;
        }

        public string GetReverseErrorDescription()
        {
            if (ReverseError != null)
                return ReverseError.GetDescription() + "\n\r Error.SystemException:" + Error.SystemException.ToString();
            return null;
        }

    }
}