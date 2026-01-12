using Aruba.MessageBrokerSystem.Client;
using Aruba.MessageBrokerSystem.Entities;

namespace UnitTestWebApi
{
    public class ProviderProducerUnitTest : IProviderProducer
    {
        public MessageBrokerResponse EnqueueMessage(MessageBrokerRequest message)
        {
            ConfigQueue configQueue;
            var response = Producer.CheckMessageAndQueue(message, out configQueue);
            response.IsAsync = message.IsAsync;
            return response;
        }
    }
}
