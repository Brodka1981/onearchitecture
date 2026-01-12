namespace Aruba.Business.DTO
{
    public class AddFiberServiceAddressSearchRequest
    {
        public string ProvinceCode { get; set; }
        public string City { get; set; }
        public string Address { get; set; }
        public string AddressNumber { get; set; }
        public string ZipCode { get; set; }
        public bool SearchResultSuccess { get; set; }
        public string IPAddress { get; set; }
        public long? EGONAddressNumberId { get; set; }
        public string Login { get; set; }
        public bool? PianetaFibraCovered { get; set; }
        public bool? PianetaFibraRedirected { get; set; }
    }
}