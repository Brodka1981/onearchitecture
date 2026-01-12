namespace Aruba.Workflow.ESecurity.ExternalProviders.DocFly.ApiEntities
{
    public class SetQuotaResponse
    {
        public string result { get; set; }
        public long timestamp { get; set; }
        public int userSpace { get; set; }
        public int errorType { get; set; }
        public string error { get; set; }
    }
}
