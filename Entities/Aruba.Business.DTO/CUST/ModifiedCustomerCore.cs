namespace Aruba.Business.DTO
{
    public class ModifiedCustomerCore
    {
        public string CustomerCode { get; set; }
        public string CompanyCode { get; set; }
        //public int CustomerID { get; set; }
        public ModifiedCustomerContactDataCore ContactData { get; set; }
        public CustomerContactData LegaleRepresentative { get; set; }
        public GdprParameters GdprParameters { get; set; }
        public string CommLanguage { get; set; }
        public string RequestDevice { get; set; }
    }
}