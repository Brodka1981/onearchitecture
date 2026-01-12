using System;

namespace Aruba.Workflow.ESecurity.ExternalProviders.DocFly3.Entities
{
    class BaseServiceArchivesData
    {
        public string userId { get; set; }
        public string serviceId { get; set; }
        public ArchiveResponse[] archives { get; set; }
    }
}
