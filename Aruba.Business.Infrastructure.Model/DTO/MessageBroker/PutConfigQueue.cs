namespace Aruba.Business.Infrastructure.Model.DTO.MessageBroker
{
    public class PutConfigQueue
    {
        public string Name { get; set; }
        public int ConsumerInstances { get; set; }
    }
}
