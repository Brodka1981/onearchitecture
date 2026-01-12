using RabbitMQ.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.MessageBrokerSystem
{
    public class MessageQueueProvider
    {
        public string Host { get; set; }
        public int? Port { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }

        private IConnection _connection;
        public IConnection Connection
        {
            get
            {
                Exception ex;
                Init(out ex);
                return _connection;
            }
        }

        public bool IsOpen
        {
            get
            {
                return (_connection != null && _connection.IsOpen);
            }
        }

        private static Object thisLock = new Object();

        public MessageQueueProvider(string host, int? port, string userName, string password)
        {
            Host = host;
            Port = port;
            UserName = userName;
            Password = password;
        }

        public bool Init(out Exception providerException)
        {
            if (!IsOpen)
            {
                lock (thisLock)
                {
                    if (!IsOpen)
                    {
                        try
                        {
                            ConnectionFactory factory = new ConnectionFactory();
                            factory.HostName = Host;
                            if (Port.HasValue)
                            {
                                factory.Port = Port.Value;
                            }
                            if (!string.IsNullOrEmpty(UserName) && !string.IsNullOrEmpty(Password))
                            {
                                factory.UserName = UserName;
                                factory.Password = Password;
                            }
                            _connection = factory.CreateConnection();
                        }
                        catch (Exception ex)
                        {
                            providerException = ex;
                            return false;
                        }
                    }
                }
            }
            providerException = null;
            return true;
        }

        public string GetConnectionHostInfo()
        {
            string ret = "";
            try
            {
                if (_connection != null)
                {
                    ret = string.Format("{0}:{1}", _connection.Endpoint.HostName, _connection.Endpoint.Port);
                }
                else
                {
                    ret = string.Format("{0}:{1}", Host, Port.GetValueOrDefault());
                }
            }
            catch
            {
                ret = string.Format("{0}:{1}", Host, Port.GetValueOrDefault());
            }
            return ret;
        }
    }

    public class MessageQueueProviders : List<MessageQueueProvider>
    {
        private static Object thisLock = new Object();
        private MessageQueueProvider currentConnectedMessageQueueProvider;
        private int currentConnectedMessageQueueProviderIndex = -1;

        public bool GetConnectedMessageQueueProvider(out MessageQueueProvider messageQueueProvider, out Exception providerException)
        {
            if (currentConnectedMessageQueueProvider == null || !currentConnectedMessageQueueProvider.IsOpen)
            {
                lock (thisLock)
                {
                    if (currentConnectedMessageQueueProvider == null || !currentConnectedMessageQueueProvider.IsOpen)
                    {
                        providerException = null;
                        for (int i = 0; i < this.Count; i++)
                        {
                            if (this[i].Init(out providerException))
                            {
                                currentConnectedMessageQueueProvider = this[i];
                                currentConnectedMessageQueueProviderIndex = i;

                                providerException = null;
                                messageQueueProvider = currentConnectedMessageQueueProvider;
                                return true;
                            }
                        }
                        if (providerException == null)
                            providerException = new Exception("Unable to find connected message queue provider");
                        messageQueueProvider = null;
                        return false;
                    }
                }
            }

            providerException = null;
            messageQueueProvider = currentConnectedMessageQueueProvider;
            return true;
        }

        public MessageQueueProvider GetCurrentConnectedMessageQueueProvider()
        {
            return currentConnectedMessageQueueProvider;
        }
    }
}
