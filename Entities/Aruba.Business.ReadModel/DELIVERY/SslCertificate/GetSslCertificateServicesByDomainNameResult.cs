using System;

namespace Aruba.Business.ReadModel.SslCertificate
{
    public class GetSslCertificateServicesByDomainNameResult
    {
        public int ServiceID { get; set; }
        public Nullable<int> ParentServiceID { get; set; }
        public int CompanyID { get; set; }
        public int CustomerID { get; set; }
        public int ProvisioningTypeID { get; set; }
        public Nullable<System.DateTime> ActivatedOnUtc { get; set; }
        public Nullable<System.DateTime> ExpiresOnUtc { get; set; }
        public Nullable<System.DateTime> DeactivatedOnUtc { get; set; }
        public int ClassOfServiceID { get; set; }
        public int Quantity { get; set; }
        public int ServiceStatusID { get; set; }
        public Nullable<int> CSR_ID { get; set; }
        public string DomainName { get; set; }
        public int SslCertificateServiceStatusID { get; set; }
        public Nullable<System.DateTime> StoredOnUtc { get; set; }
        public Nullable<System.DateTime> ProvisionedOnUtc { get; set; }
        public Nullable<int> SslCertificateInstallServiceHostingTypeID { get; set; }
        public Nullable<int> SslCertificateInstallServiceStatusID { get; set; }
    }
}
