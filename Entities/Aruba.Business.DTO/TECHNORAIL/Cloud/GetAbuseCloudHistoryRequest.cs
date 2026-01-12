using System;

namespace Aruba.Business.DTO
{
    public class GetAbuseCloudHistoryRequest
    {
        public int? IdSegnalazione { get; set; }
        public int PageNum { get; set; }
        public int PageSize { get; set; }
        public DateTime? DateHistoryTo { get; set; }
        public DateTime? DateHistoryFrom { get; set; }

    }
}