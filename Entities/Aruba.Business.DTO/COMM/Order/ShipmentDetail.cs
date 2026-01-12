namespace Aruba.Business.DTO
{
    public class ShipmentDetail
    {
        public bool UseResidenceAddress { get; set; }
        public int? IdDeliveryPointType { get; set; }
        public string Place { get; set; }
        public string Name { get; set; }
        public string LastName { get; set; }
        public string CountryCode { get; set; }
        public string ProvinceCode { get; set; }
        public string CityName { get; set; }
        public string Address { get; set; }
        public string ZipCode { get; set; }
        public string ShipmentPhone { get; set; }
        public string ShipmentEmail { get; set; }
        public string DeliveryPointWeekTime { get; set; }
        public string DeliveryPointSaturdayTime { get; set; }
    }
}
