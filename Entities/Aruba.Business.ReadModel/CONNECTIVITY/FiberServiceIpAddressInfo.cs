using Aruba.Business.ReadModel.Enums;

namespace Aruba.Business.ReadModel
{
    public class FiberServiceIpAddressInfo
    {
        public FiberServiceIpAddressType Type { get; set; }
        public string Address { get; set; }
        public bool IsStatic { get; set; }
    }
}