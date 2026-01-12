using Newtonsoft.Json;
using System;

namespace Aruba.Interfaces.DeliveryProvider.Entities
{
    public sealed class DeliveryProviderGenericError : DeliveryProviderError
    {
        public string Message { get; set; }

        [JsonConstructor]
        private DeliveryProviderGenericError()
        { }

        public DeliveryProviderGenericError(Exception ex)
            : this(ex.Message, ex)
        { }

        public DeliveryProviderGenericError(string message, Exception ex)
        {
            RawErrorText = ex.ToString();
            Message = message;
        }
    }
}
