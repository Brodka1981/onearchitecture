using Aruba.Business.ReadModel.Enums;

namespace Aruba.Business.ReadModel
{
    public class FiberServiceConnectionTypeInfo
    {
        public FiberServiceConnectionType Type { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public FiberServiceProvider Provider { get; set; }
        public FiberServiceTechnology Technology { get; set; }
    }
}