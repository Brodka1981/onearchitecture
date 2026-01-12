using Aruba.MessageBrokerSystem.DAL;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow;
using RabbitMQ.Client;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.MessageBrokerSystem.Server
{
    public static class Consumer
    {
        private static Object thisLock = new Object();

        public static MessageQueueProvider MessageQueueProvider { get; private set; }

        public static volatile bool StopRequest = false;
        public static void Stop()
        {
            StopRequest = true;
        }

        public static bool IsStopRequested(QueueThread queueThread)
        {
            return (StopRequest || (queueThread != null && queueThread.StopRequest));
        }

        private static void SetStartWorking(QueueThread queueThread)
        {
            if (queueThread != null)
                queueThread.StartWorking();
        }

        private static void SetRetryWorking(QueueThread queueThread)
        {
            if (queueThread != null)
                queueThread.SetRetryWorking();
        }

        private static void SetEndWorking(QueueThread queueThread, bool success)
        {
            if (queueThread != null)
                queueThread.EndWorking(success);
        }

        public static void Init()
        {
            if (MessageQueueProvider == null || !MessageQueueProvider.IsOpen)
            {
                lock (thisLock)
                {
                    if (MessageQueueProvider == null || !MessageQueueProvider.IsOpen)
                    {
                        try
                        {
                            MessageQueueProvider messageQueueProvider;
                            Exception providerException;

                            if (!Config.MessageQueueProviders.GetConnectedMessageQueueProvider(out messageQueueProvider, out providerException))
                                throw providerException;

                            if (messageQueueProvider == null)
                                throw new Exception("Unable to find connected message queue provider");

                            MessageQueueProvider = messageQueueProvider;
                            ProviderStateOk = (MessageQueueProvider != null && MessageQueueProvider.IsOpen);
                        }
                        catch (Exception ex)
                        {
                            ProviderStateOk = false;
                            throw ex;
                        }
                    }
                }
            }
        }

        public static bool? ProviderStateOk { get; private set; }

        private static int GetThreadId(QueueThread queueThread)
        {
            if (queueThread != null)
                return queueThread.ThreadId;
            else
                return System.Threading.Thread.CurrentThread.ManagedThreadId;
        }

        private static void InitLogPathFile(QueueThread queueThread, string messageLogId)
        {
            if (queueThread != null)
                queueThread.SetLogPathFile(messageLogId);
        }

        private static void LogInfo(QueueThread queueThread, string text, params object[] args)
        {
            if (queueThread != null)
                queueThread.LogInfo(FormatLogMsg(queueThread, "INFO", text, args));
            else
                Logger.InfoToConsole(FormatLogMsg(queueThread, "INFO", text, args));
        }

        private static void LogWarning(QueueThread queueThread, string text, params object[] args)
        {
            if (queueThread != null)
                queueThread.LogWarning(FormatLogMsg(queueThread, "WARNING", text, args));
            else
                Logger.WarningToConsole(FormatLogMsg(queueThread, "WARNING", text, args));
        }

        private static void LogError(QueueThread queueThread, string text, params object[] args)
        {
            if (queueThread != null)
                queueThread.LogError(FormatLogMsg(queueThread, "ERROR", text, args));
            else
                Logger.ErrorToConsole(FormatLogMsg(queueThread, "ERROR", text, args));
        }

        private static string FormatLogMsg(QueueThread queueThread, string type, string text, params object[] args)
        {
            if (string.IsNullOrEmpty(text))
                return "";
            return string.Format("{0}\t{1:dd-MM-yyyy HH:mm:ss:fff}\t{2}\t{3}", GetThreadId(queueThread), DateTime.Now, type, string.Format(text, args));
        }

        /// <summary>
        /// DequeueMessages
        /// </summary>
        /// <param name="queueThread"></param>
        public static void DequeueMessages(QueueThread queueThread)
        {

            Stopwatch timerGlobal = new Stopwatch();
            Stopwatch timerLocal = new Stopwatch();

            InitLogPathFile(queueThread, null);

            ConfigQueue configQueue = queueThread.ConfigQueue;

            // INIT
            try
            {
                Init();
            }
            catch (Exception ex)
            {
                LogError(queueThread, "Error connecting RabbitMQ: {0}", ex.ToStringEx());
                return;
            }

            // PROCESS MESSAGES
            try
            {
                using (var channel = MessageQueueProvider.Connection.CreateModel())
                {
                    var messageQueueProvider = MessageQueueProvider.GetConnectionHostInfo();

                    // SETUP RABBITMQ QUEUE
                    try
                    {
                        Config.SetupMessageQueue(channel, configQueue);
                    }
                    catch (Exception ex)
                    {
                        LogError(queueThread, "Error setup RabbitMQ message queues: {0}", ex.ToStringEx());
                        return;
                    }

                    channel.BasicQos(0, 1, false);

                    var consumer = new QueueingBasicConsumer(channel);
                    channel.BasicConsume(configQueue.QueueName, false, consumer);

                    LogInfo(queueThread, "Wait messages from queue: {0}, provider: {1}, consoleId: {2}, instance: {3}, server: {4}, ip: {5}", configQueue.QueueName, messageQueueProvider, Config.ConsoleId, Config.InstanceIdentifier, Config.LocalHostName, Config.LocalIPAddress);

                    while (true)
                    {
                        InitLogPathFile(queueThread, null);

                        // DEQUEUE - LETTURA MESSAGGIO
                        timerLocal = StartTimer();
                        RabbitMQ.Client.Events.BasicDeliverEventArgs ea;
                        while (true)
                        {
                            if (consumer.Queue.Dequeue(5000, out ea))
                                break;
                            if (IsStopRequested(queueThread))
                            {
                                LogInfo(queueThread, "Stopped");
                                return;
                            }
                        }
                        if (IsStopRequested(queueThread))
                        {
                            LogInfo(queueThread, "Stopped");
                            return;
                        }
                        LogInfo(queueThread, "");
                        StopTimerAndLog(queueThread, timerLocal, "Dequeue RabbitMQ: @elapsed");
                        LogInfo(queueThread, "");
                        //

                        timerGlobal = StartTimer();
                        SetStartWorking(queueThread);

                        var response = new MessageBrokerResponse();
                        response.MsgProvider = messageQueueProvider;
                        bool processable = true;
                        bool skip = false;
                        string noProcessableReason = "";

                        // MESSAGEID
                        var messageProps = ea.BasicProperties;
                        if (string.IsNullOrEmpty(messageProps.MessageId))
                            throw new Exception("Invalid message type, MessageId is null");
                        int messageId = ea.BasicProperties.MessageId.ToInt(-1);
                        //if (messageId < 0)
                        //    throw new Exception("Invalid message type, MessageId is null or invalid");

                        // READ MESSAGE HEADER
                        object objHeaderValue;
                        bool IsVolatile = false;
                        if (ea.BasicProperties.Headers != null)
                        {
                            if (ea.BasicProperties.Headers.TryGetValue("IsVolatile", out objHeaderValue))
                            {
                                byte[] byteHeaderValue = objHeaderValue as byte[];
                                string strHeaderValue = Encoding.UTF8.GetString(byteHeaderValue);
                                IsVolatile = strHeaderValue.ToBool(false);
                            }
                        }

                        MessageBrokerRequest message = null;
                        MessageQueue existingMessageQueue = null;
                        IWorkflowBase workflow = null;
                        List<WorkflowOperationOption> workflowOperationOptions = null;
                        int currentAttemp = 0;
                        int maxAttemps = 0;
                        int nextAttempDelaySec = 0;
                        bool isToRetry = false;
                        double waitForRetrySec = 0;
                        bool mustWaitForRetry = false;
                        int currentStep = 0;
                        bool isInitialStartInfoUpdated = false;
                        ActionTimer stayAliveActionTimer = null;

                        response.MessageId = messageId;

                        LogInfo(queueThread, "Receive message {0} from queue: {1}, Provider: {2}, ConsoleId: {3}, Instance: {4}, Server: {5}, Ip: {6}", messageId, configQueue.QueueName, messageQueueProvider, Config.ConsoleId, Config.InstanceIdentifier, Config.LocalHostName, Config.LocalIPAddress);
                        try
                        {
                            processable = true;
                            skip = false;

                            // INIT LOG
                            timerLocal = StartTimer();
                            InitLogPathFile(queueThread, messageId.ToString());
                            LogInfo(queueThread, "");
                            StopTimerAndLog(queueThread, timerLocal, "Init log path file: @elapsed");
                            //

                            LogInfo(queueThread, "Message {0}, Queue: {1}, Provider: {2}, ConsoleId: {3}, Instance: {4}, Server: {5}, Ip: {6}", messageId, configQueue.QueueName, messageQueueProvider, Config.ConsoleId, Config.InstanceIdentifier, Config.LocalHostName, Config.LocalIPAddress);

                            // LETTURA MESSAGGIO DA DATABASE
                            timerLocal = StartTimer();
                            Exception deserializeMessageQueueException = null;
                            if (IsVolatile)
                            {
                                existingMessageQueue = RuntimeAssemblyResolver.DeserializeMessageQueue(ea.Body, out deserializeMessageQueueException);
                            }
                            else
                            {
                                existingMessageQueue = DAL.ArubaMessageBrokerDal.GetMessageQueue(messageId);
                            }
                            if (existingMessageQueue == null)
                            {
                                processable = false;
                                skip = true;
                                if (deserializeMessageQueueException != null)
                                    noProcessableReason = string.Format("Error deserializing message: {0}", deserializeMessageQueueException.ToStringEx());
                                else
                                    noProcessableReason = string.Format("Error Message {0} not found in database", messageId);
                            }
                            StopTimerAndLog(queueThread, timerLocal, "Reading message queue from db: @elapsed");
                            //

                            // CHECK IF IS OLD SYNC MESSAGE AND DISCARD
                            if (processable)
                            {
                                if (!existingMessageQueue.IsAsync)
                                {
                                    if (existingMessageQueue.InsertedSec.HasValue && existingMessageQueue.InsertedSec > Config.CheckWfSyncMaxInsertedSec)
                                    {
                                        processable = false;
                                        skip = true;
                                        noProcessableReason = string.Format("Message {0} discarted, inserted from {1} seconds (max {2})", messageId, existingMessageQueue.InsertedSec, Config.CheckWfSyncMaxInsertedSec);
                                    }
                                }
                            }
                            //

                            // INITIAL PREPARATION
                            if (processable)
                            {
                                // LOAD WORKFLOW OPTIONS
                                timerLocal = StartTimer();
                                workflowOperationOptions = DAL.ArubaMessageBrokerDal.GetWorkflowOperationOptions(existingMessageQueue.WorkflowClassName, existingMessageQueue.CompanyID);
                                WorkflowOperationOption workflowOperationOption = null;
                                if (workflowOperationOptions != null)
                                    workflowOperationOption = workflowOperationOptions.Where(x => string.IsNullOrEmpty(x.OperationClassName)).FirstOrDefault();
                                StopTimerAndLog(queueThread, timerLocal, "Load options: @elapsed");

                                // CURRENT ATTEMP
                                currentAttemp = existingMessageQueue.CurrentAttemp.GetValueOrDefault(0);
                                existingMessageQueue.CurrentAttemp = currentAttemp;

                                // MAX ATTEMP
                                maxAttemps = existingMessageQueue.MaxAttemps.GetValueOrDefault(0);
                                if (maxAttemps == 0)
                                {
                                    if (workflowOperationOption != null)
                                    {
                                        maxAttemps = workflowOperationOption.MaxAttemps;
                                    }
                                }
                                existingMessageQueue.MaxAttemps = maxAttemps;

                                // NEXT ATTEMP DELAY SEC
                                nextAttempDelaySec = existingMessageQueue.NextAttempDelaySec.GetValueOrDefault(0);
                                if (nextAttempDelaySec == 0)
                                {
                                    if (workflowOperationOption != null)
                                    {
                                        nextAttempDelaySec = workflowOperationOption.NextAttempDelaySec;
                                    }
                                }
                                existingMessageQueue.NextAttempDelaySec = nextAttempDelaySec;

                                // IS TO RETRY
                                isToRetry = existingMessageQueue.IsToRetry.GetValueOrDefault(false);

                                // CURRENT STEP
                                currentStep = existingMessageQueue.CurrentStep.GetValueOrDefault(0);
                            }
                            //

                            // CHECK ALLREADY RUNNING OR SUCCESS
                            if (processable)
                            {
                                if (existingMessageQueue.IsProcessed)
                                {
                                    // Anomaly Cases if IsRunning
                                    // - Console is killed and rabbit resend message (IsRunning is remain true)
                                    // - Rabbit cluster is broken and resend messages and currently running
                                    if (existingMessageQueue.IsRunning)
                                    {
                                        if (existingMessageQueue.IsAsync)
                                        {
                                            // if allready running in async then check if can be reprocessed
                                            if (existingMessageQueue.CheckRunningEffective(Config.CheckWfRunningEffectiveSec))
                                            {
                                                // if effectively running (update date in few seconds)
                                                // no process but no skip also
                                                // so the message will resend in 10 minutes and reevaluate the state
                                                processable = false;
                                                skip = false;
                                                noProcessableReason = string.Format("Warning MessageQueue {0} is already running and async, so in err and resend", messageId);
                                            }
                                            else if(!IsVolatile)
                                            {
                                                // if no effectively running then recovery the message
                                                // reexecute wf from last operation

                                                // UPDATE FIX ISRUNNING - RECOVERY MESSAGE
                                                timerLocal = StartTimer();
                                                DAL.ArubaMessageBrokerDal.UpdateMessageQueueFixIsRunning(messageId);
                                                StopTimerAndLog(queueThread, timerLocal, "Update fix IsRunning to db: @elapsed");

                                                existingMessageQueue.IsRunning = false;
                                                //

                                                processable = true;
                                            }
                                        }
                                        else
                                        {
                                            // if already running in sync discard message
                                            processable = false;
                                            skip = true;
                                            noProcessableReason = string.Format("Warning MessageQueue {0} is already running and sync, so discard", messageId);
                                        }
                                    }
                                    else if (existingMessageQueue.IsSuccess.GetValueOrDefault())
                                    {
                                        processable = false;
                                        skip = true;
                                        noProcessableReason = string.Format("Warning MessageQueue {0} is already processed succesfully", messageId);
                                    }
                                    else
                                    {
                                        // if already processed and sync or not to retry
                                        if (!existingMessageQueue.IsAsync || !existingMessageQueue.IsToRetry.GetValueOrDefault(false))
                                        {
                                            processable = false;
                                            skip = true;
                                            noProcessableReason = string.Format("Warning MessageQueue {0} is already processed and is sync or not to retry", messageId);
                                        }
                                        else
                                        {
                                            // reprocess the message async
                                            // reexecute wf from last operation
                                            processable = true;
                                        }
                                    }
                                }
                            }
                            //

                            // CHECK MESSAGE RETRY DELAY
                            if (processable)
                            {
                                if (existingMessageQueue.IsAsync)
                                {
                                    if (existingMessageQueue.IsToRetry.GetValueOrDefault(false))
                                    {
                                        var endDate = existingMessageQueue.EndDate;
                                        if (endDate.HasValue)
                                        {
                                            var previousExecutionSec = (DateTime.Now - endDate.Value).TotalSeconds;
                                            if (previousExecutionSec < nextAttempDelaySec)
                                            {
                                                waitForRetrySec = nextAttempDelaySec - previousExecutionSec;
                                            }
                                        }

                                        if (waitForRetrySec > 0)
                                        {
                                            processable = false;
                                            skip = false;
                                            mustWaitForRetry = true;
                                            noProcessableReason = string.Format("Message {0} is to retry but must wait {1} seconds", messageId, waitForRetrySec);
                                        }
                                        else
                                        {
                                            SetRetryWorking(queueThread);
                                        }
                                    }
                                }
                            }
                            //

                            //////////////////////////////////////////////////
                            //////////////////////////////////////////////////
                            //////////////////////////////////////////////////

                            // CURRENT ATTEMP
                            if (!mustWaitForRetry)
                            {
                                currentAttemp = currentAttemp + 1;
                                if (existingMessageQueue != null)
                                    existingMessageQueue.CurrentAttemp = currentAttemp;
                            }
                            //

                            // UPDATE STATE START INFO
                            if (!mustWaitForRetry)
                            {
                                if (existingMessageQueue != null)
                                {
                                    timerLocal = StartTimer();
                                    if (IsVolatile && DAL.ArubaMessageBrokerDal.UpdateMessageQueueVolatileStateStart(ref existingMessageQueue, messageId, currentAttemp, currentStep, maxAttemps, messageQueueProvider))
                                    {
                                        isInitialStartInfoUpdated = true;
                                    }
                                    else if (!IsVolatile && DAL.ArubaMessageBrokerDal.UpdateMessageQueueStateStart(messageId, currentAttemp, currentStep, maxAttemps, messageQueueProvider))
                                    {
                                        isInitialStartInfoUpdated = true;

                                        // START STAY ALIVE WORKER
                                        stayAliveActionTimer = new ActionTimer(() => UpdateMessageQueueStayAliveWorker(messageId), Config.UpdateWfStayAlivePollingSec, Config.UpdateWfStayAlivePollingSec);
                                        //
                                    }
                                    else
                                    {
                                        processable = false;
                                        skip = false;
                                        noProcessableReason = string.Format("Error Starting Message {0}, probably it is allready started by another thread", messageId);
                                    }
                                    StopTimerAndLog(queueThread, timerLocal, "Update state start to db: @elapsed");
                                }
                            }
                            //

                            // CHECK VALID MESSAGE
                            if (processable)
                            {
                                if (string.IsNullOrEmpty(existingMessageQueue.MessageBrokerRequest))
                                {
                                    processable = false;
                                    skip = true;
                                    noProcessableReason = string.Format("Error Message {0} not have MessageBrokerRequest", messageId);
                                }
                            }
                            //

                            // DESERIALIZE MESSAGGE FROM DATABASE
                            if (processable)
                            {
                                timerLocal = StartTimer();
                                Exception deserializeException;
                                message = RuntimeAssemblyResolver.DeserializeMessage(existingMessageQueue.MessageBrokerRequest, out deserializeException);
                                StopTimerAndLog(queueThread, timerLocal, "Decode message {0}: @elapsed", messageId);
                                if (message == null)
                                {
                                    processable = false;
                                    skip = true;
                                    noProcessableReason = string.Format("Error deserializing message: {0}", deserializeException.ToStringEx());
                                }
                                else
                                {
                                    message.MessageId = messageId;
                                    // OVERWRITTEN WorkflowClassAssembly e WorkflowClassName
                                    if (!string.IsNullOrEmpty(existingMessageQueue.WorkflowClassAssembly))
                                        message.WorkflowClassAssembly = existingMessageQueue.WorkflowClassAssembly;
                                    if (!string.IsNullOrEmpty(existingMessageQueue.WorkflowClassName))
                                        message.WorkflowClassName = existingMessageQueue.WorkflowClassName;
                                }
                            }
                            //

                            // INSTANTIATE WORKFLOW OBJECT
                            if (processable)
                            {
                                timerLocal = StartTimer();
                                try
                                {
                                    workflow = RuntimeAssemblyResolver.GetWorkflowObject(message);
                                    processable = true;
                                    StopTimerAndLog(queueThread, timerLocal, "Dynamic load class {0} from assembly {1}: @elapsed", message.WorkflowClassName, message.WorkflowClassAssembly);
                                }
                                catch (Exception ex)
                                {
                                    processable = false;
                                    noProcessableReason = string.Format("Error loading class {0}, from assembly {1}: {2}", message.WorkflowClassName, message.WorkflowClassAssembly, ex.ToString());
                                    StopTimerAndLog(queueThread, timerLocal, "Dynamic load class {0} from assembly {1} with error: @elapsed", message.WorkflowClassName, message.WorkflowClassAssembly);
                                }
                            }
                            //

                            // LOAD WORKFLOW STATE
                            if (processable)
                            {
                                timerLocal = StartTimer();
                                workflow.LoadStateFromMessageQueue(existingMessageQueue, workflowOperationOptions);
                                StopTimerAndLog(queueThread, timerLocal, "Load workflow state: @elapsed");
                            }
                            //

                            // RUN WORKFLOW
                            if (processable)
                            {
                                // PROCESSABLE

                                // UPDATE MESSAGE QUEUE - INSERT OPERATIONS DETAILS
                                timerLocal = StartTimer();
                                if (IsVolatile)
                                {
                                    DAL.ArubaMessageBrokerDal.UpdateMessageQueueVolatile(ref existingMessageQueue, workflow);
                                }
                                else
                                {
                                    DAL.ArubaMessageBrokerDal.UpdateMessageQueue(workflow);
                                }
                                StopTimerAndLog(queueThread, timerLocal, "Update message queue from workflow object: @elapsed");
                                //

                                //////// UPDATE MESSAGE QUEUE STATE START
                                //////timerLocal = StartTimer();
                                //////DAL.ArubaMessageBrokerDal.UpdateMessageQueueStateStart(workflow, messageQueueProvider);
                                //////StopTimerAndLog(queueThread, timerLocal, "Update state start to db: @elapsed");
                                ////////

                                // EXECUTE WORKFLOW
                                timerLocal = StartTimer();
                                try
                                {
                                    if (IsVolatile)
                                    {
                                        workflow.OnStepNotify = (operation, notifyType) => { OnStepNotifyVolatile(queueThread, operation, notifyType, ref existingMessageQueue); };
                                    }
                                    else
                                    {
                                        workflow.OnStepNotify = (operation, notifyType) => { OnStepNotify(queueThread, operation, notifyType); };
                                    }
                                    workflow.OnExecuteWorkflow = (messageBrokerRequest) => { return OnExecuteWorkflow(queueThread, messageBrokerRequest); };
                                    workflow.Run();

                                    // SET RESULT
                                    if (workflow.IsSuccess)
                                    {
                                        response.Success = true;
                                        response.ResultValue = workflow.GetResultJson();
                                    }
                                    else
                                    {
                                        response.Success = false;

                                        try
                                        {
                                            response.ResultValue = workflow.GetResultJson();
                                        }
                                        catch { }
                                        
                                        response.Error = workflow.Error;
                                    }
                                }
                                catch (WorkflowOperationException wex)
                                {
                                    response.Success = false;
                                    response.Error = wex;
                                }
                                catch (Exception ex)
                                {
                                    response.Success = false;
                                    response.Error = new WorkflowOperationException(MessageCodesSystem.ERR_SYS_MSGBROKER_SERVER, ex);
                                }
                                StopTimerAndLog(queueThread, timerLocal, "Executing workflow {0}: @elapsed", message.WorkflowClassName);
                                //

                                // IS TO RETRY
                                isToRetry = workflow.IsToRetry;

                                // UPDATE MESSAGE QUEUE STATE FINISH
                                timerLocal = StartTimer();
                                if (IsVolatile)
                                {
                                    DAL.ArubaMessageBrokerDal.UpdateMessageQueueStateFinishVolatile(ref existingMessageQueue, workflow);
                                }
                                else
                                {
                                    DAL.ArubaMessageBrokerDal.UpdateMessageQueueStateFinish(workflow);
                                }
                                StopTimerAndLog(queueThread, timerLocal, "Updating state finish: @elapsed");
                                //
                            }
                            else
                            {
                                // NOT PROCESSABLE

                                // IS TO RETRY
                                if (existingMessageQueue != null && existingMessageQueue.IsAsync)
                                {
                                    // isToRetry
                                    if (currentAttemp < maxAttemps)
                                        isToRetry = true;
                                    else
                                        isToRetry = false;
                                }
                                else
                                {
                                    isToRetry = false;
                                }
                                //

                                if (isInitialStartInfoUpdated)
                                {
                                    if (IsVolatile)
                                    {
                                        DAL.ArubaMessageBrokerDal.UpdateMessageQueueVolatileStateFinishWithSysError(ref existingMessageQueue, messageId, noProcessableReason, isToRetry, nextAttempDelaySec);
                                    }
                                    else
                                    {
                                        DAL.ArubaMessageBrokerDal.UpdateMessageQueueStateFinishWithSysError(messageId, noProcessableReason, isToRetry, nextAttempDelaySec);
                                    }

                                    LogError(queueThread, "Error processing message {0}, Reason: {1}", messageId, noProcessableReason);
                                }
                                else
                                {
                                    LogError(queueThread, "Warning processing message {0}, Reason: {1}", messageId, noProcessableReason);
                                }

                                response.Success = false;
                                response.Error = new WorkflowOperationException(MessageCodesSystem.ERR_SYS_MSGBROKER_SERVER, noProcessableReason);
                            }
                            //
                        }
                        catch (Exception ex)
                        {
                            // IS TO RETRY
                            if (existingMessageQueue != null && existingMessageQueue.IsAsync)
                            {
                                // isToRetry
                                if (currentAttemp < maxAttemps)
                                    isToRetry = true;
                                else
                                    isToRetry = false;
                            }
                            else
                            {
                                isToRetry = false;
                            }
                            //

                            if (isInitialStartInfoUpdated)
                            {
                                if (IsVolatile)
                                {
                                    DAL.ArubaMessageBrokerDal.UpdateMessageQueueVolatileStateFinishWithSysError(ref existingMessageQueue, messageId, ex.ToString(), isToRetry, nextAttempDelaySec);
                                }
                                else
                                {
                                    DAL.ArubaMessageBrokerDal.UpdateMessageQueueStateFinishWithSysError(messageId, ex.ToString(), isToRetry, nextAttempDelaySec);
                                }
                            }

                            response.Success = false;
                            response.Error = new WorkflowOperationException(MessageCodesSystem.ERR_SYS_MSGBROKER_SERVER, ex);

                            LogError(queueThread, "Error processing message {0}, {1}", messageId, ex.ToString());
                        }

                        // STOP STAY ALIVE
                        if (stayAliveActionTimer != null)
                            stayAliveActionTimer.Stop();

                        // INVIO RISPOSTA SE RICHIESTA
                        try
                        {
                            if (messageProps.IsReplyToPresent())
                            {
                                LogInfo(queueThread, "Response to message {0} to queue: {1}", messageId, messageProps.ReplyTo);

                                var replyProps = channel.CreateBasicProperties();
                                replyProps.MessageId = Guid.NewGuid().ToString();
                                replyProps.CorrelationId = messageProps.CorrelationId;

                                timerLocal = StartTimer();
                                var responseBytes = JsonSerializer.ObjectToBytes(response);

                                channel.BasicPublish("", messageProps.ReplyTo, replyProps, responseBytes);
                                StopTimerAndLog(queueThread, timerLocal, "Send response: @elapsed");
                            }
                        }
                        catch (Exception ex)
                        {
                            LogError(queueThread, "Error responding to message {0}, {1}", messageId, ex.ToString());
                        }
                        //

                        // ACKNOWLEDGE DEL MESSAGGIO
                        try
                        {
                            if (response.Success)
                            {
                                channel.BasicAck(ea.DeliveryTag, false);
                                LogInfo(queueThread, "Message {0} complete succesfully", messageId);
                            }
                            else
                            {
                                // Se è sincrono o se è da scartare (skip) o se non è da riprovare
                                if ((existingMessageQueue != null && !existingMessageQueue.IsAsync) || skip || !isToRetry)
                                {
                                    channel.BasicAck(ea.DeliveryTag, false);
                                    LogError(queueThread, "Message {0} terminate with errors (NO TO RETRY): {1}, {2}, {3}", messageId, response.ResultCode, response.ResultMessage, response.ResultSystemMessage);
                                }
                                else
                                {
                                    if (IsVolatile)
                                    {
                                        // VOLATILE TO RETRY
                                        // Discard message
                                        channel.BasicAck(ea.DeliveryTag, false);
                                        // Manual reenqueue message in dead letter queue
                                        var properties = channel.CreateBasicProperties();
                                        properties.DeliveryMode = 2; // Persistent
                                        properties.ContentType = "application/json";
                                        properties.ContentEncoding = "utf-8";
                                        properties.MessageId = Guid.NewGuid().ToString();
                                        if (properties.Headers == null)
                                            properties.Headers = new Dictionary<string, object>();
                                        properties.Headers.Add("IsVolatile", "true");
                                        var byteMessage = JsonSerializer.ObjectToBytes(existingMessageQueue);
                                        channel.BasicPublish(configQueue.ExchangeNameDL, "", properties, byteMessage);
                                    }
                                    else
                                    {
                                        channel.BasicNack(ea.DeliveryTag, false, false);
                                    }
                                    LogError(queueThread, "Message {0} terminate with errors (TO RETRY): {1}, {2}, {3}", messageId, response.ResultCode, response.ResultMessage, response.ResultSystemMessage);
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            LogError(queueThread, "Error on ACKNOWLEDGE message {0}, {1}", messageId, ex.ToString());
                        }
                        //

                        SetEndWorking(queueThread, response.Success);
                        StopTimerAndLog(queueThread, timerGlobal, "Message {0} elapsed time: @elapsed", messageId);
                    }
                }
            }
            catch (Exception ex)
            {
                SetEndWorking(queueThread, false);
                StopTimer(timerGlobal);
                LogError(queueThread, "Error processing RabbitMQ messages: {0}", ex.ToString());
                return;
            }
        }

        public static void OnStepNotify(QueueThread queueThread, IOperationBase operation, enNotifyType notifyType)
        {
            // NOTIFICHE OPERAZIONI
            var timer = StartTimer();
            DAL.ArubaMessageBrokerDal.UpdateMessageQueueStepNotify(operation, notifyType);
            var message = operation.ParentWorkflow != null ? operation.ParentWorkflow.Message : null;
            StopTimerAndLog(queueThread, timer, "Update step notify to db ({0} - {1} - {2} - {3}): @elapsed", message != null ? message.WorkflowClassName : "", operation.StepNumber, operation.GetType().Name, notifyType.ToStringEx());
        }

        public static void OnStepNotifyVolatile(QueueThread queueThread, IOperationBase operation, enNotifyType notifyType, ref MessageQueue messageQueue)
        {
            // NOTIFICHE OPERAZIONI
            var timer = StartTimer();
            DAL.ArubaMessageBrokerDal.UpdateMessageQueueVolatileStepNotify(ref messageQueue, operation, notifyType);
            var message = operation.ParentWorkflow != null ? operation.ParentWorkflow.Message : null;
            StopTimerAndLog(queueThread, timer, "Update step notify to db ({0} - {1} - {2} - {3}): @elapsed", message != null ? message.WorkflowClassName : "", operation.StepNumber, operation.GetType().Name, notifyType.ToStringEx());
        }

        public static MessageBrokerResponse OnExecuteWorkflow(QueueThread queueThread, MessageBrokerRequest messageBrokerRequest)
        {
            // ACCODA UN WORKFLOW DA UN WORKFLOW
            var timer = StartTimer();
            var producer = new Aruba.MessageBrokerSystem.Client.Producer();
            var response = producer.EnqueueMessage(messageBrokerRequest);
            StopTimerAndLog(queueThread, timer, "Queue workflow ({0}): @elapsed", messageBrokerRequest != null ? messageBrokerRequest.WorkflowClassName : "");
            return response;
        }

        public static void UpdateMessageQueueStayAliveWorker(int messageId)
        {
            try
            {
                DAL.ArubaMessageBrokerDal.UpdateMessageQueueStayAlive(messageId);
            }
            catch { }
        }

        public static Stopwatch StartTimer()
        {
            var timer = new Stopwatch();
            timer.Start();
            return timer;
        }

        public static void StopTimer(Stopwatch timer)
        {
            if (timer != null)
                if (timer.IsRunning)
                    timer.Stop();
        }

        public static void StopTimerAndLog(QueueThread queueThread, Stopwatch timer, string text, params object[] args)
        {
            StopTimer(timer);
            LogInfo(queueThread, text.Replace("@elapsed", timer.Elapsed.ToString()), args);
        }


    }
}
