using System;

namespace Aruba.Business.ReadModel.SslCertificate
{
    public class GetSslCertificateInstallServicesReport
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
        public string ServiceStatus { get; set; }
        public Nullable<System.DateTime> ProvisionedOnUtc { get; set; }
        public System.DateTime ProvisioningOnUtc { get; set; }
        public Nullable<System.DateTime> UnprovisionedOnUtc { get; set; }
        public Nullable<System.DateTime> UnprovisioningOnUtc { get; set; }
        public int SslCertificateInstallServiceHostingTypeID { get; set; }
        public int SslCertificateInstallServiceStatusID { get; set; }
        public string DomainName { get; set; }
        public string InstallServiceStatus { get; set; }
        public string HostyngType { get; set; }
    }
}
