using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class BandwidthItem
    {
        public int Value { get; set; }
        public string UnitCode { get; set; }
    }
        public class BandwidthConsumption
    {
        public BandwidthItem BandwidthMax { get; set; }
        public BandwidthItem BandwidthLimit { get; set; }
    }
}
