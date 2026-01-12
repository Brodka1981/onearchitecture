using System;

namespace Aruba.Business.ReadModel.SslCertificate
{
    public class GetSslCertificateServicesReport
    {
        public int ServiceID { get; set; }
        public Nullable<int> ParentServiceID { get; set; }
        public int ProvisioningTypeID { get; set; }
        public Nullable<System.DateTime> ActivatedOnUtc { get; set; }
        public Nullable<System.DateTime> DeactivatedOnUtc { get; set; }
        public Nullable<System.DateTime> ExpiresOnUtc { get; set; }
        public int ServiceStatusID { get; set; }
        public string ServiceDeliveryMessage { get; set; }
        public Nullable<int> ServiceDeliveryStatusID { get; set; }
        public Nullable<System.DateTime> ServiceDeliveryOnUtc { get; set; }
        public string DomainName { get; set; }
        public int SslCertificateServiceStatusID { get; set; }
        public Nullable<System.DateTime> GeneratedOnUtc { get; set; }
        public System.DateTime GeneratingOnUtc { get; set; }
        public Nullable<System.DateTime> RevokingOnUtc { get; set; }
        public Nullable<System.DateTime> RevokedOnUtc { get; set; }
    }
}
