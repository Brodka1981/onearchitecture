using Newtonsoft.Json;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel.CONNECTIVITY.MessageNet
{
    public class MNCallHistoryReportsResult
    {
        [JsonProperty("reports")]
        public List<MNCallHistoryReportInfo> Reports { get; set; }
    }
}
