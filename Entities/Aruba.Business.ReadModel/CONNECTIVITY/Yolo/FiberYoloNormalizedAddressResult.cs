namespace Aruba.Business.ReadModel
{
    public class FiberYoloNormalizedAddressResult
    {
        public long EgonAddressId { get; set; }
        public string ProvinceCode { get; set; }
        public string ZipCode { get; set; }
        public string CityName { get; set; }
        public string AddressName { get; set; }
        public string AddressNumber { get; set; }
        public string AddressNumberExtension { get; set; }
    }
}