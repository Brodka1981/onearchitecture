using System.Collections.Generic;

namespace Aruba.Workflow.ESecurity.ExternalProviders.DocFly.ApiEntities
{
    public class QuotaResponse
    {
        public string result { get; set; }
        public long timestamp { get; set; }
        public long usedUserSpace { get; set; }
        public long totalUserSpace { get; set; }
        public int errorType { get; set; }
        public string error { get; set; }
        public List<ArchiveList> archiveList { get; set; }
    }

    public class ArchiveList
    {
        public string name { get; set; }
        public string nodeRef { get; set; }
        public string type { get; set; }
        public long usedSpace { get; set; }
    }
}
