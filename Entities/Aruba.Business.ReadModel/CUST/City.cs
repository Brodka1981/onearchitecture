namespace Aruba.Business.ReadModel
{
    public class City
    {
        public int CityID { get; set; }
        public int? ProvinceID { get; set; }
        public int? CountryID { get; set; }
        public string Code { get; set; }
        public string NameEnglish { get; set; }
        public bool Suppressed { get; set; }
    }
}
