using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class VDSOpenStackGetServerNetMetricsResult
    {
        public int ServerId { get; set; }
        public List<VDSOpenStackNetMetric> Metrics { get; set; }
    }

    public class VDSOpenStackNetMetric
    {
        public int KbpsIn { get; set; }

        public int KbpsOut { get; set; }

        public DateTime Time { get; set; }

    }
}
