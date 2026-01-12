using Aruba.Business.ReadModel.Enums;

namespace Aruba.Business.ReadModel
{
    public class FiberServiceRouterType
    {
        public int RouterTypeId { get; set; }
        public string Code { get; set; }
        public string Description { get; set; }
        public string OFDeviceType { get; set; }
        public FiberServiceProvider Provider { get; set; }
        public bool DefaultCgnatState { get; set; }
    }
}