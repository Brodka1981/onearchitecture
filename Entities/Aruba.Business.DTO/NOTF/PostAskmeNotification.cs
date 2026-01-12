using System.Collections.Generic;

namespace Aruba.Business.DTO
{
    public class PostAskmeNotification
    {
        public PostAskmeNotification()
        {
            Parameters = new Dictionary<string, string>();
        }

        public int RequestTypeId { get; set; }
        public Dictionary<string, string> Parameters { get; set; }
        public string ServiceCode { get; set; }
        public string ParentCode { get; set; }
        public string RequestTypeCode { get; set; }
        public string PriorityCode { get; set; }
        public string ServiceName { get; set; }
        public string ServiceCategory { get; set; }
    }
}