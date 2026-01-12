using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class CloudOpenStackNetMetrics
    {
        public int ServerId { get; set; }
        public string ServerUniqueName { get; set; }
        public List<CloudOpenStackNetMetric> Metrics { get; set; }
    }

    public class CloudOpenStackNetMetric
    {
        public int? KbpsIn { get; set; }

        public int? KbpsOut { get; set; }

        public DateTime Time { get; set; }

    }
}
