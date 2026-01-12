using System.Collections.Generic;

namespace Aruba.Business.DTO
{
    public class QuotaResponse
    {
        public string Result { get; set; }
        public long Timestamp { get; set; }
        public long UsedUserSpace { get; set; }
        public long TotalUserSpace { get; set; }
        public long ErrorType { get; set; }
        public string Error { get; set; }
        public List<ArchiveList> ArchiveList { get; set; }
    }

    public class ArchiveList
    {
        public string Name { get; set; }
        public string NodeRef { get; set; }
        public string Type { get; set; }
        public long UsedSpace { get; set; }
    }
}
