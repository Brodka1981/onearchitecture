using Aruba.Business.ReadModel.Enums;
using Aruba.DAL.Common;
using System;
using System.Data.Entity.Core.EntityClient;
using System.Data.SqlClient;
using System.Linq;

namespace Aruba.Redirect.DAL
{
    public class ArubaRedirectDAL : DalBase
    {
        private readonly string _connectionString;
        private readonly Lazy<redirectEntities> _redirectEntitiesContext;

        private redirectEntities RedirectEntitiesFactory()
        {
            return new redirectEntities(_connectionString);
        }

        public redirectEntities RedirectContext
        {
            get { return _redirectEntitiesContext.Value; }
        }

        public ArubaRedirectDAL() : base("ArubaRedirect")
        {
            var entityConnectionStringBuilder = new EntityConnectionStringBuilder()
            {
                ProviderConnectionString = ConnectionString,
                Provider = ProviderName,
                Metadata = redirectEntities.Metadata
            };
            _connectionString = entityConnectionStringBuilder.ToString();
            _redirectEntitiesContext = new Lazy<redirectEntities>(RedirectEntitiesFactory);
        }

        public bool UpdateSslStatusId(string domain, SslCertificateInstallServiceStatus status)
        {
            domain = domain.StartsWith("www.") ? domain.Substring(4) : domain;
            var wwwDomain = domain.StartsWith("www.") ? domain : "www." + domain;
            return this.RedirectContext.Database.ExecuteSqlCommand(
                 @"Update HostDomain Set SslStatusId = @status Where Dominio = @domain or Dominio = @wwwDomain",
                new SqlParameter("domain", domain), new SqlParameter("wwwDomain", wwwDomain), new SqlParameter("status", (int)status)
            ) > 0;
        }

        public bool GetAttivo(string domain)
        {
            domain = domain.StartsWith("www.") ? domain.Substring(4) : domain;
            var wwwDomain = domain.StartsWith("www.") ? domain : "www." + domain;
            return this.RedirectContext.Database.SqlQuery<bool>(
                 @"Select top 1 Attivo From HostDomain Where Dominio = @domain or Dominio = @wwwDomain",
                new SqlParameter("domain", domain), new SqlParameter("wwwDomain", wwwDomain)).FirstOrDefault();
        }
    }
}
