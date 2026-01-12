namespace Aruba.Business.Notifications.Model.DTO
{
    public class AdditionalInfo
    {
        public int? CompanyID { get; set; }
        public int? CustomerID { get; set; }
        public string OrderID { get; set; }
        public int? ServiceID { get; set; }
        public string ContractCode { get; set; }
        public string UniqueContextCode { get; set; }
    }
}
