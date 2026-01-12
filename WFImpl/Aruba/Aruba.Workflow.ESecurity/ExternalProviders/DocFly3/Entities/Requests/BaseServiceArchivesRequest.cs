namespace Aruba.Workflow.ESecurity.ExternalProviders.DocFly3.Entities
{
    public class BaseServiceArchivesRequest
    {
        public string userId { get; set; }
        public string serviceId { get; set; }
        public ArchiveRequest[] archives { get; set; }
    }
}
