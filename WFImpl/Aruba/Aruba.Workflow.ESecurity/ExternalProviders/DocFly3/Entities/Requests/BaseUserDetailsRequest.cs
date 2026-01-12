namespace Aruba.Workflow.ESecurity.ExternalProviders.DocFly3.Entities
{
    class BaseUserDetailsRequest
    {
        public User user { get; set; }
        public bool showExpiredServices { get; set; }
    }
}
