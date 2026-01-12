using Aruba.Business.ReadModel.Enums;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class FiberServiceSvlanResult
    {
        public int? CurrentPage { get; set; }
        public int TotalRecord { get; set; }
        public List<FiberServiceSvlan> Svlans { get; set; }
    }

    public class FiberServiceSvlan
    {
        public string Pop { get; set; }
        public string Kit { get; set; }
        public int Svlan { get; set; }
        public FiberServiceProvider Provider { get; set; }
        public FiberServiceConnectionType ConnectionType { get; set; }
        public bool IsActive { get; set; }
        public int Priority { get; set; }
    }
}