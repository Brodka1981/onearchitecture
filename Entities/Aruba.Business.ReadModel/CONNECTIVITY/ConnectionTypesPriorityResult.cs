using Aruba.Business.ReadModel.Enums;

namespace Aruba.Business.ReadModel
{
    public class ConnectionTypesPriorityResult
    {
        public FiberServiceConnectionType Type { get; set; }
        public FiberServiceTechnology Technology { get; set; }
        public FiberServiceProvider Provider { get; set; }
        public int Priority { get; set; }
        public bool CoverageNotificationEnabled { get; set; }
    }
}