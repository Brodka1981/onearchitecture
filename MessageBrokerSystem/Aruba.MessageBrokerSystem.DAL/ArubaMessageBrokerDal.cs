using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.MessageBrokerSystem.DAL
{
    public static class ArubaMessageBrokerDal
    {
        public static string ConsoleId { get; set; }

        private static string _connectionString;
        public static string ConnectionString
        {
            get
            {
                if (string.IsNullOrEmpty(_connectionString))
                    _connectionString = ConfigurationManager.ConnectionStrings["ArubaMessageBroker"].ConnectionString;
                return _connectionString;
            }
        }

        private static string _connectionStringWebApiLog;
        public static string ConnectionStringWebApiLog
        {
            get
            {
                if (string.IsNullOrEmpty(_connectionStringWebApiLog))
                    _connectionStringWebApiLog = ConfigurationManager.ConnectionStrings["ArubaWebApiLog"].ConnectionString;
                return _connectionStringWebApiLog;
            }
        }

        public static void RefreshConfigurationSections()
        {
            _connectionString = null;
        }

        private static object _lock = new object();
        private static object _lock2 = new object();
        private static object _lock3 = new object();
        private static object _lock4 = new object();
        public static string LastReloadCacheKey = null;
        public static DateTime? LastReloadCacheDate = null;
        private static List<ConfigQueue> _configQueues;
        private static List<MapperWebApiWorkflow> _mapperWebApiWorkflows;
        private static List<MapperWorkflowQueue> _mapperWorkflowQueues;
        private static List<WorkflowOperationOption> _workflowOperationOptions;

        private static string _localIPAddress = GetLocalIPAddress();
        public static string LocalIPAddress
        {
            get
            {
                return _localIPAddress;
            }
        }

        private static string _localHostName = GetLocalHostName();
        public static string LocalHostName
        {
            get
            {
                return _localHostName;
            }
        }

        public static List<ConfigQueue> GetConfigQueues(bool useCache = true)
        {
            if (_configQueues == null || !useCache)
            {
                lock (_lock)
                {
                    if (_configQueues == null || !useCache)
                    {
                        var items = new List<ConfigQueue>();

                        using (var connection = new System.Data.SqlClient.SqlConnection(ConnectionString))
                        {
                            using (var command = connection.CreateCommand())
                            {
                                string query = "select * from ConfigQueue where IsEnabled = 1";
                                command.CommandText = query;
                                command.Connection.Open();
                                using (var r = command.ExecuteReader())
                                {
                                    while (r.Read())
                                    {
                                        items.Add(new ConfigQueue(
                                            r["Name"].ToStringEx(),
                                            r["IsEnabled"].ToBool(), r["IsDefault"].ToBool(), r["ConsumerInstances"].ToInt(),
                                            r["ExchangeName"].ToStringEx(), r["QueueName"].ToStringEx(),
                                            r["ExchangeNameDL"].ToStringEx(), r["QueueNameDL"].ToStringEx(),
                                            r["DeadLetterQueueTTLSec"].ToInt(),
                                            r["IsVolatile"].ToBool(false)
                                            ));
                                    }
                                }
                            }
                        }
                        _configQueues = items;
                    }
                }
            }
            return _configQueues;
        }

        public static MessageQueue GetMessageQueue(int messageId)
        {
            MessageQueue messageQueue = null;
            using (var connection = new System.Data.SqlClient.SqlConnection(ConnectionString))
            {
                connection.Open();
                using (var command = connection.CreateCommand())
                {
                    string query = "select *, datediff(s, UpdateDate, getdate()) LastUpdateSec, datediff(s, InsertDate, getdate()) InsertedSec ";
                    query += " from MessageQueue ";
                    query += " where MessageID = @MessageID";
                    command.CommandText = query;

                    command.Parameters.AddParameter("@MessageID", messageId);

                    using (var r = command.ExecuteReader())
                    {
                        if (r.Read())
                        {
                            messageQueue = new MessageQueue();

                            messageQueue.MessageID = r["MessageID"].ToInt();
                            messageQueue.WorkflowClassAssembly = r["WorkflowClassAssembly"].ToStringEx();
                            messageQueue.WorkflowClassName = r["WorkflowClassName"].ToStringEx();
                            messageQueue.WorkflowParameters = r["WorkflowParameters"].ToStringEx();
                            messageQueue.MessageBrokerRequest = r["MessageBrokerRequest"].ToStringEx();
                            messageQueue.IsAsync = r["IsAsync"].ToBool();
                            messageQueue.CanReverse = r["CanReverse"].ToBoolNull();
                            messageQueue.CanRetry = r["CanRetry"].ToBoolNull();
                            messageQueue.MaxAttemps = r["MaxAttemps"].ToIntNull();
                            messageQueue.CurrentAttemp = r["CurrentAttemp"].ToIntNull();
                            messageQueue.TotalSteps = r["TotalSteps"].ToIntNull();
                            messageQueue.CurrentStep = r["CurrentStep"].ToIntNull();
                            messageQueue.InsertDate = r["InsertDate"].ToDateTime();
                            messageQueue.UpdateDate = r["UpdateDate"].ToDateTimeNull();
                            messageQueue.StartDate = r["StartDate"].ToDateTimeNull();
                            messageQueue.EndDate = r["EndDate"].ToDateTimeNull();
                            messageQueue.IsProcessed = r["IsProcessed"].ToBool();
                            messageQueue.IsRunning = r["IsRunning"].ToBool();
                            messageQueue.IsReversing = r["IsReversing"].ToBool();
                            messageQueue.IsSuccess = r["IsSuccess"].ToBoolNull();
                            messageQueue.HasError = r["HasError"].ToBoolNull();
                            messageQueue.Error = r["Error"].ToStringEx();
                            messageQueue.HasReverseError = r["HasReverseError"].ToBoolNull();
                            messageQueue.ReverseError = r["ReverseError"].ToStringEx();
                            messageQueue.IsReversed = r["IsReversed"].ToBoolNull();
                            messageQueue.IsToRetry = r["IsToRetry"].ToBoolNull();
                            messageQueue.NextAttempDelaySec = r["NextAttempDelaySec"].ToIntNull();

                            messageQueue.ReferenceId = r["ReferenceID"].ToIntNull();
                            messageQueue.ReferenceValue = r["ReferenceValue"].ToStringEx();
                            messageQueue.ClientIP = r["ClientIP"].ToStringEx();
                            messageQueue.AppName = r["AppName"].ToStringEx();
                            messageQueue.Login = r["Login"].ToStringEx();
                            messageQueue.CompanyID = r["CompanyID"].ToIntNull();
                            messageQueue.SessionID = r["SessionID"].ToStringEx();
                            messageQueue.RequestID = r["RequestID"].ToStringEx();
                            messageQueue.Controller = r["Controller"].ToStringEx();
                            messageQueue.Action = r["Action"].ToStringEx();
                            messageQueue.Version = r["Version"].ToStringEx();

                            messageQueue.Result = r["Result"].ToStringEx();
                            messageQueue.ParentMessageID = r["ParentMessageID"].ToIntNull();

                            messageQueue.InitialMsgProvider = r["InitialMsgProvider"].ToStringEx();
                            messageQueue.MsgProvider = r["MsgProvider"].ToStringEx();
                            messageQueue.ServerIP = r["ServerIP"].ToStringEx();
                            messageQueue.ConsoleID = r["ConsoleID"].ToStringEx();
                            messageQueue.CallerIP = r["CallerIP"].ToStringEx();

                            messageQueue.LastUpdateSec = r["LastUpdateSec"].ToIntNull();
                            messageQueue.InsertedSec = r["InsertedSec"].ToIntNull();
                        }
                    }
                }

                if (messageQueue != null)
                {
                    using (var command = connection.CreateCommand())
                    {
                        string query = "select * from MessageQueueDetail ";
                        query += " where MessageID = @MessageID";
                        query += " order by Step ";
                        command.CommandText = query;

                        command.Parameters.AddWithValue("@MessageID", messageId);

                        using (var r = command.ExecuteReader())
                        {
                            while (r.Read())
                            {
                                var messageQueueDetail = new MessageQueueDetail();
                                messageQueueDetail.MessageID = r["MessageID"].ToInt();
                                messageQueueDetail.Step = r["Step"].ToInt();
                                messageQueueDetail.OperationClassName = r["OperationClassName"].ToStringEx();
                                messageQueueDetail.OperationParameters = r["OperationParameters"].ToStringEx();
                                messageQueueDetail.CanReverse = r["CanReverse"].ToBoolNull();
                                messageQueueDetail.CanRetry = r["CanRetry"].ToBoolNull();
                                messageQueueDetail.MaxAttemps = r["MaxAttemps"].ToIntNull();
                                messageQueueDetail.CurrentAttemp = r["CurrentAttemp"].ToIntNull();
                                messageQueueDetail.InsertDate = r["InsertDate"].ToDateTime();
                                messageQueueDetail.UpdateDate = r["UpdateDate"].ToDateTimeNull();
                                messageQueueDetail.StartDate = r["StartDate"].ToDateTimeNull();
                                messageQueueDetail.EndDate = r["EndDate"].ToDateTimeNull();
                                messageQueueDetail.IsProcessed = r["IsProcessed"].ToBool();
                                messageQueueDetail.IsRunning = r["IsRunning"].ToBool();
                                messageQueueDetail.IsReversing = r["IsReversing"].ToBool();
                                messageQueueDetail.IsSuccess = r["IsSuccess"].ToBoolNull();
                                messageQueueDetail.HasError = r["HasError"].ToBoolNull();
                                messageQueueDetail.Error = r["Error"].ToStringEx();
                                messageQueueDetail.HasReverseError = r["HasReverseError"].ToBoolNull();
                                messageQueueDetail.ReverseError = r["ReverseError"].ToStringEx();
                                messageQueueDetail.IsReversed = r["IsReversed"].ToBoolNull();
                                messageQueueDetail.IsToRetry = r["IsToRetry"].ToBoolNull();
                                messageQueueDetail.NextAttempDelaySec = r["NextAttempDelaySec"].ToIntNull();
                                messageQueueDetail.Result = r["Result"].ToStringEx();
                                messageQueueDetail.ObjectState = r["ObjectState"].ToStringEx();

                                messageQueue.MessageQueueDetails.Add(messageQueueDetail);
                            }
                        }
                    }
                }
            }
            return messageQueue;
        }

        public static int? InsertMessageQueue(MessageBrokerRequest message, string msgProvider)
        {
            using (var connection = new System.Data.SqlClient.SqlConnection(ConnectionString))
            {
                connection.Open();
                using (var command = connection.CreateCommand())
                {
                    string query = "exec USP_MessageQueue_Insert3 @WorkflowClassAssembly, @WorkflowClassName, @WorkflowParameters, @MessageBrokerRequest, @ParentMessageID, @IsAsync, @ReferenceID, @ReferenceValue, @ClientIP, @AppName, @Login, @CompanyID, @SessionID, @RequestID, @Controller, @Action, @Version, @QueueConfigName, @MsgProvider, @CallerIP";
                    command.CommandText = query;

                    command.Parameters.AddParameter("@WorkflowClassAssembly", message.WorkflowClassAssembly);
                    command.Parameters.AddParameter("@WorkflowClassName", message.WorkflowClassName);
                    command.Parameters.AddParameter("@WorkflowParameters", message.GetWorkflowParametersJson());

                    command.Parameters.AddParameter("@MessageBrokerRequest", message.GetJson());
                    command.Parameters.AddParameter("@ParentMessageID", message.ParentMessageId);

                    command.Parameters.AddParameter("@IsAsync", message.IsAsync);

                    command.Parameters.AddParameter("@ReferenceID", message.ReferenceId);
                    command.Parameters.AddParameter("@ReferenceValue", message.ReferenceValue);
                    command.Parameters.AddParameter("@ClientIP", message.ClientIP);
                    command.Parameters.AddParameter("@AppName", message.AppName);
                    command.Parameters.AddParameter("@Login", message.Login);
                    command.Parameters.AddParameter("@CompanyID", message.CompanyID);
                    command.Parameters.AddParameter("@SessionID", message.SessionID);
                    command.Parameters.AddParameter("@RequestID", message.RequestID);
                    command.Parameters.AddParameter("@Controller", message.Controller);
                    command.Parameters.AddParameter("@Action", message.Action);
                    command.Parameters.AddParameter("@Version", message.Version);
                    command.Parameters.AddParameter("@QueueConfigName", message.QueueConfigName);

                    command.Parameters.AddParameter("@MsgProvider", msgProvider);
                    command.Parameters.AddParameter("@CallerIP", LocalIPAddress);


                    using (var r = command.ExecuteReader())
                    {
                        if (r.Read())
                            return r["MessageID"].ToIntNull();
                        else
                            throw new Exception("Error in insert MessageQueue, MessageID is null");
                    }
                }
            }
        }

        public static MessageQueue InsertMessageQueueVolatile(MessageBrokerRequest message, string msgProvider)
        {
            MessageQueue messageQueue = new MessageQueue();

            messageQueue.MessageID = -1;
            messageQueue.WorkflowClassAssembly = message.WorkflowClassAssembly;
            messageQueue.WorkflowClassName = message.WorkflowClassName;
            messageQueue.WorkflowParameters = message.GetWorkflowParametersJson();

            messageQueue.MessageBrokerRequest = message.GetJson();
            messageQueue.ParentMessageID = message.ParentMessageId;

            messageQueue.IsAsync = message.IsAsync;

            messageQueue.ReferenceId = message.ReferenceId;
            messageQueue.ReferenceValue = message.ReferenceValue;
            messageQueue.ClientIP = message.ClientIP;
            messageQueue.AppName = message.AppName;
            messageQueue.Login = message.Login;
            messageQueue.CompanyID = message.CompanyID;
            messageQueue.SessionID = message.SessionID;
            messageQueue.RequestID = message.RequestID;
            messageQueue.Controller = message.Controller;
            messageQueue.Action = message.Action;
            messageQueue.Version = message.Version;
            messageQueue.QueueConfigName = message.QueueConfigName;

            messageQueue.MsgProvider = msgProvider;
            messageQueue.CallerIP = LocalIPAddress;

            messageQueue.InsertDate = DateTime.Now;
            messageQueue.IsProcessed = false;
            messageQueue.IsRunning = false;
            messageQueue.IsReversing = false;

            return messageQueue;
        }

        public static void UpdateMessageQueue(IWorkflowBase workflow)
        {
            using (var connection = new System.Data.SqlClient.SqlConnection(ConnectionString))
            {
                connection.Open();

                using (var command = connection.CreateCommand())
                {
                    string query = "exec USP_MessageQueue_Update @MessageID, @CanReverse, @CanRetry, @TotalSteps, @MaxAttemps, @NextAttempDelaySec";
                    command.CommandText = query;

                    command.Parameters.AddParameter("@MessageID", workflow.Message.MessageId);

                    command.Parameters.AddParameter("@CanReverse", workflow.CanReverse);
                    command.Parameters.AddParameter("@CanRetry", workflow.CanRetry);
                    command.Parameters.AddParameter("@TotalSteps", workflow.TotalSteps);
                    command.Parameters.AddParameter("@MaxAttemps", workflow.MaxAttemps);
                    command.Parameters.AddParameter("@NextAttempDelaySec", workflow.NextAttempDelaySec);

                    var affectedRows = command.ExecuteNonQuery();
                    //if (affectedRows != 1)
                    //    throw new Exception("Invalid Update Affected Rows");
                }

                foreach (var step in workflow.Steps)
                {
                    using (var command = connection.CreateCommand())
                    {
                        string query = "exec USP_MessageQueueDetail_Insert @MessageID, @Step, @OperationClassName, @OperationParameters, @CanReverse, @CanRetry, @CurrentAttemp, @MaxAttemps, @NextAttempDelaySec";
                        command.CommandText = query;

                        command.Parameters.AddParameter("@MessageID", workflow.Message.MessageId);
                        command.Parameters.AddParameter("@Step", step.StepNumber);

                        command.Parameters.AddParameter("@OperationClassName", step.GetType().FullName);
                        command.Parameters.AddParameter("@OperationParameters", step.GetOperationParametersJson());
                        command.Parameters.AddParameter("@CanReverse", step.CanReverse);
                        command.Parameters.AddParameter("@CanRetry", step.CanRetry);
                        command.Parameters.AddParameter("@CurrentAttemp", step.CurrentAttemp);
                        command.Parameters.AddParameter("@MaxAttemps", step.MaxAttemps);
                        command.Parameters.AddParameter("@NextAttempDelaySec", step.NextAttempDelaySec);

                        var affectedRows = command.ExecuteNonQuery();
                        //if (affectedRows != 1)
                        //    throw new Exception("Invalid Update Affected Rows");
                    }
                }
            }
        }

        public static void UpdateMessageQueueVolatile(ref MessageQueue messageQueue, IWorkflowBase workflow)
        {
            messageQueue.CanReverse = workflow.CanReverse;
            messageQueue.CanRetry = workflow.CanRetry;
            messageQueue.TotalSteps = workflow.TotalSteps;
            messageQueue.MaxAttemps = workflow.MaxAttemps;
            messageQueue.NextAttempDelaySec = workflow.NextAttempDelaySec;
            messageQueue.UpdateDate = DateTime.Now;

            foreach (var step in workflow.Steps)
            {
                MessageQueueDetail messageQueueDetail = null;

                if (messageQueue.MessageQueueDetails != null)
                {
                    messageQueueDetail = messageQueue.MessageQueueDetails.FirstOrDefault(x => x.Step == step.StepNumber);
                }
                else
                {
                    messageQueue.MessageQueueDetails = new List<MessageQueueDetail>();
                }

                if (messageQueueDetail == null)
                {
                    messageQueueDetail = new MessageQueueDetail();
                    messageQueue.MessageQueueDetails.Add(messageQueueDetail);

                }

                messageQueueDetail.MessageID = workflow.Message.MessageId.GetValueOrDefault(-1);
                messageQueueDetail.Step = step.StepNumber;

                messageQueueDetail.OperationClassName = step.GetType().FullName;
                messageQueueDetail.OperationParameters = step.GetOperationParametersJson();
                messageQueueDetail.CanReverse = step.CanReverse;
                messageQueueDetail.CanRetry = step.CanRetry;
                messageQueueDetail.CurrentAttemp = step.CurrentAttemp;
                messageQueueDetail.MaxAttemps = step.MaxAttemps;
                messageQueueDetail.NextAttempDelaySec = step.NextAttempDelaySec;

                messageQueueDetail.InsertDate = DateTime.Now;
                messageQueueDetail.IsProcessed = false;
                messageQueueDetail.IsRunning = false;
                messageQueueDetail.IsReversing = false;
            }
            
        }
        //public static bool UpdateMessageQueueStateStart(IWorkflowBase workflow, string msgProvider)
        //{
        //    using (var connection = new System.Data.SqlClient.SqlConnection(ConnectionString))
        //    {
        //        connection.Open();
        //        using (var command = connection.CreateCommand())
        //        {
        //            string query = "exec USP_MessageQueue_Start3 @MessageID, @CurrentAttemp, @CurrentStep, @MaxAttemps, @MsgProvider, @ServerIP, @ConsoleID";
        //            command.CommandText = query;

        //            command.Parameters.AddParameter("@MessageID", workflow.Message.MessageId);

        //            command.Parameters.AddParameter("@CurrentAttemp", workflow.CurrentAttemp);
        //            command.Parameters.AddParameter("@CurrentStep", workflow.CurrentStepNumber);
        //            command.Parameters.AddParameter("@MaxAttemps", workflow.MaxAttemps);
        //            command.Parameters.AddParameter("@MsgProvider", msgProvider);
        //            command.Parameters.AddParameter("@ServerIP", LocalIPAddress);
        //            command.Parameters.AddParameter("@ConsoleID", ConsoleId);

        //            var affectedRows = command.ExecuteNonQuery();
        //            //if (affectedRows != 1)
        //            //    throw new Exception("Invalid Update Affected Rows");
        //            return (affectedRows == 1);
        //        }
        //    }
        //}

        public static bool UpdateMessageQueueStateStart(int messageId, int? currentAttemp, int? currentStepNumber, int? maxAttemps, string msgProvider)
        {
            using (var connection = new System.Data.SqlClient.SqlConnection(ConnectionString))
            {
                connection.Open();
                using (var command = connection.CreateCommand())
                {
                    string query = "exec USP_MessageQueue_Start3 @MessageID, @CurrentAttemp, @CurrentStep, @MaxAttemps, @MsgProvider, @ServerIP, @ConsoleID";
                    command.CommandText = query;

                    command.Parameters.AddParameter("@MessageID", messageId);

                    command.Parameters.AddParameter("@CurrentAttemp", currentAttemp);
                    command.Parameters.AddParameter("@CurrentStep", currentStepNumber);
                    command.Parameters.AddParameter("@MaxAttemps", maxAttemps);
                    command.Parameters.AddParameter("@MsgProvider", msgProvider);
                    command.Parameters.AddParameter("@ServerIP", LocalIPAddress);
                    command.Parameters.AddParameter("@ConsoleID", ConsoleId);

                    var affectedRows = command.ExecuteNonQuery();
                    //if (affectedRows != 1)
                    //    throw new Exception("Invalid Update Affected Rows");
                    return (affectedRows == 1);
                }
            }
        }

        public static bool UpdateMessageQueueVolatileStateStart(ref MessageQueue messageQueue, int messageId, int? currentAttemp, int? currentStepNumber, int? maxAttemps, string msgProvider)
        {
            messageQueue.CurrentAttemp = currentAttemp;
            messageQueue.CurrentStep = currentStepNumber;
            messageQueue.MaxAttemps = maxAttemps;
            messageQueue.MsgProvider = msgProvider;
            messageQueue.ServerIP = LocalIPAddress;
            messageQueue.ConsoleID = ConsoleId;

            messageQueue.UpdateDate = DateTime.Now;
            messageQueue.StartDate = DateTime.Now;
            messageQueue.IsProcessed = true;
            messageQueue.IsRunning = true;
            messageQueue.IsReversing = false;

            return true;
        }

        public static void UpdateMessageQueueStepNotify(IOperationBase operation, enNotifyType notifyType)
        {
            using (var connection = new System.Data.SqlClient.SqlConnection(ConnectionString))
            {
                connection.Open();
                using (var command = connection.CreateCommand())
                {
                    string query = "exec USP_MessageQueue_NotifyStep2 @MessageID, @Step, @IsRunning, @IsReversing, @HasError, @Error, @HasReverseError, @ReverseError, @IsToRetry, @NextAttempDelaySec, @Step_Start, @Step_Finish, @Step_IsRunning, @Step_IsReversing, @Step_IsSuccess, @Step_HasError, @Step_Error, @Step_HasReverseError, @Step_ReverseError, @Step_IsReversed, @Step_IsToRetry, @Step_NextAttempDelaySec, @Step_Result, @Step_ObjectState, @Step_Parameters";
                    command.CommandText = query;

                    command.Parameters.AddParameter("@MessageID", operation.ParentWorkflow.Message.MessageId);
                    command.Parameters.AddParameter("@Step", operation.StepNumber);

                    command.Parameters.AddParameter("@IsRunning", operation.ParentWorkflow.IsRunning);
                    command.Parameters.AddParameter("@IsReversing", operation.ParentWorkflow.IsReversing);
                    command.Parameters.AddParameter("@HasError", operation.ParentWorkflow.HasError);
                    command.Parameters.AddParameter("@Error", operation.ParentWorkflow.GetErrorJson());
                    command.Parameters.AddParameter("@HasReverseError", operation.ParentWorkflow.HasReverseError);
                    command.Parameters.AddParameter("@ReverseError", operation.ParentWorkflow.GetReverseErrorJson());
                    command.Parameters.AddParameter("@IsToRetry", operation.ParentWorkflow.IsToRetry);
                    command.Parameters.AddParameter("@NextAttempDelaySec", operation.ParentWorkflow.NextAttempDelaySec);

                    command.Parameters.AddParameter("@Step_Start", notifyType == enNotifyType.Start);
                    command.Parameters.AddParameter("@Step_Finish", notifyType == enNotifyType.Finish);

                    command.Parameters.AddParameter("@Step_IsRunning", operation.IsRunning);
                    command.Parameters.AddParameter("@Step_IsReversing", operation.IsReversing);
                    command.Parameters.AddParameter("@Step_IsSuccess", operation.IsSuccess);
                    command.Parameters.AddParameter("@Step_HasError", operation.HasError);
                    command.Parameters.AddParameter("@Step_Error", operation.GetErrorJson());
                    command.Parameters.AddParameter("@Step_HasReverseError", operation.HasReverseError);
                    command.Parameters.AddParameter("@Step_ReverseError", operation.GetReverseErrorJson());
                    command.Parameters.AddParameter("@Step_IsReversed", operation.IsReversed);
                    command.Parameters.AddParameter("@Step_IsToRetry", operation.IsToRetry);
                    command.Parameters.AddParameter("@Step_NextAttempDelaySec", operation.NextAttempDelaySec);

                    command.Parameters.AddParameter("@Step_Result", operation.GetResultJson());
                    command.Parameters.AddParameter("@Step_ObjectState", operation.GetObjectStateJson());

                    command.Parameters.AddParameter("@Step_Parameters", operation.GetOperationParametersJson());

                    var affectedRows = command.ExecuteNonQuery();
                    //if (affectedRows != 2)
                    //    throw new Exception("Invalid Update Affected Rows");
                }
            }
        }

        public static void UpdateMessageQueueVolatileStepNotify(ref MessageQueue messageQueue, IOperationBase operation, enNotifyType notifyType)
        {
            bool step_Start = (notifyType == enNotifyType.Start);
            bool step_Finish = (notifyType == enNotifyType.Finish);

            MessageQueueDetail messageQueueDetail = messageQueue.MessageQueueDetails.FirstOrDefault(x => x.Step == operation.StepNumber);

            messageQueue.UpdateDate = DateTime.Now;
            messageQueue.CurrentStep = operation.StepNumber;
            messageQueue.IsRunning = operation.ParentWorkflow.IsRunning;
            messageQueue.IsReversing = operation.ParentWorkflow.IsReversing;
            messageQueue.HasError = operation.ParentWorkflow.HasError;
            messageQueue.Error = operation.ParentWorkflow.GetErrorJson();
            messageQueue.HasReverseError = operation.ParentWorkflow.HasReverseError;
            messageQueue.ReverseError = operation.ParentWorkflow.GetReverseErrorJson();
            messageQueue.IsToRetry = operation.ParentWorkflow.IsToRetry;
            messageQueue.NextAttempDelaySec = operation.ParentWorkflow.NextAttempDelaySec;

            if (messageQueueDetail != null)
            {
                messageQueueDetail.UpdateDate = DateTime.Now;
                if (step_Start)
                    messageQueueDetail.StartDate = DateTime.Now;
                if (step_Finish)
                    messageQueueDetail.EndDate = DateTime.Now;
                messageQueueDetail.IsProcessed = true;

                messageQueueDetail.IsRunning = operation.IsRunning;
                messageQueueDetail.IsReversing = operation.IsReversing;
                messageQueueDetail.IsSuccess = operation.IsSuccess;
                messageQueueDetail.HasError = operation.HasError;
                messageQueueDetail.Error = operation.GetErrorJson();
                messageQueueDetail.HasReverseError = operation.HasReverseError;
                messageQueueDetail.ReverseError = operation.GetReverseErrorJson();
                messageQueueDetail.IsReversed = operation.IsReversed;
                messageQueueDetail.IsToRetry = operation.IsToRetry;
                messageQueueDetail.NextAttempDelaySec = operation.NextAttempDelaySec;

                messageQueueDetail.Result = operation.GetResultJson();
                messageQueueDetail.ObjectState = operation.GetObjectStateJson();

                messageQueueDetail.OperationParameters = operation.GetOperationParametersJson();
            }
        }

        public static void UpdateMessageQueueStateFinish(IWorkflowBase workflow)
        {
            using (var connection = new System.Data.SqlClient.SqlConnection(ConnectionString))
            {
                connection.Open();
                using (var command = connection.CreateCommand())
                {
                    string query = "exec USP_MessageQueue_Finish @MessageID, @IsSuccess, @HasError, @Error, @HasReverseError, @ReverseError, @IsReversed, @IsToRetry, @NextAttempDelaySec, @Result";
                    command.CommandText = query;

                    command.Parameters.AddParameter("@MessageID", workflow.Message.MessageId);

                    command.Parameters.AddParameter("@IsSuccess", workflow.IsSuccess);
                    command.Parameters.AddParameter("@HasError", workflow.HasError);
                    command.Parameters.AddParameter("@Error", workflow.GetErrorJson());
                    command.Parameters.AddParameter("@HasReverseError", workflow.HasReverseError);
                    command.Parameters.AddParameter("@ReverseError", workflow.GetReverseErrorJson());
                    command.Parameters.AddParameter("@IsReversed", workflow.IsReversed);
                    command.Parameters.AddParameter("@IsToRetry", workflow.IsToRetry);
                    command.Parameters.AddParameter("@NextAttempDelaySec", workflow.NextAttempDelaySec);

                    command.Parameters.AddParameter("@Result", workflow.GetResultJson());

                    var affectedRows = command.ExecuteNonQuery();
                    //if (affectedRows != 1)
                    //    throw new Exception("Invalid Update Affected Rows");
                }
            }
        }

        public static void UpdateMessageQueueStateFinishVolatile(ref MessageQueue messageQueue, IWorkflowBase workflow)
        {
            messageQueue.IsSuccess = workflow.IsSuccess;
            messageQueue.HasError = workflow.HasError;
            messageQueue.Error = workflow.GetErrorJson();
            messageQueue.HasReverseError = workflow.HasReverseError;
            messageQueue.ReverseError = workflow.GetReverseErrorJson();
            messageQueue.IsReversed = workflow.IsReversed;
            messageQueue.IsToRetry = workflow.IsToRetry;
            messageQueue.NextAttempDelaySec = workflow.NextAttempDelaySec;

            messageQueue.UpdateDate = DateTime.Now;
            messageQueue.EndDate = DateTime.Now;
            messageQueue.IsRunning = false;
            messageQueue.IsReversing = false;

            messageQueue.Result = workflow.GetResultJson();
        }
        public static void UpdateMessageQueueStateFinishWithSysError(int messageId, string sysError, bool isToRetry, int nextAttempDelaySec)
        {
            using (var connection = new System.Data.SqlClient.SqlConnection(ConnectionString))
            {
                connection.Open();
                using (var command = connection.CreateCommand())
                {
                    string query = "exec USP_MessageQueue_Finish_SysError2 @MessageID, @SysError, @IsToRetry, @NextAttempDelaySec";
                    command.CommandText = query;

                    command.Parameters.AddParameter("@MessageID", messageId);
                    command.Parameters.AddParameter("@SysError", sysError);
                    command.Parameters.AddParameter("@IsToRetry", isToRetry);
                    command.Parameters.AddParameter("@NextAttempDelaySec", nextAttempDelaySec);

                    var affectedRows = command.ExecuteNonQuery();
                    //if (affectedRows != 1)
                    //    throw new Exception("Invalid Update Affected Rows");
                }
            }
        }

        public static void UpdateMessageQueueVolatileStateFinishWithSysError(ref MessageQueue messageQueue, int messageId, string sysError, bool isToRetry, int nextAttempDelaySec)
        {
            messageQueue.SysError = sysError;
            messageQueue.IsToRetry = isToRetry;
            messageQueue.NextAttempDelaySec = nextAttempDelaySec;

            messageQueue.UpdateDate = DateTime.Now;
            messageQueue.EndDate = DateTime.Now;
            messageQueue.IsRunning = false;
            messageQueue.IsReversing = false;
            messageQueue.IsSuccess = false;
            messageQueue.HasError = true;
        }


        public static void UpdateMessageQueueFixIsRunning(int messageId)
        {
            using (var connection = new System.Data.SqlClient.SqlConnection(ConnectionString))
            {
                connection.Open();
                using (var command = connection.CreateCommand())
                {
                    string query = "exec USP_MessageQueue_FixIsRunning @MessageID";
                    command.CommandText = query;

                    command.Parameters.AddParameter("@MessageID", messageId);

                    var affectedRows = command.ExecuteNonQuery();
                    //if (affectedRows != 1)
                    //    throw new Exception("Invalid Update Affected Rows");
                }
            }
        }

        public static void UpdateMessageQueueStayAlive(int messageId)
        {
            using (var connection = new System.Data.SqlClient.SqlConnection(ConnectionString))
            {
                connection.Open();
                using (var command = connection.CreateCommand())
                {
                    string query = "exec USP_MessageQueue_UpdateStayAlive @MessageID";
                    command.CommandText = query;

                    command.Parameters.AddParameter("@MessageID", messageId);

                    var affectedRows = command.ExecuteNonQuery();
                    //if (affectedRows != 1)
                    //    throw new Exception("Invalid Update Affected Rows");
                }
            }
        }

        public static bool UpdateMessageQueue_TryAbortMessage(int messageId, string error)
        {
            try
            {
                using (var connection = new System.Data.SqlClient.SqlConnection(ConnectionString))
                {
                    connection.Open();
                    using (var command = connection.CreateCommand())
                    {
                        string query = "exec USP_MessageQueue_AbortMessage @MessageID, @Error ";
                        command.CommandText = query;

                        command.Parameters.AddParameter("@MessageID", messageId);

                        command.Parameters.AddParameter("@Error", error);

                        var affectedRows = command.ExecuteNonQuery();

                        return (affectedRows > 0);
                    }
                }
            }
            catch { }
            return false;
        }

        private static void AddParameter(this SqlParameterCollection parameters, string name, object value)
        {
            if (value != null)
                parameters.AddWithValue(name, value);
            else
                parameters.AddWithValue(name, DBNull.Value);
        }

        public static List<MapperWorkflowQueue> GetMapperWorkflowQueues(bool useCache = true)
        {
            if (_mapperWorkflowQueues == null || !useCache)
            {
                lock (_lock4)
                {
                    if (_mapperWorkflowQueues == null || !useCache)
                    {
                        var items = new List<MapperWorkflowQueue>();

                        using (var connection = new System.Data.SqlClient.SqlConnection(ConnectionString))
                        {
                            using (var command = connection.CreateCommand())
                            {
                                string query = "select * from MapperWorkflowQueue order by WorkflowClassAssembly, WorkflowClassName, CompanyID, IsAsync";
                                command.CommandText = query;
                                command.Connection.Open();
                                using (var r = command.ExecuteReader())
                                {
                                    while (r.Read())
                                    {
                                        items.Add(new MapperWorkflowQueue(
                                            r["WorkflowClassAssembly"].ToStringEx(),
                                            r["WorkflowClassName"].ToStringEx(),
                                            r["CompanyID"].ToIntNull(),
                                            r["IsAsync"].ToBoolNull(),
                                            r["ConfigQueueName"].ToStringEx()));
                                    }
                                }
                            }
                        }

                        _mapperWorkflowQueues = items;
                    }
                }
            }
            return _mapperWorkflowQueues;
        }

        public static MapperWorkflowQueue GetMapperWorkflowQueue(MessageBrokerRequest message)
        {
            var mapperWorkflowQueues = GetMapperWorkflowQueues();
            var query = from mapperWorkflowQueue in mapperWorkflowQueues
                        where (mapperWorkflowQueue.WorkflowClassAssembly.Equals(message.WorkflowClassAssembly, StringComparison.InvariantCultureIgnoreCase) || string.IsNullOrEmpty(mapperWorkflowQueue.WorkflowClassAssembly))
                        && (mapperWorkflowQueue.WorkflowClassName.Equals(message.WorkflowClassName, StringComparison.InvariantCultureIgnoreCase) || string.IsNullOrEmpty(mapperWorkflowQueue.WorkflowClassName))
                        && (mapperWorkflowQueue.CompanyID == message.CompanyID || mapperWorkflowQueue.CompanyID == null)
                        && (mapperWorkflowQueue.IsAsync == message.IsAsync || mapperWorkflowQueue.IsAsync == null)
                        select mapperWorkflowQueue;

            query = query.OrderBy(x => string.IsNullOrEmpty(x.WorkflowClassAssembly)).ThenBy(x => x.WorkflowClassAssembly)
                .ThenBy(x => string.IsNullOrEmpty(x.WorkflowClassName)).ThenBy(x => x.WorkflowClassName)
                .ThenByDescending(x => x.CompanyID.HasValue).ThenBy(x => x.CompanyID)
                .ThenByDescending(x => x.IsAsync.HasValue).ThenBy(x => x.IsAsync);

            return query.FirstOrDefault();
        }

        public static List<MapperWebApiWorkflow> GetMapperWebApiWorkflows(bool useCache = true)
        {
            if (_mapperWebApiWorkflows == null || !useCache)
            {
                lock (_lock2)
                {
                    if (_mapperWebApiWorkflows == null || !useCache)
                    {
                        var items = new List<MapperWebApiWorkflow>();

                        using (var connection = new System.Data.SqlClient.SqlConnection(ConnectionString))
                        {
                            using (var command = connection.CreateCommand())
                            {
                                string query = "select * from MapperWebApiWorkflow order by Controller, Action, CompanyID";
                                command.CommandText = query;
                                command.Connection.Open();
                                using (var r = command.ExecuteReader())
                                {
                                    while (r.Read())
                                    {
                                        items.Add(new MapperWebApiWorkflow(
                                            r["Controller"].ToStringEx(),
                                            r["Action"].ToStringEx(),
                                            r["CompanyID"].ToIntNull(),
                                            r["WorkflowClassAssembly"].ToStringEx(),
                                            r["WorkflowClassName"].ToStringEx()));
                                    }
                                }
                            }
                        }

                        _mapperWebApiWorkflows = items;
                    }
                }
            }
            return _mapperWebApiWorkflows;
        }

        public static MapperWebApiWorkflow GetMapperWebApiWorkflow(MessageBrokerRequest message)
        {
            if (message.Controller == null || message.Action == null)
                return null;

            var mapperWebApiWorkflows = GetMapperWebApiWorkflows();
            var query = from mapperWebApiWorkflow in mapperWebApiWorkflows
                        where mapperWebApiWorkflow.Controller.Equals(message.Controller, StringComparison.InvariantCultureIgnoreCase)
                        && mapperWebApiWorkflow.Action.Equals(message.Action, StringComparison.InvariantCultureIgnoreCase)
                        && (mapperWebApiWorkflow.CompanyID == message.CompanyID || mapperWebApiWorkflow.CompanyID == null)
                        select mapperWebApiWorkflow;

            query = query.OrderByDescending(x => x.CompanyID.HasValue).ThenBy(x => x.CompanyID);

            //var list = query.ToList();

            return query.FirstOrDefault();
        }

        public static List<WorkflowOperationOption> GetWorkflowOperationOptions(bool useCache = true)
        {
            if (_workflowOperationOptions == null || !useCache)
            {
                lock (_lock3)
                {
                    if (_workflowOperationOptions == null || !useCache)
                    {
                        var items = new List<WorkflowOperationOption>();

                        using (var connection = new System.Data.SqlClient.SqlConnection(ConnectionString))
                        {
                            using (var command = connection.CreateCommand())
                            {
                                string query = "select * from WorkflowOperationOption order by WorkflowClassName, OperationClassName, CompanyID";
                                command.CommandText = query;
                                command.Connection.Open();
                                using (var r = command.ExecuteReader())
                                {
                                    while (r.Read())
                                    {
                                        items.Add(new WorkflowOperationOption(
                                            r["WorkflowClassName"].ToStringEx(),
                                            r["OperationClassName"].ToStringEx(null),
                                            r["CompanyID"].ToIntNull(),
                                            r["MaxAttemps"].ToInt(),
                                            r["NextAttempDelaySec"].ToInt()));
                                    }
                                }
                            }
                        }

                        _workflowOperationOptions = items;
                    }
                }
            }
            return _workflowOperationOptions;
        }

        public static List<WorkflowOperationOption> GetWorkflowOperationOptions(string workflowClassName, int? companyID)
        {
            var workflowOperationOptions = GetWorkflowOperationOptions();
            var query = from workflowOperationOption in workflowOperationOptions
                        where (workflowOperationOption.WorkflowClassName.Equals(workflowClassName, StringComparison.InvariantCultureIgnoreCase) || string.IsNullOrEmpty(workflowOperationOption.WorkflowClassName))
                        && (workflowOperationOption.CompanyID == companyID || workflowOperationOption.CompanyID == null)
                        select workflowOperationOption;

            query = query.OrderBy(x => string.IsNullOrEmpty(x.WorkflowClassName)).ThenBy(x => x.WorkflowClassName).ThenBy(x => string.IsNullOrEmpty(x.OperationClassName)).ThenBy(x => x.OperationClassName).ThenByDescending(x => x.CompanyID.HasValue).ThenBy(x => x.CompanyID);

            return query.ToList();
        }

        public static WorkflowOperationOption GetWorkflowOperationOptions(string workflowClassName, string operationClassName, int? companyID)
        {
            var workflowOperationOptions = GetWorkflowOperationOptions();
            var query = from workflowOperationOption in workflowOperationOptions
                        where (workflowOperationOption.WorkflowClassName.Equals(workflowClassName, StringComparison.InvariantCultureIgnoreCase) || string.IsNullOrEmpty(workflowOperationOption.WorkflowClassName))
                        && (workflowOperationOption.OperationClassName.Equals(operationClassName, StringComparison.InvariantCultureIgnoreCase) || workflowOperationOption.OperationClassName == null)
                        && (workflowOperationOption.CompanyID == companyID || workflowOperationOption.CompanyID == null)
                        select workflowOperationOption;

            query = query.OrderBy(x => string.IsNullOrEmpty(x.WorkflowClassName)).ThenBy(x => x.WorkflowClassName).ThenBy(x => string.IsNullOrEmpty(x.OperationClassName)).ThenBy(x => x.OperationClassName).ThenByDescending(x => x.CompanyID.HasValue).ThenBy(x => x.CompanyID);

            return query.FirstOrDefault();
        }

        public static DateTime GetServerDbCurrentDate()
        {
            DateTime dateRet = DateTime.Now;
            try
            {
                using (var connection = new System.Data.SqlClient.SqlConnection(ConnectionString))
                {
                    using (var command = connection.CreateCommand())
                    {
                        string query = "select getdate()";
                        command.CommandText = query;
                        command.Connection.Open();
                        using (var r = command.ExecuteReader())
                        {
                            if (r.Read())
                            {
                                dateRet = r[0].ToDateTime(DateTime.Now);
                            }
                        }
                    }
                }
            }
            catch
            { }
            return dateRet;
        }

        // Scheduler
        public static Scheduler PickNextScheduler(int consoleID, int? previousSchedulerID)
        {
            Scheduler item = null;

            using (var connection = new System.Data.SqlClient.SqlConnection(ConnectionString))
            {
                connection.Open();
                using (var command = connection.CreateCommand())
                {
                    string query = "exec USP_Pick_Next_Scheduler @ConsoleID, @PreviousSchedulerID";
                    command.CommandText = query;

                    command.Parameters.AddParameter("@ConsoleID", consoleID);
                    command.Parameters.AddParameter("@PreviousSchedulerID", previousSchedulerID);

                    using (var r = command.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            item = new Scheduler()
                            {
                                SchedulerID = r["SchedulerID"].ToInt(),
                                Name = r["Name"].ToStringEx(),
                                ConsoleID = r["ConsoleID"].ToInt(),
                                CompanyID = r["CompanyID"].ToInt(),
                                BrandID = r["BrandID"].ToInt(),
                                Login = r["Login"].ToStringEx(),
                                WorkflowClassAssembly = r["WorkflowClassAssembly"].ToStringEx(),
                                WorkflowClassName = r["WorkflowClassName"].ToStringEx(),
                                MessageBrokerRequest = r["MessageBrokerRequest"].ToStringEx(),
                                Enabled = r["Enabled"].ToBool(),
                                InitialDate = r["InitialDate"].ToDateTime(),
                                NextDate = r["NextDate"].ToDateTimeNull(),
                                ExpiryDate = r["ExpiryDate"].ToDateTimeNull(),
                                LastExecutionDate = r["LastExecutionDate"].ToDateTimeNull(),
                                UM = r["UM"].ToStringEx(),
                                NextQuantity = r["NextQuantity"].ToInt(),
                                IsRunning = r["IsRunning"].ToBoolNull(),
                                CurrentSchedulerExecutionsID = r["CurrentSchedulerExecutionsID"].ToIntNull(),
                                DeltaTryExecutionQuantity = r["DeltaTryExecutionQuantity"].ToIntNull(),
                                DeltaTryExecutionUM = r["DeltaTryExecutionUM"].ToStringEx()
                            };
                        }
                    }
                }
            }

            return item;
        }

        public static void UpdateScheduler(Scheduler scheduler)
        {
            using (var connection = new System.Data.SqlClient.SqlConnection(ConnectionString))
            {
                connection.Open();
                using (var command = connection.CreateCommand())
                {
                    string query = "exec USP_Scheduler_Update @SchedulerID, @NextDate, @LastExecutionDate, @IsRunning, @CurrentSchedulerExecutionsID";
                    command.CommandText = query;

                    command.Parameters.AddParameter("@SchedulerID", scheduler.SchedulerID);
                    command.Parameters.AddParameter("@NextDate", scheduler.NextDate);
                    command.Parameters.AddParameter("@LastExecutionDate", scheduler.LastExecutionDate);
                    command.Parameters.AddParameter("@IsRunning", scheduler.IsRunning);
                    command.Parameters.AddParameter("@CurrentSchedulerExecutionsID", scheduler.CurrentSchedulerExecutionsID);

                    var affectedRows = command.ExecuteNonQuery();
                    //if (affectedRows != 1)
                    //    throw new Exception("Invalid Update Affected Rows");
                }
            }
        }

        public static int? InsertSchedulerExecutions(SchedulerExecutions schedulerExecutions)
        {
            using (var connection = new System.Data.SqlClient.SqlConnection(ConnectionString))
            {
                connection.Open();
                using (var command = connection.CreateCommand())
                {
                    string query = "exec USP_SchedulerExecutions_Insert2 @SchedulerID, @StartDate, @EndDate, @IsSuccess, @WorkflowClassAssembly, @WorkflowClassName, @MessageBrokerRequest, @WorkflowResult, @Error, @MessageID, @ServerIP, @ConsoleID";
                    command.CommandText = query;

                    command.Parameters.AddParameter("@SchedulerID", schedulerExecutions.SchedulerID);
                    command.Parameters.AddParameter("@StartDate", schedulerExecutions.StartDate);
                    command.Parameters.AddParameter("@EndDate", schedulerExecutions.EndDate);
                    command.Parameters.AddParameter("@IsSuccess", schedulerExecutions.IsSuccess);
                    command.Parameters.AddParameter("@WorkflowClassAssembly", schedulerExecutions.WorkflowClassAssembly);
                    command.Parameters.AddParameter("@WorkflowClassName", schedulerExecutions.WorkflowClassName);
                    command.Parameters.AddParameter("@MessageBrokerRequest", schedulerExecutions.MessageBrokerRequest);

                    command.Parameters.AddParameter("@WorkflowResult", schedulerExecutions.WorkflowResult);
                    command.Parameters.AddParameter("@Error", schedulerExecutions.Error);
                    command.Parameters.AddParameter("@MessageID", schedulerExecutions.MessageID);

                    command.Parameters.AddParameter("@ServerIP", LocalIPAddress);
                    command.Parameters.AddParameter("@ConsoleID", ConsoleId);

                    using (var r = command.ExecuteReader())
                    {
                        if (r.Read())
                        {
                            schedulerExecutions.SchedulerExecutionsID = r["SchedulerExecutionsID"].ToIntNull();
                            return schedulerExecutions.SchedulerExecutionsID;
                        }
                        else
                            throw new Exception("Error in insert SchedulerExecutions, SchedulerExecutionsID is null");
                    }
                }
            }
        }

        public static void UpdateSchedulerExecutions(SchedulerExecutions schedulerExecutions)
        {
            using (var connection = new System.Data.SqlClient.SqlConnection(ConnectionString))
            {
                connection.Open();
                using (var command = connection.CreateCommand())
                {
                    string query = "exec USP_SchedulerExecutions_Update @SchedulerExecutionsID, @SchedulerID, @StartDate, @EndDate, @IsSuccess, @WorkflowClassAssembly, @WorkflowClassName, @MessageBrokerRequest, @WorkflowResult, @Error, @MessageID, @ServerIP, @ConsoleID";
                    command.CommandText = query;
                    
                    command.Parameters.AddParameter("@SchedulerExecutionsID", schedulerExecutions.SchedulerExecutionsID);
                    command.Parameters.AddParameter("@SchedulerID", schedulerExecutions.SchedulerID);
                    command.Parameters.AddParameter("@StartDate", schedulerExecutions.StartDate);
                    command.Parameters.AddParameter("@EndDate", schedulerExecutions.EndDate);
                    command.Parameters.AddParameter("@IsSuccess", schedulerExecutions.IsSuccess);
                    command.Parameters.AddParameter("@WorkflowClassAssembly", schedulerExecutions.WorkflowClassAssembly);
                    command.Parameters.AddParameter("@WorkflowClassName", schedulerExecutions.WorkflowClassName);
                    command.Parameters.AddParameter("@MessageBrokerRequest", schedulerExecutions.MessageBrokerRequest);

                    command.Parameters.AddParameter("@WorkflowResult", schedulerExecutions.WorkflowResult);
                    command.Parameters.AddParameter("@Error", schedulerExecutions.Error);
                    command.Parameters.AddParameter("@MessageID", schedulerExecutions.MessageID);

                    command.Parameters.AddParameter("@ServerIP", LocalIPAddress);
                    command.Parameters.AddParameter("@ConsoleID", ConsoleId);

                    var affectedRows = command.ExecuteNonQuery();
                    //if (affectedRows != 1)
                    //    throw new Exception("Invalid Update Affected Rows");
                }
            }
        }

        public static void UpdateSchedulerStayAlive(int schedulerId)
        {
            using (var connection = new System.Data.SqlClient.SqlConnection(ConnectionString))
            {
                connection.Open();
                using (var command = connection.CreateCommand())
                {
                    string query = "exec USP_Scheduler_UpdateStayAlive @SchedulerID";
                    command.CommandText = query;

                    command.Parameters.AddParameter("@SchedulerID", schedulerId);

                    var affectedRows = command.ExecuteNonQuery();
                    //if (affectedRows != 1)
                    //    throw new Exception("Invalid Update Affected Rows");
                }
            }
        }

        public static void FixDiedSchedulers(int checkSchedulerRunningEffectiveSec)
        {
            using (var connection = new System.Data.SqlClient.SqlConnection(ConnectionString))
            {
                connection.Open();
                using (var command = connection.CreateCommand())
                {
                    string query = "exec USP_FixDiedSchedulers @ConsoleID, @CheckSchedulerRunningEffectiveSec";
                    command.CommandText = query;

                    command.Parameters.AddParameter("@ConsoleID", ConsoleId);
                    command.Parameters.AddParameter("@CheckSchedulerRunningEffectiveSec", checkSchedulerRunningEffectiveSec);

                    var affectedRows = command.ExecuteNonQuery();
                    //if (affectedRows != 1)
                    //    throw new Exception("Invalid Update Affected Rows");
                }
            }
        }

        // End Scheduler

        public static bool ReloadConfigCache(bool force = false)
        {
            string reloadCacheKey = "";
            bool reloaded = false;
            if (!force)
            {
                try
                {
                    SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(ConnectionString);
                    sqlConnectionStringBuilder.ConnectTimeout = 3;
                    var connectionString = sqlConnectionStringBuilder.ConnectionString;
                    using (var connection = new System.Data.SqlClient.SqlConnection(connectionString))
                    {
                        using (var command = connection.CreateCommand())
                        {
                            string query = "select * from ReloadConfigCache where ReloadConfigCacheID = 1";
                            command.CommandText = query;
                            command.Connection.Open();
                            using (var r = command.ExecuteReader())
                            {
                                if (r.Read())
                                {
                                    reloadCacheKey = r["ReloadCacheKey"].ToStringEx();
                                }
                            }
                        }
                    }
                }
                catch
                { }
            }

            if (force || reloadCacheKey != LastReloadCacheKey)
            {
                try
                {
                    reloaded = true;
                    GetConfigQueues(false);
                    GetMapperWorkflowQueues(false);
                    GetMapperWebApiWorkflows(false);
                    GetWorkflowOperationOptions(false);

                    LastReloadCacheKey = reloadCacheKey;
                    LastReloadCacheDate = DateTime.Now;

                    SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(ConnectionString);
                    sqlConnectionStringBuilder.ConnectTimeout = 3;
                    var connectionString = sqlConnectionStringBuilder.ConnectionString;
                    using (var connection = new System.Data.SqlClient.SqlConnection(connectionString))
                    {
                        connection.Open();
                        using (var command = connection.CreateCommand())
                        {
                            string query = "update ReloadConfigCache set LastReloadDate = getdate() where ReloadConfigCacheID = 1";
                            command.CommandText = query;

                            var affectedRows = command.ExecuteNonQuery();
                            //if (affectedRows != 1)
                            //    throw new Exception("Invalid Update Affected Rows");
                        }
                    }
                }
                catch
                { }
            }

            return reloaded;
        }

        public static bool CheckDatabaseConnenction()
        {
            try
            {
                SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(ConnectionString);
                sqlConnectionStringBuilder.ConnectTimeout = 3;
                var connectionString = sqlConnectionStringBuilder.ConnectionString;
                using (var connection = new System.Data.SqlClient.SqlConnection(connectionString))
                {
                    using (var command = connection.CreateCommand())
                    {
                        string query = "select 'test connection'";
                        command.CommandText = query;
                        command.Connection.Open();
                        using (var r = command.ExecuteReader())
                        {
                            return r.Read();
                        }
                    }
                }
            }
            catch
            {
                return false;
            }
        }

        public static string GetCurrentDatabaseConnection()
        {
            try
            {
                SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(ConnectionString);
                return string.Format(@"{0}\{1}", sqlConnectionStringBuilder.DataSource, sqlConnectionStringBuilder.InitialCatalog);
            }
            catch
            {
                return "";
            }
        }

        // Log
        public static List<LogWebApi> GetLogWebApi(int? response_MessageId, string request_SessionID, string request_Controller, string request_Action)
        {
            var items = new List<LogWebApi>();

            using (var connection = new System.Data.SqlClient.SqlConnection(ConnectionStringWebApiLog))
            {
                using (var command = connection.CreateCommand())
                {
                    string query = "select * from WebApiLog_Mounth with(nolock)";
                    string where = "";
                    string orderby = "order by LogId desc";

                    if (response_MessageId.HasValue)
                    {
                        if (where.Length > 0)
                            where += " and ";
                        where += " Response_MessageId = @Response_MessageId";
                    }
                    else
                    {
                        if (where.Length > 0)
                            where += " and ";
                        where += " Request_SessionID = @Request_SessionID";

                        if (where.Length > 0)
                            where += " and ";
                        where += " Request_Controller = @Request_Controller";

                        if (where.Length > 0)
                            where += " and ";
                        where += " Request_Action = @Request_Action";
                    }

                    if (where.Length > 0)
                        where = " where " + where;

                    query += " " + where + " " + orderby;

                    command.CommandText = query;

                    if (response_MessageId.HasValue)
                    {
                        command.Parameters.AddParameter("@Response_MessageId", response_MessageId);
                    }
                    else
                    {
                        command.Parameters.AddParameter("@Request_SessionID", request_SessionID);
                        command.Parameters.AddParameter("@Request_Controller", request_Controller);
                        command.Parameters.AddParameter("@Request_Action", request_Action);
                    }

                    command.Connection.Open();
                    using (var r = command.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            items.Add(new LogWebApi()
                            {
                                LogId = r["LogId"].ToInt(),
                                LogDate = r["LogDate"].ToDateTimeNull(),
                                LogLevel = r["LogLevel"].ToStringEx(),
                                LogType = r["LogType"].ToStringEx(),
                                Request_Date = r["Request_Date"].ToDateTimeNull(),
                                Request_RequestUri = r["Request_RequestUri"].ToStringEx(),
                                Request_Controller = r["Request_Controller"].ToStringEx(),
                                Request_Action = r["Request_Action"].ToStringEx(),
                                Request_Method = r["Request_Method"].ToStringEx(),
                                Request_QueryString = r["Request_QueryString"].ToStringEx(),
                                Request_Body = r["Request_Body"].ToStringEx(),
                                Request_ContextUsername = r["Request_ContextUsername"].ToStringEx(),
                                Request_CompanyCode = r["Request_CompanyCode"].ToStringEx(),
                                Request_ImpersonationLogin = r["Request_ImpersonationLogin"].ToStringEx(),
                                Request_ContentType = r["Request_ContentType"].ToStringEx(),
                                Request_ContentLength = r["Request_ContentLength"].ToIntNull(),
                                Request_Headers = r["Request_Headers"].ToStringEx(),
                                Request_IsAsync = r["Request_IsAsync"].ToBoolNull(),
                                Request_ClientIP = r["Request_ClientIP"].ToStringEx(),
                                Request_AppName = r["Request_AppName"].ToStringEx(),
                                Request_SessionID = r["Request_SessionID"].ToStringEx(),
                                Request_RequestID = r["Request_RequestID"].ToStringEx(),
                                Request_Version = r["Request_Version"].ToStringEx(),
                                Response_Date = r["Response_Date"].ToDateTimeNull(),
                                Response_Success = r["Response_Success"].ToBoolNull(),
                                Response_ResultCode = r["Response_ResultCode"].ToStringEx(),
                                Response_ResultMessage = r["Response_ResultMessage"].ToStringEx(),
                                Response_ExceptionMessage = r["Response_ExceptionMessage"].ToStringEx(),
                                Response_ValidationResultSummary = r["Response_ValidationResultSummary"].ToStringEx(),
                                Response_MessageId = r["Response_MessageId"].ToIntNull(),
                                Response_Body = r["Response_Body"].ToStringEx(),
                                Response_HttpIsSuccessStatusCode = r["Response_HttpIsSuccessStatusCode"].ToBoolNull(),
                                Response_HttpStatusCode = r["Response_HttpStatusCode"].ToStringEx(),
                                Response_ContentType = r["Response_ContentType"].ToStringEx(),
                                Response_ContentLength = r["Response_ContentLength"].ToIntNull(),
                                Response_IsAsync = r["Response_IsAsync"].ToBoolNull(),
                                Response_Version = r["Response_Version"].ToStringEx(),
                                ServerIp = r["ServerIp"].ToStringEx(),
                                LogException = r["LogException"].ToStringEx(),
                                IsDebug = r["IsDebug"].ToBoolNull(),
                            });
                        }
                    }
                }
            }

            return items;
        }

        public static List<MessageQueue> GetParentMessageQueuesLog(int parentMessageId)
        {
            List<MessageQueue> items = new List<MessageQueue>();
            using (var connection = new System.Data.SqlClient.SqlConnection(ConnectionString))
            {
                connection.Open();
                using (var command = connection.CreateCommand())
                {
                    string query = "select * from MessageQueue with(nolock) ";
                    query += " where ParentMessageID = @ParentMessageID";
                    command.CommandText = query;

                    command.Parameters.AddParameter("@ParentMessageID", parentMessageId);

                    using (var r = command.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            var messageQueue = new MessageQueue();

                            messageQueue.MessageID = r["MessageID"].ToInt();
                            messageQueue.WorkflowClassAssembly = r["WorkflowClassAssembly"].ToStringEx();
                            messageQueue.WorkflowClassName = r["WorkflowClassName"].ToStringEx();
                            messageQueue.WorkflowParameters = r["WorkflowParameters"].ToStringEx();
                            messageQueue.MessageBrokerRequest = r["MessageBrokerRequest"].ToStringEx();
                            messageQueue.IsAsync = r["IsAsync"].ToBool();
                            messageQueue.CanReverse = r["CanReverse"].ToBoolNull();
                            messageQueue.CanRetry = r["CanRetry"].ToBoolNull();
                            messageQueue.MaxAttemps = r["MaxAttemps"].ToIntNull();
                            messageQueue.CurrentAttemp = r["CurrentAttemp"].ToIntNull();
                            messageQueue.TotalSteps = r["TotalSteps"].ToIntNull();
                            messageQueue.CurrentStep = r["CurrentStep"].ToIntNull();
                            messageQueue.InsertDate = r["InsertDate"].ToDateTime();
                            messageQueue.UpdateDate = r["UpdateDate"].ToDateTimeNull();
                            messageQueue.StartDate = r["StartDate"].ToDateTimeNull();
                            messageQueue.EndDate = r["EndDate"].ToDateTimeNull();
                            messageQueue.IsProcessed = r["IsProcessed"].ToBool();
                            messageQueue.IsRunning = r["IsRunning"].ToBool();
                            messageQueue.IsReversing = r["IsReversing"].ToBool();
                            messageQueue.IsSuccess = r["IsSuccess"].ToBoolNull();
                            messageQueue.HasError = r["HasError"].ToBoolNull();
                            messageQueue.Error = r["Error"].ToStringEx();
                            messageQueue.HasReverseError = r["HasReverseError"].ToBoolNull();
                            messageQueue.ReverseError = r["ReverseError"].ToStringEx();
                            messageQueue.IsReversed = r["IsReversed"].ToBoolNull();
                            messageQueue.IsToRetry = r["IsToRetry"].ToBoolNull();
                            messageQueue.NextAttempDelaySec = r["NextAttempDelaySec"].ToIntNull();

                            messageQueue.ReferenceId = r["ReferenceID"].ToIntNull();
                            messageQueue.ReferenceValue = r["ReferenceValue"].ToStringEx();
                            messageQueue.ClientIP = r["ClientIP"].ToStringEx();
                            messageQueue.AppName = r["AppName"].ToStringEx();
                            messageQueue.Login = r["Login"].ToStringEx();
                            messageQueue.CompanyID = r["CompanyID"].ToIntNull();
                            messageQueue.SessionID = r["SessionID"].ToStringEx();
                            messageQueue.RequestID = r["RequestID"].ToStringEx();
                            messageQueue.Controller = r["Controller"].ToStringEx();
                            messageQueue.Action = r["Action"].ToStringEx();
                            messageQueue.Version = r["Version"].ToStringEx();

                            messageQueue.Result = r["Result"].ToStringEx();
                            messageQueue.ParentMessageID = r["ParentMessageID"].ToIntNull();

                            items.Add(messageQueue);
                        }
                    }
                }

            }
            return items;
        }

        // Mail
        public static string SysMailSmtpClientHost
        {
            get
            {
                return ConfigurationManager.AppSettings["SysMailSmtpClientHost"].ToStringEx();
            }
        }
        public static int? SysMailSmtpClientPort
        {
            get
            {
                return ConfigurationManager.AppSettings["SysMailSmtpClientPort"].ToIntNull();
            }
        }
        public static string SysMailSmtpClientUserName
        {
            get
            {
                return ConfigurationManager.AppSettings["SysMailSmtpClientUserName"].ToStringEx();
            }
        }
        public static string SysMailSmtpClientPassword
        {
            get
            {
                return ConfigurationManager.AppSettings["SysMailSmtpClientPassword"].ToStringEx();
            }
        }
        public static string SysMailSmtpClientDomain
        {
            get
            {
                return ConfigurationManager.AppSettings["SysMailSmtpClientDomain"].ToStringEx();
            }
        }

        public static void SendSysMailAsync(string message)
        {
            try
            {
                using (var smtpClient = new SmtpClient())
                {
                    smtpClient.Host = SysMailSmtpClientHost;

                    if (SysMailSmtpClientPort.HasValue)
                    {
                        smtpClient.Port = SysMailSmtpClientPort.Value;
                    }

                    NetworkCredential networkCredential = null;
                    if (!string.IsNullOrEmpty(SysMailSmtpClientUserName))
                    {
                        networkCredential = new NetworkCredential(SysMailSmtpClientUserName, SysMailSmtpClientPassword);
                        networkCredential.Domain = SysMailSmtpClientDomain;
                    }
                    else
                    {
                        networkCredential = default(NetworkCredential);
                    }
                    smtpClient.Credentials = networkCredential;

                    //smtpClient.Send(mailMessage);
                }
            }
            catch { }
        }

        public static string GetLocalIPAddress()
        {
            try
            {
                IPHostEntry host;
                string localIP = "";
                host = Dns.GetHostEntry(Dns.GetHostName());
                foreach (IPAddress ip in host.AddressList)
                {
                    if (ip.AddressFamily == AddressFamily.InterNetwork)
                    {
                        localIP = ip.ToString();
                        break;
                    }
                }
                return localIP;
            }
            catch
            {
                return "127.0.0.1";
            }
        }

        public static string GetLocalHostName()
        {
            try
            {
                var host = Dns.GetHostName();
                return host;
            }
            catch
            {
                return "localhost";
            }
        }

        public static SchedulerExecutions GetLastSchedulerExecution(string schedulerName, bool success = true)
        {
            var item = new SchedulerExecutions();
            using (var connection = new SqlConnection(ConnectionString))
            {
                using (var command = connection.CreateCommand())
                {
                    string query = "exec USP_Notifications_GetLastSchedulerExecution @SchedulerName, @IsSuccess";
                    command.CommandText = query;
                    command.Parameters.AddParameter("@SchedulerName", schedulerName);
                    command.Parameters.AddParameter("@IsSuccess", success ? 1 : 0);
                    command.Connection.Open();
                    using (var r = command.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            item = new SchedulerExecutions
                            {
                                SchedulerExecutionsID = r["SchedulerExecutionsID"].ToIntNull(),
                                SchedulerID = r["SchedulerID"].ToInt(),
                                StartDate = r["StartDate"].ToDateTime(),
                                EndDate = r["EndDate"].ToDateTimeNull(),
                                IsSuccess = r["IsSuccess"].ToBoolNull(),
                                WorkflowClassAssembly = r["WorkflowClassAssembly"].ToStringEx(),
                                WorkflowClassName = r["WorkflowClassName"].ToStringEx(),
                                MessageBrokerRequest = r["MessageBrokerRequest"].ToStringEx(),
                                WorkflowResult = r["MessageBrokerRequest"].ToStringEx(),
                                Error = r["Error"].ToStringEx(),
                                MessageID = r["MessageID"].ToIntNull(),
                                ServerIP = r["ServerIP"].ToStringEx(),
                                ConsoleID = r["ConsoleID"].ToStringEx()
                            };
                            break; // read only first row
                        }
                    }
                }
            }
            return item;
        }

    }
}
