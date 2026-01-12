namespace Aruba.Business.DTO
{
    public class UpdateFiberServiceAddressSearchRequest
    {
        public int AddressSearchId { get; set; }
        public int? ContactFormId { get; set; }
        public string Login { get; set; }
        public int? OrderId { get; set; }
        public bool? PianetaFibraRedirected { get; set; }
    }
}