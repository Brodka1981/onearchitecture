using System;

namespace Aruba.Business.ReadModel
{
    public class UsedSpaceData
    {
        public long Limit { get; set; }

        public DateTime Time { get; set; }

        public long TotalQuantity { get; set; }
    }
}
