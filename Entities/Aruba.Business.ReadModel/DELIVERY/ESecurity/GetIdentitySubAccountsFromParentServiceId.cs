namespace Aruba.Business.ReadModel.DELIVERY.ESecurity
{
    public class GetIdentitySubAccountsFromParentServiceId
    {
        public int ServiceId { get; set; }
        public int ServiceStatusID { get; set; }
        public string Code { get; set; }
        public string IdentityId { get; set; }
    }
}
