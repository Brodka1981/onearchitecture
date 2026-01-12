namespace Aruba.Interfaces.DeliveryProvider.Entities
{
    public sealed class SendResult
    {
        public bool Success { get; set; }

        public string ProviderResponse { get; set; }

        public DeliveryProviderError Error { get; set; }

        public SendResult()
        {            
            Success = false;
        }

        public string PrintAllRawErrors()
        {
            if (Error == null)
                return string.Empty;

            return Error.RawErrorText ?? string.Empty;
        }
    }
}
