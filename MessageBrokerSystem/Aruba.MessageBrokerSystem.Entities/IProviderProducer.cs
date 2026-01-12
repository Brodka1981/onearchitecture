
namespace Aruba.MessageBrokerSystem.Entities
{
    public interface IProviderProducer
    {
        MessageBrokerResponse EnqueueMessage(MessageBrokerRequest message);
    }
}
