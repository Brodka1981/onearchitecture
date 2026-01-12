using Aruba.Business.DTO.Enums;
using System;

namespace Aruba.Business.DTO.SslCertificate
{
    public class SslCertificateRenewal
    {
        public string CompanyCode { get; set; }
        public string CustomerCode { get; set; }

        public string DomainName { get; set; }

        public string Name { get; set; }
        public string Surname { get; set; }
        public string CodiceFiscale { get; set; }
        public string PartitaIva { get; set; }
        public string Email { get; set; }

        public Installation[] Installations { get; set; }

        public class Installation : IEquatable<Installation>
        {
            public string DomainName { get; set; }
            public string DomainName_Installing { get; set; }
            public Nullable<int> IdDominio { get; set; }
            public Nullable<int> IdDominioTerzoLivello { get; set; }
            public Nullable<int> IdArticolo { get; set; }
            public Nullable<int> IdStatus { get; set; }
            public SslCertificateInstallServiceHostingType HostingType { get; set; }

            public bool Equals(Installation other)
            {
                if (other == null)
                {
                    return false;
                }

                // Optimization for a common success case.
                if (Object.ReferenceEquals(this, other))
                {
                    return true;
                }

                // If run-time types are not exactly the same, return false.
                if (this.GetType() != other.GetType())
                {
                    return false;
                }

                // Return true if the fields match.
                // Note that the base class is not invoked because it is
                // System.Object, which defines Equals as reference equality.
                return DomainName == other.DomainName
                    && DomainName_Installing == other.DomainName_Installing
                    && IdDominio == other.IdDominio
                    && IdDominioTerzoLivello == other.IdDominioTerzoLivello
                    && IdArticolo == other.IdArticolo
                    && HostingType == other.HostingType;
            }
        }

        public string Notes { get; set; }
        public string UserIns { get; set; }
    }

    public class SslCertificateRenewalAsync : SslCertificateRenewal
    {
        public int ServiceID { get; set; }
        public string CA_Certificate_ID { get; set; }

        public bool SkipEmailNotification { get; set; }

        public bool SkipUpdateExpireDate { get; set; }
    }

    public class SslCertificateRenewalAsyncLog : SslCertificateRenewalAsync
    {
        public SslCertificateRenewalAsyncLog()
        { }

        public SslCertificateRenewalAsyncLog(SslCertificateRenewalAsync item)
        {
            this.CA_Certificate_ID = item.CA_Certificate_ID;
            this.CodiceFiscale = item.CodiceFiscale;
            this.CompanyCode = item.CompanyCode;
            this.CustomerCode = item.CustomerCode;
            this.DomainName = item.DomainName;
            this.Email = item.Email;
            this.Installations = item.Installations;
            this.Name = item.Name;
            this.Notes = item.Notes;
            this.PartitaIva = item.PartitaIva;
            this.ServiceID = item.ServiceID;
            this.SkipEmailNotification = item.SkipEmailNotification;
            this.SkipUpdateExpireDate = item.SkipUpdateExpireDate;
            this.Surname = item.Surname;
            this.UserIns = item.UserIns;
        }

        public int? MessageID { get; set; }

        public bool DomainBlocked { get; set; }
    }

    public class SslCertificateRenewalInstall
    {
        public SslCertificateRenewalAsync SslCertificateRenewalAsync { get; set; }

        public int ServiceID_Renewed { get; set; }

    }
}