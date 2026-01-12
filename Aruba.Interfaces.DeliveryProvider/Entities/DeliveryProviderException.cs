using Newtonsoft.Json;
using System;

namespace Aruba.Interfaces.DeliveryProvider.Entities
{
    public sealed class DeliveryProviderException : Exception
    {
        public DeliveryProviderError DeliveryProviderError { get; set; }

        [JsonConstructor]
        private DeliveryProviderException()
        { }

        public DeliveryProviderException(DeliveryProviderError deliveryProviderError)
        {
            DeliveryProviderError = deliveryProviderError;
        }

        public override string ToString()
        {
            return $"Raw error: {DeliveryProviderError.RawErrorText ?? "N/A"}" +
                $"{Environment.NewLine}" +
                $"{base.ToString()}";
        }
    }
}
