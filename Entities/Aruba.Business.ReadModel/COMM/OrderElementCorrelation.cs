using System;

namespace Aruba.Business.ReadModel
{
    public class OrderElementCorrelation
    {
        public int ElementNumber { get; set; }
        public int? ParentElementNumber { get; set; }
    }
}
