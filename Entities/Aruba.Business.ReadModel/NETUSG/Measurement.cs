using System;

namespace Aruba.Business.ReadModel.NETUSG
{
    public class Measurement
    {
        public DateTime Time { get; set; }

        public double Usage { get; set; }

        public double TotalUsage { get; set; }
    }
}
