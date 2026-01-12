using System;

namespace Aruba.Business.ReadModel.SslCertificate
{
    public class SslCertificateInstallServicesResult
    {
        public int ServiceID { get; set; }
        public Nullable<int> ParentServiceID { get; set; }
        public int CompanyID { get; set; }
        public int CustomerID { get; set; }
        public int ProvisioningTypeID { get; set; }
        public int ClassOfServiceID { get; set; }
        public int Quantity { get; set; }
        public DateTime? ActivatedOnUtc { get; set; }
        public DateTime? DeactivatedOnUtc { get; set; }
        public Nullable<System.DateTime> ExpiresOnUtc { get; set; }
        public int ServiceStatusID { get; set; }
        public string ServiceStatus { get; set; }
        public System.DateTime ProvisioningOnUtc { get; set; }
        public Nullable<System.DateTime> ProvisionedOnUtc { get; set; }
        public Nullable<System.DateTime> UnprovisioningOnUtc { get; set; }
        public Nullable<System.DateTime> UnprovisionedOnUtc { get; set; }
        public int SslCertificateInstallServiceHostingTypeID { get; set; }
        public int SslCertificateInstallServiceStatusID { get; set; }
        public string InstallServiceStatus { get; set; }
        public string HostyngType { get; set; }
        public string DomainName { get; set; }
        public string ParentDomainName { get; set; }
        public int? ServiceDeliveryStatusID { get; set; }
        public string ServiceDeliveryMessage { get; set; }
        public DateTime? ServiceDeliveryOnUtc { get; set; }


        public Nullable<int> IdDominio { get; set; }
        public Nullable<int> IdDominioTerzoLivello { get; set; }
        public Nullable<int> IdArticolo { get; set; }

    }
}
