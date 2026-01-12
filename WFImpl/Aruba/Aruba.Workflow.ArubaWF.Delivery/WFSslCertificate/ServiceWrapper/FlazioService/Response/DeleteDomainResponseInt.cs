namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.ServiceWrapper
{
    public class DeleteDomainResponseInt
    {
        public bool Result { get; set; }
        public string Message { get; set; }

        public string[] Data { get; set; }
        public ErrorResp Error { get; set; }
    }
}