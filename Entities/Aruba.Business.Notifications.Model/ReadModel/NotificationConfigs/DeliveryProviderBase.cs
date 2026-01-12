namespace Aruba.Business.Notifications.Model.ReadModel
{
    public class DeliveryProviderBase
    {
        public int ProviderID { get; set; }
        public int ProviderTypeID { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int CertificationTypeID { get; set; }
    }
}
