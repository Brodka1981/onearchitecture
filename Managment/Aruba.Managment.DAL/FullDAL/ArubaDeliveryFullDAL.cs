using Aruba.Business.DTO.Enums;
using Aruba.Managment.DAL.Contexts;
using System;
using System.Collections.Generic;
using System.Data.Entity.Core.EntityClient;
using System.Data.SqlClient;
using System.Linq;

namespace Aruba.Managment.DAL.FullDAL
{
    public class ArubaDeliveryFullDAL : ReadDAL.ArubaDeliveryReadDAL
    {
        ArubaDeliveryEntities managementModel;

        public ArubaDeliveryFullDAL()
            : base()
        {
            var connectionStringBuilder = new EntityConnectionStringBuilder()
            {
                ProviderConnectionString = ConnectionString,
                Provider = ProviderName,
                Metadata = ArubaDeliveryEntities.Metadata
            };
            managementModel = new ArubaDeliveryEntities(connectionStringBuilder.ToString());
        }

        public int? Get_SslCertificateToRevoke_CurrentAttempt_By_ServiceID(int serviceId)
        {
            return this.Context.Database.SqlQuery<int?>(
                "select top 1 currentAttempt from  SslCertificateToRevoke where serviceId=@serviceId",
                     new SqlParameter("@serviceId", serviceId)).SingleOrDefault();
        }

        public int Update_SslCertificateToRevoke_CurrentAttempt_By_ServiceID(int serviceId, int? currentAttempt)
        {
            return this.Context.Database.ExecuteSqlCommand(
                "update SslCertificateToRevoke set  currentAttempt=@currentAttempt where serviceId=@serviceId",
                     new SqlParameter("@serviceId", serviceId),
                     new SqlParameter("@currentAttempt", currentAttempt == null ? DBNull.Value : (object)currentAttempt));
        }

        public int Update_SslCertificateInstallService_DomainName(int serviceId_Install, string domainName_Install)
        {
            return this.Context.Database.ExecuteSqlCommand(
                "update SslCertificateInstallServices set DomainName=@domainName_Install where serviceId=@serviceId_Install",
                     new SqlParameter("@serviceId_Install", serviceId_Install),
                     new SqlParameter("@domainName_Install", domainName_Install));
        }

        public void AddSslCertificateInstallServicesHistory(int serviceId_Install, DateTime onUtc, string by)
        {
            this.Context.Database.ExecuteSqlCommand(
                @"INSERT INTO SslCertificateInstallServicesHistory
               (ServiceID
               ,DomainName
               ,SslCertificateInstallServiceHostingTypeID
               ,SslCertificateInstallServiceStatusID
               ,ProvisioningOnUtc
               ,ProvisioningBy
               ,ProvisionedOnUtc
               ,UnprovisioningOnUtc
               ,UnprovisioningBy
               ,UnprovisionedOnUtc
               ,HistoryOnUtc
               ,HistoryBy
		       ,IdDominio
		       ,IdDominioTerzoLivello
		       ,IdArticolo
		       ,UserIpAddress
		       ,Name
		       ,Surname
		       ,CodiceFiscale
		       ,PartitaIva
		       ,Email)
         SELECT ServiceID
               ,DomainName
               ,SslCertificateInstallServiceHostingTypeID
               ,SslCertificateInstallServiceStatusID
               ,ProvisioningOnUtc
               ,ProvisioningBy
               ,ProvisionedOnUtc
               ,UnprovisioningOnUtc
               ,UnprovisioningBy
               ,UnprovisionedOnUtc
               ,@OnUtc
               ,@By
		       ,IdDominio
		       ,IdDominioTerzoLivello
		       ,IdArticolo
		       ,UserIpAddress
		       ,Name
		       ,Surname
		       ,CodiceFiscale
		       ,PartitaIva
		       ,Email 
                FROM SslCertificateInstallServices 
                WHERE ServiceID = @ServiceID",
                new SqlParameter("@ServiceID", serviceId_Install),
                new SqlParameter("@OnUtc", onUtc),
                new SqlParameter("@By", by));
        }

        public int  AddSslDomainsToRevoke(string domainName, int status, bool expiredService, bool skipEmailNotification,  string notes,  string userIns)   
        {
            return  this.Context.Database.ExecuteSqlCommand(
                @"exec AddSslDomainsToRevoke
                    @domainName,
                    @status,
                    @expiredService,
                    @skipEmailNotification,
                    @notes,
                    @userIns",

                new SqlParameter("@domainName", domainName),
                new SqlParameter("@status", status),
                new SqlParameter("@expiredService", expiredService),
                new SqlParameter("@skipEmailNotification", skipEmailNotification),
                new SqlParameter("@notes",  (object)notes??DBNull.Value),
                new SqlParameter("@userIns", (object)userIns??DBNull.Value));
        }



        public int AddExpiredSslDomainsToRevoke(int serviceID, string domainName, int status,  bool skipEmailNotification)
        {
            var result = 0;

            var commandTimeout = this.Context.Database.CommandTimeout;
            this.Context.Database.CommandTimeout = 300;

            result = this.Context.Database.ExecuteSqlCommand(
                @"exec AddExpiredSslDomainsToRevoke
                    @serviceID,
                    @domainName,
                    @status, 
                    @skipEmailNotification",

                new SqlParameter("@serviceID", serviceID), 
                new SqlParameter("@domainName", domainName),
                new SqlParameter("@status", status), 
                new SqlParameter("@skipEmailNotification", skipEmailNotification));

            this.Context.Database.CommandTimeout = commandTimeout;
            return result;
        }

        public List<SslCertificateToBeUninstall> GetSslCertificateToBeUninstall()
        {
            return this.Context.Database
                .SqlQuery<SslCertificateToBeUninstall>("exec GetSslCertificateToBeUninstall")
                .ToList();
        }

        public List<SslCertificateToBeRevoke> GetSslCertificateToBeRevoke()
        {
            var sslCertificatesToBeRevoke = default(List<SslCertificateToBeRevoke>);
            var commandTimeout = this.Context.Database.CommandTimeout;
            this.Context.Database.CommandTimeout = 0;

            sslCertificatesToBeRevoke = this.Context.Database
                .SqlQuery<SslCertificateToBeRevoke>("exec GetSslCertificateToBeRevoke")
                .ToList();

            this.Context.Database.CommandTimeout = commandTimeout;
            return sslCertificatesToBeRevoke;
        }

        public int GetNumberOfRecentSslCertificateRenewLog(int serviceID, string domainName, int days)
        {            
            var time = DateTime.UtcNow.Date.AddDays(-days);

            return this.Context.Database.SqlQuery<int>(
                @"select count(*) from SslCertificateRenewLog with(nolock)
                    where ServiceId = @serviceId
                    and DomainName = @domainName
                    and CONVERT(DATE,EndTime) > CONVERT(DATE,@time)
                    and HasError = 0",
                    new SqlParameter("@serviceId", serviceID),
                    new SqlParameter("@domainName", domainName),
                    new SqlParameter("@time", time)).SingleOrDefault();
        }


        public class SslCertificateToBeUninstall
        {
            public int ServiceID { get; set; }
            public string DomainName { get; set; }
        }

        public class SslCertificateToBeRevoke
        {
            public int ServiceID { get; set; }
            public string DomainName { get; set; }
            public bool SkipEmailNotification { get; set; }
            public string Notes { get; set; }
            public string UserIns { get; set; } 
        }
    }

}
