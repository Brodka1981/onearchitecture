namespace Aruba.Business.DTO.ESecurity.Result
{
    public class PostConversionResult
    {
        public string ExternalID { get; set; }

        public string OrderID { get; set; }

        public bool IsRetry { get; set; }

        public bool NewCustomerCreated { get; set; }

        public bool UpdateServices { get; set; }
    }
}