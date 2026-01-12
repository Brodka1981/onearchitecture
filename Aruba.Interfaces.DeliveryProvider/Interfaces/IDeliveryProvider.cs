using Aruba.Interfaces.DeliveryProvider.Entities;

namespace Aruba.Interfaces.DeliveryProvider.Interfaces
{
    public interface IDeliveryProvider
    {
        SendResult Send(IMessage message);
    }
}
