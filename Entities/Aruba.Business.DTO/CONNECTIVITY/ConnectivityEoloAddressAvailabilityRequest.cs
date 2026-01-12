namespace Aruba.Business.DTO
{
    public class ConnectivityEoloAddressAvailabilityRequest
    {
        public string ProvinceCode { get; set; }
        public string ZipCode { get; set; }
        public string CityName { get; set; }
        public string StreetName { get; set; }
        public string HouseNumber { get; set; }
        public string HouseNumberExtension { get; set; }
    }
}