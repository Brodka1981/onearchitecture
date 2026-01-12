using Aruba.MessageBrokerSystem.DAL;
using Aruba.Workflow;
using RabbitMQ.Client;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Concurrent;
using Aruba.MessageBrokerSystem.Entities;
using System.Net;
using System.Net.Sockets;

namespace Aruba.MessageBrokerSystem
{
    public static class Config
    {
        public static string ConsoleName { get; set; }
        public static int ConsoleId { get; set; }

        // Stores queues that were already configured, so we can avoid re-configuring them uselessly
        [ThreadStatic]
        private static Dictionary<string, DateTime> configuredQueues;

        private static Guid _instanceIdentifier = Guid.NewGuid();
        public static Guid InstanceIdentifier
        {
            get
            {
                return _instanceIdentifier;
            }
        }

        private static Object thisLock = new Object();
        public static MessageQueueProviders MessageQueueProviders = new MessageQueueProviders();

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

        private static int? _checkWfRunningEffectiveSec = null;
        public static int CheckWfRunningEffectiveSec
        {
            get
            {
                if (!_checkWfRunningEffectiveSec.HasValue)
                    _checkWfRunningEffectiveSec = ConfigurationManager.AppSettings.Get("CheckWfRunningEffectiveSec").ToInt(180);
                return _checkWfRunningEffectiveSec.Value;
            }
        }

        private static int? _updateWfStayAlivePollingSec = null;
        public static int UpdateWfStayAlivePollingSec
        {
            get
            {
                if (!_updateWfStayAlivePollingSec.HasValue)
                    _updateWfStayAlivePollingSec = ConfigurationManager.AppSettings.Get("UpdateWfStayAlivePollingSec").ToInt(60);
                return _updateWfStayAlivePollingSec.Value;
            }
        }

        private static int? _checkSchedulerRunningEffectiveSec = null;
        public static int CheckSchedulerRunningEffectiveSec
        {
            get
            {
                if (!_checkSchedulerRunningEffectiveSec.HasValue)
                    _checkSchedulerRunningEffectiveSec = ConfigurationManager.AppSettings.Get("CheckSchedulerRunningEffectiveSec").ToInt(300);
                return _checkSchedulerRunningEffectiveSec.Value;
            }
        }

        private static int? _updateSchedulerStayAlivePollingSec = null;
        public static int UpdateSchedulerStayAlivePollingSec
        {
            get
            {
                if (!_updateSchedulerStayAlivePollingSec.HasValue)
                    _updateSchedulerStayAlivePollingSec = ConfigurationManager.AppSettings.Get("UpdateSchedulerStayAlivePollingSec").ToInt(60);
                return _updateSchedulerStayAlivePollingSec.Value;
            }
        }

        private static int? _checkWfSyncMaxInsertedSec = null;
        public static int CheckWfSyncMaxInsertedSec
        {
            get
            {
                if (!_checkWfSyncMaxInsertedSec.HasValue)
                    _checkWfSyncMaxInsertedSec = ConfigurationManager.AppSettings.Get("CheckWfSyncMaxInsertedSec").ToInt(120);
                return _checkWfSyncMaxInsertedSec.Value;
            }
        }

        static Config()
        {
            ConsoleName = ConfigurationManager.AppSettings.Get("ConsoleName").ToStringEx("");
            ConsoleId = ConfigurationManager.AppSettings.Get("ConsoleId").ToInt(1);
            LoadMessageQueueProvidersConfiguration();
        }

        public static void LoadMessageQueueProvidersConfiguration()
        {
            var hostSetting = ConfigurationManager.AppSettings.Get("RabbitMQ_HostName");
            var userName = ConfigurationManager.AppSettings.Get("RabbitMQ_UserName");
            var password = ConfigurationManager.AppSettings.Get("RabbitMQ_Password");

            var messageQueueProviders = new MessageQueueProviders();
            if (!string.IsNullOrEmpty(hostSetting))
            {
                var hostsWithPort = hostSetting.Split(',');

                foreach (var hostNameWithPort in hostsWithPort)
                {
                    string host = "";
                    int? port = null;

                    var arr = hostNameWithPort.Split(':');
                    if (arr.Length > 0)
                        host = arr[0].Trim();
                    if (arr.Length > 1)
                        port = arr[1].Trim().ToIntNull();

                    var messageQueueProvider = new MessageQueueProvider(host, port, userName, password);
                    messageQueueProviders.Add(messageQueueProvider);
                }
            }
            lock (thisLock)
            {
                MessageQueueProviders = messageQueueProviders;
            }
        }

        public static ConfigQueue SetupMessageQueue(IModel channel, ConfigQueue configQueue)
        {
            if (configuredQueues == null)
                configuredQueues = new Dictionary<string, DateTime>();
            else if (configuredQueues.ContainsKey(configQueue.QueueName))
                return configQueue;

            var opts = new Dictionary<string, object>();
            try
            {
                // DLX Exchange and Queue
                // Messages will be requeued to main queue after 1min
                opts = new Dictionary<string, object>();
                opts["x-message-ttl"] = configQueue.DeadLetterQueueTTLMilliSec;
                opts["x-dead-letter-exchange"] = configQueue.ExchangeName;
                channel.ExchangeDeclare(configQueue.ExchangeNameDL, "direct", true);
                channel.QueueDeclare(configQueue.QueueNameDL, true, false, false, opts);
                channel.QueueBind(configQueue.QueueNameDL, configQueue.ExchangeNameDL, "");
            }
            catch
            {
                // Se la coda esiste già con ttl diverso torna errore!
                //  si dovrebbe eliminare e ricreare la coda con i nuovi parametri in separata sede
            }

            // Primary Exchange and Queue
            opts = new Dictionary<string, object>();
            opts["x-dead-letter-exchange"] = configQueue.ExchangeNameDL;
            channel.ExchangeDeclare(configQueue.ExchangeName, "direct", true);
            channel.QueueDeclare(configQueue.QueueName, true, false, false, opts);
            channel.QueueBind(configQueue.QueueName, configQueue.ExchangeName, "");

            configuredQueues[configQueue.QueueName] = DateTime.Now;

            return configQueue;
        }

        public static ConfigQueue GetConfigQueue(MessageBrokerRequest message)
        {
            ConfigQueue retConfigQueue = null;

            var configQueues = DAL.ArubaMessageBrokerDal.GetConfigQueues();

            // FIND WEBAPI WORKFLOW MAPPER
            var mapperWebApiWorkflow = DAL.ArubaMessageBrokerDal.GetMapperWebApiWorkflow(message);
            if (mapperWebApiWorkflow != null)
            {
                if (string.IsNullOrEmpty(message.WorkflowClassAssembly) || string.IsNullOrEmpty(message.WorkflowClassName))
                {
                    message.WorkflowClassAssembly = mapperWebApiWorkflow.WorkflowClassAssembly;
                    message.WorkflowClassName = mapperWebApiWorkflow.WorkflowClassName;
                }
            }

            // Check if queue is specified
            if (!string.IsNullOrEmpty(message.QueueConfigName))
            {
                var configQueueFound = configQueues.Where(x => x.Name.Equals(message.QueueConfigName, StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault();
                if (configQueueFound == null)
                {
                    throw new Exception(string.Format("Queue: {0}, not found", message.QueueConfigName));
                }
                message.QueueConfigName = configQueueFound.Name;
                return configQueueFound;
            }

            // FIND WORKFLOW QUEUE MAPPER
            var mapperWorkflowQueue = DAL.ArubaMessageBrokerDal.GetMapperWorkflowQueue(message);
            if (mapperWorkflowQueue != null)
            {
                retConfigQueue = configQueues.Where(x => x.Name.Equals(mapperWorkflowQueue.ConfigQueueName, StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault();
                if (retConfigQueue != null)
                {
                    message.QueueConfigName = mapperWorkflowQueue.ConfigQueueName;
                    return retConfigQueue;
                }
            }

            retConfigQueue = GetConfigQueueDefault(configQueues);
            message.QueueConfigName = retConfigQueue.Name;
            return retConfigQueue;
        }

        public static ConfigQueue GetConfigQueue(string name)
        {
            var configQueues = DAL.ArubaMessageBrokerDal.GetConfigQueues();

            var ret = configQueues.Where(x => x.Name == name).FirstOrDefault();

            if (ret != null)
                return ret;

            return GetConfigQueueDefault(configQueues);
        }

        public static ConfigQueue GetConfigQueueDefault(List<ConfigQueue> configQueues)
        {
            var configQueue = configQueues.Where(x => x.IsDefault).FirstOrDefault();
            if (configQueue != null)
                return configQueue;
            return new ConfigQueue("Default", true, true, 1, "aruba.exchange.default", "aruba.queue.default", "aruba.exchange.default.err", "aruba.queue.default.err", 10, false);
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

        //public static string LocalIPAddress()
        //{
        //    try
        //    {
        //        IPHostEntry host;
        //        string localIP = "";
        //        host = Dns.GetHostEntry(Dns.GetHostName());
        //        foreach (IPAddress ip in host.AddressList)
        //        {
        //            if (ip.AddressFamily == AddressFamily.InterNetwork)
        //            {
        //                localIP = ip.ToString();
        //                break;
        //            }
        //        }
        //        return localIP;
        //    }
        //    catch
        //    {
        //        return "127.0.0.1";
        //    }
        //}
    }
}
