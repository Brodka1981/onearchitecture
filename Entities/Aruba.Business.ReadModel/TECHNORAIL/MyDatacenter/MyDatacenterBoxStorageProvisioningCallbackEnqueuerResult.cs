namespace Aruba.Business.ReadModel
{
    public class MyDatacenterBoxStorageProvisioningCallbackEnqueuerResult
    {
        public string ClassidraKey { get; set; }
        public string ClassidraServiceCode { get; set; }
        public string RequestId { get; set; }
        public bool Success { get; set; }
        public string ProcessAction { get; set; }
        public string Error { get; set; }
    }
}
