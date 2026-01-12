namespace Aruba.Business.DTO
{
    public class OrderCustomerIdentity
    {
        public int? ExistingCustomerIdentityID { get; set; }
        public CustomerContactData Contacts { get; set; }
    }
}
