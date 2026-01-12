using Aruba.MessageBrokerSystem.Entities;
using RabbitMQ.Client;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.MessageBrokerSystem.Client
{
    public class Producer : IProviderProducer
    {
        private static Object thisLock = new Object();

        public static MessageQueueProvider MessageQueueProvider { get; private set; }

        private static int WaitForResponseTimeOutSec
        {
            get
            {
                return ConfigurationManager.AppSettings.Get("WaitForResponseTimeOutSec").ToInt(180);
            }
        }
        private static int WaitForResponseTimeOutMilliSec
        {
            get
            {
                return WaitForResponseTimeOutSec * 1000;
            }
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

        public static void ReloadConfigCache(bool force)
        {
            DAL.ArubaMessageBrokerDal.ReloadConfigCache(force);
        }

        private static MessageBrokerResponse InternalEnqueueMessage(MessageBrokerRequest message)
        {
            MessageBrokerResponse responseMessage = new MessageBrokerResponse();
            Stopwatch timerResponse = null;

            ConfigQueue configQueue;
            responseMessage = CheckMessageAndQueue(message, out configQueue);

            if (!responseMessage.Success)
                return responseMessage;

            responseMessage.IsAsync = message.IsAsync;

            // Init RabbitMQ
            try
            {
                Init();
            }
            catch (Exception ex)
            {
                responseMessage.Success = false;
                responseMessage.Error = new WorkflowOperationException(MessageCodesSystem.ERR_SYS_MSGBROKER_CLIENT, ex);
                return responseMessage;
            }

            if ((message.IsVolatile.HasValue && message.IsVolatile.Value) || (!message.IsVolatile.HasValue && configQueue.IsVolatile))
            {
                return InternalEnqueueMessageVolatile(configQueue, message, ref responseMessage);
            }

            // Procedura
            try
            {
                using (var channel = MessageQueueProvider.Connection.CreateModel())
                {
                    // Info Used Provider
                    var messageQueueProvider = MessageQueueProvider.GetConnectionHostInfo();
                    responseMessage.MsgProvider = messageQueueProvider;

                    // Setup coda su RabbitMQ
                    Config.SetupMessageQueue(channel, configQueue);

                    // Inserimento messaggio su db ed attribuzione MessageId
                    message.MessageId = Aruba.MessageBrokerSystem.DAL.ArubaMessageBrokerDal.InsertMessageQueue(message, messageQueueProvider);
                    if (!message.MessageId.HasValue)
                    {
                        responseMessage.Success = false;
                        responseMessage.Error = new WorkflowOperationException(MessageCodesSystem.ERR_SYS_MSGBROKER_CLIENT, new Exception("Error inserting message to database and obtaining message id"));
                        return responseMessage;
                    }
                    responseMessage.MessageId = message.MessageId;

                    // Proprietà messaggio
                    var properties = channel.CreateBasicProperties();
                    properties.DeliveryMode = 2; // Persistent
                    properties.ContentType = "application/json";
                    properties.ContentEncoding = "utf-8";
                    properties.MessageId = message.MessageId.Value.ToString();

                    QueueDeclareOk replyQueueName = null;
                    string correlationId = Guid.NewGuid().ToString();
                    if (!message.IsAsync)
                    {
                        // Crea coda di risposta rpc temporanea
                        replyQueueName = channel.QueueDeclare(string.Format("aruba.queue.rpc.{0}", message.MessageId.Value), false, true, true, null);
                        properties.ReplyTo = replyQueueName;
                        properties.CorrelationId = correlationId;
                    }

                    // Codifica corpo del messaggio
                    //var byteMessage = JsonSerializer.ObjectToBytes(message);
                    byte[] byteMessage = null;

                    // Invio messaggio
                    channel.BasicPublish(configQueue.ExchangeName, "", properties, byteMessage);

                    //Logger.InfoToConsole("Client: {0}, Publish message {1} to: {2}", System.Threading.Thread.CurrentThread.ManagedThreadId, message.MessageId, configQueue.ExchangeName);

                    if (!message.IsAsync)
                    {   
                        // Attesa della risposta dalla coda rpc temporanea
                        var consumer = new QueueingBasicConsumer(channel);
                        channel.BasicConsume(replyQueueName, false, consumer);
                        timerResponse = StartTimer();
                        while (true)
                        {
                            //Logger.InfoToConsole("Client: {0}, Wait for response to message {1} from queue: {2}", System.Threading.Thread.CurrentThread.ManagedThreadId, message.MessageId.Value, replyQueueName.QueueName);

                            //var ea = consumer.Queue.Dequeue();
                            RabbitMQ.Client.Events.BasicDeliverEventArgs ea;
                            consumer.Queue.Dequeue(WaitForResponseTimeOutMilliSec, out ea);
                            if (ea != null)
                            {
                                if (ea.BasicProperties.CorrelationId.Equals(correlationId, StringComparison.InvariantCultureIgnoreCase))
                                {
                                    responseMessage = JsonSerializer.BytesToObject<MessageBrokerResponse>(ea.Body);

                                    //Logger.InfoToConsole("Client: {0}, Receive response to message {1} from queue: {2}", System.Threading.Thread.CurrentThread.ManagedThreadId, message.MessageId.Value, replyQueueName.QueueName);

                                    return responseMessage;
                                }
                                else if (timerResponse.Elapsed.TotalSeconds >= WaitForResponseTimeOutSec)
                                {
                                    responseMessage.Success = false;

                                    string timeoutError = string.Format("Caller Timeout (CorrelationId not found) - Message not aborted - Waiting for response to message: {0} from queue: {1} --> {2} timeout sec: {3} - Received CorrelationId: {4}, Expected CorrelationId: {5}", message.MessageId.Value, configQueue.QueueName, replyQueueName.QueueName, WaitForResponseTimeOutSec, ea.BasicProperties.CorrelationId, correlationId);
                                    var workflowOperationException = new WorkflowOperationException(MessageCodesSystem.ERR_SYS_MSGBROKER_CLIENT_RESPONSE_TIMEOUT, timeoutError);
                                    
                                    responseMessage.Error = workflowOperationException;

                                    //Logger.InfoToConsole("Client: {0}, Timeout waiting for response to message {1} from queue: {2}", System.Threading.Thread.CurrentThread.ManagedThreadId, message.MessageId.Value, replyQueueName.QueueName);

                                    return responseMessage;
                                }
                            }
                            else
                            {
                                responseMessage.Success = false;

                                string timeoutError = string.Format("Caller Timeout - Message aborted - Waiting for response to message: {0} from queue: {1} --> {2} timeout sec: {3}", message.MessageId.Value, configQueue.QueueName, replyQueueName.QueueName, WaitForResponseTimeOutSec);
                                var workflowOperationException = new WorkflowOperationException(MessageCodesSystem.ERR_SYS_MSGBROKER_CLIENT_RESPONSE_TIMEOUT_ABORTED, timeoutError);

                                if (!Aruba.MessageBrokerSystem.DAL.ArubaMessageBrokerDal.UpdateMessageQueue_TryAbortMessage(message.MessageId.Value, workflowOperationException.GetJson()))
                                {
                                    timeoutError = string.Format("Caller Timeout - Message not aborted - Waiting for response to message: {0} from queue: {1} --> {2} timeout sec: {3}", message.MessageId.Value, configQueue.QueueName, replyQueueName.QueueName, WaitForResponseTimeOutSec);
                                    workflowOperationException = new WorkflowOperationException(MessageCodesSystem.ERR_SYS_MSGBROKER_CLIENT_RESPONSE_TIMEOUT, timeoutError);
                                }

                                responseMessage.Error = workflowOperationException;

                                //Logger.InfoToConsole("Client: {0}, Timeout waiting for response to message {1} from queue: {2}", System.Threading.Thread.CurrentThread.ManagedThreadId, message.MessageId.Value, replyQueueName.QueueName);

                                return responseMessage;
                            }
                        }
                    }
                    else
                    {
                        if (message != null)
                            responseMessage.MessageId = message.MessageId;
                        responseMessage.Success = true;
                        return responseMessage;
                    }
                }
            }
            catch (Exception ex)
            {
                responseMessage.Success = false;
                responseMessage.Error = new WorkflowOperationException(MessageCodesSystem.ERR_SYS_MSGBROKER_CLIENT, new Exception(string.Format("EnqueueMessage {0} error: {1}", message.IsAsync ? "async" : "sync", ex.ToString())));
                return responseMessage;
            }
            finally
            {
                StopTimer(timerResponse);
            }
        }

        private static MessageBrokerResponse InternalEnqueueMessageVolatile(ConfigQueue configQueue, MessageBrokerRequest message, ref MessageBrokerResponse responseMessage)
        {
            Stopwatch timerResponse = null;
            
            // Procedura
            try
            {
                using (var channel = MessageQueueProvider.Connection.CreateModel())
                {
                    // Info Used Provider
                    var messageQueueProvider = MessageQueueProvider.GetConnectionHostInfo();
                    responseMessage.MsgProvider = messageQueueProvider;

                    // Setup coda su RabbitMQ
                    Config.SetupMessageQueue(channel, configQueue);
                    
                    // Proprietà messaggio
                    var properties = channel.CreateBasicProperties();
                    properties.DeliveryMode = 2; // Persistent
                    properties.ContentType = "application/json";
                    properties.ContentEncoding = "utf-8";
                    properties.MessageId = Guid.NewGuid().ToString();
                    if (properties.Headers == null)
                        properties.Headers = new Dictionary<string, object>();
                    properties.Headers.Add("IsVolatile", "true");
                    

                    QueueDeclareOk replyQueueName = null;
                    string correlationId = Guid.NewGuid().ToString();
                    if (!message.IsAsync)
                    {
                        // Crea coda di risposta rpc temporanea
                        replyQueueName = channel.QueueDeclare(string.Format("aruba.queue.rpc.{0}", properties.MessageId), false, true, true, null);
                        properties.ReplyTo = replyQueueName;
                        properties.CorrelationId = correlationId;
                    }

                    // Codifica corpo del messaggio
                    var messageQueue = Aruba.MessageBrokerSystem.DAL.ArubaMessageBrokerDal.InsertMessageQueueVolatile(message, messageQueueProvider);
                    var byteMessage = JsonSerializer.ObjectToBytes(messageQueue);
                    
                    // Invio messaggio
                    channel.BasicPublish(configQueue.ExchangeName, "", properties, byteMessage);

                    //Logger.InfoToConsole("Client: {0}, Publish message {1} to: {2}", System.Threading.Thread.CurrentThread.ManagedThreadId, message.MessageId, configQueue.ExchangeName);

                    if (!message.IsAsync)
                    {
                        // Attesa della risposta dalla coda rpc temporanea
                        var consumer = new QueueingBasicConsumer(channel);
                        channel.BasicConsume(replyQueueName, false, consumer);
                        timerResponse = StartTimer();
                        while (true)
                        {
                            //Logger.InfoToConsole("Client: {0}, Wait for response to message {1} from queue: {2}", System.Threading.Thread.CurrentThread.ManagedThreadId, message.MessageId.Value, replyQueueName.QueueName);

                            //var ea = consumer.Queue.Dequeue();
                            RabbitMQ.Client.Events.BasicDeliverEventArgs ea;
                            consumer.Queue.Dequeue(WaitForResponseTimeOutMilliSec, out ea);
                            if (ea != null)
                            {
                                if (ea.BasicProperties.CorrelationId.Equals(correlationId, StringComparison.InvariantCultureIgnoreCase))
                                {   
                                    responseMessage = JsonSerializer.BytesToObject<MessageBrokerResponse>(ea.Body);

                                    //Logger.InfoToConsole("Client: {0}, Receive response to message {1} from queue: {2}", System.Threading.Thread.CurrentThread.ManagedThreadId, message.MessageId.Value, replyQueueName.QueueName);

                                    return responseMessage;
                                }
                                else if (timerResponse.Elapsed.TotalSeconds >= WaitForResponseTimeOutSec)
                                {
                                    responseMessage.Success = false;

                                    string timeoutError = string.Format("Caller Timeout (CorrelationId not found) - Message not aborted - Waiting for response to message: {0} from queue: {1} --> {2} timeout sec: {3} - Received CorrelationId: {4}, Expected CorrelationId: {5}", message.MessageId.Value, configQueue.QueueName, replyQueueName.QueueName, WaitForResponseTimeOutSec, ea.BasicProperties.CorrelationId, correlationId);
                                    var workflowOperationException = new WorkflowOperationException(MessageCodesSystem.ERR_SYS_MSGBROKER_CLIENT_RESPONSE_TIMEOUT, timeoutError);

                                    responseMessage.Error = workflowOperationException;

                                    //Logger.InfoToConsole("Client: {0}, Timeout waiting for response to message {1} from queue: {2}", System.Threading.Thread.CurrentThread.ManagedThreadId, message.MessageId.Value, replyQueueName.QueueName);

                                    return responseMessage;
                                }
                            }
                            else
                            {
                                responseMessage.Success = false;

                                string timeoutError = string.Format("Caller Timeout - Message not aborted - Waiting for response to message: {0} from queue: {1} --> {2} timeout sec: {3}", message.MessageId.Value, configQueue.QueueName, replyQueueName.QueueName, WaitForResponseTimeOutSec);
                                var workflowOperationException = new WorkflowOperationException(MessageCodesSystem.ERR_SYS_MSGBROKER_CLIENT_RESPONSE_TIMEOUT, timeoutError);

                                responseMessage.Error = workflowOperationException;

                                //Logger.InfoToConsole("Client: {0}, Timeout waiting for response to message {1} from queue: {2}", System.Threading.Thread.CurrentThread.ManagedThreadId, message.MessageId.Value, replyQueueName.QueueName);

                                return responseMessage;
                            }
                        }
                    }
                    else
                    {
                        if (messageQueue != null)
                            responseMessage.MessageId = messageQueue.MessageID;
                        responseMessage.Success = true;
                        return responseMessage;
                    }
                }
            }
            catch (Exception ex)
            {
                responseMessage.Success = false;
                responseMessage.Error = new WorkflowOperationException(MessageCodesSystem.ERR_SYS_MSGBROKER_CLIENT, new Exception(string.Format("EnqueueMessage {0} error: {1}", message.IsAsync ? "async" : "sync", ex.ToString())));
                return responseMessage;
            }
            finally
            {
                StopTimer(timerResponse);
            }
        }

        public MessageBrokerResponse EnqueueMessage(MessageBrokerRequest message)
        {
            return InternalEnqueueMessage(message);
        }

        public static MessageBrokerResponse CheckMessageAndQueue(MessageBrokerRequest message, out ConfigQueue configQueue)
        {
            MessageBrokerResponse responseMessage = new MessageBrokerResponse();
            configQueue = null;

            // Check message
            if (message == null)
            {
                responseMessage.Success = false;
                responseMessage.Error = new WorkflowOperationException(MessageCodesSystem.ERR_SYS_MSGBROKER_CLIENT, new Exception("Message cannot be null"));
                return responseMessage;
            }

            // Determine config queue (and WorkflowClassName)
            try
            {
                configQueue = Config.GetConfigQueue(message);
            }
            catch (Exception ex)
            {
                responseMessage.Success = false;
                responseMessage.Error = new WorkflowOperationException(MessageCodesSystem.ERR_SYS_MSGBROKER_CLIENT, new Exception(string.Format("Error getting config queue {0}", ex.ToString())));
                return responseMessage;
            }
            if (configQueue == null)
            {
                responseMessage.Success = false;
                responseMessage.Error = new WorkflowOperationException(MessageCodesSystem.ERR_SYS_MSGBROKER_CLIENT, new Exception(string.Format("ConfigQueue not found for WorkflowClassName: {0}", message.WorkflowClassName)));
                return responseMessage;
            }

            // Check WorkflowClassAssembly
            if (string.IsNullOrEmpty(message.WorkflowClassAssembly))
            {
                responseMessage.Success = false;
                responseMessage.Error = new WorkflowOperationException(MessageCodesSystem.ERR_SYS_MSGBROKER_CLIENT, new Exception(string.Format("WorkflowClassAssembly not specified or not found, Controller: {0}, Action: {1}, Company: {2}", message.Controller, message.Action, message.CompanyID)));
                return responseMessage;
            }

            // Check WorkflowClassName
            if (string.IsNullOrEmpty(message.WorkflowClassName))
            {
                responseMessage.Success = false;
                responseMessage.Error = new WorkflowOperationException(MessageCodesSystem.ERR_SYS_MSGBROKER_CLIENT, new Exception(string.Format("WorkflowClassName not specified or not found, Controller: {0}, Action: {1}, Company: {2}", message.Controller, message.Action, message.CompanyID)));
                return responseMessage;
            }

            responseMessage.Success = true;
            return responseMessage;
        }

        private static Stopwatch StartTimer()
        {
            var timer = new Stopwatch();
            timer.Start();
            return timer;
        }

        private static void StopTimer(Stopwatch timer)
        {
            if (timer != null)
                if (timer.IsRunning)
                    timer.Stop();
        }
    }
}
