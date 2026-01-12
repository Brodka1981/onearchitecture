using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.MessageBrokerSystem.Entities
{
    public class ConfigQueue
    {
        public string Name { get; set; }

        public bool IsEnabled { get; set; }
        public bool IsDefault { get; set; }

        public int ConsumerInstances { get; set; }

        public string ExchangeName { get; set; }
        public string QueueName { get; set; }

        public string ExchangeNameDL { get; set; }
        public string QueueNameDL { get; set; }

        public int DeadLetterQueueTTLSec { get; set; }
        public int DeadLetterQueueTTLMilliSec {
            get
            {
                return DeadLetterQueueTTLSec * 1000;
            }
        }

        public bool IsVolatile { get; set; }

        public ConfigQueue(string name, bool isEnabled, bool isDefault, int consumerInstance, string exchangeName, string queueName, string exchangeNameDL, string queueNameDL, int deadLetterQueueTTLSec, bool isVolatile)
        {
            Name = name;

            IsEnabled = isEnabled;
            IsDefault = isDefault;

            ConsumerInstances = consumerInstance;

            ExchangeName = exchangeName;
            QueueName = queueName;

            ExchangeNameDL = exchangeNameDL;
            QueueNameDL = queueNameDL;

            DeadLetterQueueTTLSec = deadLetterQueueTTLSec;

            IsVolatile = isVolatile;
        }

        public override string ToString()
        {
            return Name;
        }
    }
}
