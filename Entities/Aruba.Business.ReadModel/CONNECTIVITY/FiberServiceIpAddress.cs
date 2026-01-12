using Aruba.Business.ReadModel.Enums;

namespace Aruba.Business.ReadModel
{
    public class FiberServiceIpAddress
    {
        public FiberServiceIpAddressType AddressType { get; set; }
        public string Address { get; set; }
    }
}