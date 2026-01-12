using Aruba.Business.DTO.Enums;

namespace Aruba.Business.DTO
{
    public class ImportConnectivityAddressesRequest
    {
        public ConnectivityType ConnectivityType { get; set; }
        public int MaxCuncurrency { get; set; }
    }
}
