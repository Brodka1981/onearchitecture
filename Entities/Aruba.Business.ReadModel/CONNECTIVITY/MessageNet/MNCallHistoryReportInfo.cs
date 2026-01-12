using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel.CONNECTIVITY.MessageNet
{
    public class MNCallHistoryReportInfo
    {
        [JsonProperty("id")]
        public string ReportId { get; set; }

        [JsonProperty("userid")]
        public string UserId { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("tipo")]
        public string ReportTypeCode { get; set; }

        [JsonProperty("filetype")]
        public string ReportFileType { get; set; }

        [JsonProperty("data")]
        public DateTime ReferenceDate { get; set; }

        [JsonProperty("inizio")]
        public DateTime StartDate { get; set; }

        [JsonProperty("fine")]
        public DateTime EndDate { get; set; }

        [JsonProperty("metadata")]
        public Dictionary<string, string> Metadata { get; set; }
    }
}
