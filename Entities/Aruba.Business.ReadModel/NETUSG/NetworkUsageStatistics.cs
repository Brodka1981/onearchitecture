using System.Collections.Generic;

namespace Aruba.Business.ReadModel.NETUSG
{
    public class NetworkUsageStatistics
    {
        public int ItemCount { get; set; }

        public int Density { get; set; }

        public IEnumerable<Measurement> Inbound { get; set; }

        public IEnumerable<Measurement> Outbound { get; set; }
    }
}
