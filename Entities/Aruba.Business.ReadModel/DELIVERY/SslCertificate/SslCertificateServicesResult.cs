using System;

namespace Aruba.Business.ReadModel.SslCertificate
{
    public class SslCertificateServicesResult
    {
        public int ServiceID { get; set; }
        public Nullable<int> ParentServiceID { get; set; }
        public int CompanyID { get; set; }
        public int CustomerID { get; set; }
        public int ProvisioningTypeID { get; set; }
        public DateTime? ActivatedOnUtc { get; set; }
        public DateTime? DeactivatedOnUtc { get; set; }
        public Nullable<System.DateTime> ExpiresOnUtc { get; set; }
        public int ClassOfServiceID { get; set; }
        public int Quantity { get; set; }
        public int ServiceStatusID { get; set; }
        public string ServiceStatus { get; set; }
        public Nullable<int> CSR_ID { get; set; }
        public string CA_Certificate_ID { get; set; }
        public string Certificate_SerialNumber { get; set; }
        public string DomainName { get; set; }
        public int SslCertificateServiceStatusID { get; set; }
        public System.DateTime GeneratingOnUtc { get; set; }
        public Nullable<System.DateTime> GeneratedOnUtc { get; set; }
        public Nullable<System.DateTime> RevokingOnUtc { get; set; }
        public Nullable<System.DateTime> RevokedOnUtc { get; set; }
        public Nullable<System.DateTime> SuspendingOnUtc { get; set; }
        public Nullable<System.DateTime> SuspendedOnUtc { get; set; }
        public Nullable<System.DateTime> ReactivatingOnUtc { get; set; }
        public Nullable<System.DateTime> ReactivatedOnUtc { get; set; }
        public string SslCertificateServiceStatus { get; set; }
        public int? ServiceDeliveryStatusID { get; set; }
        public string ServiceDeliveryMessage { get; set; }
        public DateTime? ServiceDeliveryOnUtc { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public string CodiceFiscale { get; set; }
        public string PartitaIva { get; set; }
        public string Email { get; set; }
        public bool NotRenew { get; set; }
        public string CompanyName { get; set; }
        public string CertificateTypeShortName { get; set; } 
        public int CertificateTypeID { get; set; }
    }
}
