namespace Aruba.Workflow.ESecurity.ExternalProviders.DocFly3.Entities
{
    public class BaseUserCreateRequest
    {
        public Owner owner { get; set; }
        public string[] channels { get; set; }
    }
}
