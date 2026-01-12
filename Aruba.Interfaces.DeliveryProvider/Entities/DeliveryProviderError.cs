using System.Collections.Generic;

namespace Aruba.Interfaces.DeliveryProvider.Entities
{
    public abstract class DeliveryProviderError
    {
        public string RawErrorText { get; set; }
        public ICollection<DeliveryProviderError> InnerErrors { get; set; }

        public DeliveryProviderError()
        {
            RawErrorText = string.Empty;
            InnerErrors = new List<DeliveryProviderError>();
        }
    }
}
