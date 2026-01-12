namespace Aruba.Business.Infrastructure.Model.ReadModel.MessageBroker
{
    public class ConfigQueue
    {
        public string Name { get; set; }
        public string QueueName { get; set; }
        public string QueueNameDL { get; set; }
        public int ConsumerInstances { get; set; }
        public string ExchangeName { get; set; }
        public string ExchangeNameDL { get; set; }
        public int DeadLetterQueueTTLSec { get; set; }
        public bool IsDefault { get; set; }
        public bool IsEnabled { get; set; }
    }
}
