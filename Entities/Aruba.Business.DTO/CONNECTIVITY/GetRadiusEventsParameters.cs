using System;

namespace Aruba.Business.DTO
{
    public class GetRadiusEventsParameters
    {
        public string CallingStationId { get; set; }
        public string Kit { get; set; }
        public string Cvlan { get; set; }
        public string Svlan { get; set; }
        public string MacAddress { get; set; }
        public DateTime? StartDateUtc { get; set; }
        public DateTime? EndDateUtc { get; set; }
        public int CurrentPage { get; set; }
        public int PageSize { get; set; }
    }
}
