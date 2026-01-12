using Aruba.Business.DTO.Enums;

namespace Aruba.Business.DTO
{
    public class CreateFiberPacPalServiceRequest
    {
        public string RemoteId { get; set; }
        public int ProfileId { get; set; }
        public string Kit { get; set; }
        public string Pop { get; set; }
        public int Svlan { get; set; }
        public int Cvlan { get; set; }
        public FiberServiceIpv4AddressMode Ipv4AddressMode { get; set; }
        public string ProvinceCode { get; set; }
    }
}
