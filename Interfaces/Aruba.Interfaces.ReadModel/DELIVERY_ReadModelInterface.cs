using Aruba.Business.DTO.SslCertificate;
using Aruba.Business.ReadModel;
using Aruba.Business.ReadModel.CONNECTIVITY;
using Aruba.Business.ReadModel.DELIVERY.ESecurity;
using Aruba.Business.ReadModel.DELIVERY.Office365;
using Aruba.Business.ReadModel.Enums;
using Aruba.Business.ReadModel.ReverseDNS;
using Aruba.Business.ReadModel.SslCertificate;
using Aruba.Business.ReadModel.TECHNORAIL.Services.ESecurity;
using Aruba.Interfaces.Common;
using Aruba.Interfaces.Connectivity.MessageNet;
using Aruba.Interfaces.Connectivity.MessageNet.CallHistory;
using Aruba.Managment.DAL.Contexts;
using Aruba.Managment.DAL.FullDAL;
using Aruba.Managment.DAL.ReadDAL;
using Aruba.MessageBrokerSystem.Entities;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Entity.Core;
using System.Data.Entity.Core.Objects;
using System.Data.Entity.Infrastructure;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using DTO = Aruba.Business.DTO;
using DTOEnums = Aruba.Business.DTO.Enums;

namespace Aruba.Interfaces.ReadModel
{
    public class DELIVERY_ReadModelInterface : ModelInterfaceBase
    {
        private readonly ArubaDeliveryFullDAL _arubaDeliveryFullDAL;
        private ArubaDeliveryReadDAL _arubaDeliveryReadDAL;
        private readonly ArubaCommSysFullDAL _arubaCommSysFullDAL;
        private readonly CUST_ReadModelInterface cust_ReadModelInterface;
        private System.Data.Entity.DbContextTransaction _deliveryTransaction;
        private readonly ArubaCommSysReadDAL _arubaCommSyssReadDAL;

        public DELIVERY_ReadModelInterface(UserContext userContext)
            : base(userContext)
        {
            _arubaDeliveryReadDAL = new ArubaDeliveryReadDAL();
            _arubaDeliveryFullDAL = new ArubaDeliveryFullDAL();
            _arubaCommSysFullDAL = new ArubaCommSysFullDAL();
            cust_ReadModelInterface = new CUST_ReadModelInterface(this.UserContext);
            _arubaCommSyssReadDAL = new ArubaCommSysReadDAL(); ;

        }
        public void ReplaceDAL(ArubaDeliveryReadDAL arubaDeliveryReadDAL)
        {
            _arubaDeliveryReadDAL = arubaDeliveryReadDAL;
        }

        public void BeginTransaction()
        {
            _deliveryTransaction = _arubaDeliveryFullDAL.Context.Database.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
        }

        public void RollbackTransaction()
        {
            if (_deliveryTransaction != null)
            {
                _deliveryTransaction.Rollback();
                _deliveryTransaction.Dispose();
                _deliveryTransaction = null;
            }
        }

        public void CommitTransaction()
        {
            if (_deliveryTransaction != null)
            {
                _deliveryTransaction.Commit();
                _deliveryTransaction.Dispose();
                _deliveryTransaction = null;
            }
        }

        public Office365AuthorizationLink GetOffice365AuthorizationLinksByGuid(Guid authorizationLinksGuid)
        {
            Office365AuthorizationLink result = null;
            var resultSQL = _arubaDeliveryFullDAL.Context.OneArch_GetOffice365AuthorizationLinksByGuid(authorizationLinksGuid).FirstOrDefault();
            if (resultSQL != null) 
            {
                result = new Office365AuthorizationLink
                {
                    AuthorizationLinksGuid = resultSQL.AuthorizationLinksGuid,
                    CreationDate = resultSQL.CreationDate,
                    ExpirationDate  = resultSQL.ExpirationDate,
                    IsUsed = resultSQL.IsUsed,
                    IsValid = resultSQL.IsValid,
                    ServiceID = resultSQL.ServiceID,
                    UsedDate = resultSQL.UsedDate
                };
            }

            return result;

        }

        public Office365AuthorizationLink GetLastOffice365AuthorizationLinksByServiceId(int serviceID)
        {
            Office365AuthorizationLink result = null;
            var resultSQL = _arubaDeliveryFullDAL.Context.OneArch_GetLastOffice365AuthorizationLinksByServiceId(serviceID).FirstOrDefault();
            if (resultSQL != null)
            {
                result = new Office365AuthorizationLink
                {
                    AuthorizationLinksGuid = resultSQL.AuthorizationLinksGuid,
                    CreationDate = resultSQL.CreationDate,
                    ExpirationDate = resultSQL.ExpirationDate,
                    IsUsed = resultSQL.IsUsed,
                    IsValid = resultSQL.IsValid,
                    ServiceID = resultSQL.ServiceID,
                    UsedDate = resultSQL.UsedDate
                };
            }

            return result;

        }

        public Guid? CreateAuthorizationLinkByServiceID(int serviceID)
        {
            var result = _arubaDeliveryFullDAL.Context.OneArch_CreateAuthorizationLinkByServiceID(serviceID);
            return result.FirstOrDefault();
        }

        public void SetOffice365AuthorizationLinksAsUsedByGuid(System.Guid authorizationLinksGuid)
        {
            _arubaDeliveryFullDAL.Context.OneArch_SetOffice365AuthorizationLinksAsUsedByGuid(authorizationLinksGuid);
        }

        public Office365InternalCerberoTenantsResult GetOffice365InternalCerberoTenant(string partnerCenterCustomerId)
        {
            Office365InternalCerberoTenantsResult result = null;
            var resultSQL = _arubaDeliveryFullDAL.Context.OneArch_GetOffice365InternalCerberoTenants(partnerCenterCustomerId).FirstOrDefault();
            if (resultSQL != null)
            {
                result = new Office365InternalCerberoTenantsResult
                {
                   InternalCerberoTenantID = resultSQL.InternalCerberoTenantID,
                   PartnerCenterCustomerId  = resultSQL.PartnerCenterCustomerId
                };
            }

            return result;

        }

        public void SetOffice365InternalCerberoTenants(string partnerCenterCustomerId) 
        {
            _arubaDeliveryFullDAL.Context.OneArch_SetOffice365InternalCerberoTenants(partnerCenterCustomerId);
        }

        public IEnumerable<ArubaDeliveryFullDAL.SslCertificateToBeRevoke> GetSslCertificateToBeRevoke()
        {
            //REMARKS _arubaDeliveryFullDAL.Context.GetSslCertificateToBeRevoke is obsolete
            return _arubaDeliveryFullDAL.GetSslCertificateToBeRevoke();
        }

        public IEnumerable<ArubaDeliveryFullDAL.SslCertificateToBeUninstall> GetSslCertificateToBeUninstall()
        {
            //REMARKS: _arubaDeliveryFullDAL.Context.GetSslCertificateToBeUninstall is obsolete
            return _arubaDeliveryFullDAL.GetSslCertificateToBeUninstall();
        }

        public SslCertificateServicesResult GetSslCertificateService(int serviceID, bool includeAborted = false)
        {
            var result = _arubaDeliveryFullDAL.Context.GetSslCertificateServices(null, serviceID)
                .Select(x => new SslCertificateServicesResult()
                {
                    ServiceID = x.ServiceID,
                    ParentServiceID = x.ParentServiceID,
                    CompanyID = x.CompanyID,
                    CustomerID = x.CustomerID,
                    ProvisioningTypeID = x.ProvisioningTypeID,
                    ActivatedOnUtc = x.ActivatedOnUtc,
                    DeactivatedOnUtc = x.DeactivatedOnUtc,
                    ExpiresOnUtc = x.ExpiresOnUtc,
                    ClassOfServiceID = x.ClassOfServiceID,
                    Quantity = x.Quantity,
                    ServiceStatusID = x.ServiceStatusID,
                    ServiceStatus = x.ServiceStatus,
                    CSR_ID = x.CSR_ID,
                    CA_Certificate_ID = x.CA_Certificate_ID,
                    Certificate_SerialNumber = x.Certificate_SerialNumber,
                    DomainName = x.DomainName,
                    SslCertificateServiceStatusID = x.SslCertificateServiceStatusID,
                    GeneratingOnUtc = x.GeneratingOnUtc,
                    GeneratedOnUtc = x.GeneratedOnUtc,
                    RevokingOnUtc = x.RevokingOnUtc,
                    RevokedOnUtc = x.RevokedOnUtc,
                    SuspendingOnUtc = x.SuspendingOnUtc,
                    SuspendedOnUtc = x.SuspendedOnUtc,
                    ReactivatingOnUtc = x.ReactivatingOnUtc,
                    ReactivatedOnUtc = x.ReactivatedOnUtc,
                    SslCertificateServiceStatus = x.SslCertificateServiceStatus,
                    ServiceDeliveryMessage = x.ServiceDeliveryMessage,
                    ServiceDeliveryOnUtc = x.ServiceDeliveryOnUtc,
                    ServiceDeliveryStatusID = x.ServiceDeliveryStatusID,
                    Name = x.Name,
                    Surname = x.Surname,
                    CodiceFiscale = x.CodiceFiscale,
                    Email = x.Email,
                    PartitaIva = x.PartitaIva,
                    NotRenew = x.NotRenew
                });

            if (!includeAborted)
                result = result.Where(x => x.SslCertificateServiceStatusID != (int)SslCertificateServiceStatus.Cancelled);

            return result.SingleOrDefault();
        }


        public List<ServiceStatusResult> GetServicesStatusResult(int[] servicesId)
        {
            string subqueryNotProvisionedCount = string.Format("(select COUNT(1) from ServiceOrdersToProcess where ServiceId in ({0}) and Processed = 0) as NotProvisionedCount", string.Join(",", servicesId));
            string query = string.Format("SELECT s.[ServiceID],s.[ParentServiceID],s.[OrderID],s.[ServiceStatusID], i.[EncryptedIdentityId] as EncryptedIdentityId, {1} " +
                " FROM [Services] s left join [SpidIdentityServices] i on i.[ServiceId] = s.[ServiceID] " +
                " WHERE s.[ServiceID] IN ({0}) ", string.Join(",", servicesId), subqueryNotProvisionedCount);
            var services = _arubaDeliveryFullDAL.Context.Database.SqlQuery<ServiceStatusResult>(query).ToList();
            if (services.Any())
            {
                return services;
            }
          
            return null;
        }

        public bool GetIsProcessesOrder(int orderId)
        {
            string query = string.Format("SELECT [Processed] FROM [dbo].[ServiceOrdersToProcess] WHERE OrderID = {0}", orderId);
            return _arubaDeliveryFullDAL.Context.Database.SqlQuery<bool>(query).FirstOrDefault();
        }


        public List<SslCertificateServicesResult> GetSslCertificateServicesByDomainName(string domainName, bool includeAborted = false)
        {
            var result = _arubaDeliveryFullDAL.Context.GetSslCertificateServices(domainName, null)
                .Select(x => new SslCertificateServicesResult()
                {
                    ServiceID = x.ServiceID,
                    ParentServiceID = x.ParentServiceID,
                    CompanyID = x.CompanyID,
                    CustomerID = x.CustomerID,
                    ProvisioningTypeID = x.ProvisioningTypeID,
                    ActivatedOnUtc = x.ActivatedOnUtc,
                    DeactivatedOnUtc = x.DeactivatedOnUtc,
                    ExpiresOnUtc = x.ExpiresOnUtc,
                    ClassOfServiceID = x.ClassOfServiceID,
                    Quantity = x.Quantity,
                    ServiceStatusID = x.ServiceStatusID,
                    ServiceStatus = x.ServiceStatus,
                    CSR_ID = x.CSR_ID,
                    CA_Certificate_ID = x.CA_Certificate_ID,
                    Certificate_SerialNumber = x.Certificate_SerialNumber,
                    DomainName = x.DomainName,
                    SslCertificateServiceStatusID = x.SslCertificateServiceStatusID,
                    GeneratingOnUtc = x.GeneratingOnUtc,
                    GeneratedOnUtc = x.GeneratedOnUtc,
                    RevokingOnUtc = x.RevokingOnUtc,
                    RevokedOnUtc = x.RevokedOnUtc,
                    SuspendingOnUtc = x.SuspendingOnUtc,
                    SuspendedOnUtc = x.SuspendedOnUtc,
                    ReactivatingOnUtc = x.ReactivatingOnUtc,
                    ReactivatedOnUtc = x.ReactivatedOnUtc,
                    SslCertificateServiceStatus = x.SslCertificateServiceStatus,
                    ServiceDeliveryMessage = x.ServiceDeliveryMessage,
                    ServiceDeliveryOnUtc = x.ServiceDeliveryOnUtc,
                    ServiceDeliveryStatusID = x.ServiceDeliveryStatusID,
                    CompanyName = x.CompanyName,
                    CertificateTypeShortName = x.CertificateTypeShortName,
                    CertificateTypeID = x.CertificateTypeID
                });

            if (!includeAborted)
                result = result.Where(x => x.SslCertificateServiceStatusID != (int)SslCertificateServiceStatus.Cancelled);

            return result.ToList();
        }

        public List<SslCertificateInstallServicesResult> GetSslCertificateInstallServices(string domainName, int? hostingTypeID, int? serviceID, int? parentServiceID)
        {
            var result = _arubaDeliveryFullDAL.Context.GetSslCertificateInstallServices(domainName, hostingTypeID, serviceID, parentServiceID)
                .Select(x => new SslCertificateInstallServicesResult()
                {
                    ServiceID = x.ServiceID,
                    ParentServiceID = x.ParentServiceID,
                    CompanyID = x.CompanyID,
                    CustomerID = x.CustomerID,
                    ProvisioningTypeID = x.ProvisioningTypeID,
                    ClassOfServiceID = x.ClassOfServiceID,
                    Quantity = x.Quantity,
                    ActivatedOnUtc = x.ActivatedOnUtc,
                    DeactivatedOnUtc = x.DeactivatedOnUtc,
                    ExpiresOnUtc = x.ExpiresOnUtc,
                    ServiceStatusID = x.ServiceStatusID,
                    ServiceStatus = x.ServiceStatus,
                    ProvisioningOnUtc = x.ProvisioningOnUtc,
                    ProvisionedOnUtc = x.ProvisionedOnUtc,
                    UnprovisioningOnUtc = x.UnprovisioningOnUtc,
                    UnprovisionedOnUtc = x.UnprovisionedOnUtc,
                    SslCertificateInstallServiceHostingTypeID = x.SslCertificateInstallServiceHostingTypeID,
                    SslCertificateInstallServiceStatusID = x.SslCertificateInstallServiceStatusID,
                    InstallServiceStatus = x.InstallServiceStatus,
                    HostyngType = x.HostyngType,
                    DomainName = x.DomainName,
                    ServiceDeliveryMessage = x.ServiceDeliveryMessage,
                    ServiceDeliveryOnUtc = x.ServiceDeliveryOnUtc,
                    ServiceDeliveryStatusID = x.ServiceDeliveryStatusID,
                    IdArticolo = x.IdArticolo,
                    IdDominio = x.IdDominio,
                    IdDominioTerzoLivello = x.IdDominioTerzoLivello,
                    ParentDomainName = x.ParentDomainName
                }).ToList();

            return result;
        }

        public GetSslCertificateServiceHistoryResult GetSslCertificateServiceHistory(int serviceID, int currentPage, int pageSize)
        {
            var totRec = new ObjectParameter("TotRec", typeof(int));

            var items = _arubaDeliveryFullDAL.Context.GetSslCertificateServicesHistory(serviceID, currentPage, pageSize, totRec)
                .Select(x => new SslCertificateServicesResult()
                {
                    ServiceID = x.ServiceID,
                    ParentServiceID = x.ParentServiceID,
                    CompanyID = x.CompanyID,
                    CustomerID = x.CustomerID,
                    ProvisioningTypeID = x.ProvisioningTypeID,
                    ActivatedOnUtc = x.ActivatedOnUtc,
                    DeactivatedOnUtc = x.DeactivatedOnUtc,
                    ExpiresOnUtc = x.ExpiresOnUtc,
                    ClassOfServiceID = x.ClassOfServiceID,
                    Quantity = x.Quantity,
                    ServiceStatusID = x.ServiceStatusID,
                    ServiceStatus = x.ServiceStatus,
                    CSR_ID = x.CSR_ID,
                    CA_Certificate_ID = x.CA_Certificate_ID,
                    Certificate_SerialNumber = x.Certificate_SerialNumber,
                    DomainName = x.DomainName,
                    SslCertificateServiceStatusID = x.SslCertificateServiceStatusID,
                    GeneratingOnUtc = x.GeneratingOnUtc,
                    GeneratedOnUtc = x.GeneratedOnUtc,
                    RevokingOnUtc = x.RevokingOnUtc,
                    RevokedOnUtc = x.RevokedOnUtc,
                    SuspendingOnUtc = x.SuspendingOnUtc,
                    SuspendedOnUtc = x.SuspendedOnUtc,
                    ReactivatingOnUtc = x.ReactivatingOnUtc,
                    ReactivatedOnUtc = x.ReactivatedOnUtc,
                    SslCertificateServiceStatus = x.SslCertificateServiceStatus,
                    ServiceDeliveryMessage = x.ServiceDeliveryMessage,
                    ServiceDeliveryOnUtc = x.ServiceDeliveryOnUtc,
                    ServiceDeliveryStatusID = x.ServiceDeliveryStatusID
                }).ToList();

            var result = new GetSslCertificateServiceHistoryResult();
            result.Count = (int)totRec.Value;
            result.Items = items;

            return result;
        }

        public GetSslCertificateInstallServicesHistoryResult GetSslCertificateInstallServicesHistory(int parentServiceID, int currentPage, int pageSize)
        {
            var totRec = new ObjectParameter("TotRec", typeof(int));

            var items = _arubaDeliveryFullDAL.Context.GetSslCertificateInstallServicesHistory(parentServiceID, currentPage, pageSize, totRec)
                .Select(x => new SslCertificateInstallServicesResult()
                {
                    ServiceID = x.ServiceID,
                    ParentServiceID = x.ParentServiceID,
                    CompanyID = x.CompanyID,
                    CustomerID = x.CustomerID,
                    ProvisioningTypeID = x.ProvisioningTypeID,
                    ClassOfServiceID = x.ClassOfServiceID,
                    Quantity = x.Quantity,
                    ActivatedOnUtc = x.ActivatedOnUtc,
                    DeactivatedOnUtc = x.DeactivatedOnUtc,
                    ExpiresOnUtc = x.ExpiresOnUtc,
                    ServiceStatusID = x.ServiceStatusID,
                    ServiceStatus = x.ServiceStatus,
                    ProvisioningOnUtc = x.ProvisioningOnUtc,
                    ProvisionedOnUtc = x.ProvisionedOnUtc,
                    UnprovisioningOnUtc = x.UnprovisioningOnUtc,
                    UnprovisionedOnUtc = x.UnprovisionedOnUtc,
                    SslCertificateInstallServiceHostingTypeID = x.SslCertificateInstallServiceHostingTypeID,
                    SslCertificateInstallServiceStatusID = x.SslCertificateInstallServiceStatusID,
                    InstallServiceStatus = x.InstallServiceStatus,
                    HostyngType = x.HostyngType,
                    DomainName = x.DomainName,
                    ServiceDeliveryMessage = x.ServiceDeliveryMessage,
                    ServiceDeliveryOnUtc = x.ServiceDeliveryOnUtc,
                    ServiceDeliveryStatusID = x.ServiceDeliveryStatusID,
                    ParentDomainName = x.ParentDomainName,
                }).ToList();

            var result = new GetSslCertificateInstallServicesHistoryResult();
            result.Count = (int)totRec.Value;
            result.Items = items;

            return result;
        }

        /* Count SSL certificate generated */
        public List<SslReportGeneratedOnDomain> GetSslCertificateGeneratedOnDomain(DateTime? utcMin, DateTime? utcMax)
        {

            var sslReportGenerated_List = new List<SslReportGeneratedOnDomain>();

            if (!utcMin.HasValue)
                utcMin = new DateTime(2016, 12, 20);


            if (!utcMax.HasValue)
                utcMax = DateTime.Now.Date.AddDays(1).Subtract(new TimeSpan(1));

            var generatedDomainCertificates = _arubaDeliveryFullDAL.Context.GetSslCertificateGeneratedOnDomain(utcMin, utcMax);

            return generatedDomainCertificates
                .Select(x => new SslReportGeneratedOnDomain()
                {
                    StatusDescription = x.StatusDescription,
                    Number = x.Number
                }).ToList();
        }

        /* Count SSL certificate Installed */
        public List<SslReportDomainInstalled> GetSslReportDomainInstalled(DateTime? utcMin, DateTime? utcMax)
        {
            var sslReportInstalled_List = new List<SslReportDomainInstalled>();

            if (!utcMin.HasValue)
                utcMin = new DateTime(2016, 12, 20);

            if (!utcMax.HasValue)
                utcMax = DateTime.Now.Date.AddDays(1).Subtract(new TimeSpan(1));

            var installedCertificates = _arubaDeliveryFullDAL.Context.GetSslReportInstalled(utcMin, utcMax);

            return installedCertificates
                .Select(x => new SslReportDomainInstalled()
                {
                    StatusDescription = x.StatusDescription,
                    Number = x.Number
                }).ToList();
        }

        public List<SslReportStatusGroupByProduct> GetSslReportInstalledByProduct(DateTime? utcMin, DateTime? utcMax)
        {
            var sslReportInstalledByProduct_List = new List<SslReportStatusGroupByProduct>();


            if (!utcMin.HasValue)
                utcMin = new DateTime(2016, 12, 20);

            if (!utcMax.HasValue)
                utcMax = DateTime.Now.Date.AddDays(1).Subtract(new TimeSpan(1));


            var installedCertificates = _arubaDeliveryFullDAL.Context.GetSslReportInstalledByProduct(utcMin, utcMax);

            return installedCertificates
               .Select(x => new SslReportStatusGroupByProduct()
               {
                   StatusDescription = x.StatusDescription,
                   TotalStatusCount = x.Number,
                   ProductId = x.IdArticolo
               }).ToList();

        }

        public List<SslMonthlyReport> GetSslMonthlyReport(string companyCode, DateTime? utcMin, DateTime? utcMax)
        {
            var sslMonthlyReport_List = new List<SslMonthlyReport>();

            var companyID = _arubaCommSysFullDAL.Context.GetCompanyIDByCode(companyCode).Single();

            if (!utcMin.HasValue)
            {
                utcMin = _arubaDeliveryFullDAL.Context.GetSslCertificateGeneratedOnUtcLower(companyID).SingleOrDefault();
                if (!utcMin.HasValue)
                {
                    return sslMonthlyReport_List;
                }
            }

            if (!utcMax.HasValue)
            {
                utcMax = DateTime.Now.Date.AddDays(1).Subtract(new TimeSpan(1));
            }

            var utcMin_Temp = utcMin.Value;

            while (utcMin_Temp <= utcMax)
            {
                var utcMin_OneMonthAdded = utcMin_Temp.AddMonths(1);

                var utcMin_FirstDay_NextMonth = new DateTime(utcMin_OneMonthAdded.Year, utcMin_OneMonthAdded.Month, 1);

                var utcMax_Temp = utcMin_FirstDay_NextMonth.Subtract(new TimeSpan(1));

                if (utcMax_Temp > utcMax)
                {
                    utcMax_Temp = utcMax.Value;
                }

                var activations = _arubaDeliveryFullDAL.Context.GetSslActivationsReport(
                    companyID, utcMin_Temp, utcMax_Temp).Single().Value;

                var disactivations = _arubaDeliveryFullDAL.Context.GetSslDisactivationsReport(
                    companyID, utcMin_Temp, utcMax_Temp).Single().Value;

                sslMonthlyReport_List.Add(new SslMonthlyReport
                {
                    Month = new DateTime(utcMin_Temp.Year, utcMin_Temp.Month, 1),
                    NumberOfActivations = activations,
                    NumberOfDeactivations = disactivations,
                });

                utcMin_Temp = utcMin_FirstDay_NextMonth;
            }

            return sslMonthlyReport_List;
        }

        public GetSslCertificateInstallServicesReportResult GetSslCertificateInstallServicesReport(string companyCode, DateTime? provisioningOnUtcMin, DateTime? provisioningOnUtcMax,
           string sslCertificateInstallServiceStatusesList, int currentPage, int pageSize, int? sslInstallServiceHostingTypeID)
        {
            var companyID = _arubaCommSysFullDAL.Context.GetCompanyIDByCode(companyCode).Single();

            var totRec = new ObjectParameter("TotRec", typeof(int));

            var items = _arubaDeliveryFullDAL.Context.GetSslCertificateInstallServicesReport(
               companyID, provisioningOnUtcMin, provisioningOnUtcMax, sslCertificateInstallServiceStatusesList, currentPage, pageSize, sslInstallServiceHostingTypeID, totRec)
               .Select(x => new GetSslCertificateInstallServicesReport()
               {
                   ServiceID = x.ServiceID,
                   DomainName = x.DomainName,
                   HostyngType = x.HostyngType,
                   ServiceStatus = x.ServiceStatus,
                   InstallServiceStatus = x.InstallServiceStatus,
                   ProvisionedOnUtc = x.ProvisionedOnUtc,
                   ProvisioningOnUtc = x.ProvisioningOnUtc,
                   ProvisioningTypeID = x.ProvisioningTypeID,
                   ServiceDeliveryMessage = x.ServiceDeliveryMessage,
                   ServiceDeliveryStatusID = x.ServiceDeliveryStatusID,
                   SslCertificateInstallServiceHostingTypeID = x.SslCertificateInstallServiceHostingTypeID,
                   SslCertificateInstallServiceStatusID = x.SslCertificateInstallServiceStatusID,
                   UnprovisionedOnUtc = x.UnprovisionedOnUtc,
                   UnprovisioningOnUtc = x.UnprovisioningOnUtc,
                   ParentServiceID = x.ParentServiceID,
                   ServiceStatusID = x.ServiceStatusID,
                   ExpiresOnUtc = x.ExpiresOnUtc,
                   ActivatedOnUtc = x.ActivatedOnUtc,
                   DeactivatedOnUtc = x.DeactivatedOnUtc,
               }).ToList();

            return new GetSslCertificateInstallServicesReportResult()
            {
                Count = (int)totRec.Value,
                Items = items
            };

        }

        public GetSslCertificateServicesReportResult GetSslCertificateServicesReport(string companyCode, DateTime? generatingDateMin, DateTime? generatingDateMax,
            string sslCertificateServiceStatusesList,
            int currentPage, int pageSize)
        {
            var companyID = _arubaCommSysFullDAL.Context.GetCompanyIDByCode(companyCode).Single();

            var totRec = new ObjectParameter("TotRec", typeof(int));

            var items = _arubaDeliveryFullDAL.Context.GetSslCertificateServicesReport(
                companyID, generatingDateMin, generatingDateMax, sslCertificateServiceStatusesList, currentPage, pageSize, totRec)
                .Select(x => new GetSslCertificateServicesReport()
                {
                    ActivatedOnUtc = x.ActivatedOnUtc,
                    DeactivatedOnUtc = x.DeactivatedOnUtc,
                    DomainName = x.DomainName,
                    ExpiresOnUtc = x.ExpiresOnUtc,
                    GeneratedOnUtc = x.GeneratedOnUtc,
                    GeneratingOnUtc = x.GeneratingOnUtc,
                    ParentServiceID = x.ParentServiceID,
                    ProvisioningTypeID = x.ProvisioningTypeID,
                    RevokedOnUtc = x.RevokedOnUtc,
                    RevokingOnUtc = x.RevokingOnUtc,
                    ServiceDeliveryMessage = x.ServiceDeliveryMessage,
                    ServiceDeliveryOnUtc = x.ServiceDeliveryOnUtc,
                    ServiceDeliveryStatusID = x.ServiceDeliveryStatusID,
                    ServiceID = x.ServiceID,
                    ServiceStatusID = x.ServiceStatusID,
                    SslCertificateServiceStatusID = x.SslCertificateServiceStatusID

                }
            ).ToList();

            return new GetSslCertificateServicesReportResult()
            {
                Count = (int)totRec.Value,
                Items = items
            };

        }

        public GetSslCertificateServicesWithItemSearchResult GetSslCertificateServicesWithItemSearch(string companyCode, string domainName, DateTime? generatingDateMin, DateTime? generatingDateMax,
            DateTime? storedDateMin, DateTime? storedDateMax, DateTime? disableDateMin, DateTime? disableDateMax, string generatingBy, int? sslCertificateServiceStatusID,
            int currentPage, int pageSize)
        {
            var companyID = _arubaCommSysFullDAL.Context.GetCompanyIDByCode(companyCode).Single();

            var totRec = new ObjectParameter("TotRec", typeof(int));

            var items = _arubaDeliveryFullDAL.Context.GetSslCertificateServicesWithItemSearch(companyID, domainName, generatingDateMin, generatingDateMax,
                storedDateMin, storedDateMax, disableDateMin, disableDateMax, generatingBy, sslCertificateServiceStatusID,
                    currentPage, pageSize, totRec).Select(x => new GetSslCertificateServicesWithItemSearchItem()
                    {
                        ServiceID = x.ServiceID,
                        ParentServiceID = x.ParentServiceID,
                        ExpiresOnUtc = x.ExpiresOnUtc,
                        DomainName = x.DomainName,
                        SslCertificateServiceStatusID = x.SslCertificateServiceStatusID,
                        GeneratingBy = x.GeneratingBy,
                        GeneratingOnUtc = x.GeneratingOnUtc,
                    }).ToList();

            // fill services issues
            foreach (var item in items)
            {
                var serviceIssues = _arubaDeliveryFullDAL.Context.GetSslCertificateServicesIssues(item.ServiceID).ToList();

                if (serviceIssues.Any(p => p.ServiceDeliveryStatusID.HasValue && p.ServiceDeliveryStatusID == (int)ServiceDeliveryStatus.Error))
                {
                    item.ServiceDeliveryStatusIssuesID = (int)ServiceDeliveryStatus.Error;
                }
                else if (serviceIssues.Any(p => p.ServiceDeliveryStatusID.HasValue && p.ServiceDeliveryStatusID == (int)ServiceDeliveryStatus.Warning))
                {
                    item.ServiceDeliveryStatusIssuesID = (int)ServiceDeliveryStatus.Warning;
                }
            }

            GetSslCertificateServicesWithItemSearchResult result = new GetSslCertificateServicesWithItemSearchResult();
            result.Count = (int)totRec.Value;
            result.Items = items;

            return result;
        }

        public FiberServiceVoiceSummaryResponse GetFiberServiceVoiceSummary(int serviceId)
        {
            var configInternationalVoiceAvailable = ConfigurationManager.AppSettings.Get("Fiber.Voice.FeatureInternationalVoiceAvailable").ToBool();
            var configRealm = ConfigurationManager.AppSettings.Get("Fiber.Voice.Realm").ToString();
            var configSipProxies = ConfigurationManager.AppSettings.Get("Fiber.Voice.SipProxies").ToString().Split(';').ToList();

            if (serviceId <= 0)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBEROPERATION_SERVICENOTSPECIFIED);
            }

            var fiberService = GetFiberService(serviceId);
            if (fiberService == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBEROPERATION_SERVICENOTEXIST);
            }

            var technoCustReadModelInterface = new TECHNO_CUST_ReadModelInterface(UserContext);
            var anagrafica = technoCustReadModelInterface.GetAnagraficaByLoginId(fiberService.LoginID);
            var anagraficaDetails = technoCustReadModelInterface.GetAnagraficaDetails(anagrafica.IDAnagrafica);
            var subjectLegalTypeId = ((DTOEnums.SubjectLegalType?)anagraficaDetails.SubjectLegalTypeID) ?? DTOEnums.SubjectLegalType.Individual;
            var serviceBillingRate = GetFiberServiceBillingRates(serviceId).Single();

            var voiceService = new FiberServiceVoiceSummary();
            var result = new FiberServiceVoiceSummaryResponse()
            {
                Enabled = fiberService.ConnectivityStatus == ConnectivityServiceStatus.Active,
                InternationalCallsFeatureEnabled = configInternationalVoiceAvailable,
                VoiceService = voiceService,
                IsCustomerBusiness = DTOEnums.Ex.IsAzienda(subjectLegalTypeId)
            };

            var fiberServiceVoiceData = _arubaDeliveryFullDAL.Context.GetFiberServiceVoice(serviceId, null).FirstOrDefault();
            if (fiberServiceVoiceData == null)
            {
                return result;
            }

            var voiceStatus = (ServiceStatuses)fiberServiceVoiceData.ServiceStatus;

            voiceService.RealmUrl = configRealm;
            voiceService.SipProxyUrls = configSipProxies;
            voiceService.IsFiberServiceMigration = fiberService.ActivationType == FiberServiceActivationType.Migration;

            if (fiberServiceVoiceData == null)
            {
                return result;
            }

            voiceService.VoiceId = fiberServiceVoiceData.VoiceId;
            voiceService.Status = voiceStatus;
            voiceService.MigrationCodeRecipient = fiberServiceVoiceData.MigrationCode;
            voiceService.IsNumberPortability = (FiberServiceVoiceActivationType)fiberServiceVoiceData.FiberServiceVoiceActivationTypeId == FiberServiceVoiceActivationType.Migration;
            voiceService.ClientId = fiberServiceVoiceData.MessageNetUserId;
            voiceService.Uri = fiberServiceVoiceData.MessageNetUri;
            voiceService.RequestedFrom = (TypologyRequestedFrom)fiberServiceVoiceData.RequestedFrom;
            voiceService.ProfileId = fiberServiceVoiceData.FiberServiceVoiceProfileId;
            voiceService.ProvisioningStatus = (FiberServiceVoiceProvisioningStatus?)fiberServiceVoiceData.FiberServiceVoiceProvisioningStatusId;
            voiceService.ServiceCustomerDocumentId = fiberServiceVoiceData.ServiceCustomerDocumentId;

            if (voiceService.IsNumberPortability)
            {
                voiceService.PhoneNumber = fiberServiceVoiceData.PhoneNumber;
            }

            var linkedServices = GetFiberServiceAdditionalServices(serviceId)
                .Where(srv => srv.AdditionalServiceType == FiberServiceAdditionalServiceType.Voice4ChannelExtension && srv.LinkedAdditionalServiceId == fiberServiceVoiceData.VoiceId && srv.ServiceStatus != ServiceStatuses.Deactivated)
                .ToList();

            if (voiceService.ProfileId == (int)FiberServiceVoiceProfileId.Extended4Channels && linkedServices.Count > 0)
            {
                voiceService.MultiChannelStatus = ServiceStatuses.Active;
            }
            else if (voiceService.ProfileId != (int)FiberServiceVoiceProfileId.Extended4Channels && linkedServices.Count == 0)
            {
                voiceService.MultiChannelStatus = ServiceStatuses.NotActive;
            }
            else
            {
                voiceService.MultiChannelStatus = ServiceStatuses.Unknown;
            }

            voiceService.Modules = new List<FiberServiceVoiceModuleSummary>();
            var voiceModules = GetFiberServiceVoiceModules(serviceId, null);
            foreach (var voiceModule in voiceModules)
            {
                voiceService.Modules.Add(new FiberServiceVoiceModuleSummary
                {
                    ModuleId = voiceModule.ModuleId,
                    IsReplaced = voiceModule.IsReplaced,
                    MessageNetDocumentId = voiceModule.MessageNetDocumentId,
                    CustomerDocumentFileId = voiceModule.FileId,
                    Status = voiceModule.FileStatus,
                    FileType = voiceModule.FileType,
                    RejectionReasonMessage = voiceModule.RejectionReason,
                    SourceFileName = voiceModule.SourceFileName,
                    CreatedOnUtc = voiceModule.CreatedOnUtc
                });
            }

            if (!string.IsNullOrEmpty(fiberServiceVoiceData.MessageNetUserId) && voiceStatus != ServiceStatuses.Deactivated)
            {
                try
                {
                    FiberServiceVoiceFillMessageNetInfo(voiceService,
                        fiberServiceVoiceData.MessageNetUserId,
                        fiberServiceVoiceData.MessageNetUri,
                        voiceService.IsNumberPortability ? fiberServiceVoiceData.NumberPortabilityId : null,
                        serviceBillingRate);
                }
                catch
                {
                    ;
                }
            }

            return result;
        }

        private void FiberServiceVoiceFillMessageNetInfo(FiberServiceVoiceSummary voiceService, string messageNetUserId, string messageNetUri, string messageNetNpId, FiberServiceBillingRate serviceBillingRate)
        {
            var messageNetServiceProvider = MessageNetServiceProviderFactory.GetProvider();

            var userInfoResult = messageNetServiceProvider.GetUserInfo(messageNetUserId);
            if (!userInfoResult.IsSuccess)
            {
                return;
            }

            var userInfo = userInfoResult.ResponseContent;
            var uriInfo = userInfo.Uris.FirstOrDefault(uri => uri.Uri == messageNetUri);

            voiceService.PhoneCredit = GetFiberServiceVoiceMessageNetBalanceWithVat(userInfo, serviceBillingRate.OrderVatRate);

            if (uriInfo != null)
            {
                if (!uriInfo.Cli.Equals("DISABLED", StringComparison.CurrentCultureIgnoreCase))
                {
                    voiceService.PhoneNumber = uriInfo.Cli;
                }

                voiceService.Password = new SecureString(uriInfo.Password);

                var numberInfoResult = messageNetServiceProvider.GetNumberInfo(uriInfo.Cli);
                if (numberInfoResult.IsSuccess)
                {
                    var numberInfo = numberInfoResult.ResponseContent;
                    voiceService.MigrationCodeDonating = numberInfo.MigrationCode;
                }
            }

            if (!string.IsNullOrEmpty(messageNetNpId))
            {
                voiceService.NumberPortability = new FiberServiceVoiceNumberPortabilitySummary();
                voiceService.NumberPortability.Id = messageNetNpId;

                var portabilityInfoResult = messageNetServiceProvider.GetPortabilityInfo(messageNetNpId);
                if (portabilityInfoResult.IsSuccess)
                {
                    var portabilityInfo = portabilityInfoResult.ResponseContent;
                    voiceService.NumberPortability.Reason = portabilityInfo.RejectReason;
                    voiceService.NumberPortability.Status = portabilityInfo.Status;
                }
            }
        }

        public float GetFiberServiceVoiceMessageNetBalanceWithVat(Business.ReadModel.CONNECTIVITY.MessageNet.MNUserInfoResult userInfo, decimal vatRate)
        {
            // for some mysterious reason the MessageNet client is handling the balance amounts as floats instead of decimals therefore it cannot hold the exact amounts returned by the MessageNet API
            // (this should be fixed whenever possible but this change causes a chain reaction with other MessageNet client methods which also should be fixed at the same time)
            // since calculating VAT amount on an imprecise value (float) will cause even more imprecision then for now we do a little hack:
            // if the balance returned from the MessageNet already contains the VAT amount calculated with the desired VAT rate then we use it as-is (thus not introducing more imprecision)
            // we calculate VAT amount on our own only if the desired VAT rate is other than the one returned by the MessageNet

            int userInfoVatPercentage;
            if (int.TryParse(userInfo.Balance.TaxPercentage, out userInfoVatPercentage) && (userInfoVatPercentage / 100m) == vatRate)
            {
                return userInfo.Balance.Balance;
            }

            return userInfo.Balance.BalanceNet * (float)(1 + vatRate);
        }

        public GetExpiringSslCertificateServicesResult GetExpiringSslCertificateServices(GetExpiringSslCertificateServicesQuery getExpiringSslCertificateServicesQuery)
        {
            var serviceList = new List<GetExpiringSslCertificateServicesResult.ExpiringSslCertificateServices>();

            var expiryDate = DateTime.UtcNow.Date.AddHours(getExpiringSslCertificateServicesQuery.ExpireBeforeHours).AddSeconds(-1);
            var expiringItems = _arubaDeliveryFullDAL.Context.GetExpiringSslCertificateServices(expiryDate).ToList();

            if (expiringItems.Count > 0)
            {
                var company_IDs = expiringItems.Select(s => s.CompanyID).Distinct().ToArray();
                var company_Codes = new Dictionary<int, string>();
                foreach (var company_ID in company_IDs)
                {
                    company_Codes.Add(company_ID, cust_ReadModelInterface.GetCompanyCodeById(company_ID, true));
                }

                var customer_IDs = expiringItems.Select(s => s.CustomerID).Distinct().ToArray();
                var customer_Codes = new Dictionary<int, string>();
                foreach (var customer_ID in customer_IDs)
                {
                    customer_Codes.Add(customer_ID, customer_ID.ToString());
                }

                foreach (var itemCert in expiringItems)
                {
                    //// <SWHD-1460>
                    ////this method reads previous ssl installation data, we need replace it to actual list of domains for SSL install
                    //var sslCertificateInstallServices = _arubaDeliveryFullDAL.Context.GetSslCertificateInstallServices(null, null, null, itemCert.ServiceID)
                    //    .Where(p => p.SslCertificateInstallServiceStatusID == (int)SslCertificateInstallServiceStatus.Provisioned)
                    //    .ToList();

                    //// </SWHD-1460>
                    //var installation_List = new List<GetExpiringSslCertificateServicesResult.ExpiringSslCertificateServices.Installation>();

                    //foreach (var itemInstall in sslCertificateInstallServices)
                    //{
                    //    installation_List.Add(new GetExpiringSslCertificateServicesResult.ExpiringSslCertificateServices.Installation
                    //    {
                    //        DomainName = itemInstall.DomainName,
                    //        HostingType = (SslCertificateInstallServiceHostingType)itemInstall.SslCertificateInstallServiceHostingTypeID
                    //    });
                    //}

                    serviceList.Add(new GetExpiringSslCertificateServicesResult.ExpiringSslCertificateServices
                    {
                        ServiceID = itemCert.ServiceID,
                        DomainName = itemCert.DomainName,
                        CustomerCode = customer_Codes[itemCert.CustomerID],
                        CompanyCode = company_Codes[itemCert.CompanyID],
                        Installations = new GetExpiringSslCertificateServicesResult.ExpiringSslCertificateServices.Installation[0]
                    });
                }
            }

            return new GetExpiringSslCertificateServicesResult
            {
                SslCertificateServices = serviceList.ToArray(),
            };
        }

        public GetSslCertificateToBeCheckedInstallationResult GetSslCertificateToBeCheckedInstallation(int pageSize, int fromDaysAgo, int toDaysAgo, int timeoutSeconds)
        {
            var _oldCommandTimeout = _arubaDeliveryFullDAL.Context.Database.CommandTimeout;
            _arubaDeliveryFullDAL.Context.Database.CommandTimeout = timeoutSeconds; // seconds

            var getSslCertificateToBeCheckedInstallation_Result = _arubaDeliveryFullDAL.Context.USP_GetSslCertificateToBeCheckedInstallation(pageSize, fromDaysAgo, toDaysAgo).ToList();
            var result = new GetSslCertificateToBeCheckedInstallationResult
            {
                CertificatesToBeCheckedInstallation = getSslCertificateToBeCheckedInstallation_Result.Select(
                    sslCertificateToBeCheckedInstallation => new GetSslCertificateToBeCheckedInstallationItem
                    {
                        LogId = sslCertificateToBeCheckedInstallation.LogId,
                        StartTime = sslCertificateToBeCheckedInstallation.StartTime,
                        OldServiceId = sslCertificateToBeCheckedInstallation.OldServiceId,
                        NewServiceId = sslCertificateToBeCheckedInstallation.NewServiceId,
                        DomainName = sslCertificateToBeCheckedInstallation.DomainName,
                        OrderId = sslCertificateToBeCheckedInstallation.OrderId,
                        HasInstallation = sslCertificateToBeCheckedInstallation.HasInstallation,
                        DomainExpiredOrNotValidOrder = sslCertificateToBeCheckedInstallation.DomainExpiredOrNotValidOrder,
                        ObjectSerialized = sslCertificateToBeCheckedInstallation.ObjectSerialized,
                        HasError = sslCertificateToBeCheckedInstallation.HasError,
                        Error = sslCertificateToBeCheckedInstallation.Error,
                        Checked = sslCertificateToBeCheckedInstallation.Checked
                    }).ToList()
            };

            _arubaDeliveryFullDAL.Context.Database.CommandTimeout = _oldCommandTimeout;

            return result;
        }

        public FiberServiceVoiceCallHistoryResponse GetFiberServiceVoiceCallHistory(int serviceId, VoicePeriodType period, int pageNumber = 0, int pageSize = 10, string sortBy = null, bool sortAsc = true)
        {
            var voiceInfo = GetFiberServiceVoiceSummary(serviceId)?.VoiceService;

            if (voiceInfo == null || string.IsNullOrEmpty(voiceInfo.ClientId))
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_FIBER_FIBERSERVICEVOICECALLHISTORY);

            var serviceBillingRate = GetFiberServiceBillingRates(serviceId).Single();
            var provider = MessageNetServiceProviderFactory.GetProvider();
            var result = provider.GetCallHistory(voiceInfo.ClientId, DateTimeOffset.Now.AddDays(-(int)period), DateTimeOffset.Now);
            var callHistoryParser = new CallHistoryParser(result.CsvRows);
            var rowsParsed = callHistoryParser.BuildPagedRows(new CallHistoryFilters(period, pageNumber, pageSize, sortBy, sortAsc));

            return new FiberServiceVoiceCallHistoryResponse()
            {
                TotalItems = rowsParsed.TotalItems,
                PageCount = rowsParsed.PagesCount,
                PageNumber = rowsParsed.PageNumber,
                PageSize = rowsParsed.PageSize,
                CallHistory = rowsParsed.RowsFiltered?.Select(row => new FiberServiceVoceCallHistoryItem
                {
                    Timestamp = row.Timestamp.UtcDateTime,
                    Status = TypologyCall.Outgoing,
                    MaskedNumber = row.DestinationNumberMasked,
                    Duration = row.Duration,
                    Cost = Math.Round(row.Cost / 100 * (1 + serviceBillingRate.OrderVatRate), 2)
                }).ToList()
            };
        }

        public GetSslCertificateRenewBulkResult GetSslCertificateRenewBulk(GetSslCertificateRenewBulkQuery getSslCertificateRenewBulkQuery)
        {
            var services = new List<GetSslCertificateRenewBulkResult.SslCertificateService>();

            var getSslCertificateRenewBulk_Result = _arubaDeliveryFullDAL.Context.GetSslCertificateRenewBulk(
                    getSslCertificateRenewBulkQuery.FromGeneratedOnUtc, getSslCertificateRenewBulkQuery.ToGeneratedOnUtc,
                    getSslCertificateRenewBulkQuery.FromExpiresOnUtc, getSslCertificateRenewBulkQuery.ToExpiresOnUtc,
                    (int?)getSslCertificateRenewBulkQuery.SslCertificateServiceStatus,
                    null, null, null, null, new ObjectParameter("TotRec", 0),
                    (getSslCertificateRenewBulkQuery.CertificatesPolicies?.Any()).GetValueOrDefault() ?
                        string.Join(",", getSslCertificateRenewBulkQuery.CertificatesPolicies) :
                        null
                ).ToList();

            if (getSslCertificateRenewBulkQuery.MaxCount.HasValue
                && getSslCertificateRenewBulk_Result.Count > getSslCertificateRenewBulkQuery.MaxCount.Value)
            {
                getSslCertificateRenewBulk_Result = getSslCertificateRenewBulk_Result.Take(getSslCertificateRenewBulkQuery.MaxCount.Value).ToList();
            }

            if (getSslCertificateRenewBulk_Result.Count > 0)
            {
                var company_IDs = getSslCertificateRenewBulk_Result.Select(s => s.CompanyID).Distinct().ToArray();

                var company_Codes = new Dictionary<int, string>();
                foreach (var company_ID in company_IDs)
                {
                    company_Codes.Add(company_ID, cust_ReadModelInterface.GetCompanyCodeById(company_ID));
                }

                var customer_IDs = getSslCertificateRenewBulk_Result.Select(s => s.CustomerID).Distinct().ToArray();

                var customer_Codes = new Dictionary<int, string>();
                foreach (var customer_ID in customer_IDs)
                {
                    customer_Codes.Add(customer_ID, customer_ID.ToString());
                }

                foreach (var getSslCertificateRenewBulk_ResultItem in getSslCertificateRenewBulk_Result)
                {
                    services.Add(new GetSslCertificateRenewBulkResult.SslCertificateService
                    {
                        ServiceID = getSslCertificateRenewBulk_ResultItem.ServiceID,
                        DomainName = getSslCertificateRenewBulk_ResultItem.DomainName,
                        CustomerCode = customer_Codes[getSslCertificateRenewBulk_ResultItem.CustomerID],
                        CompanyCode = company_Codes[getSslCertificateRenewBulk_ResultItem.CompanyID],
                    });
                }
            }

            return new GetSslCertificateRenewBulkResult
            {
                SslCertificateServices = services.ToArray(),
            };
        }

        public GetSslCertificateRenewBulkPreviewPagedResult GetSslCertificateRenewBulkPreviewPaged(
             GetSslCertificateRenewBulkQuery getSslCertificateRenewBulkQuery, int? maxCount, string sortField, bool sortAscending,
             int currentPage, int pageSize)
        {
            var services = new List<GetSslCertificateRenewBulkPreviewPagedResult.SslCertificateService>();

            var totRecParameter = new ObjectParameter("TotRec", 0);

            var getSslCertificateRenewBulk_Result = _arubaDeliveryFullDAL.Context.GetSslCertificateRenewBulk(
                    getSslCertificateRenewBulkQuery.FromGeneratedOnUtc, getSslCertificateRenewBulkQuery.ToGeneratedOnUtc,
                    getSslCertificateRenewBulkQuery.FromExpiresOnUtc, getSslCertificateRenewBulkQuery.ToExpiresOnUtc,
                    (int?)getSslCertificateRenewBulkQuery.SslCertificateServiceStatus,
                    sortField, sortAscending, currentPage, pageSize, totRecParameter,
                    (getSslCertificateRenewBulkQuery.CertificatesPolicies?.Any()).GetValueOrDefault() ?
                        string.Join(",", getSslCertificateRenewBulkQuery.CertificatesPolicies) :
                        null
                ).ToList();

            var result = new GetSslCertificateRenewBulkPreviewPagedResult
            {
                Count = (int)totRecParameter.Value,
                SslCertificateServices = getSslCertificateRenewBulk_Result.Select(
                    sslCertificate => new GetSslCertificateRenewBulkPreviewPagedResult.SslCertificateService
                    {
                        SslCertificateServiceStatus = (SslCertificateServiceStatus)sslCertificate.SslCertificateServiceStatusID,
                        DomainName = sslCertificate.DomainName,
                        GeneratedOnUtc = sslCertificate.GeneratedOnUtc,
                        ExpiresOnUtc = sslCertificate.ExpiresOnUtc,
                    }).ToArray()
            };

            if (maxCount.HasValue && result.Count > maxCount.Value)
            {
                result.Count = maxCount.Value;
                result.SslCertificateServices = result.SslCertificateServices.Take(maxCount.Value).ToArray();
            }

            return result;
        }

        public List<GetExpiredSslDomainsToRevokeResult> GetExpiredSslDomainsToRevoke()
        {
            var commandTimeout = _arubaDeliveryFullDAL.Context.Database.CommandTimeout;
            _arubaDeliveryFullDAL.Context.Database.CommandTimeout = 0;

            var result = _arubaDeliveryFullDAL.Context.GetExpiredSslDomainsToRevoke()
                .Select(x => new GetExpiredSslDomainsToRevokeResult()
                {
                    CertificateServiceID = x.CertificateServiceID,
                    CertificateDomainName = x.CertificateDomainName
                }).ToList();

            _arubaDeliveryFullDAL.Context.Database.CommandTimeout = commandTimeout;
            return result;
        }

        public GetServiceNotesResult GetServiceNotes(string serviceIds, int? pageIndex, int? pageSize)
        {
            var result = new GetServiceNotesResult();

            var totRec = new ObjectParameter("TotRec", typeof(int));
            var notes = _arubaDeliveryReadDAL.Context.USP_GetService_Notes(serviceIds, pageIndex, pageSize, totRec);
            result.Items = notes.Select(n => new ServiceNoteResult()
            {
                CreatedOnUtc = n.CreatedOnUtc,
                Operator = n.Operator,
                Priority = n.Priority.Value,
                RowNum = n.RowNum,
                ServiceID = n.ServiceID,
                ServiceNoteID = n.ServiceNoteID,
                Text = n.Text
            }).ToList();

            result.Count = Convert.ToInt32(totRec.Value);

            return result;
        }

        public GetServiceNotesResult GetServiceNotes(int serviceId, int? pageIndex = null, int? pageSize = null, string serviceIds = null)
        {
            var input = Convert.ToString(serviceId);
            if (serviceIds != null)
            {
                input = string.Concat(input, ",", serviceIds);
            }
            return GetServiceNotes(input, pageIndex, pageSize);
        }

        public ServiceOrderProcessingInfo GetServiceOrderProcessingInfo(int serviceId, int orderId)
        {
            return _arubaDeliveryReadDAL.Context.GetServiceOrderProcessingInfo(serviceId, orderId).Select(info => new ServiceOrderProcessingInfo
            {
                IsPending = !info.Processed && !info.InProcessing,
                IsCompleted = info.Processed
            }).FirstOrDefault();
        }

        public List<Office365StatisticItem> GetOffice365Statistics(DateTime? dateFrom, DateTime? dateTo)
        {
            var items = _arubaDeliveryReadDAL.Context.USP_GetOffice365ActiveStats(dateFrom, dateTo)
                .Select(x => new Office365StatisticItem()
                {
                    OfferTypeId = x.TechnorailArticleId,
                    OfferType = x.ClassOfService,
                    TotActive = x.TotActive ?? 0,
                    IsExpiring = x.IsExpiring
                }).ToList();

            return items ?? new List<Office365StatisticItem>();
        }

        public IEnumerable<GetOffice365ServicesByUsernameMicrosoftResult> GetOffice365ServicesByUsernameMicrosoft(string userNameMicrosoft)
        {
            return _arubaDeliveryReadDAL.Context.GetOffice365ServicesByUsernameMicrosoft(userNameMicrosoft)
                .Select(p => new GetOffice365ServicesByUsernameMicrosoftResult()
                {
                    ServiceID = p.ServiceID,
                    ServiceStatusID = p.ServiceStatusID,
                    PartnerCenterCustomerPrimaryDomainName = p.UserNameMicrosoft,
                    PartnerCenterCustomerId = p.PartnerCenterCustomerId,
                    ArubaAdminPartnerCenterCustomerUserId = p.ArubaAdminPartnerCenterCustomerUserId,
                    ArubaAdminUserName = p.ArubaAdminUserName,
                });
        }

        public IEnumerable<Office365CountryCultures> GetOffice365CountryCultures(string countryISO2)
        {
            return _arubaDeliveryReadDAL.Context.GetOffice365CountryCultures(countryISO2)
                .Select(p => new Office365CountryCultures()
                {
                    CultureId = p.CultureId,
                    CultureName = p.CultureName,
                    DisplayName = p.DisplayName,
                    CountryISO2 = p.CountryISO2,
                    CountryOrder = p.CountryOrder,
                });
        }

        public GetOffice365ServiceByServiceIDResult GetOffice365ServiceByServiceID(int serviceID)
        {
            var item = _arubaDeliveryReadDAL.Context.GetOffice365ServiceByServiceID(serviceID).FirstOrDefault();

            var result = new GetOffice365ServiceByServiceIDResult();

            if (item != null)
            {
                result.ServiceID = item.ServiceID;
                result.CorrelationServiceID = item.CorrelationServiceID;
                result.CompanyID = item.CompanyID;
                result.PrimaryDomainName = item.PrimaryDomainName;
                result.NumberOfSeats = item.Quantity;
                result.CreatedOnUtc = item.CreatedOnUtc;
                result.CreatedBy = item.CreatedBy;
                result.ProvisionedOnUtc = item.ProvisionedOnUtc;
                result.ProvisionedBy = item.ProvisionedBy;
                result.Duration = item.Duration;
                result.LoginID = item.LoginID;
                result.ExpiresOnUtc = item.ExpiresOnUtc;
                result.SuspendedOnUtc = item.SuspendedOnUtc;
                result.DeactivatedOnUtc = item.DeactivatedOnUtc;
                result.ClassOfServiceId = item.ClassOfServiceId;
                result.TechnorailArticleId = item.TechnorailArticleId;
                result.ProductCode = item.ProductCode;
                result.Office365OfferId = item.Office365OfferId;
                result.ServiceStatusID = item.ServiceStatusID;
                result.ClassOfServiceName = item.Description;
                result.UserNameMicrosoft = item.UserNameMicrosoft;
                result.PartnerCenterCustomerId = item.PartnerCenterCustomerId;
                result.ArubaAdminPartnerCenterCustomerUserId = item.ArubaAdminPartnerCenterCustomerUserId;
                result.ArubaAdminUserName = item.ArubaAdminUserName;
                result.CustomerAdminPartnerCenterCustomerUserId = item.CustomerAdminPartnerCenterCustomerUserId;
                result.CustomerAdminUserName = item.CustomerAdminUserName;
                result.SubscriptionId = item.SubscriptionId;
                result.OrderID = item.OrderID;
                result.FirstOrderDuration = GetDurationOfOrder(item.OrderID);
                result.DomainConfigurationTypeID = item.DomainConfigurationTypeID;
                result.RecordTXT = item.RecordTXT;
                result.RecordTXTVerified = item.RecordTXTVerified;
            }

            return result;
        }

        public Office365RefreshToken GetOffice365ValidRefreshToken()
        {
            var item = _arubaDeliveryReadDAL.Context.USP_Office365RefreshTokens_Get_Valid().FirstOrDefault();

            if (item != null)
            {
                var secureData = new SecureString()
                {
                    IsCrypted = true,
                    SecureData = item.Value
                };

                return new Office365RefreshToken()
                {
                    ID = item.ID,
                    Value = secureData.GetClearTextValue(),
                    CreatedOnUtc = item.CreatedOnUtc
                };
            }

            return null;
        }

        public List<GetOffice365ServiceByServiceIDResult> GetOffice365ServiceByServiceStatusIDsByExpiresOnUtc(string serviceStatusIds, DateTime expirationStartDate, DateTime expirationEndDate)
        {
            expirationStartDate = expirationStartDate.Date.AddMilliseconds(-2);
            expirationEndDate = expirationEndDate.Date.AddDays(1).AddMilliseconds(-3);

            var items = _arubaDeliveryReadDAL.Context.GetOffice365ServiceByServiceStatusIDsByExpiresOnUtc(serviceStatusIds, expirationStartDate, expirationEndDate)
                .Select(x => new GetOffice365ServiceByServiceIDResult()
                {
                    ServiceID = x.ServiceID,
                    CompanyID = x.CompanyID,
                    PrimaryDomainName = x.PrimaryDomainName,
                    NumberOfSeats = x.Quantity,
                    CreatedOnUtc = x.CreatedOnUtc,
                    CreatedBy = x.CreatedBy,
                    ProvisionedOnUtc = x.ProvisionedOnUtc,
                    ProvisionedBy = x.ProvisionedBy,
                    Duration = x.Duration,
                    LoginID = x.LoginID,
                    ExpiresOnUtc = x.ExpiresOnUtc,
                    SuspendedOnUtc = x.SuspendedOnUtc,
                    DeactivatedOnUtc = x.DeactivatedOnUtc,
                    ClassOfServiceId = x.ClassOfServiceId,
                    TechnorailArticleId = x.TechnorailArticleId,
                    ProductCode = x.ProductCode,
                    Office365OfferId = x.Office365OfferId,
                    ServiceStatusID = x.ServiceStatusID,
                    ClassOfServiceName = x.Description,
                    UserNameMicrosoft = x.UserNameMicrosoft,
                    PartnerCenterCustomerId = x.PartnerCenterCustomerId,
                    ArubaAdminPartnerCenterCustomerUserId = x.ArubaAdminPartnerCenterCustomerUserId,
                    ArubaAdminUserName = x.ArubaAdminUserName,
                    CustomerAdminPartnerCenterCustomerUserId = x.CustomerAdminPartnerCenterCustomerUserId,
                    CustomerAdminUserName = x.CustomerAdminUserName,
                    SubscriptionId = x.SubscriptionId,
                    OrderID = x.OrderID,
                    FirstOrderDuration = GetDurationOfOrder(x.OrderID),
                    DomainConfigurationTypeID = x.DomainConfigurationTypeID,
                    RecordTXT = x.RecordTXT,
                    RecordTXTVerified = x.RecordTXTVerified,
                }).ToList();

            return items;
        }

        public List<Office365ServiceDetailsItem> GetOffice365ServiceByServiceIDs(List<int> serviceIDs)
        {
            var serviceIdsParameter = string.Join(",", serviceIDs);

            var items = _arubaDeliveryReadDAL.Context.GetOffice365ServiceByServiceIDs(serviceIdsParameter)
                .Select(x => new Office365ServiceDetailsItem()
                {
                    ServiceID = x.ServiceID,
                    CompanyID = x.CompanyID,
                    PrimaryDomainName = x.PrimaryDomainName,
                    NumberOfSeats = x.Quantity,
                    CreatedOnUtc = x.CreatedOnUtc,
                    CreatedBy = x.CreatedBy,
                    ProvisionedOnUtc = x.ProvisionedOnUtc,
                    ProvisionedBy = x.ProvisionedBy,
                    Duration = x.Duration,
                    LoginID = x.LoginID,
                    ExpiresOnUtc = x.ExpiresOnUtc,
                    ClassOfServiceId = x.ClassOfServiceId,
                    TechnorailArticleId = x.TechnorailArticleId,
                    ProductCode = x.ProductCode,
                    ServiceStatusID = x.ServiceStatusID,
                    ClassOfServiceName = x.Description
                }).ToList();

            return items;
        }

        public List<int?> GetUnprocessedItems(int serviceID)
        {
            var items = _arubaDeliveryFullDAL.Context.GetUnprocessedItems(serviceID).ToList();
            return items;
        }

        public GetOffice365ServiceByUserIDResult GetOffice365ServiceByIdUser(int customerId, string statuses = null, string sortBy = null, string sortMode = null, int? currentPage = null, int? pageSize = null)
        {
            var totRec = new ObjectParameter("TotRec", typeof(int));
            GetOffice365ServiceByUserIDResult result = new GetOffice365ServiceByUserIDResult();
            var items = _arubaDeliveryReadDAL.Context.GetOffice365ServiceByIdUser(customerId, statuses, sortBy, sortMode, currentPage, pageSize, totRec)
               .Select(x => new Office365LicenseInfo()
               {
                   ActivationDate = x.ActivationDate,
                   CancelationDate = x.CancelationDate,
                   CreationDate = x.CreationDate,
                   ExpirationDate = x.ExpirationDate,
                   IsRenewable = x.IsRenewable.Value,
                   LicenseCount = x.LicenseCount,
                   LicenseId = x.LicenseId,
                   ProductDescription = x.ProductDescription,
                   ServiceType = (ServiceTypes)x.ServiceType,
                   StatusType = (ServiceStatuses)x.StatusType,
                   ProductCode = x.ProductCode,
                   PrimaryDomainName = x.PrimaryDomainName,
                   LicenseType = (Office365Offers)x.LicenseType,
                   RecordTXT = x.RecordTXT,
                   RecordTXTVerified = x.RecordTXTVerified,
                   DomainConfigurationType = x.DomainConfigurationTypeID.HasValue ? (Office365DomainTypes?)x.DomainConfigurationTypeID.Value : null
               })
               .ToList();


            result.Items = items;
            result.Count = Convert.ToInt32(totRec.Value);

            return result;
        }

        public GetOffice365ProcessingInfoByServiceIDResult GetOffice365ProcessingInfoByServiceID(int serviceID)
        {
            var processInfo = _arubaDeliveryReadDAL.Context.USP_GetOffice365ProcessingInfoByServiceID(serviceID)
                .Select(x => new GetOffice365ProcessingInfoByServiceIDResult()
                {
                    ServiceId = x.ServiceId,
                    OrderId = x.OrderId,
                    ServiceStatusID = x.ServiceStatusID,
                    ProcessingStartedOn = x.ProcessingStartedOn,
                    Processed = x.Processed,
                    InProcessing = x.InProcessing,
                    ProcessedDate = x.ProcessedDate,
                    LastPeekedOn = x.LastPeekedOn,
                    PeekedRetries = x.PeekedRetries,
                    FailedRetries = x.FailedRetries,
                    Success = x.Success
                }
                ).FirstOrDefault();

            return processInfo;
        }

        public List<Office365License> GetLicenseTypesByUserId(int userId)
        {
            var returnValue = new List<Office365License>();
            var ret = _arubaDeliveryReadDAL.Context.GetLicenseTypesByUserId(userId).ToList();

            foreach (var license in ret)
            {
                var duration = GetDurationOfOrder(license.FirstOrderId);
                returnValue.Add(new Office365License()
                {
                    PrimaryDomainName = license.PrimaryDomainName,
                    ProductCode = license.ProductCode,
                    ServiceID = license.ServiceID,
                    ServiceStatusID = (ServiceStatuses)license.ServiceStatusID,
                    IsRenewable = license.IsRenewable.Value,
                    FirstDuration = duration,
                    ExpiresOnUtc = license.ExpiresOnUtc,
                }
                );
            }

            return returnValue;
        }

        public List<int> GetCustomerServiceId(int loginId)
        {
            return _arubaDeliveryReadDAL.Context.CustomerGetServices(loginId)
                .Select(s => s.ServiceID)
                .ToList();
        }

        private int GetDurationOfOrder(int? orderId)
        {
            if (orderId.HasValue)
            {
                var technorailReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
                var itemsOfOrder = technorailReadModelInterface.GetItemDetails(orderId.Value);
                if (itemsOfOrder != null && itemsOfOrder.Any())
                {
                    return itemsOfOrder.Max(i => i.Duration);
                }
                else
                {
                    return 0;
                }
            }
            else
            {
                return 0;
            }
        }

        public Office365LicenseDetailsInfo GetOffice365ServiceDetail(int licenseId, int? ownerId = null)
        {
            Office365LicenseDetailsInfo license = _arubaDeliveryReadDAL.Context.GetOffice365ServiceDetails(licenseId).Select(item => new Office365LicenseDetailsInfo
            {
                ActivationDate = item.ActivationDate,
                CancelationDate = item.CancelationDate,
                CreationDate = item.CreationDate,
                ExpirationDate = item.ExpirationDate,
                IsRenewable = item.IsRenewable.Value,
                LicenseCount = item.LicenseCount,
                LicenseId = item.LicenseId,
                ProductDescription = item.ProductDescription,
                ServiceType = (ServiceTypes)item.ServiceType,
                StatusType = item.StatusType.HasValue ? (ServiceStatuses)item.StatusType : ServiceStatuses.Unknown,
                LicenseType = (Office365Offers)item.LicenseType,
                PrimaryDomainName = item.PrimaryDomainName,
                CustomerAdminUserName = item.CustomerAdminUserName,
                UserId = item.UserId,
                RecordTXT = item.RecordTXT,
                RecordTXTVerified = item.RecordTXTVerified,
                DomainConfigurationType = item.DomainConfigurationTypeID.HasValue ? (Office365DomainTypes?)item.DomainConfigurationTypeID.Value : null
            }).SingleOrDefault();

            if (ownerId.HasValue && license != null && ownerId.Value != license.UserId)
                throw new UnauthorizedAccessException("Customer isn't owner of this service");

            return license;
        }

        public GetOffice365Services GetOffice365Services(int? serviceID, int? office365ServiceStatusID,
                                                        int? companyID, string primaryDomainName, string emailAddress,
                                                        int? numberOfSeats, DateTime? createdOnUtc_FROM,
                                                        DateTime? createdOnUtc_TO, string createdBy,
                                                        DateTime? provisionedOnUtc_FROM, DateTime? provisionedOnUtc_TO,
                                                        string provisionedBy, int? classesOfServiceID, int? userID, int? customerID,
                                                        DateTime? expireOnUtc_FROM, DateTime? expireOnUtc_TO, int? orderId, string orderIdList, string loginIdList,
                                                        int? currentPage, int? pageSize)
        {

            var results = new GetOffice365Services();

            var totRec = new ObjectParameter("TotRec", typeof(int));

            var items = _arubaDeliveryReadDAL.Context.GetOffice365Services(serviceID, office365ServiceStatusID,
                                                        companyID, primaryDomainName,
                                                        numberOfSeats, createdOnUtc_FROM,
                                                        createdOnUtc_TO, createdBy,
                                                        provisionedOnUtc_FROM,
                                                        provisionedOnUtc_TO, provisionedBy, userID, customerID,
                                                        expireOnUtc_FROM, expireOnUtc_TO, orderId, classesOfServiceID,
                                                        orderIdList, loginIdList, currentPage, pageSize, totRec).Select(x => new Office365ServiceDetailsItem()
                                                        {
                                                            ServiceID = x.ServiceID,
                                                            CompanyID = x.CompanyID,
                                                            PrimaryDomainName = x.PrimaryDomainName,
                                                            NumberOfSeats = x.Quantity,
                                                            CreatedOnUtc = x.CreatedOnUtc,
                                                            CreatedBy = x.CreatedBy,
                                                            ProvisionedOnUtc = x.ProvisionedOnUtc,
                                                            //ServiceStatusName = x.Office365ServiceStatusName,
                                                            ProvisionedBy = x.ProvisionedBy,
                                                            ServiceStatusID = x.ServiceStatusID,
                                                            StatusName = x.Office365ServiceStatusName,
                                                            ExpiresOnUtc = x.ExpiresOnUtc,
                                                            UserNameMicrosoft = x.UserNameMicrosoft,
                                                            ClassOfServiceId = x.ClassOfServiceID,
                                                            OrderID = x.OrderId,
                                                            LoginID = x.LoginID
                                                        });

            results.Items.AddRange(items);
            results.Count = Convert.ToInt32(totRec.Value);

            return results;
        }

        public GetOffice365Services GetOffice365ServicesByOrderIdToProcess(string orderIdList, int? currentPage, int? pageSize)
        {

            var results = new GetOffice365Services();

            var totRec = new ObjectParameter("TotRec", typeof(int));

            var items = _arubaDeliveryReadDAL.Context.USP_GetOffice365ServicesByOrderIdToProcess(orderIdList, currentPage, pageSize, totRec)
                                                    .Select(x => new Office365ServiceDetailsItem()
                                                    {
                                                        ServiceID = x.ServiceID,
                                                        CompanyID = x.CompanyID,
                                                        PrimaryDomainName = x.PrimaryDomainName,
                                                        NumberOfSeats = x.Quantity,
                                                        CreatedOnUtc = x.CreatedOnUtc,
                                                        CreatedBy = x.CreatedBy,
                                                        ProvisionedOnUtc = x.ProvisionedOnUtc,
                                                        //ServiceStatusName = x.Office365ServiceStatusName,
                                                        ProvisionedBy = x.ProvisionedBy,
                                                        ServiceStatusID = x.ServiceStatusID,
                                                        StatusName = x.Office365ServiceStatusName,
                                                        ExpiresOnUtc = x.ExpiresOnUtc,
                                                        UserNameMicrosoft = x.UserNameMicrosoft,
                                                        ClassOfServiceId = x.ClassOfServiceID,
                                                        OrderID = x.OrderId,
                                                        LoginID = x.LoginID
                                                    });

            results.Items.AddRange(items);
            results.Count = Convert.ToInt32(totRec.Value);

            return results;
        }

        public int? GetMaxProcessedItemID()
        {
            var result = _arubaDeliveryFullDAL.Context.GetMaxProcessedItemID().SingleOrDefault();
            return result;
        }

        public bool CheckOffice365DomainName(string primaryDomainName, int articleID)
        {
            var result = _arubaDeliveryReadDAL.Context.CheckOffice365DomainName(primaryDomainName, articleID).Single();

            return Convert.ToBoolean(result);
        }

        public List<ServiceItem> GetItemByID(int serviceID, int itemID)
        {
            var result = _arubaDeliveryReadDAL.Context.GetItemByID(serviceID, itemID)
                .Select(x => new ServiceItem()
                {
                    ItemID = x.ItemID,
                    ServiceID = x.ServiceID
                })
                .ToList();
            return result;
        }

        public T MergeOffice365LicenseDetail<T>(T destination, Office365LicenseInfo source) where T : Office365LicenseInfo
        {
            if (destination == null || source == null)
                return destination;

            destination.IsAutoRenewActive = source.IsAutoRenewActive;
            destination.UnpaidOrder = source.UnpaidOrder;
            destination.AutomaticRenewDeviceId = source.AutomaticRenewDeviceId;
            return destination;
        }

        public List<T> MergeOffice365LicenseDetail<T>(List<T> destination, List<Office365LicenseInfo> source) where T : Office365LicenseInfo
        {
            return destination.Select(deliveryItem =>
            {
                var technorailItem = source.Where(e => e.LicenseId == deliveryItem.LicenseId).SingleOrDefault();
                if (technorailItem != null)
                {
                    deliveryItem = MergeOffice365LicenseDetail(deliveryItem, technorailItem);
                }
                return deliveryItem;
            }).ToList();
        }

        public GetOffice365AvailableDomainsResult GetOffice365AvailableDomains(int companyID)
        {
            GetOffice365AvailableDomainsResult result = new GetOffice365AvailableDomainsResult();

            result.Domains = _arubaDeliveryReadDAL.Context.GetAvailableOffice365Domains(companyID)
                .Select(x => new Office365AvailableDomain()
                {
                    DomainName = x.DomainName,
                    Office365AvailableDomainsID = x.Office365AvailableDomainsID
                }).ToList();
            return result;
        }

        public bool ExistsOffice365DomainName(string domainName)
        {
            var result = _arubaDeliveryReadDAL.Context.ExistsOffice365DomainName(domainName).FirstOrDefault();
            return result.HasValue && result.Value;
        }

        public List<Nullable<int>> GetOffice365ServiceByDomainName(string domainName)
        {
            var result = _arubaDeliveryReadDAL.Context.USP_GetOffice365ServiceByDomainName(domainName).ToList();
            return result;
        }

        public ReverseDNSResultInternal GetReverseDnsQueueByIp(string ip)
        {
            return _arubaDeliveryReadDAL.Context.DNS_GetReverseDnsQueueByIp(ip)
                .Select(r => new ReverseDNSResultInternal
                {
                    IPAddress = r.IP,
                    HostNames = !string.IsNullOrEmpty(r.Hostnames) ? r.Hostnames.Split(';') : new string[] { },
                    ToInsert = r.ToInsert,
                    CreatedOnUtc = r.CreatedOnUtc,
                    ModifiedOnUtc = r.ModifiedOnUtc
                })
                .SingleOrDefault();
        }

        public IEnumerable<ReverseDNSResultInternal> GetReverseDnsQueues()
        {
            return _arubaDeliveryReadDAL.Context.DNS_GetReverseDnsQueues()
                .Select(r => new ReverseDNSResultInternal
                {
                    IPAddress = r.IP,
                    HostNames = !string.IsNullOrEmpty(r.Hostnames) ? r.Hostnames.Split(';') : new string[] { },
                    ToInsert = r.ToInsert,
                    CreatedOnUtc = r.CreatedOnUtc,
                    ModifiedOnUtc = r.ModifiedOnUtc
                });
        }

        public ServiceOrderToProcess GetAndLockServiceOrderToProcess(
            DateTime? fromDateTime,
            IEnumerable<Business.DTO.Enums.ClassOfService> classes = null,
            int autoLockExpirationInMinutes = 30)
        {
            var serviceClasses = string.Join(",", classes.Select(c => ((int)c).ToString(System.Globalization.CultureInfo.InvariantCulture)));
            var result = this._arubaDeliveryReadDAL.Context.GetAndLockServiceOrderToProcess(
                    fromDateTime,
                    serviceClasses: serviceClasses,
                    autoLockExpirationInMinutes: autoLockExpirationInMinutes)
                .ToArray();

            return result.Select(x => new Business.ReadModel.ServiceOrderToProcess
            {
                ServiceId = x.ServiceId,
                OrderId = x.OrderId,
                ClassOfServiceId = x.ClassOfServiceID,
                ProvisioningTypeId = x.ProvisioningTypeID,
                NextDateTimeToProcessFrom = x.PeekedDate.GetValueOrDefault(DateTime.UtcNow),
            }).FirstOrDefault();
        }

        public Business.DTO.Enums.ClassOfService? GetClassIdOfService(int serviceId)
        {
            var result = _arubaDeliveryFullDAL.Context.GetClassIdOfService(serviceId);
            return (Business.DTO.Enums.ClassOfService?)result.FirstOrDefault();
        }

        public GetSpidIdentityServiceResult GetSpidIdentityService(int serviceId, bool includeDeleted = false)
        {
            return GetSpidIdentityServicesInternal(serviceId, null, null, includeDeleted).FirstOrDefault();
        }

        public GetSpidIdentityServiceResult GetSpidIdentityService(string identityId, bool includeDeleted = false)
        {
            return GetSpidIdentityServicesInternal(null, null, identityId, includeDeleted).FirstOrDefault();
        }

        public IEnumerable<GetSpidIdentityServiceResult> GetSpidIdentityServicesForCustomer(int customerId, bool includeDeleted = false)
        {
            return GetSpidIdentityServicesInternal(null, customerId, null, includeDeleted);
        }
        public IEnumerable<GetSpidIdentityServiceResult> GetListSpidIdentityServicesByIdentityService(string identityId, bool includeDeleted = false)
        {
            return GetSpidIdentityServicesInternal(null, null, identityId, includeDeleted);
        }

        public GetSpidServiceDetailResult GetSpidServiceDetail(int serviceId)
        {
            return GetSpidServiceDetailInternal(serviceId);
        }

        public GetSpidOtpServiceResult GetSpidOtpService(int serviceId, bool includeDeleted = false)
        {
            return GetSpidOtpServicesInternal(serviceId, null, null, includeDeleted).FirstOrDefault();
        }

        public IEnumerable<GetSpidOtpServiceResult> GetSpidOtpServicesByParentServiceId(int parentServiceId, bool includeDeleted = false)
        {
            return GetSpidOtpServicesInternal(null, null, parentServiceId, includeDeleted);
        }

        public GetSpidL3ServiceResult GetSpidL3Service(int serviceId, bool includeDeleted = false)
        {
            return GetSpidL3ServicesInternal(serviceId, null, includeDeleted).FirstOrDefault();
        }
        public IEnumerable<GetSpidOtpServiceResult> GetSpidOtpServicesForCustomer(int customerId, bool includeDeleted = false)
        {
            return GetSpidOtpServicesInternal(null, customerId, null, includeDeleted);
        }

        public IEnumerable<GetSpidL3ServiceResult> GetSpidL3ServicesForCustomer(int customerId, bool includeDeleted = false)
        {
            return GetSpidL3ServicesInternal(null, customerId, includeDeleted);
        }

        public GetSubConservationServiceResult GetSubConservationService(int serviceId, bool includeDeleted = false)
        {
            return GetSubConservationServicesInternal(serviceId, null, null, includeDeleted).FirstOrDefault();
        }

        public IEnumerable<GetSubConservationServiceResult> GetSubConservationServicesForCustomer(int customerId, bool includeDeleted = false)
        {
            return GetSubConservationServicesInternal(null, customerId, null, includeDeleted);
        }

        public GetSubConservationServiceResult GetSubConservationServiceFromUsername(string username, bool includeDeleted = false)
        {
            return GetSubConservationServicesInternal(null, null, username, includeDeleted).FirstOrDefault();
        }

        public GetSpidChildAccountsResult GetSpidChildAccounts (string idSpid)
        {
            ObjectParameter errorDescParam = new ObjectParameter("errorDesc", typeof(string));
            ObjectParameter returnValueParam = new ObjectParameter("returnValue", typeof(int));

            var items = _arubaDeliveryReadDAL.Context.GetSpidChildAccounts(idSpid, errorDescParam,  returnValueParam);

            if (items == null)
            {
                return null;
            }
            var result = new GetSpidChildAccountsResult();
            result.ChildAccounts = items
                .Select(x => 
                    new SpidChildAccount() 
                    { 
                        Nome = x.Nome, 
                        ServiceId = x.ServiceID, 
                        ParentIdentityId = x.ParentIdentityId 
                    })
                .ToList();
            return result;
        }

        public List<GetSubConservationServiceByServiceIDResult> GetSubConservationServiceByServiceStatusIDsByExpiresOnUtc(string serviceStatusIds, DateTime expirationStartDate, DateTime expirationEndDate, int dayToExpire)
        {
            expirationStartDate = expirationStartDate.Date.AddMilliseconds(-2);
            expirationEndDate = expirationEndDate.Date.AddDays(1).AddMilliseconds(-3);

            var items = _arubaDeliveryReadDAL.Context.GetSubConservationServiceByServiceStatusIDsByExpiresOnUtc(serviceStatusIds, expirationStartDate, expirationEndDate)
                .Select(x => new GetSubConservationServiceByServiceIDResult()
                {
                    ServiceID = x.ServiceID,
                    CompanyID = x.CompanyID,
                    NumberOfSeats = x.Quantity,
                    CreatedOnUtc = x.CreatedOnUtc,
                    LoginID = x.LoginID,
                    ExpiresOnUtc = x.ExpiresOnUtc,
                    SuspendedOnUtc = x.SuspendedOnUtc,
                    DeactivatedOnUtc = x.DeactivatedOnUtc,
                    ProductCode = string.Empty,
                    ServiceStatusID = x.ServiceStatusID,
                    ClassOfServiceName = x.Description,
                    OrderID = x.OrderID,
                    FirstOrderDuration = GetDurationOfOrder(x.OrderID),
                    DaysToExpire = dayToExpire,
                }).ToList();

            return items;
        }

        public IEnumerable<GetSpidServiceResult> GetSpidChildServices(int parentServiceID, bool includeDeleted = false)
        {
            return GetSpidChildServicesInternal(parentServiceID, includeDeleted);
        }

        public IEnumerable<GetServiceOrdersToProcessResult> GetServiceOrdersToProcess(int? serviceId, int? orderId)
        {
            return GetServiceOrdersToProcessResultInternal(serviceId, orderId);
        }

        private IEnumerable<GetServiceOrdersToProcessResult> GetServiceOrdersToProcessResultInternal(int? serviceID, int? orderId)
        {
            ObjectParameter errorDescParam = new ObjectParameter("errorDesc", typeof(string));
            ObjectParameter returnValueParam = new ObjectParameter("returnValue", typeof(int));
            var srvs = this._arubaDeliveryReadDAL
                .Context
                .GetServiceOrdersToProcess(
                    serviceID   ,
                    orderId,
                    errorDescParam,
                    returnValueParam
                ).ToArray();

            int returnValue = (int)returnValueParam.Value;

            if (returnValue != 1)
            {
                string errDesc = (string)errorDescParam.Value ?? "Unknown error.";
                throw new InvalidOperationException("An error occours while retriving services to activate data. " + errDesc);
            }

            return srvs.Select(srv => new GetServiceOrdersToProcessResult
            {
                ServiceID = srv.ServiceID,
                OrderID = srv.OrderID,
                InProcessing = srv.InProcessing,
                ProcessingStartedOn = srv.ProcessingStartedOn.GetValueOrDefault(),
                Processed = srv.Processed,
                ProcessedDate = srv.ProcessedDate,
                LastPeekedOn = srv.LastPeekedOn.GetValueOrDefault(),
                PeekedRetries = srv.PeekedRetries,
                FailedRetries = srv.FailedRetries,
                Success = srv.Success.GetValueOrDefault(false),
            });
        }

        private IEnumerable<GetSpidServiceResult> GetSpidChildServicesInternal(int parentServiceID, bool includeDeleted)
        {
            ObjectParameter errorDescParam = new ObjectParameter("errorDesc", typeof(string));
            ObjectParameter returnValueParam = new ObjectParameter("returnValue", typeof(int));
            var srvs = this._arubaDeliveryFullDAL
                .Context
                .GetSpidChildServices(
                    parentServiceID,
                    includeDeleted,
                    errorDescParam,
                    returnValueParam
                ).ToArray();

            int returnValue = (int)returnValueParam.Value;

            if (returnValue != 1)
            {
                string errDesc = (string)errorDescParam.Value ?? "Unknown error.";
                throw new InvalidOperationException("An error occours while retriving SPID services data. " + errDesc);
            }

            return srvs.Select(srv => new GetSpidServiceResult
            {
                ServiceID = srv.ServiceID,
                ParentServiceID = srv.ParentServiceID,
                CompanyID = srv.CompanyID,
                CustomerID = srv.CustomerID,
                ProvisioningTypeID = srv.ProvisioningTypeID,
                ActivatedOnUtc = srv.ActivatedOnUtc,
                ExpiresOnUtc = srv.ExpiresOnUtc,
                DeactivatedOnUtc = srv.DeactivatedOnUtc,
                ClassOfServiceID = srv.ClassOfServiceID,
                Quantity = srv.Quantity,
                ServiceStatusID = srv.ServiceStatusID,
                OrderID = srv.OrderID,
                SuspendedOnUtc = srv.SuspendedOnUtc,
                ServiceDeliveryMessage = srv.ServiceDeliveryMessage,
                ServiceDeliveryOnUtc = srv.ServiceDeliveryOnUtc,
                ServiceDeliveryStatusID = srv.ServiceDeliveryStatusID,
                LoginID = srv.LoginID,
                Login = srv.Login,
                DeletedOnUtc = srv.DeletedOnUtc,
                CreatedOnUtc = srv.CreatedOnUtc,
                ModifiedOnUtc = srv.ModifiedOnUtc
            });
        }

        public IEnumerable<GetSpidServiceDetailResult> GetSpidServicesByCustomer(int customerId, bool includeDeleted)
        {
            return GetSpidServicesByCustomerInternal(customerId)
                .Where(srv => includeDeleted || srv.ServiceStatusID != 10);
        }

        private IEnumerable<GetSpidServiceDetailResult> GetSpidServicesByCustomerInternal(int customerId)
        {
            return _arubaDeliveryReadDAL.Context
                .GetSpidServiceForCustomer(customerId)
                .Select(srv => new GetSpidServiceDetailResult()
                {
                    ServiceID = srv.ServiceID,
                    ParentServiceID = srv.ParentServiceID,
                    CustomerID = srv.CustomerID,
                    ActivatedOnUtc = srv.ActivatedOnUtc,
                    ExpiresOnUtc = srv.ExpiresOnUtc,
                    ServiceStatusID = srv.ServiceStatusID,
                    Statusdesc = srv.Statusdesc,
                    Login = srv.Login,
                    LoginID = srv.LoginID,
                    IdentificationTypeId = srv.IdentificationTypeId,
                    Description = srv.Description,
                    SpidID = srv.SpidID,
                    OTPServiceTypeId = srv.OTPServiceTypeId,
                    OTPServiceTypeDesc = srv.OTPServiceTypeDesc,
                    Duration = srv.Duration,
                    OTPExternatID = srv.OTPExternatID,
                    SpidIdentityTypesDescription = srv.SpidIdentityTypes_Descr,
                    SpidIdentityTypesId = srv.SpidIdentityTypes_Id,
                    L3ServiceTypeId = srv.L3ServiceTypeId,
                    L3ExternalId = srv.L3ExternalID,
                    L3ServiceTypeDesc = srv.L3ServiceTypeDesc,
                    DurationL3 = srv.DurationL3,
                    EncryptedIdentityId = srv.EncryptedIdentityId
                });
        }

        private IEnumerable<GetSpidIdentityServiceResult> GetSpidIdentityServicesInternal(int? serviceId, int? customerId, string spidIdentityId = null, bool includeDeleted = false)
        {
            ObjectParameter errorDescParam = new ObjectParameter("errorDesc", typeof(string));
            ObjectParameter returnValueParam = new ObjectParameter("returnValue", typeof(int));
            var srvs = this._arubaDeliveryFullDAL
                .Context
                .GetSpidIdentityService(
                    serviceId,
                    customerId,
                    spidIdentityId,
                    includeDeleted,
                    errorDescParam,
                    returnValueParam)
                .ToArray();

            var returnValue = (int)returnValueParam.Value;

            if (returnValue != 1)
            {
                var errDesc = (string)errorDescParam.Value ?? "Unknown error.";
                throw new InvalidOperationException(
                    "An error occurred while retrieving SPID Identity services. " + errDesc);
            }

            return srvs.Select(srv => new GetSpidIdentityServiceResult
            {
                ActivatedOnUtc = srv.ActivatedOnUtc,
                ClassOfServiceID = srv.ClassOfServiceID,
                CompanyID = srv.CompanyID,
                CustomerID = srv.CustomerID,
                DeactivatedOnUtc = srv.DeactivatedOnUtc,
                ExpiresOnUtc = srv.ExpiresOnUtc,
                OrderID = srv.OrderID,
                ParentServiceID = srv.ParentServiceID,
                ProvisioningTypeID = srv.ProvisioningTypeID,
                Quantity = srv.Quantity,
                ServiceID = srv.ServiceID,
                ServiceStatusID = srv.ServiceStatusID,
                SuspendedOnUtc = srv.SuspendedOnUtc,
                SpidIdentificationTypeCode = srv.SpidIdentificationTypeCode,
                SpidIdentificationTypeDescription = srv.SpidIdentificationTypeDescription,
                SpidIdentificationTypeId = srv.SpidIdentificationTypeId,
                SpidIdentityTypeCode = srv.SpidIdentityTypeCode,
                SpidIdentityTypeDescription = srv.SpidIdentityTypeDescription,
                SpidIdentityId = srv.SpidIdentityId,
                SpidEncryptedIdentityId = srv.SpidEncryptedIdentityId,
                SpidSubAccountName = srv.SpidSubAccountName,
                SpidSubAccountParentIdentityId = srv.SpidSubAccountParentIdentityId

            });
        }

        public IEnumerable<ServiceResult> GetExpiredSpidServicesFromDate(DateTime? fromDate)
        {
            ObjectParameter errorDescParam = new ObjectParameter("errorDesc", typeof(string));
            ObjectParameter returnValueParam = new ObjectParameter("returnValue", typeof(int));

            var services = _arubaDeliveryReadDAL
                .Context
                .GetExpiredSpidServicesFromDate(fromDate, errorDescParam, returnValueParam)
                .ToList();
            
            var returnValue = (int)returnValueParam.Value;
            if (returnValue != 1)
            {
                var errDesc = (string)errorDescParam.Value ?? "Unknown error.";
                throw new Exception(
                    "An error occurred while retrieving services. " + errDesc);
            }

            var result = services.Select(x => new ServiceResult
            {
                ServiceID = x.ServiceID,
                ParentServiceID = x.ParentServiceID,
                CompanyID = x.CompanyID,
                CustomerID = x.CustomerID,
                ProvisioningTypeID = x.ProvisioningTypeID,
                ActivatedOnUtc = x.ActivatedOnUtc,
                ExpiresOnUtc = x.ExpiresOnUtc,
                DeactivatedOnUtc = x.DeactivatedOnUtc,
                ClassOfServiceID = x.ClassOfServiceID,
                Quantity = x.Quantity,
                ServiceStatusID = x.ServiceStatusID,
                OrderID = x.OrderID,
                SuspendedOnUtc = x.SuspendedOnUtc,
                ServiceDeliveryMessage = x.ServiceDeliveryMessage,
                ServiceDeliveryOnUtc = x.ServiceDeliveryOnUtc,
                ServiceDeliveryStatusID = x.ServiceStatusID,
                LoginID = x.LoginID,
                Login = x.Login,
                DeletedOnUtc = x.DeletedOnUtc,
                CreatedOnUtc = x.CreatedOnUtc,
                ModifiedOnUtc = x.ModifiedOnUtc
            });

            return result;
        }

        public IEnumerable<ServiceResult> GetServicesExpiringInDate(int classOfServiceId, int expireDaysLeft, int expireDaysRight, string overrideStatuses)
        {
            ObjectParameter errorDescParam = new ObjectParameter("errorDesc", typeof(string));
            ObjectParameter returnValueParam = new ObjectParameter("returnValue", typeof(int));

            var srvs = this._arubaDeliveryReadDAL
                .Context
                .GetServicesExpireInDate(classOfServiceId, expireDaysLeft, expireDaysRight, overrideStatuses, errorDescParam, returnValueParam)
                .ToArray();

            var returnValue = (int)returnValueParam.Value;

            if (returnValue != 1)
            {
                var errDesc = (string)errorDescParam.Value ?? "Unknown error.";
                throw new Exception(
                    "An error occurred while retrieving services. " + errDesc);
            }

            var result = srvs.Select(x => new ServiceResult
            {
                ServiceID = x.ServiceID,
                ParentServiceID = x.ParentServiceID,
                CompanyID = x.CompanyID,
                CustomerID = x.CustomerID,
                ProvisioningTypeID = x.ProvisioningTypeID,
                ActivatedOnUtc = x.ActivatedOnUtc,
                ExpiresOnUtc = x.ExpiresOnUtc,
                DeactivatedOnUtc = x.DeactivatedOnUtc,
                ClassOfServiceID = x.ClassOfServiceID,
                Quantity = x.Quantity,
                ServiceStatusID = x.ServiceStatusID,
                OrderID = x.OrderID,
                SuspendedOnUtc = x.SuspendedOnUtc,
                ServiceDeliveryMessage = x.ServiceDeliveryMessage,
                ServiceDeliveryOnUtc = x.ServiceDeliveryOnUtc,
                ServiceDeliveryStatusID = x.ServiceStatusID,
                LoginID = x.LoginID,
                Login = x.Login,
                DeletedOnUtc = x.DeletedOnUtc,
                CreatedOnUtc = x.CreatedOnUtc,
                ModifiedOnUtc = x.ModifiedOnUtc
            });

            return result;
        }

        public IEnumerable<GetSpidServiceResult> GetServicesByExpirationDays(int ClassOfServiceID, int ExpirationDays, bool IncludeSuspended)
        {
            ObjectParameter errorDescParam = new ObjectParameter("errorDesc", typeof(string));
            ObjectParameter returnValueParam = new ObjectParameter("returnValue", typeof(int));

            var srvs = this._arubaDeliveryReadDAL
                             .Context
                             .GetServicesByExpirationDate(ClassOfServiceID, ExpirationDays, IncludeSuspended, errorDescParam, returnValueParam)
                             .ToArray();

            var returnValue = (int)returnValueParam.Value;

            if (returnValue != 1)
            {
                var errDesc = (string)errorDescParam.Value ?? "Unknown error.";
                throw new Exception(
                    "An error occurred while retrieving SPID services. " + errDesc);
            }

            var result = srvs.Select(x => new GetSpidServiceResult
            {
                ServiceID = x.ServiceID,
                ParentServiceID = x.ParentServiceID,
                CompanyID = x.CompanyID,
                CustomerID = x.CustomerID,
                ProvisioningTypeID = x.ProvisioningTypeID,
                ActivatedOnUtc = x.ActivatedOnUtc,
                ExpiresOnUtc = x.ExpiresOnUtc,
                DeactivatedOnUtc = x.DeactivatedOnUtc,
                ClassOfServiceID = x.ClassOfServiceID,
                Quantity = x.Quantity,
                ServiceStatusID = x.ServiceStatusID,
                OrderID = x.OrderID,
                SuspendedOnUtc = x.SuspendedOnUtc,
                ServiceDeliveryMessage = x.ServiceDeliveryMessage,
                ServiceDeliveryOnUtc = x.ServiceDeliveryOnUtc,
                ServiceDeliveryStatusID = x.ServiceStatusID,
                LoginID = x.LoginID,
                Login = x.Login,
                DeletedOnUtc = x.DeletedOnUtc,
                CreatedOnUtc = x.CreatedOnUtc,
                ModifiedOnUtc = x.ModifiedOnUtc
            });

            return result;
        }

        private GetSpidServiceDetailResult GetSpidServiceDetailInternal(int serviceId)
        {
            GetSpidServiceDetailResult result = null;

            if (serviceId == 0) { return result; }

            var deliveryDal = new ArubaDeliveryReadDAL();
            var svrs = this._arubaDeliveryReadDAL
                .Context
                .GetSpidServiceDetail(serviceId).FirstOrDefault();

            if (svrs != null)
            {
                result = new GetSpidServiceDetailResult()
                {
                    ServiceID = svrs.ServiceID,
                    ParentServiceID = svrs.ParentServiceID,
                    CustomerID = svrs.CustomerID,
                    ActivatedOnUtc = svrs.ActivatedOnUtc,
                    ExpiresOnUtc = svrs.ExpiresOnUtc,
                    ServiceStatusID = svrs.ServiceStatusID,
                    Statusdesc = svrs.Statusdesc,
                    Login = svrs.Login,
                    LoginID = svrs.LoginID,
                    IdentificationTypeId = svrs.IdentificationTypeId,
                    Description = svrs.Description,
                    SpidID = svrs.SpidID,
                    OTPServiceTypeId = svrs.OTPServiceTypeId,
                    OTPServiceTypeDesc = svrs.OTPServiceTypeDesc,
                    Duration = svrs.Duration,
                    OTPExternatID = svrs.OTPExternatID,
                    SpidIdentityTypesDescription = svrs.SpidIdentityTypes_Descr,
                    SpidIdentityTypesId = svrs.SpidIdentityTypes_Id,
                    L3ServiceTypeId = svrs.L3ServiceTypeId,
                    L3ExternalId = svrs.l3ExternalID,
                    L3ServiceTypeDesc = svrs.L3ServiceTypeDesc,
                    DurationL3 = svrs.DurationL3,
                    EncryptedIdentityId = svrs.EncryptedIdentityId
                };
            }

            return result;
        }

        private IEnumerable<GetSpidOtpServiceResult> GetSpidOtpServicesInternal(int? serviceId, int? customerId, int? parentServiceId, bool includeDeleted = false)
        {
            ObjectParameter errorDescParam = new ObjectParameter("errorDesc", typeof(string));
            ObjectParameter returnValueParam = new ObjectParameter("returnValue", typeof(int));
            var srvs = this._arubaDeliveryFullDAL
                .Context
                .GetSpidOtpService(
                    serviceId,
                    customerId,
                    parentServiceId,
                    includeDeleted,
                    errorDescParam,
                    returnValueParam)
                .ToArray();

            var returnValue = (int)returnValueParam.Value;

            if (returnValue != 1)
            {
                var errDesc = (string)errorDescParam.Value ?? "Unknown error.";
                throw new InvalidOperationException(
                    "An error occurred while retrieving SPID OTP services. " + errDesc);
            }

            return srvs.Select(srv => new GetSpidOtpServiceResult
            {
                ActivatedOnUtc = srv.ActivatedOnUtc,
                ClassOfServiceID = srv.ClassOfServiceID,
                CompanyID = srv.CompanyID,
                CustomerID = srv.CustomerID,
                DeactivatedOnUtc = srv.DeactivatedOnUtc,
                ExpiresOnUtc = srv.ExpiresOnUtc,
                OrderID = srv.OrderID,
                ParentServiceID = srv.ParentServiceID,
                ProvisioningTypeID = srv.ProvisioningTypeID,
                Quantity = srv.Quantity,
                ServiceID = srv.ServiceID,
                ServiceStatusID = srv.ServiceStatusID,
                SuspendedOnUtc = srv.SuspendedOnUtc,
                SpidOtpCode = srv.SpidOtpCode,
                SpidOtpDescription = srv.SpidOtpDescription,
                SpidOtpDuration = srv.SpidOtpDuration,
                SpidOtpQuantity = srv.SpidOtpQuantity,
                SpidOtpServiceTypeId = srv.SpidOtpServiceTypeId,
                CredentialID = srv.CredentialID
            });
        }

        private IEnumerable<GetSpidL3ServiceResult> GetSpidL3ServicesInternal(int? serviceId, int? customerId, bool includeDeleted = false)
        {
            ObjectParameter errorDescParam = new ObjectParameter("errorDesc", typeof(string));
            ObjectParameter returnValueParam = new ObjectParameter("returnValue", typeof(int));
            var srvs = this._arubaDeliveryFullDAL
                .Context
                .GetSpidL3Service(
                    serviceId,
                    customerId,
                    includeDeleted,
                    errorDescParam,
                    returnValueParam)
                .ToArray();

            var returnValue = (int)returnValueParam.Value;

            if (returnValue != 1)
            {
                var errDesc = (string)errorDescParam.Value ?? "Unknown error.";
                throw new InvalidOperationException(
                    "An error occurred while retrieving SPID L3 services. " + errDesc);
            }

            return srvs.Select(srv => new GetSpidL3ServiceResult
            {
                ActivatedOnUtc = srv.ActivatedOnUtc,
                ClassOfServiceID = srv.ClassOfServiceID,
                CompanyID = srv.CompanyID,
                CustomerID = srv.CustomerID,
                DeactivatedOnUtc = srv.DeactivatedOnUtc,
                ExpiresOnUtc = srv.ExpiresOnUtc,
                OrderID = srv.OrderID,
                ParentServiceID = srv.ParentServiceID,
                ProvisioningTypeID = srv.ProvisioningTypeID,
                Quantity = srv.Quantity,
                ServiceID = srv.ServiceID,
                ServiceStatusID = srv.ServiceStatusID,
                SuspendedOnUtc = srv.SuspendedOnUtc,
                SpidL3Code = srv.SpidL3Code,
                SpidL3Description = srv.SpidL3Description,
                SpidL3Duration = srv.SpidL3Duration,
                SpidL3Quantity = srv.SpidL3Quantity,
                SpidL3ServiceTypeId = srv.SpidL3ServiceTypeId,
                CredentialID = srv.CredentialID
            });
        }

        public IEnumerable<string> GetSpidIdentityIdFromServiceId(int serviceId)
        {
            return _arubaDeliveryFullDAL.Context.GetSpidIdentityIdFromServiceId(serviceId);
        }

        private IEnumerable<GetSubConservationServiceResult> GetSubConservationServicesInternal(int? serviceId, int? customerId, string username, bool includeDeleted = false)
        {
            ObjectParameter errorDescParam = new ObjectParameter("errorDesc", typeof(string));
            ObjectParameter returnValueParam = new ObjectParameter("returnValue", typeof(int));
            var srvs = this._arubaDeliveryFullDAL
                .Context
                .GetSubConservationService(
                    serviceId,
                    customerId,
                    includeDeleted,
                    errorDescParam,
                    returnValueParam,
                    username)
                .ToArray();

            var returnValue = (int)returnValueParam.Value;

            if (returnValue != 1)
            {
                var errDesc = (string)errorDescParam.Value ?? "Unknown error.";
                throw new InvalidOperationException(
                    "An error occurred while retrieving SubConservation services. " + errDesc);
            }

            return srvs.Select(srv => new GetSubConservationServiceResult
            {
                ActivatedOnUtc = srv.ActivatedOnUtc,
                ClassOfServiceID = srv.ClassOfServiceID,
                CompanyID = srv.CompanyID,
                CustomerID = srv.CustomerID,
                LoginID = srv.LoginID,
                Login = srv.Login,
                DeactivatedOnUtc = srv.DeactivatedOnUtc,
                Duration = srv.Duration,
                ExpiresOnUtc = srv.ExpiresOnUtc,
                NArchives = srv.NArchives,
                NClasses = srv.NClasses,
                NGBStorage = srv.NGBStorage,
                NUsers = srv.NUsers,
                OrderID = srv.OrderID,
                ParentServiceID = srv.ParentServiceID,
                PECAddress = srv.PECAddress,
                ProvisioningTypeID = srv.ProvisioningTypeID,
                Quantity = srv.Quantity,
                ServiceID = srv.ServiceID,
                ServiceStatusID = srv.ServiceStatusID,
                SuspendedOnUtc = srv.SuspendedOnUtc,
                UserName = srv.UserName,
            });
        }

        public GetSpidCustomerDataByIdentityIdResult GetSpidCustomerDataByIdentityId(string identityID)
        {
            GetSpidCustomerDataByIdentityIdResult retUserData = null; ;

            ObjectParameter errorDescParam = new ObjectParameter("errorDesc", typeof(string));
            ObjectParameter returnValueParam = new ObjectParameter("returnValue", typeof(int));

            var uData = _arubaDeliveryReadDAL.Context.GetSpidCustomerDataByIdentityId(identityID, errorDescParam, returnValueParam).ToList();

            int retValue = (int)returnValueParam.Value;

            if (retValue != 1)
            {
                string errDesc = (string)errorDescParam.Value ?? "Unknown error.";
                throw new InvalidOperationException(String.Concat("An error occurred while retrieving SPID Identity services. ", errDesc));
            }

            if (uData.Count() > 0)
            {
                retUserData = uData.Select(x => new GetSpidCustomerDataByIdentityIdResult()
                {
                    CustomerID = x.CustomerID,
                    IdentityId = x.IdentityId,
                    Login = x.Login,
                    LoginID = x.LoginID,
                    OrderID = x.OrderID,
                    ServiceId = x.ServiceId
                }).First();
            }

            return retUserData;
        }

        public int? GetOrderToProcessIdFromServiceId(int serviceId)
        {
            // Get order's list associated at serviceId. Ordered by last ordered.
            var orderIdValue = _arubaDeliveryFullDAL.Context.GetOrderToProcessIdFromServiceId(serviceId).OrderByDescending(x => x);
            // Get First order that will be processed
            return orderIdValue.FirstOrDefault();
        }

        public IEnumerable<int?> GetOrdersToProcessIdFromServiceId(int serviceId)
        {
            // Get order's list associated at serviceId. Ordered by last ordered.
            return _arubaDeliveryFullDAL.Context.GetOrderToProcessIdFromServiceId(serviceId);
        }

        public int? GetServiceParentId(int serviceId)
        {
            var parentIdValue = _arubaDeliveryFullDAL.Context.GetServiceParentId(serviceId).FirstOrDefault();
            return parentIdValue;
        }

        public Business.DTO.Enums.ServiceStatus? GetServiceStatus(int serviceId)
        {
            var statusValue = _arubaDeliveryFullDAL.Context.GetServiceStatus(serviceId).FirstOrDefault();

            return (Business.DTO.Enums.ServiceStatus?)statusValue;
        }

        public GetServiceProvisioningStatusResult GetServiceProvisioningStatus(int orderId, int? serviceId = null)
        {
            var status = _arubaDeliveryFullDAL
                .Context
                .GetServiceProvisioningStatus(orderId, serviceId)
                .FirstOrDefault();

            if (status == null) return new GetServiceProvisioningStatusResult
            {
                OrderId = orderId,
                ServiceCount = 0,
                Processed = 0,
                NotProcessed = 0,
                Success = false
            };

            return new GetServiceProvisioningStatusResult
            {
                OrderId = orderId,
                ServiceCount = status.ServiceCount.GetValueOrDefault(0),
                Processed = status.Processed.GetValueOrDefault(0),
                NotProcessed = status.NotProcessed.GetValueOrDefault(0),
                Success = status.Success == 1
            };
        }

        public List<int> GetProcessingErrorServiceOrders(int provisioningTypeId)
        {
            var result = _arubaDeliveryReadDAL.Context.USP_GetProcessingErrorServiceOrders(provisioningTypeId).Where(pp => pp.HasValue)
                .Select(p => p.Value).ToList();

            return result;
        }

        public int GetOffice365DomainConfigurationTypeId(string domainConfigurationTypeCode)
        {
            var result = _arubaDeliveryReadDAL.Context.USP_GetOfficeConfigurationTypeID(domainConfigurationTypeCode).Where(pp => pp.HasValue)
                .Select(p => p.Value).First();

            return result;
        }

        public ServiceOrderToProcess GetAndLockServiceOrderToProcessByServiceId(int serviceId)
        {
            var result = _arubaDeliveryReadDAL.Context.GetAndLockServiceOrderToProcessByServiceID(serviceId);

            return result.Select(x => new ServiceOrderToProcess
            {
                ServiceId = x.ServiceId,
                OrderId = x.OrderId,
                ClassOfServiceId = x.ClassOfServiceID,
                ProvisioningTypeId = x.ProvisioningTypeID,
            }).FirstOrDefault();
        }

        public GetOffice365DnsConfigurationsReminderResult GetOffice365DnsConfigurationsReminder(int daysFromLastModify)
        {
            var queryResult = _arubaDeliveryReadDAL.Context.GetOffice365DnsConfigurationReminder(daysFromLastModify);

            var result = new GetOffice365DnsConfigurationsReminderResult()
            {
                Services = queryResult.Select(x => new GetOffice365DnsConfigurationReminderResult
                {
                    ServiceID = x.ServiceID,
                    ArubaAdminPartnerCenterCustomerUserId = x.ArubaAdminPartnerCenterCustomerUserId,
                    ArubaAdminUserName = x.ArubaAdminUserName,
                    ClassOfServiceId = x.ClassOfServiceId,
                    CompanyID = x.CompanyID,
                    CreatedBy = x.CreatedBy,
                    CreatedOnUtc = x.CreatedOnUtc,
                    CustomerAdminPartnerCenterCustomerUserId = x.CustomerAdminPartnerCenterCustomerUserId,
                    CustomerAdminUserName = x.CustomerAdminUserName,
                    DeactivatedOnUtc = x.DeactivatedOnUtc,
                    DomainConfigurationTypeID = x.DomainConfigurationTypeID,
                    Duration = x.Duration,
                    ExpiresOnUtc = x.ExpiresOnUtc,
                    LoginID = x.LoginID,
                    Office365OfferId = x.Office365OfferId,
                    OrderID = x.OrderID,
                    PartnerCenterCustomerId = x.PartnerCenterCustomerId,
                    PrimaryDomainName = x.PrimaryDomainName,
                    ProductCode = x.ProductCode,
                    ProvisionedBy = x.ProvisionedBy,
                    ProvisionedOnUtc = x.ProvisionedOnUtc,
                    Quantity = x.Quantity,
                    RecordTXT = x.RecordTXT,
                    RecordTXTVerified = x.RecordTXTVerified,
                    ServiceStatusID = x.ServiceStatusID,
                    SubscriptionId = x.SubscriptionId,
                    SuspendedOnUtc = x.SuspendedOnUtc,
                    TechnorailArticleId = x.TechnorailArticleId,
                    UserNameMicrosoft = x.UserNameMicrosoft
                }).ToList()
            };

            return result;
        }


        public GetConservationServicesDocFlyImportUserResult GetConservationServicesDocFlyImportUser(string userName)
        {
            var queryResult = _arubaDeliveryReadDAL.Context.GetConservationServicesDocFlyImportUserByUserName(userName);

            var result = queryResult.Select(x => new GetConservationServicesDocFlyImportUserResult
            {
                ID = x.ID,
                UserName = x.UserName,
                ExpireDate = x.ExpireDate,
                Email = x.Email,
                Enabled = x.Enabled,
                ServiceId = x.ServiceId
            }).FirstOrDefault();

            return result;
        }

        public List<GetExpiringSubConservationImportResult> GetExpiringSubConservationImport(int expireDaysLeft, int expireDaysRight)
        {
            var result = _arubaDeliveryFullDAL.Context.GetExpiringSubConservationImport(expireDaysLeft, expireDaysRight)
                .Select(x => new GetExpiringSubConservationImportResult
                {
                    IdDocFly = x.IdDocFly,
                    ServiceId = x.ServiceId,
                    Email = x.Email,
                    UserName = x.UserName,
                    ExpireDate = x.ExpireDate,
                    CompanyId = x.CompanyID,
                    CustomerId = x.CustomerID,
                    LoginId = x.LoginID
                }).ToList();

            return result;
        }

        public GetSslCertificateInstallationBulkPreviewPagedResult GetSslCertificateInstallationBulkPreviewPaged(
         GetSslCertificateInstallationBulkQuery getSslCertificateInstallationBulkQuery, string sortField, bool sortAscending,
         int currentPage, int pageSize)
        {
            var services = new List<GetSslCertificateInstallationBulkPreviewPagedResult.SslCertificateInstallService>();

            var totRecParameter = new ObjectParameter("TotRec", 0);

            var originalCommandTimeout = _arubaDeliveryFullDAL.Context.Database.CommandTimeout;

            _arubaDeliveryFullDAL.Context.Database.CommandTimeout = int.MaxValue;

            var getSslCertificateInstallationBulk_Result = _arubaDeliveryFullDAL.Context.GetSslCertificateInstallationBulk(
                getSslCertificateInstallationBulkQuery.FromProvisioningOnUtc, getSslCertificateInstallationBulkQuery.ToProvisioningOnUtc,
                (int?)getSslCertificateInstallationBulkQuery.SslCertificateInstallServiceStatus,
                (int?)getSslCertificateInstallationBulkQuery.SslCertificateInstallServiceHostingType,
                sortField, sortAscending, currentPage, pageSize, totRecParameter).ToList();

            _arubaDeliveryFullDAL.Context.Database.CommandTimeout = originalCommandTimeout;

            return new GetSslCertificateInstallationBulkPreviewPagedResult
            {
                Count = (int)totRecParameter.Value,
                SslCertificateInstallServices = getSslCertificateInstallationBulk_Result.Select(
                    sslCertificateInstallation => new GetSslCertificateInstallationBulkPreviewPagedResult.SslCertificateInstallService
                    {
                        DomainName_Install = sslCertificateInstallation.DomainName_Install,
                        SslCertificateInstallServiceHostingType = (SslCertificateInstallServiceHostingType)sslCertificateInstallation.SslCertificateInstallServiceHostingTypeID,
                        SslCertificateInstallServiceStatus = (SslCertificateInstallServiceStatus)sslCertificateInstallation.SslCertificateInstallServiceStatusID,
                        SslCertificateServiceStatus = (SslCertificateServiceStatus)sslCertificateInstallation.SslCertificateServiceStatusID,
                        ProvisioningOnUtc = sslCertificateInstallation.ProvisioningOnUtc,
                    })
                    .ToArray()
            };
        }

        public GetSslCertificateInstallationBulkResult GetSslCertificateInstallationBulk(GetSslCertificateInstallationBulkQuery getSslCertificateInstallationBulkQuery)
        {
            var installServices = new List<GetSslCertificateInstallationBulkResult.SslCertificateInstallService>();

            var getSslCertificateInstallationBulk_Result = _arubaDeliveryFullDAL.Context.GetSslCertificateInstallationBulk(
                getSslCertificateInstallationBulkQuery.FromProvisioningOnUtc, getSslCertificateInstallationBulkQuery.ToProvisioningOnUtc,
                (int?)getSslCertificateInstallationBulkQuery.SslCertificateInstallServiceStatus,
                (int?)getSslCertificateInstallationBulkQuery.SslCertificateInstallServiceHostingType,
                null, null, null, null, new ObjectParameter("TotRec", 0)).ToList();

            if (getSslCertificateInstallationBulk_Result.Count > 0)
            {
                var company_IDs = getSslCertificateInstallationBulk_Result
                    .Select(s => s.CompanyID).Distinct().ToArray();

                var company_Codes = new Dictionary<int, string>();
                foreach (var company_ID in company_IDs)
                {
                    company_Codes.Add(company_ID, cust_ReadModelInterface.GetCompanyCodeById(company_ID));
                }

                foreach (var getSslCertificateInstallationBulk_ResultItem in getSslCertificateInstallationBulk_Result)
                {
                    installServices.Add(new GetSslCertificateInstallationBulkResult.SslCertificateInstallService
                    {
                        CustomerCode = getSslCertificateInstallationBulk_ResultItem.CustomerID.ToString(),
                        CompanyCode = company_Codes[getSslCertificateInstallationBulk_ResultItem.CompanyID],

                        ServiceID = getSslCertificateInstallationBulk_ResultItem.ServiceID,
                        DomainName = getSslCertificateInstallationBulk_ResultItem.DomainName,
                        SslCertificateServiceStatus = (SslCertificateServiceStatus)getSslCertificateInstallationBulk_ResultItem.SslCertificateServiceStatusID,
                        DomainName_Install = getSslCertificateInstallationBulk_ResultItem.DomainName_Install,
                        SslCertificateInstallServiceStatus = (SslCertificateInstallServiceStatus)getSslCertificateInstallationBulk_ResultItem.SslCertificateInstallServiceStatusID,
                        SslCertificateInstallServiceHostingType = (SslCertificateInstallServiceHostingType)getSslCertificateInstallationBulk_ResultItem.SslCertificateInstallServiceHostingTypeID
                    });
                }
            }

            return new GetSslCertificateInstallationBulkResult
            {
                SslCertificateInstallServices = installServices.ToArray(),
            };
        }

        public List<SslCertificateInstallData> GetSslIntallErrors(DateTime? dateFrom, DateTime? dateTo, string domain)
        {
            _arubaDeliveryFullDAL.Context.Database.CommandTimeout = 180; // increase query timeout, because this query can be slow
            var result = _arubaDeliveryFullDAL.Context.GetSslCertificateInstallErrors(dateFrom, dateTo, domain)
                .Select(x => new SslCertificateInstallData
                {
                    ServiceID = x.ServiceID,
                    DomainName = x.DomainName,
                    SslCertificateInstallServiceStatusID = x.SslCertificateInstallServiceStatusID,
                    SslCertificateInstallServiceHostingTypeID = x.SslCertificateInstallServiceHostingTypeID,
                    HostyngType = x.HostingType,
                    ProvisioningOnUtc = x.ProvisioningOnUtc,
                    ParentServiceID = x.ParentServiceID,
                    DomainInstall = x.DomainInstall,
                    Certificate_SerialNumber = x.Certificate_SerialNumber
                }).ToList();
            return result;
        }

        public List<SpidIdentificationTypeStatisticsResult> GetSpidIdentityTypeStatistics(DateTime? startDate, DateTime? endDate)
        {
            List<SpidIdentificationTypeStatisticsResult> result = new List<SpidIdentificationTypeStatisticsResult>();

            //imposto a mano perchè alcuni mesi vanno in timeout a causa delle performances del db
            ((IObjectContextAdapter)_arubaDeliveryReadDAL.Context).ObjectContext.CommandTimeout = 0; // Aspetta fin quando termina la usp
            var retVal = _arubaDeliveryReadDAL.Context.USP_SPID_GetIdentificationTypeStatistics(startDate, endDate).ToList();

            if (retVal.Any())
            {
                retVal.ToList().ForEach(r =>
                {
                    var item = new SpidIdentificationTypeStatisticsResult
                    {
                        Count = r.Count,
                        CreationDate = r.CreationDate,
                        Description = r.Description,
                        IdentificationTypeId = r.IdentificationTypeId,
                        IdentityServiceTypeId = r.IdentityServiceTypeId,
                        IDTipoUtenteAnagrafica = r.IDTipoUtenteAnagrafica

                    };

                    result.Add(item);
                });
            }

            return result;
        }

        public List<SpidSubAccountResult> GetSpidSubAccount(int serviceId)
        {
            var retVal = _arubaDeliveryReadDAL.Context.GetSpidSubAccount(serviceId).ToList();
            var result = new List<SpidSubAccountResult>();

            if (retVal.Any())
            {
                retVal.ForEach(r =>
                {
                    var item = new SpidSubAccountResult
                    {
                        Nome = r.Nome,
                        ServiceId = r.ServiceId,
                        ParentIdentityId = r.ParentIdentityId
                    };

                    result.Add(item);
                });
            }

            return result;
        }



        public List<string> GetCertificatesPolicies()
        {
            return _arubaDeliveryReadDAL.Context.SslCertificateServices
                .Select(ssl => ssl.Certificate_Policy ?? string.Empty)
                .OrderByDescending(ssl => ssl)
                .Distinct()
                .ToList();
        }

        public FiberService GetFiberService(int serviceId)
        {
            return _arubaDeliveryFullDAL.Context.GetFiberService(serviceId)
                .Select(service => new FiberService()
                {
                    ServiceID = service.ServiceID,
                    CompanyID = service.CompanyID,
                    CustomerID = service.CustomerID,
                    ProvisioningTypeID = service.ProvisioningTypeID,
                    ActivationRequestedOnUtc = service.ActivationRequestedOnUtc,
                    ActivationOrderConfirmedOnUtc = service.ActivationOrderConfirmedOnUtc,
                    ActivatedOnUtc = service.ActivatedOnUtc,
                    ExpiresOnUtc = service.ExpiresOnUtc,
                    DeactivationRequestedOnUtc = service.DeactivationRequestedOnUtc,
                    DeactivatedOnUtc = service.DeactivatedOnUtc,
                    ClassOfServiceID = service.ClassOfServiceID,
                    ClassOfServiceName = service.ClassOfServiceName,
                    PriceListCode = service.PriceListCode,
                    Quantity = service.Quantity,
                    InternalStatus = (ServiceStatuses)service.ServiceStatusID,
                    OrderID = service.OrderID,
                    CreatedOnUtc = service.CreatedOnUtc,
                    SuspendedOnUtc = service.SuspendedOnUtc,
                    Provider = (FiberServiceProvider)service.ProviderId,
                    ProviderCode = service.ProviderCode,
                    Technology = (FiberServiceTechnology)service.TechnologyId,
                    TechnologyCode = service.TechnologyCode,
                    ConnectionType = (FiberServiceConnectionType)service.ConnectionTypeId,
                    ConnectionTypeCode = service.ConnectionTypeCode,
                    ConnectionTypeVariant = (FiberServiceConnectionTypeVariant?)service.ConnectionTypeVariantId,
                    ConnectionTypeVariantCode = service.ConnectionTypeVariantCode,
                    FiberServiceTypeId = service.FiberServiceTypeId,
                    FiberServiceType = (FiberServiceType)service.FiberServiceTypeId,
                    FiberServiceTypeCode = service.FiberServiceTypeCode,
                    FiberServiceTypeDescription = service.FiberServiceTypeDescription,
                    IsMise = service.IsMise,
                    ConnectivityStatus = (ConnectivityServiceStatus)service.ConnectivityServiceStatusId,
                    Duration = service.Duration,
                    ActivationType = (FiberServiceActivationType)service.FiberServiceActivationTypeId,
                    ContactFirstName = service.ContactFirstName,
                    ContactLastName = service.ContactLastName,
                    ContactPhoneNumber = ParsePhoneNumber(service.ContactPhoneNumber),
                    ContactPhoneCountryCode = service.ContactPhoneCountryCode,
                    ActivationBuildingId = service.ActivationBuildingId,
                    ActivationEgonAddressNumberId = service.ActivationEgonAddressNumberId,
                    ActivationCity = service.ActivationCity,
                    ActivationAddress = service.ActivationAddress,
                    ActivationAddressNumber = service.ActivationAddressNumber,
                    ActivationZipCode = service.ActivationZipCode,
                    ActivationIstatCode = service.ActivationIstatCode,
                    ActivationProvinceCode = service.ActivationProvinceCode,
                    ActivationAppointmentDate = service.ActivationAppointmentDate,
                    ActivationAppointmentStatus = (FiberServiceActivationAppointmentStatus)service.FiberServiceActivationAppointmentStatusId,
                    MigrationCode = service.MigrationCode,
                    CosCode = service.CosCode,
                    AutoRenewFrequency = service.AutoRenewFrequency,
                    LoginID = service.LoginID.Value,
                    Login = service.Login,
                    OFResourceId = service.OFResourceId,
                    OFServiceId = service.OFServiceId,
                    FWe2eId = service.FWe2eId,
                    OFRouterId = service.OFRouterId,
                    OFProfile = service.OFProfile,
                    RadiusProfile = service.RadiusProfile,
                    ProfileId = service.ProfileId,
                    Pop = service.Pop,
                    Kit = service.Kit,
                    Uvlan = service.Uvlan,
                    Svlan = service.Svlan,
                    Cvlan = service.Cvlan,
                    RadiusUserId = service.RadiusUserId,
                    SupportTypeCode = service.SupportTypeCode,
                    SupportOFServiceName = service.SupportOFServiceName,
                    RouterTypeCode = service.RouterTypeCode,
                    RouterOFDeviceType = service.RouterOFDeviceType,
                    ActivationBillingTypeCode = service.ActivationBillingTypeCode,
                    ActivationMainProductCode = service.ActivationMainProductCode,
                    ActivationExtraProductCode = service.ActivationExtraProductCode,
                    RouterDeliveryStatus = service.RouterDeliveryStatusId != null ? (FiberServiceAdditionalDeliveryStatus?)service.RouterDeliveryStatusId : null,
                    SupportDeliveryStatus = service.SupportDeliveryStatusId != null ? (FiberServiceAdditionalDeliveryStatus?)service.SupportDeliveryStatusId : null,
                    CustomInstallationDeliveryStatus = service.CustomInstallationDeliveryStatusId != null ? (FiberServiceAdditionalDeliveryStatus?)service.CustomInstallationDeliveryStatusId : null,
                    RouterDeliveryResultId = service.RouterDeliveryResultId,
                    SupportDeliveryResultId = service.SupportDeliveryResultId,
                    CustomInstallationDeliveryResultId = service.CustomInstallationDeliveryResultId,
                    CustomInstallationOrderId = service.CustomInstallationOrderId,
                    PostDeliveryCheckOnUtc = service.PostDeliveryCheckOnUtc,
                    IsPostDeliveryCheckPerformed = service.IsPostDeliveryCheckPerformed ?? false,
                    FirstOrderId = service.FirstOrderId,
                    FirstOrderDate = service.FirstOrderDate,
                    LastOrderId = service.LastOrderId,
                    OrderVatRateCode = service.OrderVatRateCode,
                    IsAutoSuspensionEnabled = service.IsAutoSuspensionEnabled,
                    IsAutoDeactivationEnabled = service.IsAutoDeactivationEnabled,
                    AutoDeactivationRequested = service.AutoDeactivationRequested,
                    AutoSuspensionRequested = service.AutoSuspensionRequested,
                    IsDeactivationPending = service.IsDeactivationPending,
                    PendingRenewOrderId = service.PendingRenewOrderId,
                    ActivationWorkOrderId = service.ActivationWorkOrderId,
                    FirstOrderAdditionalInfoId = service.FirstOrderAdditionalInfoId,
                    ServiceCustomerDocumentId = service.ServiceCustomerDocumentId,
                    MigratedOutOnUtc = service.MigratedOutOnUtc,
                    ActivatingMigrationId = service.ActivatingMigrationId,
                    DeactivatingMigrationId = service.DeactivatingMigrationId,
                    AreaCode = service.AreaCode,
                    StaticIpv4AdditionalServiceId = service.StaticIpv4AdditionalServiceId,
                    StaticIpv4ServiceStatus = service.StaticIpv4ServiceStatusId.HasValue ? (ServiceStatuses)service.StaticIpv4ServiceStatusId.Value : ServiceStatuses.NotActive,
                    StaticIpv6AdditionalServiceId = service.StaticIpv6AdditionalServiceId,
                    StaticIpv6ServiceStatus = service.StaticIpv6ServiceStatusId.HasValue ? (ServiceStatuses)service.StaticIpv6ServiceStatusId.Value : ServiceStatuses.NotActive,
                    VoiceAdditionalServiceId = service.VoiceAdditionalServiceId,
                    EnableStopGo = service.EnableStopGo,
                    VoiceServiceActivationType = service.FiberServiceVoiceActivationTypeId != null ? (FiberServiceVoiceActivationType?)service.FiberServiceVoiceActivationTypeId : null,
                    VoiceServiceStatus = service.VoiceServiceStatusId.HasValue ? (ServiceStatuses)service.VoiceServiceStatusId.Value : ServiceStatuses.NotActive,
                    VoiceIncluded = service.VoiceIncluded,
                    IsStaticIpv4Included = service.IsStaticIpv4Included,
                    VoiceProvisioningStatus = (FiberServiceVoiceProvisioningStatus?)service.VoiceProvisioningStatusId,
                    FiberServiceOrderCustomerTypeId = (FiberServiceOrderCustomerType)service.FiberServiceOrderCustomerTypeId,
                    ContractRenewDate = service.ContractRenewDate,
                    SuspensionReason = (FiberServiceSuspensionReason?)service.SuspensionReasonId,
                    DeactivationReason = (FiberServiceDeactivationReason?)service.DeactivationReasonId
                }).FirstOrDefault();
        }

        private PhoneNumber ParsePhoneNumber(string number)
        {
            if (string.IsNullOrEmpty(number)) return null;

            var result = new PhoneNumber();

            ObjectResult<string> phonePrefixes = _arubaCommSysFullDAL.Context.GetPhonePrefixes();

            string prefix = phonePrefixes.FirstOrDefault(phonePrefix => number.StartsWith(phonePrefix));
            if (prefix != null)
            {
                result.Number = number.Remove(0, prefix.Length);
                result.Prefix = prefix;
            }
            else
            {
                result.Number = number;
            }

            return result;
        }

        public List<FiberToAutoRenew> GetFiberToAutoRenew(int dayBeforeExpire)
        {
            return _arubaDeliveryFullDAL.Context.GetFiberServicesToAutoRenew(dayBeforeExpire)
                .Select(s => new FiberToAutoRenew()
                {
                    ExpireDate = s.ExpireDate.Value,
                    FrequencyDuration = s.AutoRenewFrequencyDuration,
                    ServiceId = s.ServiceId,
                    PendingRenewOrderId = s.PendingRenewOrderId,
                    CustomerId = s.CustomerID,
                    Login = s.Login,
                    LoginId = s.LoginID
                })
                .ToList();
        }

        public List<FiberServiceBasicInfo> GetFiberServices(string ofResourceId = null, string ofServiceId = null,
            string login = null, string contactLastName = null, string orderCodeOlo = null, int? serviceCustomerDocumentId = null,
            string connectivityStatusIds = null, string internalStatusIds = null, string activationTypeIds = null, string serviceIds = null,
            string pop = null, string svlan = null, string providerCode = null, string connectionTypeCode = null,
            DateTime? ActivationDateFrom = null, DateTime? ActivationDateTo = null, DateTime? ActivationRequestDateFrom = null,
            DateTime? ActivationRequestDateTo = null, DateTime? DACDateFrom = null, DateTime? DACDateTo = null, bool? IPV4Static = null,
            bool? hasVoiceService = null, int? voiceStatusId = null, string voiceClientId = null, string voiceNumberPortability = null, string voicePhoneNumber = null,
            int? fiberServiceOrderCustomerType = null, int? activationProblemType = null, string fwE2eId = null)
        {
            return _arubaDeliveryReadDAL.Context.GetFiberServices(ofResourceId, ofServiceId, login, contactLastName, orderCodeOlo, serviceCustomerDocumentId, connectivityStatusIds, internalStatusIds, activationTypeIds, serviceIds, pop, svlan, providerCode, connectionTypeCode, ActivationDateFrom, ActivationDateTo, ActivationRequestDateFrom, ActivationRequestDateTo, DACDateFrom, DACDateTo, IPV4Static, hasVoiceService, voiceStatusId, voiceClientId, voiceNumberPortability, voicePhoneNumber, fiberServiceOrderCustomerType, activationProblemType, fwE2eId).Select(service => new FiberServiceBasicInfo
            {
                ServiceId = service.ServiceId,
                ContactFirstName = service.ContactFirstName,
                ContactLastName = service.ContactLastName,
                Login = service.Login,
                ActivatedOnUtc = service.ActivatedOnUtc,
                AreaCode = service.AreaCode,
                RouterTypeCode = service.RouterTypeCode,
                FiberServiceType = (FiberServiceType)service.FiberServiceTypeId,
                ConnectivityStatus = (ConnectivityServiceStatus)service.ConnectivityServiceStatusId,
                InternalStatus = (ServiceStatuses)service.InternalStatusId,
                ActivationType = (FiberServiceActivationType)service.ActivationTypeId,
                CosCode = service.CosCode,
                ActivationAppointmentDate = service.ActivationAppointmentDate,
                ActivationRequestedOnUtc = service.ActivationRequestedOnUtc,
                HasStaticIPV4 = service.StaticIpv4AdditionalServiceId.HasValue,
                VoiceStatus = service.VoiceStatusId.HasValue ? (ServiceStatuses?)service.VoiceStatusId.Value : null,
                DeactivatedOnUtc = service.DeactivatedOnUtc,
                Provider = (FiberServiceProvider)service.ProviderId,
                ConnectionType = (FiberServiceConnectionType)service.ConnectionTypeId,
                FiberServiceVoiceActivationType = service.FiberServiceVoiceActivationTypeId == null ? FiberServiceVoiceActivationType.Undefined : (FiberServiceVoiceActivationType)service.FiberServiceVoiceActivationTypeId,
                RadiusProfileCode = service.RadiusProfileCode,
                MaxDownloadMbps = service.MaxDownloadMbps,
                MaxUploadMbps = service.MaxUploadMbps,
                MiseVoucherCode = service.MiseVoucherCode,
                MiseVoucherRequestDate = service.MiseVoucherRequestDate,
                ActivationProvinceCode = service.ActivationProvinceCode,
                OFResourceId = service.OFResourceId,
                Pop = service.Pop,
                Kit = service.Kit,
                Svlan = service.Svlan,
                ActivationWorkOrderCodeOLO = service.ActivationWorkOrderCodeOLO,
                FiberServiceOrderCustomerType = (FiberServiceOrderCustomerType)service.FiberServiceOrderCustomerTypeId,
                FWe2eId = service.FWe2eId,
                FiberServiceDeactivationReason = (FiberServiceDeactivationReason?)service.DeactivationReasonId
            }).ToList();
        }

        public FiberServiceWorkOrderResult GetFiberServiceWorkOrders(int? serviceId = null, DTO.Enums.FiberServiceWorkOrderType? workOrderType = null, string orderCodeOLO = null, int? orderId = null,
            string sortBy = null, string sortMode = null, int? currentPage = null, int? pageSize = null)
        {
            var result = new FiberServiceWorkOrderResult();

            var totalRecord = new ObjectParameter("TotalRecord", typeof(int));
            var workOrders = _arubaDeliveryReadDAL.Context.GetFiberServiceWorkOrders(serviceId, (int?)workOrderType, orderCodeOLO, orderId, sortBy, sortMode, currentPage, pageSize, totalRecord);

            result.WorkOrders = workOrders.Select(workOrder => new FiberServiceWorkOrder
            {
                WorkOrderId = workOrder.FiberServiceWorkOrderId.Value,
                Type = (FiberServiceWorkOrderType)workOrder.FiberServiceWorkOrderTypeId.Value,
                ServiceId = workOrder.FiberServiceId,
                Status = (FiberServiceWorkOrderStatus)workOrder.FiberServiceWorkOrderStatusId.Value,
                OrderCodeOLO = workOrder.OrderCodeOLO,
                OrderCodeWHS = workOrder.OrderCodeWHS,
                OrderId = workOrder.OrderId,
                StartDateUtc = workOrder.StartDateUtc.Value,
                UpdateDateUtc = workOrder.UpdateDateUtc.Value,
                EndDateUtc = workOrder.EndDateUtc,
                IsClosed = workOrder.EndDateUtc.HasValue,
                CompletionDateUtc = workOrder.CompletionDateUtc,
                IsAcsProcessed = workOrder.IsAcsProcessed,
                IsRadiusProcessed = workOrder.IsRadiusProcessed,
                IsFinalized = workOrder.IsFinalized.Value,
                OFServiceId = workOrder.OFServiceId,
                IsServiceOrderProcessingCompleted = workOrder.IsServiceOrderProcessingCompleted
            }).ToList();

            result.CurrentPage = currentPage;
            result.TotalRecord = (int)totalRecord.Value;

            return result;
        }

        public List<FiberServiceWorkOrder> GetFiberServiceWorkOrders(int? serviceId, DTO.Enums.FiberServiceWorkOrderType? workOrderType, string orderCodeOLO, int? orderId)
            => GetFiberServiceWorkOrders(serviceId, workOrderType, orderCodeOLO, orderId, null, null, null, null).WorkOrders;

        public FiberServiceWorkOrder GetFiberServiceActiveWorkOrder(int serviceId, DTO.Enums.FiberServiceWorkOrderType workOrderType)
        {
            FiberServiceWorkOrder workOrder = null;

            List<FiberServiceWorkOrder> workOrders = GetFiberServiceWorkOrders(serviceId, workOrderType, null, null);

            if (workOrders.Any())
            {
                IEnumerable<FiberServiceWorkOrder> activeWorkOrders = workOrders.Where(wo => !wo.IsClosed);

                if (!activeWorkOrders.Any())
                {
                    workOrder = workOrders
                        .OrderByDescending(wo => wo.EndDateUtc.Value)
                        .First();
                }
                else
                {
                    if (activeWorkOrders.Count() > 1)
                    {
                        throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_FIBERSERVICE_WORKORDERS_WORKORDERAMBIGOUS);
                    }

                    workOrder = activeWorkOrders.Single();
                }
            }

            return workOrder;
        }

        public FiberServiceOperationResult GetFiberServiceOperations(int? serviceId = null, int? workOrderId = null, DTO.Enums.FiberServiceEventType? eventType = null, string orderCodeOLO = null,
            string sortBy = null, string sortMode = null, int? currentPage = null, int? pageSize = null)
        {
            var result = new FiberServiceOperationResult();

            var totalRecord = new ObjectParameter("TotalRecord", typeof(int));
            var operations = _arubaDeliveryReadDAL.Context.GetFiberServiceOperations(serviceId, workOrderId, (int?)eventType, orderCodeOLO, sortBy, sortMode, currentPage, pageSize, totalRecord);

            result.Operations = operations.Select(operation => new FiberServiceOperation
            {
                OperationId = operation.FiberServiceOperationId.Value,
                Name = operation.OperationName,
                Source = operation.OperationSource,
                IsExternalSource = operation.IsExternalOperationSource.Value,
                WorkOrderId = operation.FiberServiceWorkOrderId.Value,
                ServiceId = operation.ServiceId,
                EventType = (FiberServiceEventType)operation.FiberServiceEventTypeId.Value,
                WorkOrderType = (FiberServiceWorkOrderType)operation.FiberServiceWorkOrderTypeId.Value,
                OrderCodeOLO = operation.OrderCodeOLO,
                RequestDateUtc = operation.RequestDateUtc.Value,
                RequestNotificationId = operation.RequestNotificationId,
                RequestNotificationDateUtc = operation.RequestNotificationDateUtc,
                RequestSuccess = operation.RequestSuccess.Value,
                RequestReasonCode = operation.RequestReasonCode,
                RequestReasonMessage = operation.RequestReasonMessage,
                ResponseSuccess = operation.ResponseSuccess.Value,
                ResponseReasonCode = operation.ResponseReasonCode,
                ResponseReasonMessage = operation.ResponseReasonMessage,
                ProcessingSuccess = operation.ProcessingSuccess.Value,
                ProcessingManualExecution = operation.ProcessingManualExecution.Value,
                ProcessingAttempt = operation.ProcessingAttempt.Value,
                ProcessingSessionId = operation.ProcessingSessionId,
                ProcessingMessageId = operation.ProcessingMessageId
            }).ToList();

            result.CurrentPage = currentPage;
            result.TotalRecord = (int)totalRecord.Value;

            return result;
        }

        public List<FiberServiceOperation> GetFiberServiceOperations(int? serviceId, int? workOrderId, DTO.Enums.FiberServiceEventType? eventType, string orderCodeOLO)
            => GetFiberServiceOperations(serviceId, workOrderId, eventType, orderCodeOLO, null, null, null, null).Operations;

        public FiberServiceOperation GetFiberServiceOperation(int operationId)
        {
            return _arubaDeliveryReadDAL.Context.GetFiberServiceOperation(operationId).Select(operation => new FiberServiceOperation
            {
                OperationId = operation.FiberServiceOperationId,
                Name = operation.OperationName,
                Source = operation.OperationSource,
                IsExternalSource = operation.IsExternalOperationSource,
                WorkOrderId = operation.FiberServiceWorkOrderId,
                ServiceId = operation.ServiceId,
                EventType = (FiberServiceEventType)operation.FiberServiceEventTypeId,
                WorkOrderType = (FiberServiceWorkOrderType)operation.FiberServiceWorkOrderTypeId,
                OrderCodeOLO = operation.OrderCodeOLO,
                RequestDateUtc = operation.RequestDateUtc,
                RequestNotificationId = operation.RequestNotificationId,
                RequestNotificationDateUtc = operation.RequestNotificationDateUtc,
                RequestSuccess = operation.RequestSuccess,
                RequestReasonCode = operation.RequestReasonCode,
                RequestReasonMessage = operation.RequestReasonMessage,
                ResponseSuccess = operation.ResponseSuccess,
                ResponseReasonCode = operation.ResponseReasonCode,
                ResponseReasonMessage = operation.ResponseReasonMessage,
                ProcessingSuccess = operation.ProcessingSuccess,
                ProcessingManualExecution = operation.ProcessingManualExecution,
                ProcessingAttempt = operation.ProcessingAttempt,
                ProcessingSessionId = operation.ProcessingSessionId,
                ProcessingMessageId = operation.ProcessingMessageId
            }).SingleOrDefault();
        }

        public FiberServiceOperationPayloads GetFiberServiceOperationPayloads(int operationId)
        {
            return _arubaDeliveryReadDAL.Context.GetFiberServiceOperationPayloads(operationId).Select(operation => new FiberServiceOperationPayloads
            {
                ProcessingDetails = operation.ProcessingDetails,
                ProcessingSuccess = operation.ProcessingSuccess,
                RequestContent = operation.RequestContent,
                RequestPayload = operation.RequestPayload,
                RequestSuccess = operation.RequestSuccess,
                ResponseContent = operation.ResponseContent,
                ResponsePayload = operation.ResponsePayload,
                ResponseSuccess = operation.ResponseSuccess
            }).SingleOrDefault();
        }

        public DeliveryService GetDeliveryService(int serviceId)
        {
           
            return _arubaDeliveryReadDAL.Context.GetServiceByID(serviceId).Select(service => new DeliveryService
            {
                ServiceId = service.ServiceID,
                ActivatedOnUtc = service.ActivatedOnUtc,
                ClassOfServiceId = service.ClassOfServiceID,
                CompanyId = service.CompanyID,
                CustomerId = service.CustomerID,
                DeactivatedOnUtc = service.DeactivatedOnUtc,
                ExpiresOnUtc = service.ExpiresOnUtc,
                OrderId = service.OrderID,
                ParentServiceId = service.ParentServiceID,
                ProvisioningTypeId = service.ProvisioningTypeID,
                Quantity = service.Quantity,
                ServiceStatusId = service.ServiceStatusID
            }).SingleOrDefault();
        }

        public FiberServiceCvlan GetAndLockFiberServiceCvlan(string pop)
        {
            FiberServiceCvlan result = null;

            Func<GetAndLockFiberServiceCvlan_Result, FiberServiceCvlan> mapper = dbResult => new FiberServiceCvlan
            {
                Pop = pop,
                Kit = dbResult.Kit,
                Svlan = dbResult.Svlan.Value,
                Cvlan = dbResult.Cvlan.Value,
                CvlanAvailable = dbResult.CvlanAvailable.Value,
                CvlanPercantageUsage = dbResult.CvlanPercantageUsage.Value,
                CvlanTotal = dbResult.CvlanTotal.Value
            };

            try
            {
                result = _arubaDeliveryFullDAL.Context.GetAndLockFiberServiceCvlan(pop).Select(mapper).Single();
            }
            catch (EntityCommandExecutionException ex) when ((ex.InnerException as SqlException).ContainsMessageCode())
            {
                throw new WorkflowOperationException(((SqlException)ex.InnerException).GetMessageCode(MessageCodesConnectivity.SqlMessageCodes));
            }

            return result;
        }

        public FiberServiceCvlanAvailabilityStats GetFiberServiceCvlanAvailabilityStats(string pop)
        {
            FiberServiceCvlanAvailabilityStats result = null;

            Func<GetFiberServiceCvlanAvailabilityStats_Result, FiberServiceCvlanAvailabilityStats> mapper = dbResult => new FiberServiceCvlanAvailabilityStats
            {
                Available = dbResult.Available.Value,
                PercantageUsage = dbResult.PercantageUsage.Value,
                Total = dbResult.Total.Value
            };

            try
            {
                result = _arubaDeliveryFullDAL.Context.GetFiberServiceCvlanAvailabilityStats(pop).Select(mapper).Single();
            }
            catch (EntityCommandExecutionException ex) when ((ex.InnerException as SqlException).ContainsMessageCode())
            {
                throw new WorkflowOperationException(((SqlException)ex.InnerException).GetMessageCode(MessageCodesConnectivity.SqlMessageCodes));
            }

            return result;
        }

        public List<FiberServicePendingRadiusProvisioning> GetFiberServicePendingRadiusProvisionings()
        {
            return _arubaDeliveryReadDAL.Context.GetFiberServicePendingRadiusProvisionings().Select(data => new FiberServicePendingRadiusProvisioning
            {
                OFResourceId = data.OFResourceId,
                OFServiceId = data.OFServiceId,
                OrderId = data.OrderId,
                ServiceId = data.ServiceId,
                WorkOrderCodeOLO = data.OrderCodeOLO,
                WorkOrderId = data.FiberServiceWorkOrderId,
                WorkOrderStatus = (FiberServiceWorkOrderStatus)data.FiberServiceWorkOrderStatusId,
                WorkOrderType = (FiberServiceWorkOrderType)data.FiberServiceWorkOrderTypeId
            }).ToList();
        }

        public List<FiberServicePendingAcsProvisioning> GetFiberServicePendingAcsProvisionings()
        {
            return _arubaDeliveryReadDAL.Context.GetFiberServicePendingAcsProvisionings().Select(data => new FiberServicePendingAcsProvisioning
            {
                OFResourceId = data.OFResourceId,
                OFServiceId = data.OFServiceId,
                OrderId = data.OrderId,
                ServiceId = data.ServiceId,
                WorkOrderCodeOLO = data.OrderCodeOLO,
                WorkOrderId = data.FiberServiceWorkOrderId,
                WorkOrderStatus = (FiberServiceWorkOrderStatus)data.FiberServiceWorkOrderStatusId
            }).ToList();
        }

        public List<FiberServicePendingProvisioningFinalization> GetFiberServicePendingProvisioningFinalizations()
        {
            return _arubaDeliveryReadDAL.Context.GetFiberServicePendingProvisioningFinalizations().Select(data => new FiberServicePendingProvisioningFinalization
            {
                OFResourceId = data.OFResourceId,
                OrderId = data.OrderId,
                ServiceId = data.ServiceId,
                WorkOrderCodeOLO = data.OrderCodeOLO,
                WorkOrderId = data.FiberServiceWorkOrderId,
                IsMiseProcessFinalized = data.IsMiseProcessFinalized
            }).ToList();
        }

        public List<FiberServicePendingPostDeliveryCheck> GetFiberServicePendingPostDeliveryChecks()
        {
            return _arubaDeliveryReadDAL.Context.GetFiberServicePendingPostDeliveryChecks().Select(data => new FiberServicePendingPostDeliveryCheck
            {
                OFResourceId = data.OFResourceId,
                ServiceId = data.ServiceId
            }).ToList();
        }

        public List<FiberServicePendingDismission> GetFiberServicePendingDismissions()
        {
            return _arubaDeliveryReadDAL.Context.GetFiberServicePendingDismissions().Select(data => new FiberServicePendingDismission
            {
                OFResourceId = data.OFResourceId,
                ServiceId = data.ServiceId,
                IsAutoDeactivationRequested = data.AutoDeactivationRequested,
                IsAutoSuspensionRequested = data.AutoSuspensionRequested,
                IsDeactivationPending = data.IsDeactivationPending
            }).ToList();
        }

        public List<FiberServicePendingMiseFinalization> GetFiberServicePendingMiseFinalizations(string documentUploadReminderCode, string paymentReminderCode)
        {
            return _arubaDeliveryReadDAL.Context.GetFiberServicePendingMiseFinalizations(documentUploadReminderCode, paymentReminderCode).Select(data => new FiberServicePendingMiseFinalization
            {
                ServiceId = data.ServiceId,
                OrderId = data.OrderID.Value,
                CustomerDocumentId = data.ServiceCustomerDocumentId,
                DocumentStatus = (CustomerDocumentValidationStatus)data.ServiceCustomerDocumentStatusId,
                MiseStatus = data.ServiceCustomerDocumentMISEStatusId.HasValue ? (CustomerDocumentMISEStatus?)data.ServiceCustomerDocumentMISEStatusId : null,
                IsDocumentActive = data.ServiceCustomerDocumentActive ?? false,
                DocumentUploadReminderLastSentOnUtc = data.DocumentUploadReminderLastSentOnUtc,
                DocumentUploadReminderLastIterationId = data.DocumentUploadReminderLastIterationId,
                PaymentReminderLastSentOnUtc = data.PaymentReminderLastSentOnUtc,
                PaymentReminderLastIterationId = data.PaymentReminderLastIterationId
            }).ToList();
        }

        public FiberServiceWorkOrder GetFiberServiceWorkOrder(int workOrderId)
        {
            return _arubaDeliveryReadDAL.Context.GetFiberServiceWorkOrder(workOrderId).Select(workOrder => new FiberServiceWorkOrder
            {
                CompletionDateUtc = workOrder.CompletionDateUtc,
                EndDateUtc = workOrder.EndDateUtc,
                IsAcsProcessed = workOrder.IsAcsProcessed,
                IsClosed = workOrder.EndDateUtc.HasValue,
                IsFinalized = workOrder.IsFinalized,
                IsRadiusProcessed = workOrder.IsRadiusProcessed,
                IsServiceOrderProcessingCompleted = workOrder.IsServiceOrderProcessingCompleted,
                OFServiceId = workOrder.OFServiceId,
                OrderCodeOLO = workOrder.OrderCodeOLO,
                OrderCodeWHS = workOrder.OrderCodeWHS,
                OrderId = workOrder.OrderId,
                ServiceId = workOrder.FiberServiceId,
                StartDateUtc = workOrder.StartDateUtc,
                Status = (FiberServiceWorkOrderStatus)workOrder.FiberServiceWorkOrderStatusId,
                Type = (FiberServiceWorkOrderType)workOrder.FiberServiceWorkOrderTypeId,
                UpdateDateUtc = workOrder.UpdateDateUtc,
                WorkOrderId = workOrder.FiberServiceWorkOrderId
            }).SingleOrDefault();
        }

        public int GetNextSequenceValue(string sequenceName)
        {
            var value = new ObjectParameter("NextSequenceValue", typeof(int));
            _arubaDeliveryReadDAL.Context.GetNextSequenceValue(sequenceName, value);

            return (int)value.Value;
        }

        public List<ServiceExpiryConfigurationRecipient> GetServiceExpiryNotificationRecipients(string productCode, string channelType)
        {
            ObjectParameter errorDescParam = new ObjectParameter("errorDesc", typeof(string));
            ObjectParameter returnValueParam = new ObjectParameter("returnValue", typeof(int));

            var recipients = this._arubaDeliveryFullDAL
                .Context
                .USP_GetServiceExpiryNotificationRecipients(channelType, productCode, errorDescParam, returnValueParam)
                .ToArray();

            var returnValue = (int)returnValueParam.Value;

            if (returnValue != 1)
            {
                var errDesc = (string)errorDescParam.Value ?? "Unknown error.";
                throw new Exception(
                    "An error occurred while retrieving service expiry configuration recipients " + errDesc);
            }

            List<ServiceExpiryConfigurationRecipient> result;

            try
            {
                result = recipients.Select(x => new ServiceExpiryConfigurationRecipient()
                {
                    RecipientCode = (RecipientType)Enum.Parse(typeof(RecipientType), x.RecipientCode, true),
                    Index = x.Index
                }).ToList();
            }
            catch (ArgumentException ex)
            {
                throw new ArgumentException("Recipient value not recognized", ex);
            }

            return result;
        }

        public IEnumerable<ServiceExpiryConfigurationResult> GetServiceExpiryNotificationConfiguration()
        {
            ObjectParameter errorDescParam = new ObjectParameter("errorDesc", typeof(string));
            ObjectParameter returnValueParam = new ObjectParameter("returnValue", typeof(int));

            var configuration = this._arubaDeliveryReadDAL
                .Context
                .GetServiceExpiryNotificationConfiguration(errorDescParam, returnValueParam)
                .ToArray();

            var returnValue = (int)returnValueParam.Value;

            if (returnValue != 1)
            {
                var errDesc = (string)errorDescParam.Value ?? "Unknown error.";
                throw new Exception(
                    "An error occurred while retrieving service expiry configuration. " + errDesc);
            }

            var result = configuration.Select(config => new ServiceExpiryConfigurationResult
            {
                ProductCode = config.ProductCode,
                ProductType = config.ProductType,
                ChannelType = config.ChannelType,
                WindowID = config.WindowID,
                UserDataSourceType = config.UserDataSourceType,
                UserDataSourceIdentifier = config.UserDataSourceIdentifier,
                ServiceDataSourceType = config.ServiceDataSourceType,
                ServiceDataSourceIdentifier = config.ServiceDataSourceIdentifier,
                DefaultLanguageCode = config.DefaultLanguageCode,
                SendOnWeekDays = config.SendOnWeekDays,
                SendBetweenHours = config.SendBetweenHours,
                Threshold = config.Threshold,
                Duration = config.Duration.HasValue ? config.Duration.Value : -1,
                LastExecutionDate = config.LastExecutionDate
            });

            return result;
        }

        public int? GetExpiryNotificationWindowHistoryID(string channelType, string productCode, Guid windowId)
        {
            var result = this._arubaDeliveryReadDAL.Context
                .USP_GetExpiryNotificationWindowHistoryID(channelType, productCode, windowId).FirstOrDefault();

            return result;
        }

        public List<ServiceToNotify> FilterAlreadySentNotifications(int notificationHistoryId, List<ServiceToNotify> serviceList)
        {
            serviceList.ForEach(service =>
            {
                var historyDetail = this._arubaDeliveryReadDAL.Context
                    .USP_GetServiceExpiryHistoryDetail(
                        notificationHistoryId,
                        service.ServiceID,
                        service.ServiceType,
                        service.ExpireDate)
                    .FirstOrDefault();

                if (historyDetail != null)
                {
                    service.HistoryDetail = new ServiceToNotifyHistoryDetail()
                    {
                        AlreadySentToNotification = historyDetail.SentToNotification,
                        Address = historyDetail.Address
                    };
                }
            });

            return serviceList.Where(x => x.HistoryDetail == null || !x.HistoryDetail.AlreadySentToNotification).ToList();
        }

        public int UpdateServiceExpiryWindowExecutionDate(string productCode, string channelType, Guid windowId)
        {
            var result = this._arubaDeliveryReadDAL.Context
                .USP_UpdateServiceExpiryExecutionDate(channelType, productCode, windowId).FirstOrDefault();

            return result.HasValue ? result.Value : -1;
        }

        public int InsertServiceExpiryHistoryExecution(int historyId, bool hasErrors)
        {
            var result = this._arubaDeliveryReadDAL.Context.USP_InsertServiceExpiryHistoryExecution(historyId, hasErrors).FirstOrDefault();

            return result.HasValue ? result.Value : -1;
        }

        public int UpdateServiceExpiryHistoryExecution(int historyExecutionId, bool hasErrors)
        {
            var result = this._arubaDeliveryFullDAL.Context.USP_UpdateServiceExpiryHistoryExecutionDetailHasErrors(historyExecutionId, hasErrors).FirstOrDefault();
            return result.HasValue ? result.Value : -1;
        }

        public int UpdateServiceExpiryExecutionDate(int historyId, int historyExecutionId, int serviceId, int serviceType, DateTime expireDate, bool sentToNotification, string address)
        {
            return this._arubaDeliveryReadDAL.Context
                .USP_UpdateServiceExpirySentToNavigation(historyId, historyExecutionId, serviceId, serviceType, expireDate, sentToNotification, address);
        }

        public List<FiberServiceProfile> GetFiberServiceProfiles()
        {
            return _arubaDeliveryReadDAL.Context.GetFiberServiceProfiles().Select(profile => new FiberServiceProfile
            {
                AreaCode = profile.AreaCode,
                OFProfile = profile.OFProfile,
                ProfileId = profile.FiberServiceProfileId,
                RadiusProfile = profile.RadiusProfile,
                FiberType = (FiberServiceType)profile.TypeId,
                FiberTypeCode = profile.TypeCode,
                UserVlan = profile.UserVlan,
                MultiCos = (profile.MultiCos ?? string.Empty).Split(';').Where(cos => !string.IsNullOrWhiteSpace(cos)).Select(cos => cos.Trim()).ToArray(),
                IsActive = profile.IsActive,
                ExtraBandwidthAdditionalServiceType = (FiberServiceAdditionalServiceType?)profile.ExtraBandwidthAdditionalServiceTypeId,
                Provider = (FiberServiceProvider)profile.ProviderId,
                ConnectionType = (FiberServiceConnectionType)profile.ConnectionTypeId,
                ConnectionTypeVariant = (FiberServiceConnectionTypeVariant?)profile.ConnectionTypeVariantId
            }).ToList();
        }

        public List<int> GetFiberServicesToCreateOrderCustomInstallation()
        {
            return _arubaDeliveryReadDAL.Context.GetFiberServicesToCreateOrderCustomInstallation().Select(s => s.Value).ToList();
        }

        public bool IsFiberServicePopPresent(string pop)
        {
            return (_arubaDeliveryReadDAL.Context.IsFiberServicePopPresent(pop).SingleOrDefault() ?? 0) == 1;
        }

        public CustomerDocumentResult GetCustomerDocuments(int? loginId, List<CustomerDocumentValidationStatus> statuses, List<CustomerDocumentConservationStatus> conservationStatuses, List<CustomerDocumentMISEStatus> MISEStatuses, string sortBy = null, string sortMode = null, int? currentPage = null, int? pageSize = null)
        {
            CustomerDocumentResult result = new CustomerDocumentResult();
            ObjectParameter totalRecord = new ObjectParameter("totalRecord", typeof(int));

            string statusIds = null;
            if (statuses != null && statuses.Count > 0)
                statusIds = string.Join(",", statuses.Select(value => (int)value));

            string MISEStatusIds = null;
            if (MISEStatuses != null && MISEStatuses.Count > 0)
                MISEStatusIds = string.Join(",", MISEStatuses.Select(value => (int)value));

            string conservataionStatusIds = null;
            if (conservationStatuses != null && conservationStatuses.Count > 0)
                conservataionStatusIds = string.Join(",", conservationStatuses.Select(value => (int)value));

            result.CustomerDocumentList = _arubaDeliveryReadDAL.Context.GetCustomerDocuments(loginId, statusIds, conservataionStatusIds, MISEStatusIds, sortBy, sortMode, currentPage, pageSize, totalRecord)
                .Select(customerDoc => new CustomerDocumentInternal
                {
                    CustomerDocumentId = customerDoc.ServiceCustomerDocumentId.Value,
                    ValidationStatus = (CustomerDocumentValidationStatus)customerDoc.ServiceCustomerDocumentStatusId,
                    DocumentType = (CustomerDocumentType)customerDoc.ServiceCustomerDocumentTypeId,
                    ConservationStatus = (CustomerDocumentConservationStatus?)customerDoc.ServiceCustomerDocumentConservationStatusId,
                    MISEStatus = (CustomerDocumentMISEStatus?)customerDoc.ServiceCustomerDocumentMISEStatusId,
                    ExpiringDate = customerDoc.ExpirationDateOnUtc,
                    ValidationDate = customerDoc.ValidationDateOnUtc,
                    RejectionId = customerDoc.RejectionId,
                    UploadDate = customerDoc.UploadDate.Value,
                    Number = new SecureString(customerDoc.IdentityDocumentNumber, true),
                    Username = customerDoc.Username,
                    Name = new SecureString(customerDoc.Name, true),
                    Surname = new SecureString(customerDoc.Surname, true),
                    IsValid = ((CustomerDocumentValidationStatus)customerDoc.ServiceCustomerDocumentStatusId == CustomerDocumentValidationStatus.Valid && (!customerDoc.ExpirationDateOnUtc.HasValue || customerDoc.ExpirationDateOnUtc.Value.Date >= DateTime.Now.Date)),
                    Note = customerDoc.LastChangeStatusNote
                }).ToList();
            result.CurrentPage = currentPage;
            result.TotRec = (int)totalRecord.Value;
            return result;
        }

        public CustomerDocument GetCustomerDocumentByLoginId(int loginId)
        {
            CustomerDocument customerDocument = _arubaDeliveryReadDAL.Context.GetCustomerDocumentByLoginId(loginId)
                .Select(customerDoc => new CustomerDocument
                {
                    CustomerDocumentId = customerDoc.ServiceCustomerDocumentId,
                    DocumentType = (CustomerDocumentType)customerDoc.ServiceCustomerDocumentTypeId,
                    ValidationStatus = (CustomerDocumentValidationStatus)customerDoc.ServiceCustomerDocumentStatusId,
                    ExpiringDate = customerDoc.ExpirationDateOnUtc,
                    IssueDate = new SecureString(customerDoc.IssueDate, true),
                    IssuingBody = new SecureString(customerDoc.IssuingBody, true),
                    Number = new SecureString(customerDoc.IdentityDocumentNumber, true),
                    Username = customerDoc.Username,
                    Name = new SecureString(customerDoc.Name, true),
                    Surname = new SecureString(customerDoc.Surname, true),
                    LoginId = customerDoc.LoginId,
                    UploadDateOnUtc = customerDoc.UploadDateOnUtc.Value,
                    ValidationDateOnUtc = customerDoc.ValidationDateOnUtc,
                    ConservationStatus = (CustomerDocumentConservationStatus?)customerDoc.ServiceCustomerDocumentConservationStatusId,
                    MISEStatus = (CustomerDocumentMISEStatus?)customerDoc.ServiceCustomerDocumentMISEStatusId,
                    ConservationStatusUpdatedDateOnUtc = customerDoc.ConservationStatusUpdatedDateOnUtc,
                    PdaId = customerDoc.PdaId,
                    PdvId = customerDoc.PdvId,
                    IsValid = ((CustomerDocumentValidationStatus)customerDoc.ServiceCustomerDocumentStatusId == CustomerDocumentValidationStatus.Valid && customerDoc.ExpirationDateOnUtc.Date >= DateTime.Now.Date)
                }).FirstOrDefault();

            if (customerDocument != null)
            {
                customerDocument.Files = GetCustomerDocumentFiles(customerDocument.CustomerDocumentId);

                var customerDocumentLogs = GetCustomerDocumentLogs(customerDocument.CustomerDocumentId, CustomerDocumentLogEventTypes.ViewedDocument, CustomerDocumentLogEventTypes.ChangedValidationStatus);

                customerDocument.LastAccessed = customerDocumentLogs
                    .Where(s => s.CustomerDocumentLogEventType == CustomerDocumentLogEventTypes.ViewedDocument)
                    .OrderByDescending(s => s.EventDate)
                    .FirstOrDefault();

                customerDocument.LastModified = customerDocumentLogs
                    .Where(s => s.CustomerDocumentLogEventType == CustomerDocumentLogEventTypes.ChangedValidationStatus)
                    .OrderByDescending(s => s.EventDate)
                    .FirstOrDefault();
            }

            return customerDocument;
        }

        public CustomerDocument GetCustomerDocumentByServiceId(int serviceId, ServiceType serviceType)
        {
            CustomerDocument customerDocument = _arubaDeliveryReadDAL.Context.GetCustomerDocumentByServiceId(serviceId, (int)serviceType)
                .Select(customerDoc => new CustomerDocument
                {
                    CustomerDocumentId = customerDoc.ServiceCustomerDocumentId,
                    DocumentType = (CustomerDocumentType)customerDoc.ServiceCustomerDocumentTypeId,
                    ValidationStatus = (CustomerDocumentValidationStatus)customerDoc.ServiceCustomerDocumentStatusId,
                    ExpiringDate = customerDoc.ExpirationDateOnUtc,
                    IssueDate = new SecureString(customerDoc.IssueDate, true),
                    IssuingBody = new SecureString(customerDoc.IssuingBody, true),
                    Number = new SecureString(customerDoc.IdentityDocumentNumber, true),
                    Username = customerDoc.Username,
                    Name = new SecureString(customerDoc.Name, true),
                    Surname = new SecureString(customerDoc.Surname, true),
                    LoginId = customerDoc.LoginId,
                    UploadDateOnUtc = customerDoc.UploadDateOnUtc.Value,
                    ValidationDateOnUtc = customerDoc.ValidationDateOnUtc,
                    ConservationStatus = (CustomerDocumentConservationStatus?)customerDoc.ServiceCustomerDocumentConservationStatusId,
                    MISEStatus = (CustomerDocumentMISEStatus?)customerDoc.ServiceCustomerDocumentMISEStatusId,
                    ConservationStatusUpdatedDateOnUtc = customerDoc.ConservationStatusUpdatedDateOnUtc,
                    PdaId = customerDoc.PdaId,
                    PdvId = customerDoc.PdvId,
                    IsValid = ((CustomerDocumentValidationStatus)customerDoc.ServiceCustomerDocumentStatusId == CustomerDocumentValidationStatus.Valid && customerDoc.ExpirationDateOnUtc.Date >= DateTime.Now.Date),
                    LastChangeStatusNote = customerDoc.LastChangeStatusNote
                }).FirstOrDefault();

            if (customerDocument != null)
            {
                customerDocument.Files = GetCustomerDocumentFiles(customerDocument.CustomerDocumentId);

                var customerDocumentLogs = GetCustomerDocumentLogs(customerDocument.CustomerDocumentId, CustomerDocumentLogEventTypes.ViewedDocument, CustomerDocumentLogEventTypes.ChangedValidationStatus);

                customerDocument.LastAccessed = customerDocumentLogs
                    .Where(s => s.CustomerDocumentLogEventType == CustomerDocumentLogEventTypes.ViewedDocument)
                    .OrderByDescending(s => s.EventDate)
                    .FirstOrDefault();

                customerDocument.LastModified = customerDocumentLogs
                    .Where(s => s.CustomerDocumentLogEventType == CustomerDocumentLogEventTypes.ChangedValidationStatus)
                    .OrderByDescending(s => s.EventDate)
                    .FirstOrDefault();
            }

            return customerDocument;
        }


        public CustomerDocumentStatus GetCustomerDocumentStatusByLoginId(int loginId)
        {
            CustomerDocumentStatus customerDocumentStatus = _arubaDeliveryReadDAL.Context.GetCustomerDocumentByLoginId(loginId)
                .Select(customerDoc => new CustomerDocumentStatus
                {
                    CustomerDocumentId = customerDoc.ServiceCustomerDocumentId,
                    ValidationStatus = (CustomerDocumentValidationStatus)customerDoc.ServiceCustomerDocumentStatusId,
                    ExpiringDate = customerDoc.ExpirationDateOnUtc,
                    UploadDateOnUtc = customerDoc.UploadDateOnUtc.Value,
                    ValidationDateOnUtc = customerDoc.ValidationDateOnUtc,
                    ConservationStatus = (CustomerDocumentConservationStatus?)customerDoc.ServiceCustomerDocumentConservationStatusId,
                    ConservationStatusUpdatedDateOnUtc = customerDoc.ConservationStatusUpdatedDateOnUtc,
                    IsValid = ((CustomerDocumentValidationStatus)customerDoc.ServiceCustomerDocumentStatusId == CustomerDocumentValidationStatus.Valid && customerDoc.ExpirationDateOnUtc.Date >= DateTime.Now.Date)
                }).FirstOrDefault();

            return customerDocumentStatus;
        }

        public CustomerDocumentStatus GetCustomerDocumentStatusById(int customerDocumentId)
        {
            CustomerDocumentStatus customerDocumentStatus = _arubaDeliveryReadDAL.Context.GetCustomerDocumentById(customerDocumentId)
                .Select(customerDoc => new CustomerDocumentStatus
                {
                    CustomerDocumentId = customerDoc.ServiceCustomerDocumentId,
                    ValidationStatus = (CustomerDocumentValidationStatus)customerDoc.ServiceCustomerDocumentStatusId,
                    ExpiringDate = customerDoc.ExpirationDateOnUtc,
                    UploadDateOnUtc = customerDoc.UploadDateOnUtc.Value,
                    ValidationDateOnUtc = customerDoc.ValidationDateOnUtc,
                    ConservationStatus = (CustomerDocumentConservationStatus?)customerDoc.ServiceCustomerDocumentConservationStatusId,
                    ConservationStatusUpdatedDateOnUtc = customerDoc.ConservationStatusUpdatedDateOnUtc,
                    IsValid = ((CustomerDocumentValidationStatus)customerDoc.ServiceCustomerDocumentStatusId == CustomerDocumentValidationStatus.Valid && customerDoc.ExpirationDateOnUtc.Date >= DateTime.Now.Date)
                }).FirstOrDefault();

            return customerDocumentStatus;
        }

        public CustomerDocumentValidityInfo GetCustomerDocumentValidityInfo(int customerDocumentId)
        {
            return _arubaDeliveryReadDAL.Context.GetCustomerDocumentValidityInfo(customerDocumentId).Select(customerDoc => new CustomerDocumentValidityInfo
            {
                CustomerDocumentId = customerDoc.ServiceCustomerDocumentId,
                ValidationStatus = (CustomerDocumentValidationStatus)customerDoc.ServiceCustomerDocumentStatusId,
                ExpiringDate = customerDoc.ExpirationDateOnUtc,
                IsValid = ((CustomerDocumentValidationStatus)customerDoc.ServiceCustomerDocumentStatusId == CustomerDocumentValidationStatus.Valid && (customerDoc.ExpirationDateOnUtc.Date >= DateTime.Now.Date)),
                MiseStatus = customerDoc.ServiceCustomerDocumentMISEStatusId.HasValue ? (CustomerDocumentMISEStatus?)customerDoc.ServiceCustomerDocumentMISEStatusId : null
            }).FirstOrDefault();
        }

        public FiberServiceActivationBillingType GetFiberServiceActivationBillingType(string mainProductCode, string extraProductCode)
        {
            return _arubaDeliveryReadDAL.Context.GetFiberServiceActivationBillingTypes().Select(type => new FiberServiceActivationBillingType
            {
                ActivationBillingTypeId = type.FiberServiceActivationBillingTypeId,
                Code = type.Code,
                Description = type.Description,
                MainProductCode = type.MainProductCode,
                ExtraProductCode = type.ExtraProductCode
            }).SingleOrDefault(type => type.MainProductCode == mainProductCode && type.ExtraProductCode == extraProductCode);
        }

        public CustomerDocument GetCustomerDocumentById(int customerDocumentId)
        {
            CustomerDocument customerDocument = _arubaDeliveryReadDAL.Context.GetCustomerDocumentById(customerDocumentId)
                .Select(customerDoc => new CustomerDocument
                {
                    CustomerDocumentId = customerDoc.ServiceCustomerDocumentId,
                    DocumentType = (CustomerDocumentType)customerDoc.ServiceCustomerDocumentTypeId,
                    ValidationStatus = (CustomerDocumentValidationStatus)customerDoc.ServiceCustomerDocumentStatusId,
                    ExpiringDate = customerDoc.ExpirationDateOnUtc,
                    IssueDate = new SecureString(customerDoc.IssueDate, true),
                    IssuingBody = new SecureString(customerDoc.IssuingBody, true),
                    Number = new SecureString(customerDoc.IdentityDocumentNumber, true),
                    Username = customerDoc.Username,
                    Name = new SecureString(customerDoc.Name, true),
                    Surname = new SecureString(customerDoc.Surname, true),
                    LoginId = customerDoc.LoginId,
                    UploadDateOnUtc = customerDoc.UploadDateOnUtc.Value,
                    ValidationDateOnUtc = customerDoc.ValidationDateOnUtc,
                    ConservationStatus = (CustomerDocumentConservationStatus?)customerDoc.ServiceCustomerDocumentConservationStatusId,
                    MISEStatus = (CustomerDocumentMISEStatus?)customerDoc.ServiceCustomerDocumentMISEStatusId,
                    ConservationStatusUpdatedDateOnUtc = customerDoc.ConservationStatusUpdatedDateOnUtc,
                    PdaId = customerDoc.PdaId,
                    PdvId = customerDoc.PdvId,
                    IsValid = ((CustomerDocumentValidationStatus)customerDoc.ServiceCustomerDocumentStatusId == CustomerDocumentValidationStatus.Valid && customerDoc.ExpirationDateOnUtc.Date >= DateTime.Now.Date),
                    LastChangeStatusNote = customerDoc.LastChangeStatusNote
                }).FirstOrDefault();

            if (customerDocument != null)
            {
                customerDocument.Files = GetCustomerDocumentFiles(customerDocument.CustomerDocumentId);

                var customerDocumentLogs = GetCustomerDocumentLogs(customerDocument.CustomerDocumentId, CustomerDocumentLogEventTypes.ViewedDocument, CustomerDocumentLogEventTypes.ChangedValidationStatus);

                customerDocument.LastAccessed = customerDocumentLogs
                    .Where(s => s.CustomerDocumentLogEventType == CustomerDocumentLogEventTypes.ViewedDocument)
                    .OrderByDescending(s => s.EventDate)
                    .FirstOrDefault();

                customerDocument.LastModified = customerDocumentLogs
                    .Where(s => s.CustomerDocumentLogEventType == CustomerDocumentLogEventTypes.ChangedValidationStatus)
                    .OrderByDescending(s => s.EventDate)
                    .FirstOrDefault();
            }

            return customerDocument;
        }

        public List<CustomerDocumentEventLog> GetCustomerDocumentLogs(int customerDocumentId, params CustomerDocumentLogEventTypes[] eventTypes)
        {
            string eventTypeIds = eventTypes != null && eventTypes.Length > 0 ? string.Join(",", eventTypes.Select(value => (int)value)) : null;

            return _arubaDeliveryReadDAL.Context.GetCustomerDocumentLogs(customerDocumentId, eventTypeIds)
                .Select(customerDocLog => new CustomerDocumentEventLog
                {
                    CustomerDocumentLogId = customerDocLog.ServiceCustomerDocumentLogId.Value,
                    CustomerDocumentId = customerDocLog.ServiceCustomerDocumentId.Value,
                    CustomerDocumentLogEventType = (CustomerDocumentLogEventTypes)customerDocLog.ServiceCustomerDocumentLogEventTypeId,
                    EventDate = customerDocLog.EventDateOnUtc.Value,
                    Description = customerDocLog.Description,
                    Username = customerDocLog.Username
                }).ToList();
        }

        public List<CustomerDocumentFileDetail> GetCustomerDocumentFilesDetail(int? customerDocumentId, params CustomerDocumentFileStatus[] statuses)
        {
            string statusIds = statuses != null && statuses.Length > 0 ? string.Join(",", statuses.Select(value => (int)value)) : null;

            return _arubaDeliveryReadDAL.Context.GetCustomerDocumentFiles(customerDocumentId, statusIds)
                .Select(customerDocFile => new CustomerDocumentFileDetail
                {
                    CustomerDocumentFileId = customerDocFile.ServiceCustomerDocumentFileId,
                    CustomerDocumentId = customerDocFile.ServiceCustomerDocumentId,
                    Status = (CustomerDocumentFileStatus)customerDocFile.ServiceCustomerDocumentFileStatusId,
                    ModifiedOnUtc = customerDocFile.ModifiedOnUtc,
                    RepositoryFileName = customerDocFile.RepositoryFileName,
                    SourceFileName = customerDocFile.SourceFileName,
                    FileType = (CustomerDocumentFileType)customerDocFile.ServiceCustomerDocumentFileTypeId,
                    RejectionReason = (CustomerDocumentRejectionReason?)customerDocFile.ServiceCustomerDocumentValidationRejectionId
                }).ToList();
        }

        public List<CustomerDocumentFile> GetCustomerDocumentFiles(int customerDocumentId, params CustomerDocumentFileStatus[] statuses)
        {
            string statusIds = statuses != null && statuses.Length > 0 ? string.Join(",", statuses.Select(value => (int)value)) : null;

            return _arubaDeliveryReadDAL.Context.GetCustomerDocumentFiles(customerDocumentId, statusIds)
                .Select(customerDocFile => new CustomerDocumentFile
                {
                    CustomerDocumentFileId = customerDocFile.ServiceCustomerDocumentFileId,
                    SourceFileName = customerDocFile.SourceFileName,
                    Status = (CustomerDocumentFileStatus)customerDocFile.ServiceCustomerDocumentFileStatusId,
                    FileType = (CustomerDocumentFileType)customerDocFile.ServiceCustomerDocumentFileTypeId,
                    RejectionReason = (CustomerDocumentRejectionReason?)customerDocFile.ServiceCustomerDocumentValidationRejectionId
                }).ToList();
        }

        public List<FiberServiceDocumentUploadReminderToProcess> GetFiberServiceDocumentUploadRemindersToProcess(string reminderCode, DateTime? paidAfterUtc, DateTime paidBeforeUtc)
        {
            return _arubaDeliveryReadDAL.Context.GetFiberServiceDocumentUploadRemindersToProcess(reminderCode, paidAfterUtc, paidBeforeUtc).Select(reminder => new FiberServiceDocumentUploadReminderToProcess
            {
                ServiceId = reminder.ServiceId,
                OrderId = reminder.OrderId.Value,
                ActivationOrderConfirmedOnUtc = reminder.ActivationOrderConfirmedOnUtc.Value
            }).ToList();
        }

        public List<FiberServiceActivationInProgressReminderToProcess> GetFiberServiceActivationInProgressRemindersToProcess(string reminderCode, DateTime? requestSentAfter, DateTime requestSentBeforeUtc, string[] areaCodes = null)
        {
            string areaCodesInputList = areaCodes != null && areaCodes.Length > 0
                ? string.Join(",", areaCodes)
                : null;

            return _arubaDeliveryReadDAL.Context.GetFiberServiceActivationInProgressRemindersToProcess(reminderCode, requestSentAfter, requestSentBeforeUtc, areaCodesInputList).Select(reminder => new FiberServiceActivationInProgressReminderToProcess
            {
                ServiceId = reminder.ServiceId,
                OrderId = reminder.OrderId.Value,
                WorkOrderCodeOLO = reminder.OrderCodeOLO
            }).ToList();
        }

        public List<FiberServiceFirstOrderPaymentReminderToProcess> GetFiberServiceFirstOrderPaymentRemindersToProcess(string reminderCode, DateTime? createdAfterUtc, DateTime createdBeforeUtc)
        {
            return _arubaDeliveryReadDAL.Context.GetFiberServiceFirstOrderPaymentRemindersToProcess(reminderCode, createdAfterUtc, createdBeforeUtc).Select(reminder => new FiberServiceFirstOrderPaymentReminderToProcess
            {
                ServiceId = reminder.ServiceId,
                OrderId = reminder.OrderId.Value,
                CreatedOnUtc = reminder.CreatedOnUtc
            }).ToList();
        }

        public List<FiberServiceMiseRequestExpirationReminderToProcess> GetFiberServiceMiseRequestExpirationRemindersToProcess(string reminderCode, DateTime requestedFromDate, DateTime requestedToDate)
        {
            return _arubaDeliveryReadDAL.Context.GetFiberServiceMiseRequestExpirationRemindersToProcess(reminderCode, requestedFromDate, requestedToDate).Select(reminder => new FiberServiceMiseRequestExpirationReminderToProcess
            {
                ServiceId = reminder.ServiceId,
                OrderId = reminder.OrderId.Value
            }).ToList();
        }

        public List<CustomerDocumentFileInternal> GetCustomerDocumentInternalFiles(int? customerDocumentId, string networkShareLocation, params CustomerDocumentFileStatus[] statuses)
        {
            if (string.IsNullOrEmpty(networkShareLocation))
                throw new Exception(MessageCodesCustomer.ERR_CUSTOMER_DOCUMENT_PATH_NULL.Message);

            string statusIds = statuses != null && statuses.Length > 0 ? string.Join(",", statuses.Select(value => (int)value)) : null;

            return _arubaDeliveryReadDAL.Context.GetCustomerDocumentFiles(customerDocumentId, statusIds)
                .Select(customerDocFile => new CustomerDocumentFileInternal
                {
                    FileId = customerDocFile.ServiceCustomerDocumentFileId,
                    CustomerDocumentId = customerDocFile.ServiceCustomerDocumentId,
                    Status = (CustomerDocumentFileStatus)customerDocFile.ServiceCustomerDocumentFileStatusId,
                    FileType = (CustomerDocumentFileType)customerDocFile.ServiceCustomerDocumentFileTypeId,
                    ModifiedOnUtc = customerDocFile.ModifiedOnUtc,
                    RepositoryFileName = customerDocFile.RepositoryFileName,
                    SourceFileName = customerDocFile.SourceFileName,
                    Content = new SecureBinary(GetFileContent(Path.Combine(networkShareLocation, customerDocFile.RepositoryFileName)), true)
                }).ToList();

        }

        private byte[] GetFileContent(string path)
        {
            if (string.IsNullOrEmpty(path) || !File.Exists(path))
                return null;

            return File.ReadAllBytes(path);
        }

        public CustomerDocument GetCustomerDocumentByPdaId(string pdaId)
        {
            CustomerDocument customerDocument = _arubaDeliveryReadDAL.Context.GetCustomerDocumentByPdaId(pdaId)
                .Select(customerDoc => new CustomerDocument
                {
                    CustomerDocumentId = customerDoc.ServiceCustomerDocumentId,
                    DocumentType = (CustomerDocumentType)customerDoc.ServiceCustomerDocumentTypeId,
                    ValidationStatus = (CustomerDocumentValidationStatus)customerDoc.ServiceCustomerDocumentStatusId,
                    ExpiringDate = customerDoc.ExpirationDateOnUtc,
                    IssueDate = new SecureString(customerDoc.IssueDate, true),
                    IssuingBody = new SecureString(customerDoc.IssuingBody, true),
                    Number = new SecureString(customerDoc.IdentityDocumentNumber, true),
                    Username = customerDoc.Username,
                    Name = new SecureString(customerDoc.Name, true),
                    Surname = new SecureString(customerDoc.Surname, true),
                    LoginId = customerDoc.LoginId,
                    UploadDateOnUtc = customerDoc.UploadDateOnUtc.Value,
                    ValidationDateOnUtc = customerDoc.ValidationDateOnUtc,
                    ConservationStatus = (CustomerDocumentConservationStatus?)customerDoc.ServiceCustomerDocumentConservationStatusId,
                    ConservationStatusUpdatedDateOnUtc = customerDoc.ConservationStatusUpdatedDateOnUtc,
                    PdaId = customerDoc.PdaId,
                    PdvId = customerDoc.PdvId,
                    IsValid = ((CustomerDocumentValidationStatus)customerDoc.ServiceCustomerDocumentStatusId == CustomerDocumentValidationStatus.Valid && customerDoc.ExpirationDateOnUtc.Date >= DateTime.Now.Date)
                }).FirstOrDefault();

            if (customerDocument != null)
            {
                customerDocument.Files = GetCustomerDocumentFiles(customerDocument.CustomerDocumentId);

                var customerDocumentLogs = GetCustomerDocumentLogs(customerDocument.CustomerDocumentId, CustomerDocumentLogEventTypes.ViewedDocument, CustomerDocumentLogEventTypes.ChangedValidationStatus);

                customerDocument.LastAccessed = customerDocumentLogs
                    .Where(s => s.CustomerDocumentLogEventType == CustomerDocumentLogEventTypes.ViewedDocument)
                    .OrderByDescending(s => s.EventDate)
                    .FirstOrDefault();

                customerDocument.LastModified = customerDocumentLogs
                    .Where(s => s.CustomerDocumentLogEventType == CustomerDocumentLogEventTypes.ChangedValidationStatus)
                    .OrderByDescending(s => s.EventDate)
                    .FirstOrDefault();
            }

            return customerDocument;
        }

        public List<CustomerDocumentToCancelProcess> GetInactiveCustomerDocuments(int inactiveInDays)
        {
            return _arubaDeliveryReadDAL.Context.GetInactiveCustomerDocuments(inactiveInDays)
                .Select(customerDoc => new CustomerDocumentToCancelProcess
                {
                    CustomerDocumentId = customerDoc.ServiceCustomerDocumentId,
                    ConservationStatus = (CustomerDocumentConservationStatus?)customerDoc.ServiceCustomerDocumentConservationStatusId,
                    ConservationStatusUpdatedDateOnUtc = customerDoc.ConservationStatusUpdatedDateOnUtc,
                    PdaId = customerDoc.PdaId,
                    PdvId = customerDoc.PdvId,
                    ServiceId = customerDoc.ServiceId,
                    ServiceType = (ServiceType)customerDoc.ServiceTypeId
                }).ToList();
        }

        public List<CustomerDocumentForConservation> GetCustomerDocumentsForConservation()
        {
            return _arubaDeliveryReadDAL.Context.GetCustomerDocumentsForConservations()
                .Select(customerDoc => new CustomerDocumentForConservation
                {
                    CustomerDocumentId = customerDoc.ServiceCustomerDocumentId,
                    ValidationStatus = (CustomerDocumentValidationStatus)customerDoc.ServiceCustomerDocumentStatusId,
                    DocumentType = (CustomerDocumentType)customerDoc.ServiceCustomerDocumentTypeId,
                    ConservationStatus = (CustomerDocumentConservationStatus?)customerDoc.ServiceCustomerDocumentConservationStatusId,
                    ExpiringDate = customerDoc.ExpirationDateOnUtc,
                    Number = new SecureString(customerDoc.IdentityDocumentNumber, true),
                    Username = customerDoc.Username,
                    Name = new SecureString(customerDoc.Name, true),
                    Surname = new SecureString(customerDoc.Surname, true),
                    PdaId = customerDoc.PdaId,
                    PdvId = customerDoc.PdvId,
                    LoginId = customerDoc.LoginId
                }).ToList();
        }

        public List<CustomerDocumentToDeleteProcess> GetIncompletCustomerDocuments(int inactiveInDays)
        {
            return _arubaDeliveryReadDAL.Context.GetIncompletCustomerDocuments(inactiveInDays)
                .Select(customerDocument => new CustomerDocumentToDeleteProcess
                {
                    CustomerDocumentId = customerDocument.ServiceCustomerDocumentId.Value,
                    ServiceId = customerDocument.ServiceId,
                    OrderId = customerDocument.OrderId
                }).ToList();
        }

        public FiberServiceInActivationResult GetFiberServiceInActivation(string connectivityServiceStatusIds = null, string internalStatusIds = null, bool? isActivationAppointmentDateConfirmed = null,
            string areaCode = null, string providerCode = null, string activationTypeIds = null, DateTime? activationRequestDateFrom = null, DateTime? activationRequestDateTo = null,
            DateTime? DACDateFrom = null, DateTime? DACDateTo = null, DTO.Enums.FiberServiceOrderCustomerType? orderCustomerType = null,
            string sortBy = null, string sortMode = null, int? currentPage = null, int? pageSize = null)
        {
            var result = new FiberServiceInActivationResult();

            var totalRecord = new ObjectParameter("TotalRecord", typeof(int));
            var fiberServices = _arubaDeliveryReadDAL.Context.GetFiberServiceInActivation(connectivityServiceStatusIds, internalStatusIds, isActivationAppointmentDateConfirmed,
                areaCode, providerCode, activationTypeIds, activationRequestDateFrom, activationRequestDateTo, DACDateFrom, DACDateTo, (int?)orderCustomerType, sortBy, sortMode, currentPage, pageSize, totalRecord);

            result.FiberServices = fiberServices.Select(fiberService => new FiberServiceInActivation
            {
                ServiceId = fiberService.ServiceId,
                ConnectivityStatus = (ConnectivityServiceStatus)fiberService.ConnectivityServiceStatusId,
                Provider = (FiberServiceProvider)fiberService.ProviderId,
                ConnectionType = (FiberServiceConnectionType)fiberService.ConnectionTypeId,
                CreatedOnUtc = fiberService.CreatedOnUtc,
                OrderId = fiberService.OrderID.Value,
                ActivationAppointmentDate = fiberService.ActivationAppointmentDate,
                ActivationRequestDateOnUtc = fiberService.ActivationRequestDate,
                ActivationSuspendedDateOnUtc = fiberService.ActivationSuspendedDate,
                Area = fiberService.AreaCode,
                FiberServiceType = (FiberServiceType)fiberService.FiberServiceTypeId,
                ContactLastName = fiberService.ContactLastName,
                HasRouter = fiberService.RouterTypeId != null,
                IsActivationAppointmentDateConfirmed = fiberService.IsActivationAppointmentDateConfirmed,
                StatusReason = !string.IsNullOrEmpty(fiberService.ActivationSuspendedRequestReasonMessage) ? $"{fiberService.ActivationSuspendedRequestReasonMessage} ({fiberService.ActivationSuspendedRequestReasonCode})" : string.Empty,
                Note = GetServiceOperationNote(fiberService.ActivationSuspendedRequestPayload),
                ActivationWaitDays = fiberService.ActivationWaitDays,
                FiberServiceActivationType = (FiberServiceActivationType)fiberService.FiberServiceActivationTypeId,
                Login = fiberService.Login,
                InternalStatus = (ServiceStatuses)fiberService.InternalStatusId
            }).ToList();

            result.CurrentPage = currentPage;
            result.TotalRecord = (int)totalRecord.Value;

            return result;
        }

        public CustomerDocumentsControlReportResult GetCustomerDocumentsControlReport(DateTime initDate, DateTime endDate)
        {

            var result = new CustomerDocumentsControlReportResult();
            result.CustomerDocumentsControlResultList = new List<CustomerDocumentsControlReportInternal>();

            _arubaDeliveryReadDAL.Context.GetCustomerDocumentsControlReport(initDate, endDate)
            .ToList()
            .ForEach((data) =>
            {
                var item = new CustomerDocumentsControlReportInternal();

                item.Utente = data.Utente;
                item.Data = data.Data;
                item.Descrizione = data.Descrizione;

                result.CustomerDocumentsControlResultList.Add(item);
            });

            return result;
        }

        public List<FiberDocumentExpired> GetFiberDocumentExpired(string remainderCodeNotIn)
        {
            return _arubaDeliveryReadDAL.Context.GetFiberDocumentExpired(remainderCodeNotIn).Select(s => new FiberDocumentExpired
            {
                OrderDate = s.OrderDate,
                OrderID = s.OrderID,
                ServiceID = s.ServiceID
            }).ToList();
        }

        private string GetServiceOperationNote(string rawContent)
        {
            try
            {
                var response = JObject.Parse(rawContent);
                return (string)response["Note"];
            }
            catch
            {
                return null;
            }
        }

        public FiberServiceMigration GetFiberServiceMigration(int migrationId)
        {
            return _arubaDeliveryReadDAL.Context.GetFiberServiceMigration(migrationId).Select(migration => new FiberServiceMigration
            {
                MigrationId = migration.MigrationId,
                MigrationType = (FiberServiceMigrationType)migration.MigrationTypeId,
                CreatedOnUtc = migration.CreatedOnUtc,
                ModifiedOnUtc = migration.ModifiedOnUtc,
                ServiceId = migration.ServiceId,
                OrderId = migration.OrderId,
                CowCode = migration.CowCode,
                CorCode = migration.CorCode,
                CosCode = migration.CosCode,
                MigrationCodeChecksum = migration.MigrationCodeChecksum,
                DirectoryNumbers = DeserializeFiberServiceMigrationDirectoryNumbers(migration.DirectoryNumbers),
                RequestOrderCode = migration.RequestOrderCode,
                SessionCode = migration.SessionCode,
                OppositeOperatorCode = migration.OppositeOperatorCode,
                OppositeOperatorName = migration.OppositeOperatorName,
                RequestedOnUtc = migration.RequestedOnUtc,
                VerificationDeadlineOnUtc = migration.VerificationDeadlineOnUtc,
                StateReasonCode = migration.StateReasonCode,
                StateReasonMessage = migration.StateReasonMessage,
                WorkOrderId = migration.WorkOrderId,
                WorkOrderStatus = (FiberServiceWorkOrderStatus?)migration.WorkOrderStatusId,
                RetriedMigrationId = migration.RetriedMigrationId,
                MigrationAppointmentDate = migration.MigrationAppointmentDate,
                VoiceServiceActivationType = (FiberServiceVoiceActivationType?)migration.VoiceServiceActivationTypeId,
                ConnectivityServiceStatus = (ConnectivityServiceStatus?)migration.ConnectivityServiceStatusId,
                InternalServiceStatus = (ServiceStatuses?)migration.InternalServiceStatusId,
                ActivationWorkOrderStatus = (FiberServiceWorkOrderStatus?)migration.ActivationWorkOrderStatusId,
                OrderCustomerType = (FiberServiceOrderCustomerType?)migration.OrderCustomerTypeId
            }).SingleOrDefault();
        }

        public IEnumerable<Aruba.Business.ReadModel.CONNECTIVITY.GetServiceUserReferentHistoryResult> GetServiceUserReferentHistory(int serviceID)
        {
            return _arubaDeliveryReadDAL.Context.GetServiceUserReferentHistory(serviceID).Select(a => new Aruba.Business.ReadModel.CONNECTIVITY.GetServiceUserReferentHistoryResult
            {
                IPAddress = a.IPAddress,
                FiberServiceID = a.FiberServiceID,
                FirstName = a.FirstName,
                ID = a.ID,
                LastName = a.LastName,
                Login = a.Login,
                PhoneNumber = a.PhoneNumber,
                PhoneNumberCountryCode = a.PhoneNumberCountryCode,
                UpdateDate = a.UpdateDate
            }).ToList();
        }

        public FiberServiceMigrationResult GetFiberServiceMigrations(DTO.Enums.FiberServiceMigrationType? migrationType = null, int? orderId = null, string resourceId = null, DTO.Enums.FiberServiceWorkOrderStatus? status = null,
            string requestOrderCode = null, int? serviceId = null, int? workOrderId = null, DateTime? requestedOnUtcFrom = null, DateTime? requestedOnUtcTo = null,
            DTO.Enums.ConnectivityServiceStatus? connectivityServiceStatus = null, DTO.Enums.ServiceStatus? internalServiceStatus = null, bool excludeCompleted = false, DTO.Enums.FiberServiceOrderCustomerType? orderCustomerType = null,
            string sortBy = null, string sortMode = null, int? currentPage = null, int? pageSize = null)
        {
            var result = new FiberServiceMigrationResult();

            var totalRecord = new ObjectParameter("TotalRecord", typeof(int));
            var migrations = _arubaDeliveryReadDAL.Context.GetFiberServiceMigrations((int)migrationType, orderId, resourceId, (int?)status, requestOrderCode, serviceId, workOrderId, requestedOnUtcFrom, requestedOnUtcTo,
                 (int?)connectivityServiceStatus, (int?)internalServiceStatus, excludeCompleted, (int?)orderCustomerType, sortBy, sortMode, currentPage, pageSize, totalRecord);

            result.Migrations = migrations.Select(migration => new FiberServiceMigration
            {
                MigrationId = migration.MigrationId.Value,
                MigrationType = (FiberServiceMigrationType)migration.MigrationTypeId.Value,
                CreatedOnUtc = migration.CreatedOnUtc.Value,
                ModifiedOnUtc = migration.ModifiedOnUtc.Value,
                ServiceId = migration.ServiceId,
                OrderId = migration.OrderId,
                CowCode = migration.CowCode,
                CorCode = migration.CorCode,
                CosCode = migration.CosCode,
                MigrationCodeChecksum = migration.MigrationCodeChecksum,
                DirectoryNumbers = DeserializeFiberServiceMigrationDirectoryNumbers(migration.DirectoryNumbers),
                RequestOrderCode = migration.RequestOrderCode,
                SessionCode = migration.SessionCode,
                OppositeOperatorCode = migration.OppositeOperatorCode,
                OppositeOperatorName = migration.OppositeOperatorName,
                RequestedOnUtc = migration.RequestedOnUtc,
                VerificationDeadlineOnUtc = migration.VerificationDeadlineOnUtc,
                StateReasonCode = migration.StateReasonCode,
                StateReasonMessage = migration.StateReasonMessage,
                WorkOrderId = migration.WorkOrderId,
                WorkOrderStatus = (FiberServiceWorkOrderStatus?)migration.WorkOrderStatusId,
                RetriedMigrationId = migration.RetriedMigrationId,
                MigrationAppointmentDate = migration.MigrationAppointmentDate,
                VoiceServiceActivationType = (FiberServiceVoiceActivationType?)migration.VoiceServiceActivationTypeId,
                IsVoiceServiceReadyForPhase3 = migration.VoiceServiceActivationTypeId == null
                    ? null
                    : (bool?)(migration.VoiceServiceActivationTypeId == (int)FiberServiceVoiceActivationType.NewActivation
                            || migration.VoiceServiceProvisioningStatusId == (int)FiberServiceVoiceProvisioningStatus.Activating
                            || migration.VoiceServiceProvisioningStatusId == (int)FiberServiceVoiceProvisioningStatus.ActivationSuccess
                            || migration.VoiceServiceProvisioningStatusId == (int)FiberServiceVoiceProvisioningStatus.ActivationCanceled
                            || migration.VoiceServiceProvisioningStatusId == (int)FiberServiceVoiceProvisioningStatus.Deactivating
                            || migration.VoiceServiceProvisioningStatusId == (int)FiberServiceVoiceProvisioningStatus.DeactivationError
                            || migration.VoiceServiceProvisioningStatusId == (int)FiberServiceVoiceProvisioningStatus.DeactivationSuccess
                            || (migration.VoiceServiceProvisioningStatusId == (int)FiberServiceVoiceProvisioningStatus.ManualActivation && migration.VoiceServiceStatusId == (int)ServiceStatuses.Activating)),
                ConnectivityServiceStatus = (ConnectivityServiceStatus?)migration.ConnectivityServiceStatusId,
                InternalServiceStatus = (ServiceStatuses?)migration.InternalServiceStatusId,
                ActivationWorkOrderStatus = (FiberServiceWorkOrderStatus?)migration.ActivationWorkOrderStatusId,
                OrderCustomerType = (FiberServiceOrderCustomerType?)migration.OrderCustomerTypeId
            }).ToList();

            result.CurrentPage = currentPage;
            result.TotalRecord = (int)totalRecord.Value;

            return result;
        }

        public FiberServiceMigrationResult GetFiberServiceMigrationsEx(DTO.Enums.FiberServiceMigrationType? migrationType = null, int? orderId = null, string resourceId = null, DTO.Enums.FiberServiceWorkOrderStatus? status = null,
                string requestOrderCode = null, int? serviceId = null, int? workOrderId = null, DateTime? requestedOnUtcFrom = null, DateTime? requestedOnUtcTo = null,
                string sortBy = null, string sortMode = null, int? currentPage = null, int? pageSize = null)
        {
            var result = new FiberServiceMigrationResult();

            var totalRecord = new ObjectParameter("TotalRecord", typeof(int));
            var migrations = _arubaDeliveryReadDAL.Context.GetFiberServiceMigrations((int?)migrationType, orderId, resourceId, (int?)status, requestOrderCode, serviceId, workOrderId, requestedOnUtcFrom, requestedOnUtcTo,
                null, null, false, null, sortBy, sortMode, currentPage, pageSize, totalRecord);

            result.Migrations = migrations.Select(migration => new FiberServiceMigration
            {
                MigrationId = migration.MigrationId.Value,
                MigrationType = (FiberServiceMigrationType)migration.MigrationTypeId.Value,
                CreatedOnUtc = migration.CreatedOnUtc.Value,
                ModifiedOnUtc = migration.ModifiedOnUtc.Value,
                ServiceId = migration.ServiceId,
                OrderId = migration.OrderId,
                CowCode = migration.CowCode,
                CorCode = migration.CorCode,
                CosCode = migration.CosCode,
                MigrationCodeChecksum = migration.MigrationCodeChecksum,
                DirectoryNumbers = DeserializeFiberServiceMigrationDirectoryNumbers(migration.DirectoryNumbers),
                RequestOrderCode = migration.RequestOrderCode,
                SessionCode = migration.SessionCode,
                OppositeOperatorCode = migration.OppositeOperatorCode,
                OppositeOperatorName = migration.OppositeOperatorName,
                RequestedOnUtc = migration.RequestedOnUtc,
                VerificationDeadlineOnUtc = migration.VerificationDeadlineOnUtc,
                StateReasonCode = migration.StateReasonCode,
                StateReasonMessage = migration.StateReasonMessage,
                WorkOrderId = migration.WorkOrderId,
                WorkOrderStatus = migration.WorkOrderStatusId != null ? (FiberServiceWorkOrderStatus?)migration.WorkOrderStatusId : null,
                RetriedMigrationId = migration.RetriedMigrationId,
                MigrationAppointmentDate = migration.MigrationAppointmentDate,
                VoiceServiceActivationType = migration.VoiceServiceActivationTypeId != null ? (FiberServiceVoiceActivationType?)migration.VoiceServiceActivationTypeId : null,
                OrderCustomerType = (FiberServiceOrderCustomerType?)migration.OrderCustomerTypeId
            }).ToList();

            result.CurrentPage = currentPage;
            result.TotalRecord = (int)totalRecord.Value;

            return result;
        }

        public FiberServiceMigration GetFiberServiceMigration(DTO.Enums.FiberServiceMigrationType migrationType, string requestOrderCode)
        {
            return GetFiberServiceMigrations(
                migrationType: migrationType,
                requestOrderCode: requestOrderCode
            ).Migrations.FirstOrDefault();
        }

        private List<string> DeserializeFiberServiceMigrationDirectoryNumbers(string serializedNumbers)
        {
            var deserializedNumbers = new List<string>();

            if (!string.IsNullOrWhiteSpace(serializedNumbers))
            {
                deserializedNumbers = serializedNumbers
                    .Split(';')
                    .Select(number => !string.IsNullOrWhiteSpace(number) ? number.Trim() : null)
                    .ToList();
            }

            return deserializedNumbers;
        }

        public FiberServiceNoticeProcessingData GetFiberServiceNoticeProcessingData(int serviceId)
        {
            return _arubaDeliveryReadDAL.Context.GetFiberServiceNoticeProcessingData(serviceId).Select(data => new FiberServiceNoticeProcessingData
            {
                ServiceId = data.ServiceId,
                ActivationAppointmentDate = data.ActivationAppointmentDate,
                FiberServiceType = (FiberServiceType)data.FiberServiceTypeId,
                IsMise = data.IsMise,
                ActivationType = (FiberServiceActivationType)data.ActivationTypeId,
                ActivatingMigrationId = data.ActivatingMigrationId,
                VoiceServiceActivationType = data.FiberServiceVoiceActivationTypeId != null ? (FiberServiceVoiceActivationType?)data.FiberServiceVoiceActivationTypeId : null
            }).SingleOrDefault();
        }

        public string GetAndLockFiberServiceIpAddress(int serviceId, DTO.Enums.FiberServiceIpAddressType ipAddressType, string geocode, DateTime? freedBeforeUtc)
        {
            return _arubaDeliveryFullDAL.Context.GetAndLockFiberServiceIpAddress(serviceId, (int)ipAddressType, geocode, freedBeforeUtc).Single();
        }

        public List<FiberServiceIpAddress> GetFiberServiceIpAddresses(int serviceId)
        {
            return _arubaDeliveryReadDAL.Context.GetFiberServiceIpAddresses(serviceId).Select(ipAddress => new FiberServiceIpAddress
            {
                AddressType = (FiberServiceIpAddressType)ipAddress.IpAddressTypeId,
                Address = ipAddress.IpAddress
            }).ToList();
        }

        public List<FiberServiceAdditionalService> GetFiberServiceAdditionalServices(int fiberServiceId)
        {
            return _arubaDeliveryReadDAL.Context.GetFiberServiceAdditionalServices(fiberServiceId).Select(service => new FiberServiceAdditionalService
            {
                AdditionalServiceId = service.FiberServiceAdditionalServiceId,
                FiberServiceId = service.FiberServiceId,
                AdditionalServiceType = (FiberServiceAdditionalServiceType)service.AdditionalServiceTypeId,
                ServiceStatus = (ServiceStatuses)service.ServiceStatusId,
                ActivatedOnUtc = service.ActivatedOnUtc,
                DeactivatedOnUtc = service.DeactivatedOnUtc,
                DeactivationScheduledOnUtc = service.DeactivationScheduledOnUtc,
                PendingWorkOrderId = service.PendingWorkOrderId,
                FirstBilledOnUtc = service.FirstBilledOnUtc,
                LastBilledOnUtc = service.LastBilledOnUtc,
                AlwaysBillFromDate = service.AlwaysBillFromDate,
                AlwaysBillToDate = service.AlwaysBillToDate,
                BillingAdjustmentOrderItemId = service.BillingAdjustmentOrderItemId,
                ProductCode = service.ProductCode,
                IsExtraBandwidth = service.IsExtraBandwidth,
                PriceListCode = service.PriceListCode,
                LinkedAdditionalServiceId = service.LinkedAdditionalServiceId
            }).ToList();
        }

        public List<FiberServiceAdditionalServiceTypeInfo> GetFiberServiceAdditionalServiceTypes()
        {
            return _arubaDeliveryReadDAL.Context.GetFiberServiceAdditionalServiceTypes().Select(additionalServiceType => new FiberServiceAdditionalServiceTypeInfo
            {
                Type = (FiberServiceAdditionalServiceType)additionalServiceType.FiberServiceAdditionalServiceTypeId,
                ProductCode = additionalServiceType.ProductCode,
                IsExtraBandwidth = additionalServiceType.IsExtraBandwidth
            }).ToList();
        }

        public List<FiberServiceReminder> GetFiberServiceReminders(int serviceId, string reminderCode)
        {
            return _arubaDeliveryReadDAL.Context.GetFiberServiceReminders(serviceId, reminderCode).Select(reminder => new FiberServiceReminder
            {
                ReminderCode = reminder.ReminderCode,
                ReminderContext = reminder.ReminderContext,
                ProcessedOnUtc = reminder.ProcessedOnUtc
            }).ToList();
        }

        public List<FiberServiceAppliedDiscount> GetFiberServiceAppliedDiscounts(int serviceId)
        {
            return _arubaDeliveryReadDAL.Context.GetFiberServiceAppliedDiscounts(serviceId).Select(appliedDiscount => new FiberServiceAppliedDiscount
            {
                AppliedDiscountId = appliedDiscount.FiberServiceAppliedDiscountId,
                DiscountCode = appliedDiscount.DiscountCode,
                PromoName = appliedDiscount.PromoName,
                StartDate = appliedDiscount.StartDate,
                EndDate = appliedDiscount.EndDate,
                IsCurrent = appliedDiscount.IsCurrent,
                IsPromo = appliedDiscount.IsPromo,
                IsVoucher = appliedDiscount.IsVoucher,
                ApplyDuration = appliedDiscount.ApplyDuration,
                AppliedDuration = appliedDiscount.AppliedDuration
            }).ToList();
        }

        public List<FiberServiceActivationProblemTypeResult> GetFiberServiceActivationProblemTypes()
        {
            return _arubaDeliveryReadDAL.Context.GetFiberServiceActivationProblemTypes().Select(activationproblem => new FiberServiceActivationProblemTypeResult()
            {
                FiberServiceActivationProblemTypeId = activationproblem.FiberServiceActivationProblemTypeId,
                Name = activationproblem.Name
            }).ToList();
        }

        public StopGoRow GetFiberServiceActiveStopGo(int serviceId)
        {
            CurrentContractDates currentContractDates;
            try
            {
                currentContractDates = GetCurrentContractDates(serviceId);
            }
            catch
            {
                currentContractDates = null;
            }

            if (currentContractDates == null)
            {
                return null;
            }

            return GetStopGoHistory(serviceId, currentContractDates.ContractStartDate, currentContractDates.ContractEndDate, true)
                .FirstOrDefault(sg => sg.Status == StopGoRowStatus.IsActive);
        }

        private List<StopGoRow> GetStopGoHistory(int serviceId, DateTime startDateContract, DateTime endDateContract, bool excludeStopGoCancelled = true)
        {
            return _arubaDeliveryFullDAL.Context.GetStopGoHistory(serviceId, startDateContract, endDateContract, excludeStopGoCancelled)?
                .Select(stopGoRow => new StopGoRow()
                {
                    Id = stopGoRow.FiberServiceStopGoID,
                    ServiceID = stopGoRow.ServiceID,
                    RadiusProfileId = stopGoRow.FiberServiceProfileID,
                    TotalDaysUsed = stopGoRow.TotalDaysUsed,
                    Status = (StopGoRowStatus)stopGoRow.Status,
                    Discount = stopGoRow.Discount,
                    IDOrder = stopGoRow.IDOrder,
                    StartDate = stopGoRow.StartDateOnUtc,
                    StopDate = stopGoRow.EndDateOnUtc,
                    CreationDate = stopGoRow.CreationDateOnUtc,
                    RadiusProcessedDate = stopGoRow.RadiusProcessedDateOnUtc,
                    CancellationDate = stopGoRow.CancellationDateOnUtc,
                    BilledDate = stopGoRow.BilledDateOnUtc
                })
                .ToList();
        }

        private List<StopGoContabilizzatoRow> GetStopGoContabilizzati(int serviceId)
        {
            return _arubaDeliveryFullDAL.Context.GetStopGoContabilizzati(serviceId)?
                .Select(stopGoContabilizzatoRow => new StopGoContabilizzatoRow()
                {
                    Id = stopGoContabilizzatoRow.FiberServiceStopGoID,
                    ServiceID = stopGoContabilizzatoRow.ServiceID,
                    Discount = stopGoContabilizzatoRow.Discount,
                    StartDate = stopGoContabilizzatoRow.StartDateOnUtc,
                    StopDate = stopGoContabilizzatoRow.EndDateOnUtc,
                    CreationDate = stopGoContabilizzatoRow.CreationDateOnUtc,
                    BilledDate = stopGoContabilizzatoRow.BilledDateOnUtc,
                    IDOrder = stopGoContabilizzatoRow.IDOrder
                })
                .ToList();
        }

        public List<StopGoItemRenewal> GetFiberServiceRenewals()
        {
            return _arubaDeliveryFullDAL.Context.GetFiberServiceRenewalStopAndGo()
                    .Select(stopGoRow => new StopGoItemRenewal()
                    {
                        ServiceId = stopGoRow.ServiceID,
                        RenewContractDate = stopGoRow.RenewContractDate
                    })
                    .ToList();
        }

        public StopGoRow GetFiberServiceStopGo(int stopGoId)
        {
            return _arubaDeliveryFullDAL.Context.GetFiberServiceStopGo(stopGoId)
                .Select(stopGoRow => new StopGoRow()
                {
                    Id = stopGoRow.FiberServiceStopGoID,
                    StartDate = stopGoRow.StartDateOnUtc,
                    StopDate = stopGoRow.EndDateOnUtc,
                    CreationDate = stopGoRow.CreationDateOnUtc,
                    CancellationDate = stopGoRow.CancellationDateOnUtc,
                    RadiusProfileId = stopGoRow.FiberServiceProfileID,
                    RadiusProcessedDate = stopGoRow.RadiusProcessedDateOnUtc,
                    TotalDaysUsed = stopGoRow.TotalDaysUsed,
                    ServiceID = stopGoRow.ServiceID
                })
                .FirstOrDefault();
        }

        public ProgramFiberServiceStopGoResult ProgramStopGo(int serviceId, DateTime startDateRequested /*, DateTime endDate*/)
        {
            var totalDaysAvailable = TimeSpan.FromDays(ConfigurationManager.AppSettings.Get("DayOfStopGoFiberService").ToInt(30));
            var oneSecond = TimeSpan.FromSeconds(1);

            if (serviceId <= 0)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBEROPERATION_SERVICENOTSPECIFIED);
            }

            var startDateLocal = DateTime.SpecifyKind(startDateRequested, DateTimeKind.Local);
            var endDateLocal = startDateLocal + totalDaysAvailable - oneSecond;

            var startDateUtc = startDateLocal.ToUniversalTime();
            var endDateUtc = endDateLocal.ToUniversalTime();

            if (startDateUtc <= DateTime.UtcNow)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_PROGRAMMSTOPGO_STARTDATENOTVALID);
            }

            if (endDateUtc < startDateUtc)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_PROGRAMMSTOPGO_ENDDATENOTVALID);
            }

            var fiberService = GetFiberService(serviceId);
            if (fiberService == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBEROPERATION_SERVICENOTEXIST);
            }

            if (fiberService.ProfileId == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_PROGRAMMSTOPGO_PROFILEIDNOTVALID);
            }

            var summary = GetStopGoSummary(serviceId);

            if (!summary.IsStopGoAvailable)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_STOPGO_NOT_AVAILABLE);
            }

            if (summary.StartContractDate.Date == startDateLocal.Date)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_PROGRAMMSTOPGO_STARTDATE_NOTVALID);
            }

            DateTime lastDatePossible = summary.StopContractDate.AddDays(-31);
            if (startDateUtc.Date > lastDatePossible.Date)
            {
                int daysBeforeTheRenewal = (summary.StopContractDate - startDateUtc).Days;
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_PROGRAMMSTOPGO_STARTDATE_NOT_VALID.AddPar(daysBeforeTheRenewal));
            }

            if (summary.CurrentStopGoId.HasValue)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_PROGRAMMSTOPGO_STOPGOALREADYEXISTS);
            }

            int stopGoId = InsertFiberServiceStopGo(serviceId, startDateUtc, endDateUtc, fiberService.ProfileId.Value);

            if (stopGoId <= 0)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_INSERT_STOPGO);
            }

            return new ProgramFiberServiceStopGoResult()
            {
                FiberServiceStopGoId = stopGoId
            };
        }

        private bool IsStopGoAvailable(FiberService fiberService)
        {
            if (fiberService == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBEROPERATION_SERVICENOTEXIST);
            }

            return fiberService.EnableStopGo;
        }

        public DeleteFiberStopGoResult DeleteStopGo(int stopGoId, string cancellationUser, string userRole)
        {
            var stopGo = this.GetFiberServiceStopGo(stopGoId);
            if (stopGo == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBEROPERATION_STOPGONOTVALID);
            }

            DateTime oldStopDate = stopGo.StopDate;
            DateTime cancellationDate = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, DateTime.UtcNow.Day, 23, 59, 59, DateTimeKind.Local)
                                            .ToUniversalTime();
            this.DeleteFiberServiceStopGo(stopGoId, cancellationDate, cancellationUser, userRole);

            stopGo = this.GetFiberServiceStopGo(stopGoId);
            if (stopGo.CancellationDate == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_CANCELL_STOPGO);
            }

            return new DeleteFiberStopGoResult();
        }

        public int InsertFiberServiceStopGo(int serviceId, DateTime startDate, DateTime endDate, int profileId)
        {
            return _arubaDeliveryFullDAL.Context.InsertFiberServiceStopGo(serviceId, startDate, endDate, profileId).Select(sg => sg.StopGoID).FirstOrDefault();
        }

        public void DeleteFiberServiceStopGo(int stopGoId, DateTime cancellationDate, string cancellationUser, string userRole)
        {
            _arubaDeliveryFullDAL.Context.CancelPeriodOfFiberServiceStopGo(stopGoId, cancellationDate, cancellationUser, userRole);
        }

        public StopGoDetails GetStopGoSummary(int serviceId, bool legacyBehavior = false)
        {
            if (serviceId <= 0)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBEROPERATION_SERVICENOTSPECIFIED);
            }

            var fiberService = GetFiberService(serviceId);
            if (fiberService == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBEROPERATION_SERVICENOTEXIST);
            }

            var currentContractDates = GetCurrentContractDates(serviceId);
            if (currentContractDates == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_CONTRACT_NOTVALID);
            }

            var historyStopGo = GetStopGoHistory(serviceId, currentContractDates.ContractStartDate, currentContractDates.ContractEndDate);

            var technoCommReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
            var commReadModelInterface = new COMM_ReadModelInterface(UserContext);

            var discountProductCode = ConfigurationManager.AppSettings.Get("Fiber.StopGoDiscountProductCode").ToStringEx("FIBER_ADDON_DISCOUNTSTOPGO");
            var discountIdArticolo = commReadModelInterface.GetTechnorailArticleIdByCommSysProductCode(discountProductCode).Value;

            var details = new StopGoDetails()
            {
                StartContractDate = DateTime.SpecifyKind(currentContractDates.ContractStartDate, DateTimeKind.Utc),
                StopContractDate = DateTime.SpecifyKind(currentContractDates.ContractEndDate, DateTimeKind.Utc),
                IsStopGoAvailable = IsStopGoAvailable(fiberService),

                HistoryStopGo = historyStopGo?.Select(stopGoItem =>
                {
                    decimal? percentualeIva = null;
                    if (stopGoItem.Discount.HasValue)
                        percentualeIva = technoCommReadModelInterface.GetInfoOfOrder(stopGoItem.IDOrder.Value, discountIdArticolo).PercentualeIVA;

                    decimal? discountValue = null;
                    if (stopGoItem.Discount.HasValue && percentualeIva.HasValue)
                        discountValue = stopGoItem.Discount.Value * percentualeIva.Value;

                    var startDateUtc = DateTime.SpecifyKind(stopGoItem.StartDate, DateTimeKind.Utc);
                    var stopDateUtc = DateTime.SpecifyKind(stopGoItem.StopDate, DateTimeKind.Utc);

                    return new StopGo()
                    {
                        Id = stopGoItem.Id,
                        CreationDate = DateTime.SpecifyKind(stopGoItem.CreationDate, DateTimeKind.Utc),
                        StartDate = legacyBehavior ? startDateUtc : DateTime.SpecifyKind(startDateUtc.ToLocalTime(), DateTimeKind.Utc),
                        StopDate = legacyBehavior ? stopDateUtc : DateTime.SpecifyKind(stopDateUtc.ToLocalTime(), DateTimeKind.Utc),
                        TotalDaysUsed = stopGoItem.TotalDaysUsed,
                        Status = stopGoItem.Status,
                        DiscountValue = discountValue,
                        IsDeleted = stopGoItem.CancellationDate != null,
                        BilledDate = stopGoItem.BilledDate
                    };
                }).ToList(),
                CurrentStopGoId = historyStopGo?.FirstOrDefault(sg => sg.Status != StopGoRowStatus.Undefined && sg.Status != StopGoRowStatus.IsDoneInThePast)?.Id
            };

            return details;
        }

        public CurrentContractDates GetCurrentContractDates(int serviceId)
        {
            try
            {
                var result = _arubaDeliveryFullDAL.Context.GetDateCurrentContractFiberService(serviceId).FirstOrDefault();
                if (result != null)
                {
                    return new CurrentContractDates()
                    {
                        ContractStartDate = result.CurrentStartDateContract,
                        ContractEndDate = result.CurrentStopDateContract,
                        FirstContractStartDate = result.FirstStartDateContract
                    };
                }
            }
            catch
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_CONTRACT_NOTVALID);
            }
            return null;
        }

        public int UpdateStopGoWithRadiusResponse(int stopGoId, int radiusResponse)
        {
            return _arubaDeliveryFullDAL.Context.UpdateStopGoWithRadiusResponse(stopGoId, radiusResponse);
        }

        public List<StopGoItemToProcessOnRadius> GetStopGoToProcessOnRadius()
        {
            return _arubaDeliveryReadDAL.Context.GetStopGoToProcessOnRadius().Select(data => new StopGoItemToProcessOnRadius
            {
                StopGoId = data.StopGoId,
                ServiceId = data.ServiceId,
                StartDate = data.StartDateOnUtc,
                EndDate = data.EndDateOnUtc,
                RadiusOperation = (StopGoRadiusOperation)data.RadiusOperation,
                OFServiceId = data.OFServiceId,
                RadiusProfileCode = data.RadiusProfileCode,
                CancellationDate = data.CancellationDateOnUtc
            }).ToList();
        }

        public StopGoContabilizzatoDetails GetStopGoBilled(int serviceId)
        {
            var discountProductCode = ConfigurationManager.AppSettings.Get("Fiber.StopGoDiscountProductCode").ToStringEx("FIBER_ADDON_DISCOUNTSTOPGO");

            if (serviceId <= 0)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBEROPERATION_SERVICENOTSPECIFIED);
            }

            var fiberService = this.GetFiberService(serviceId);
            if (fiberService == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBEROPERATION_SERVICENOTEXIST);
            }

            var listOfStopGoAccounted = this.GetStopGoContabilizzati(serviceId);

            var stopGoContabilizzatoDetails = new StopGoContabilizzatoDetails();
            stopGoContabilizzatoDetails.StopGoContabilizzato = new List<StopGoContabilizzato>();

            if (listOfStopGoAccounted.Count > 0)
            {
                var technoCommReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
                var commReadModelInterface = new COMM_ReadModelInterface(UserContext);

                var discountIdArticolo = commReadModelInterface.GetTechnorailArticleIdByCommSysProductCode(discountProductCode).Value;

                foreach (StopGoContabilizzatoRow stopGoAccounted in listOfStopGoAccounted)
                {
                    if (stopGoAccounted.IDOrder.HasValue)
                    {
                        var infoOfOrder = technoCommReadModelInterface.GetInfoOfOrder(stopGoAccounted.IDOrder.Value, discountIdArticolo);
                        var currentStopGoContabilizzato = new StopGoContabilizzato
                        {
                            Id = stopGoAccounted.Id,
                            StartDate = stopGoAccounted.StartDate,
                            StopDate = stopGoAccounted.StopDate,
                            DiscountValue = stopGoAccounted.Discount * infoOfOrder.PercentualeIVA,
                            CreationDate = stopGoAccounted.CreationDate,
                            BilledDate = stopGoAccounted.BilledDate,
                            IDOrder = stopGoAccounted.IDOrder.Value,
                            EvesioneDate = infoOfOrder.DataEvasione,
                            StartCompetenceDate = infoOfOrder.DataInizioCompetenza,
                            StopCompetenceDate = infoOfOrder.DataFineCompetenza
                        };
                        stopGoContabilizzatoDetails.StopGoContabilizzato.Add(currentStopGoContabilizzato);
                    }
                }
            }

            return stopGoContabilizzatoDetails;
        }

        public FiberServiceSvlanResult GetFiberServiceSvlans(string pop, string kit, int? svlan, DTOEnums.FiberServiceConnectionType? connectionType, string sortBy = null, string sortMode = null, int? currentPage = null, int? pageSize = null)
        {
            var result = new FiberServiceSvlanResult();

            var totalRecord = new ObjectParameter("TotalRecord", typeof(int));
            var svlans = _arubaDeliveryReadDAL.Context.GetFiberServiceSvlans(pop, kit, svlan, (int?)connectionType, sortBy, sortMode, currentPage, pageSize, totalRecord);

            result.Svlans = svlans.Select(svlanInfo => new FiberServiceSvlan
            {
                Pop = svlanInfo.Pop,
                Kit = svlanInfo.Kit,
                Svlan = svlanInfo.Svlan.Value,
                Provider = (FiberServiceProvider)svlanInfo.ProviderId.Value,
                ConnectionType = (FiberServiceConnectionType)svlanInfo.ConnectionTypeId.Value,
                IsActive = svlanInfo.IsActive.Value,
                Priority = svlanInfo.Priority.Value
            }).ToList();

            result.CurrentPage = currentPage;
            result.TotalRecord = (int)totalRecord.Value;

            return result;
        }

        public FiberServiceSvlanProvisioningResult GetFiberServiceSvlansProvisioning(string pop, string kit, int? svlan, string sortBy = null, string sortMode = null, int? currentPage = null, int? pageSize = null)
        {
            var result = new FiberServiceSvlanProvisioningResult();

            var totalRecord = new ObjectParameter("TotalRecord", typeof(int));
            var svlans = _arubaDeliveryReadDAL.Context.GetFiberServiceSvlansProvisioning(pop, kit, svlan, sortBy, sortMode, currentPage, pageSize, totalRecord).ToList();

            result.Svlans = svlans.Select(svlanInfo => new FiberServiceSvlanProvisioning
            {
                Pop = svlanInfo.Pop,
                Kit = svlanInfo.Kit,
                Svlan = svlanInfo.Svlan,
                DeliveryPop = svlanInfo.DeliveryPop,
                ProvisioningRequestCode = svlanInfo.ProvisioningRequestCode,
                ProvisioningOrderCode = svlanInfo.ProvisioningOrderCode,
                ProvisioningRequestType = svlanInfo.ProvisioningRequestType,
                ProvisioningStatus = svlanInfo.ProvisioningStatus,
                ProvisioningRequestedOn = svlanInfo.ProvisioningRequestedOn.Value,
                ProvisioningCompletedOn = svlanInfo.ProvisioningCompletedOn
            }).ToList();

            if (svlans.Count > 0)
            {
                result.LastImportedFilename = svlans.First().ImportedFilename;
                result.LastUpdateDateOnUtc = (DateTime?)svlans.Max(svlanInfo => svlanInfo.ImportedOnUtc);
            }

            result.CurrentPage = currentPage;
            result.TotalRecord = (int)totalRecord.Value;

            return result;
        }

        public List<FiberServiceKitProvisioning> GetFiberServiceKitsProvisioning()
        {
            return _arubaDeliveryReadDAL.Context.GetFiberServiceKitsProvisioning().Select(svlanInfo => new FiberServiceKitProvisioning
            {
                Kit = svlanInfo.Kit,
                ProvinceCode = svlanInfo.ProvinceCode
            }).ToList();
        }

        public FiberServiceSvlanToImportResult GetFiberServiceSvlansToImport()
        {
            var result = new FiberServiceSvlanToImportResult();

            result.Svlans = _arubaDeliveryReadDAL.Context.GetFiberServiceSvlansToImport().Select(svlanInfo => new FiberServiceSvlanToImport
            {
                Pop = svlanInfo.Pop,
                Kit = svlanInfo.Kit,
                Svlan = svlanInfo.Svlan.Value
            }).ToList();

            return result;
        }

        public UpdateFiberServiceVoiceProvisioningResult UpdateFiberServiceVoiceProvisioning(int serviceID, string migrationCode, DTOEnums.ServiceStatus status,
                                                                                             string clientID, string phoneNumber, string uri,
                                                                                             bool IsNumberPortability)
        {
            UpdateFiberServiceVoiceProvisioningResult result = new UpdateFiberServiceVoiceProvisioningResult();

            var fiberServiceVoiceData = _arubaDeliveryFullDAL.Context.GetFiberServiceVoice(serviceID, null).FirstOrDefault();
            if (fiberServiceVoiceData == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_FIBERSERVICE_VOICENOTPRESENT);
            }

            int activationTypeId = IsNumberPortability ? 2 : 1;

            _arubaDeliveryFullDAL.Context.UpdateFiberServiceVoiceProvisioning(fiberServiceVoiceData.VoiceId, phoneNumber, (int)status, clientID, uri, migrationCode, activationTypeId);

            if (status == DTOEnums.ServiceStatus.Active)
            {
                _arubaDeliveryFullDAL.Context.SetFiberServiceAdditionalServiceActivation(fiberServiceVoiceData.VoiceId, (int)DTOEnums.ServiceStatus.Active, DateTime.UtcNow, null);
            }

            return result;
        }

        public FiberServiceVoice GetFiberServiceVoice(int? serviceId = null, string messageNetUserId = null)
        {
            return _arubaDeliveryReadDAL.Context.GetFiberServiceVoice(serviceId, messageNetUserId).Select(service => new FiberServiceVoice
            {
                VoiceAdditionalServiceId = service.VoiceId,
                ServiceId = service.ServiceID,
                PhoneNumber = service.PhoneNumber,
                MigrationCode = service.MigrationCode,
                MessageNetUserId = service.MessageNetUserId,
                MessageNetUri = service.MessageNetUri,
                VoiceServiceStatus = (ServiceStatuses)service.ServiceStatus,
                VoiceServiceActivationType = (FiberServiceVoiceActivationType)service.FiberServiceVoiceActivationTypeId,
                RequestedFrom = (TypologyRequestedFrom)service.RequestedFrom,
                VoiceProfileId = service.FiberServiceVoiceProfileId,
                ProvisioningStatus = (FiberServiceVoiceProvisioningStatus?)service.FiberServiceVoiceProvisioningStatusId,
                NumberPortabilityId = service.NumberPortabilityId,
                ServiceCustomerDocumentId = service.ServiceCustomerDocumentId,
                AssignedPhoneNumber = service.AssignedPhoneNumber
            }).SingleOrDefault();
        }

        public List<FiberServiceVoiceBasicInfo> GetFiberServiceVoices(string assignedPhoneNumber = null)
        {
            return _arubaDeliveryReadDAL.Context.GetFiberServiceVoices(assignedPhoneNumber).Select(service => new FiberServiceVoiceBasicInfo
            {
                VoiceAdditionalServiceId = service.FiberServiceAdditionalServiceId,
                FiberServiceId = service.FiberServiceId
            }).ToList();
        }

        public List<FiberServiceAppliedExtraCost> GetFiberServiceAppliedExtraCosts(int serviceId)
        {
            return _arubaDeliveryReadDAL.Context.GetFiberServiceAppliedExtraCosts(serviceId).Select(appliedExtraCost => new FiberServiceAppliedExtraCost
            {
                ExtraCostTypeId = appliedExtraCost.FiberServiceExtraCostTypeId,
                ProductCode = appliedExtraCost.ProductCode,
                ApplyDuration = appliedExtraCost.ApplyDuration,
                IsCurrent = appliedExtraCost.IsCurrent,
                IsAccountable = appliedExtraCost.IsAccountable,
                AppliedDuration = appliedExtraCost.AppliedDuration
            }).ToList();
        }

        public List<FiberServiceExtraCostTypeInfo> GetFiberServiceExtraCostTypes()
        {
            return _arubaDeliveryReadDAL.Context.GetFiberServiceExtraCostTypes().Select(info => new FiberServiceExtraCostTypeInfo
            {
                ExtraCostTypeId = info.FiberServiceExtraCostTypeId,
                Type = (FiberServiceExtraCostType)info.FiberServiceExtraCostTypeId,
                ProductCode = info.ProductCode,
                ParentProductCode = info.ParentProductCode,
                ApplyDuration = info.ApplyDuration,
                IsAccountable = info.IsAccountable
            }).ToList();
        }

        public List<FiberServiceTypeInfo> GetFiberServiceTypes()
        {
            return _arubaDeliveryReadDAL.Context.GetFiberServiceTypes().Select(type => new FiberServiceTypeInfo
            {
                TypeId = type.Id,
                Type = (FiberServiceType)type.Id,
                Code = type.Code,
                Description = type.Description,
                DefaultContractDurationMonths = type.DefaultContractDurationMonths,
                IsMise = type.IsMise,
                IsVoiceIncluded = type.VoiceIncluded,
                IsStaticIpv4Included = type.IsStaticIpv4Included,
                InitialVoiceProfileId = type.InitialVoiceProfileId
            }).ToList();
        }

        public string GetFiberServicePopByProvinceCode(FiberServiceConnectionType connectionType, string provinceCode)
        {
            return _arubaDeliveryReadDAL.Context.GetFiberServicePopByProvinceCode((int)connectionType, provinceCode).SingleOrDefault();
        }

        public List<FiberServiceKitPop> GetFiberServiceKitPops(string pop = null)
        {
            return _arubaDeliveryReadDAL.Context.GetFiberServiceKitPops(pop).Select(data => new FiberServiceKitPop
            {
                Kit = data.Kit,
                Pop = data.Pop,
                ProvisioningPort = data.ProvisioningPort
            }).ToList();
        }

        public List<FiberServiceIdsInfo> GetFiberServiceIds(int? serviceId = null, string ofResourceId = null, string ofServiceId = null, string cosCode = null, string fwe2eId = null, bool? includeDismissedExternalIds = true)
        {
            return _arubaDeliveryReadDAL.Context.GetFiberServiceIds(serviceId, ofResourceId, ofServiceId, cosCode, fwe2eId, includeDismissedExternalIds).Select(info => new FiberServiceIdsInfo
            {
                ServiceId = info.ServiceId,
                OFResourceId = info.OFResourceId,
                OFServiceId = info.OFServiceId,
                CosCode = info.CosCode,
                FWe2eId = info.FWe2eId
            }).ToList();
        }

        public List<FiberServiceConnectionTypeInfo> GetFiberServiceConnectionTypes()
        {
            return _arubaDeliveryReadDAL.Context.GetFiberServiceConnectionTypes().Select(type => new FiberServiceConnectionTypeInfo
            {
                Type = (FiberServiceConnectionType)type.FiberServiceConnectionTypeId,
                Code = type.Code,
                Name = type.Name,
                Provider = (FiberServiceProvider)type.FiberServiceProviderId,
                Technology = (FiberServiceTechnology)type.FiberServiceTechnologyId
            }).ToList();
        }

        public List<FiberServiceVoiceProvisioning> GetFiberServiceVoicesProvisioning()
        {
            return _arubaDeliveryReadDAL.Context.GetFiberServiceVoicesProvisioning()
                .Select(voice => new FiberServiceVoiceProvisioning
                {
                    ServiceId = voice.ServiceId,
                    ProvisioningType = (FiberServiceVoiceProvisioningType)voice.ProvisioningType,
                }).ToList();
        }

        public MigrationKitGetFilterDataResponse GetMigrationKitFilterData()
        {
            MigrationKitGetFilterDataResponse result = new MigrationKitGetFilterDataResponse();

            var serviceStatusesFilter = ConfigurationManager.AppSettings["FiberService.MigrationKit.ServiceStatusesFilter"].Split(';');
            var workOrderStatusesFilter = ConfigurationManager.AppSettings["FiberService.MigrationKit.WorkOrderStatusesFilter"].Split(';');

            result.Providers = new List<MigrationKitProvider>
            {
                new MigrationKitProvider { Id = (int)FiberServiceProvider.OpenFiber, Name = nameof(FiberServiceProvider.OpenFiber) }
            };

            // ServiceStatuses
            result.ServiceStatuses = new List<MigrationKitServiceStatus>();

            var serviceStatusValues = Enum.GetValues(typeof(ConnectivityServiceStatus));
            foreach (var value in serviceStatusValues)
            {
                var name = Enum.GetName(typeof(ConnectivityServiceStatus), value);
                result.ServiceStatuses.Add(new MigrationKitServiceStatus
                {
                    Id = (int)value,
                    Name = name,
                    VisibleInMigrationLineFilter = serviceStatusesFilter.Contains(((int)value).ToString())
                });
            }

            // Regions
            result.Regions = new List<MigrationKitRegion>();

            var regions = _arubaCommSyssReadDAL.Context.GetRegions("IT").Select(r => new Regioni()
            {
                RegioneID = r.RegionID,
                CountryID = r.CountryID,
                NameEnglish = r.NameEnglish,
            }).ToList();

            var provinces = _arubaCommSyssReadDAL.Context.GetProvinces("IT").Select(p => new Province()
            {
                CountryID = p.CountryID,
                NameEnglish = p.NameEnglish,
                Code = p.Code,
                ProvinceID = p.ProvinceID,
                RegionID = p.RegionID,
            }).ToList();

            foreach (var region in regions)
            {
                var migrationKitRegion = new MigrationKitRegion
                {
                    Id = region.RegioneID,
                    Name = region.NameEnglish,
                    Provinces = new List<MigrationKitProvince>()
                };

                var regionProvinces = provinces.Where(p => p.RegionID == region.RegioneID).OrderBy(p => p.NameEnglish);
                foreach (var province in regionProvinces)
                {
                    migrationKitRegion.Provinces.Add(new MigrationKitProvince
                    {
                        Id = province.ProvinceID,
                        Code = province.Code,
                        Name = province.NameEnglish
                    });
                }

                result.Regions.Add(migrationKitRegion);
            }

            // MigrationStatuses
            result.MigrationStatuses = new List<MigrationKitStatus>();

            var workOrderStatusValues = Enum.GetValues(typeof(FiberServiceWorkOrderStatus));
            foreach (var value in workOrderStatusValues)
            {
                if (workOrderStatusesFilter.Contains(((int)value).ToString()))
                {
                    var name = Enum.GetName(typeof(FiberServiceWorkOrderStatus), value);
                    result.MigrationStatuses.Add(new MigrationKitStatus
                    {
                        Id = (int)value,
                        Name = name
                    });
                }
            }

            return result;
        }

        public List<MigrationKitEligibleFiberServiceRow> MigrationKitGetEligibleFiberServices(int? providerId, int? serviceId, int? serviceStatus, int? regionId, string provinceCode, int popFilterType, string popFilter, string kit, int? svlan, int? cvlan)
        {
            return _arubaDeliveryReadDAL.Context.MigrationKitGetEligibleFiberServices(providerId, serviceId, serviceStatus, regionId, provinceCode, popFilterType, popFilter, kit, svlan, cvlan)?
                .Select(mKEligibleFiberServices => new MigrationKitEligibleFiberServiceRow()
                {
                    ProviderId = mKEligibleFiberServices.FiberServiceProviderId,
                    ServiceId = mKEligibleFiberServices.ServiceId,
                    OrderId = mKEligibleFiberServices.OrderID,
                    ServiceStatus = (ConnectivityServiceStatus)mKEligibleFiberServices.ConnectivityServiceStatusId,
                    RegionId = mKEligibleFiberServices.RegionID,
                    ProvinceCode = mKEligibleFiberServices.ProvinceCode,
                    Pop = mKEligibleFiberServices.Pop,
                    Kit = mKEligibleFiberServices.Kit,
                    Svlan = mKEligibleFiberServices.Svlan,
                    Cvlan = mKEligibleFiberServices.Cvlan,
                    DefaultKit = mKEligibleFiberServices.DefaultKit
                })
                .ToList();
        }

        public MigrationKitGetEligibleFiberServicesResponse GetMigrationKitEligibleFiberServicesPaginated(int currentPage, int pageSize, int? providerId, int? serviceId, int? serviceStatus, int? regionId, string provinceCode, int popFilterType, string popFilter, string kit, int? svlan, int? cvlan)
        {
            var result = new MigrationKitGetEligibleFiberServicesResponse();
            var dati = MigrationKitGetEligibleFiberServices(providerId, serviceId, serviceStatus, regionId, provinceCode, popFilterType, popFilter, kit, svlan, cvlan);

            result.CurrentPage = currentPage;
            result.TotalServices = dati.Count;

            result.Services = new List<MigrationKitEligibleFiberService>();
            foreach (var dato in dati.Skip(currentPage * pageSize).Take(pageSize))
            {
                result.Services.Add(new MigrationKitEligibleFiberService
                {
                    ProviderId = dato.ProviderId,
                    ServiceId = dato.ServiceId,
                    ServiceStatus = dato.ServiceStatus,
                    RegionId = dato.RegionId,
                    ProvinceCode = dato.ProvinceCode,
                    Pop = dato.Pop,
                    Kit = dato.Kit,
                    Svlan = dato.Svlan ?? 0,
                    Cvlan = dato.Cvlan ?? 0,
                    DefaultKit = dato.DefaultKit
                });
            }

            return result;
        }

        public List<MigrationKitGetMigrationListsRow> GetMigrationKitLists(string name, int? providerId, DateTime? creationDate, int? lineServiceID, int? lineMigrationStatus, int? lineRegionId, string lineProviceCode, string linePop, string lineSourceKit, int? lineSourceSvlan, int? lineSourceCvlan, string lineTargetKit, int? lineTargetSvlan, int? lineTargetCvlan)
        {
            return _arubaDeliveryReadDAL.Context.MigrationKitGetMigrationLists(name, providerId, creationDate, lineServiceID, lineMigrationStatus, lineRegionId, lineProviceCode, linePop, lineSourceKit, lineSourceSvlan, lineSourceCvlan, lineTargetKit, lineTargetSvlan, lineTargetCvlan)?
                  .Select(mKGetMigrationLists => new MigrationKitGetMigrationListsRow()
                  {
                      MigrationKitListId = mKGetMigrationLists.MigrationKitListId,
                      Name = mKGetMigrationLists.Name,
                      FiberServiceProviderId = mKGetMigrationLists.FiberServiceProviderId,
                      Description = mKGetMigrationLists.Description,
                      WorkOrdersCreationStatusId = mKGetMigrationLists.WorkOrdersCreationStatusId,
                      CreatedOnUtc = mKGetMigrationLists.CreatedOnUtc,
                      TotalLines = mKGetMigrationLists.TotalLines,
                      SummaryInMigration = mKGetMigrationLists.SummaryInMigration,
                      SummaryMigrated = mKGetMigrationLists.SummaryMigrated,
                      SummaryInError = mKGetMigrationLists.SummaryInError,
                      SummaryToBeMigrated = mKGetMigrationLists.TotalLines - mKGetMigrationLists.SummaryInMigration - mKGetMigrationLists.SummaryMigrated - mKGetMigrationLists.SummaryInError
                  })
                  .ToList();
        }

        public MigrationKitGetListsResponse GetMigrationKitListsPaginated(int currentPage, int pageSize, string name, int? providerId, DateTime? creationDate, int? lineServiceID, int? lineMigrationStatus, int? lineRegionId, string lineProviceCode, string linePop, string lineSourceKit, int? lineSourceSvlan, int? lineSourceCvlan, string lineTargetKit, int? lineTargetSvlan, int? lineTargetCvlan)
        {
            var result = new MigrationKitGetListsResponse();
            var dati = this.GetMigrationKitLists(name, providerId, creationDate, lineServiceID, lineMigrationStatus, lineRegionId, lineProviceCode, linePop, lineSourceKit, lineSourceSvlan, lineSourceCvlan, lineTargetKit, lineTargetSvlan, lineTargetCvlan);

            result.CurrentPage = currentPage;
            result.Lists = new List<MigrationKitGetListResponse>();
            foreach (var dato in dati.Skip(currentPage * pageSize).Take(pageSize))
            {
                result.Lists.Add(new MigrationKitGetListResponse
                {
                    Id = dato.MigrationKitListId,
                    Name = dato.Name,
                    ProviderId = dato.FiberServiceProviderId,
                    Description = dato.Description,
                    WorkOrderCreationStatusId = dato.WorkOrdersCreationStatusId,
                    CreationDate = dato.CreatedOnUtc,
                    TotalLines = dato.TotalLines ?? 0,
                    SummaryToBeMigrated = dato.SummaryToBeMigrated ?? 0,
                    SummaryInMigration = dato.SummaryInMigration ?? 0,
                    SummaryMigrated = dato.SummaryMigrated ?? 0,
                    SummaryInError = dato.SummaryInError ?? 0
                });
            }

            result.TotalLists = result.Lists.Count;

            return result;
        }

        public MigrationKitGetMigrationListsRow GetMigrationKitListByListId(int listId)
        {
            return _arubaDeliveryReadDAL.Context.MigrationKitGetMigrationList(listId)?
                    .Select(mKGetMigrationList => new MigrationKitGetMigrationListsRow()
                    {
                        MigrationKitListId = mKGetMigrationList.MigrationKitListId,
                        Name = mKGetMigrationList.Name,
                        FiberServiceProviderId = mKGetMigrationList.FiberServiceProviderId,
                        Description = mKGetMigrationList.Description,
                        WorkOrdersCreationStatusId = mKGetMigrationList.WorkOrdersCreationStatusId,
                        SourceFileName = mKGetMigrationList.SourceFileName,
                        CreatedOnUtc = mKGetMigrationList.CreatedOnUtc,
                        IsDeleted = mKGetMigrationList.IsDeleted,
                        TotalLines = mKGetMigrationList.TotalLines,
                        SummaryInMigration = mKGetMigrationList.SummaryInMigration,
                        SummaryMigrated = mKGetMigrationList.SummaryMigrated,
                        SummaryInError = mKGetMigrationList.SummaryInError,
                        SummaryToBeMigrated = mKGetMigrationList.TotalLines - mKGetMigrationList.SummaryInMigration - mKGetMigrationList.SummaryMigrated - mKGetMigrationList.SummaryInError
                    }).FirstOrDefault();
        }

        public MigrationKitGetListResponse GetMigrationKitList(int listId)
        {
            MigrationKitGetListResponse result = new MigrationKitGetListResponse();
            var datiDB = this.GetMigrationKitListByListId(listId);
            if (datiDB != null)
            {
                result = new MigrationKitGetListResponse
                {
                    Id = datiDB.MigrationKitListId,
                    Name = datiDB.Name,
                    ProviderId = datiDB.FiberServiceProviderId,
                    Description = datiDB.Description,
                    WorkOrderCreationStatusId = datiDB.WorkOrdersCreationStatusId,
                    SourceFileName = datiDB.SourceFileName,
                    CreationDate = datiDB.CreatedOnUtc,
                    TotalLines = datiDB.TotalLines ?? 0,
                    SummaryToBeMigrated = datiDB.SummaryToBeMigrated ?? 0,
                    SummaryInMigration = datiDB.SummaryInMigration ?? 0,
                    SummaryMigrated = datiDB.SummaryMigrated ?? 0,
                    SummaryInError = datiDB.SummaryInError ?? 0
                };
            }
            return result;
        }

        public List<MigrationKitGetMigrationLineRow> GetMigrationKitLines(int? listId, int? serviceId, int? serviceStatus, int? migrationStatus, int? regionId, string provinceCode, string pop, string sourceKit, int? sourceSvlan, int? sourceCvlan, string targetKit, int? targetSvlan, int? targetCvlan)
        {
            return _arubaDeliveryReadDAL.Context.MigrationKitGetMigrationLines(listId, serviceId, serviceStatus, migrationStatus, regionId, provinceCode, pop, sourceKit, sourceSvlan, sourceCvlan, targetKit, targetSvlan, targetCvlan)?
                  .Select(mKGetMigrationLine => new MigrationKitGetMigrationLineRow()
                  {
                      MigrationKitListId = mKGetMigrationLine.MigrationKitListId,
                      MigrationKitLineId = mKGetMigrationLine.MigrationKitLineId,
                      FiberServiceId = mKGetMigrationLine.FiberServiceId,
                      ConnectivityServiceStatusId = (ServiceStatuses)mKGetMigrationLine.ConnectivityServiceStatusId,
                      WorkOrderId = mKGetMigrationLine.WorkOrderId,
                      FiberServiceWorkOrderStatusId = mKGetMigrationLine.FiberServiceWorkOrderStatusId,
                      FiberServiceOperationId = mKGetMigrationLine.FiberServiceOperationId,
                      ProcessingAttempt = mKGetMigrationLine.ProcessingAttempt,
                      RegionId = mKGetMigrationLine.RegionId,
                      ProvinceCode = mKGetMigrationLine.ProvinceCode,
                      Pop = mKGetMigrationLine.Pop,
                      SourceKit = mKGetMigrationLine.SourceKit,
                      SourceSvlan = mKGetMigrationLine.SourceSvlan,
                      SourceCvlan = mKGetMigrationLine.SourceCvlan,
                      TargetKit = mKGetMigrationLine.TargetKit,
                      TargetSvlan = mKGetMigrationLine.TargetSvlan,
                      TargetCvlan = mKGetMigrationLine.TargetCvlan,
                      LastModifiedOnUtc = mKGetMigrationLine.LastModifiedOnUtc,
                      LastModifiedByUser = mKGetMigrationLine.LastModifiedByUser,
                      CreatedOnUtc = mKGetMigrationLine.CreatedOnUtc,
                      CreatedByUser = mKGetMigrationLine.CreatedByUser
                  })
                  .ToList();
        }

        public MigrationKitGetLinesResponse GetMigrationKitLinesPaginated(int currentPage, int pageSize, int? listId, int? serviceId, int? serviceStatus, int? migrationStatus, int? regionId, string provinceCode, string pop, string sourceKit, int? sourceSvlan, int? sourceCvlan, string targetKit, int? targetSvlan, int? targetCvlan)
        {
            var result = new MigrationKitGetLinesResponse();
            var dati = this.GetMigrationKitLines(listId, serviceId, serviceStatus, migrationStatus, regionId, provinceCode, pop, sourceKit, sourceSvlan, sourceCvlan, targetKit, targetSvlan, targetCvlan);

            result.CurrentPage = currentPage;
            result.Lines = new List<MigrationKitLine>();
            foreach (var dato in dati.Skip(currentPage * pageSize).Take(pageSize))
            {
                result.Lines.Add(new MigrationKitLine
                {
                    Id = dato.MigrationKitLineId,
                    ServiceId = dato.FiberServiceId,
                    ServiceStatus = (int)dato.ConnectivityServiceStatusId,
                    WorkOrderId = dato.WorkOrderId,
                    MigrationStatus = dato.FiberServiceWorkOrderStatusId ?? 0,
                    AttemptsCount = dato.ProcessingAttempt ?? 0,
                    RegionId = dato.RegionId,
                    ProvinceCode = dato.ProvinceCode,
                    Pop = dato.Pop,
                    SourceKit = dato.SourceKit,
                    SourceSvlan = dato.SourceSvlan,
                    SourceCvlan = dato.SourceCvlan,
                    TargetKit = dato.TargetKit,
                    TargetSvlan = dato.TargetSvlan ?? 0,
                    TargetCvlan = dato.TargetCvlan ?? 0,
                    LastModifiedDate = dato.LastModifiedOnUtc
                });
            }
            result.TotalLines = dati.Count;

            return result;
        }

        public MigrationKitLineRow GetMigrationKitLine(int? lineId, int workOrderId)
        {
            return _arubaDeliveryReadDAL.Context.MigrationKitGetLine(lineId, workOrderId)?
                .Select(mKMigrationLine => new MigrationKitLineRow()
                {
                    MigrationKitLineId = mKMigrationLine.MigrationKitLineId,
                    MigrationKitListId = mKMigrationLine.MigrationKitListId,
                    FiberServiceId = mKMigrationLine.FiberServiceId,
                    WorkOrderId = mKMigrationLine.WorkOrderId,
                    FiberServiceWorkOrderStatusId = mKMigrationLine.FiberServiceWorkOrderStatusId,
                    RegionId = mKMigrationLine.RegionId,
                    ProvinceCode = mKMigrationLine.ProvinceCode,
                    Pop = mKMigrationLine.Pop,
                    SourceKit = mKMigrationLine.SourceKit,
                    SourceSvlan = mKMigrationLine.SourceSvlan,
                    SourceCvlan = mKMigrationLine.SourceCvlan,
                    TargetKit = mKMigrationLine.TargetKit,
                    TargetSvlan = mKMigrationLine.TargetSvlan,
                    TargetCvlan = mKMigrationLine.TargetCvlan,
                    CreatedOnUtc = mKMigrationLine.CreatedOnUtc,
                    CreatedByUser = mKMigrationLine.CreatedByUser,
                    LastModifiedOnUtc = mKMigrationLine.LastModifiedOnUtc,
                    LastModifiedByUser = mKMigrationLine.LastModifiedByUser
                })
                .FirstOrDefault();
        }

        public List<MigrationKitLineRow> GetMigrationKitLinesByStatus(int? fiberServiceWorkOrderStatusId)
        {
            return _arubaDeliveryReadDAL.Context.MigrationKitGetLinesByStatus(fiberServiceWorkOrderStatusId)?
                .Select(mKMigrationLine => new MigrationKitLineRow()
                {
                    MigrationKitLineId = mKMigrationLine.MigrationKitLineId,
                    MigrationKitListId = mKMigrationLine.MigrationKitListId,
                    FiberServiceId = mKMigrationLine.FiberServiceId,
                    WorkOrderId = mKMigrationLine.WorkOrderId,
                    FiberServiceWorkOrderStatusId = mKMigrationLine.FiberServiceWorkOrderStatusId,
                    RegionId = mKMigrationLine.RegionId,
                    ProvinceCode = mKMigrationLine.ProvinceCode,
                    Pop = mKMigrationLine.Pop,
                    SourceKit = mKMigrationLine.SourceKit,
                    SourceSvlan = mKMigrationLine.SourceSvlan,
                    SourceCvlan = mKMigrationLine.SourceCvlan,
                    TargetKit = mKMigrationLine.TargetKit,
                    TargetSvlan = mKMigrationLine.TargetSvlan,
                    TargetCvlan = mKMigrationLine.TargetCvlan,
                    CreatedOnUtc = mKMigrationLine.CreatedOnUtc,
                    CreatedByUser = mKMigrationLine.CreatedByUser,
                    LastModifiedOnUtc = mKMigrationLine.LastModifiedOnUtc,
                    LastModifiedByUser = mKMigrationLine.LastModifiedByUser
                })
                .ToList();
        }

        public List<MigrationKitLineRow> GetMigrationKitLinesByServiceId(int serviceId)
        {
            return _arubaDeliveryReadDAL.Context.MigrationKitGetLinesByServiceId(serviceId)?
                   .Select(mKMigrationLine => new MigrationKitLineRow()
                   {
                       MigrationKitLineId = mKMigrationLine.MigrationKitLineId,
                       MigrationKitListId = mKMigrationLine.MigrationKitListId,
                       FiberServiceId = mKMigrationLine.FiberServiceId,
                       WorkOrderId = mKMigrationLine.WorkOrderId ?? 0,
                       FiberServiceWorkOrderStatusId = mKMigrationLine.FiberServiceWorkOrderStatusId
                   })
                .ToList();
        }

        public int InsertMigrationKitLine(int migrationKitListId, int fiberServiceId, int regionId, string provinceCode, string pop, string sourceKit, int sourceSvlan, int sourceCvlan, string createdByUser)
        {
            return _arubaDeliveryReadDAL.Context.MigrationKitInsertLine(migrationKitListId, fiberServiceId, regionId, provinceCode, pop, sourceKit, sourceSvlan, sourceCvlan, createdByUser).Select(mkl => mkl.Value).FirstOrDefault();
        }

        public void DeleteMigrationKitList(int? migrationKitListId, string lastModifiedByUser)
        {
            _arubaDeliveryReadDAL.Context.MigrationKitDeleteList(migrationKitListId, lastModifiedByUser);
        }

        public int InsertMigrationKitList(string name, int fiberServiceProviderId, string description, string sourceFileName, string creationUser)
        {
            return _arubaDeliveryReadDAL.Context.MigrationKitInsertList(name, fiberServiceProviderId, description, sourceFileName, creationUser).Select(mkl => mkl.Value).FirstOrDefault();
        }

        public void UpdateMigrationKitListTarget(int? migrationKitLineId, string targetKit, int? targetSvlan, int? targetCvlan, string lastModifiedByUser)
        {
            _arubaDeliveryFullDAL.Context.MigrationKitUpdateListTarget(migrationKitLineId, targetKit, targetSvlan, targetCvlan, lastModifiedByUser);
        }

        public List<FiberServiceActivationProblemResult> GetFiberServiceActivationProblems(int fiberServiceId)
        {
            return _arubaDeliveryReadDAL.Context.GetFiberServiceActivationProblems(fiberServiceId).Select(activationproblem => new FiberServiceActivationProblemResult()
            {
                SelectedActivationProblemTypeId = activationproblem.Value
            }).ToList();
        }

        public List<PassiveInvoiceGetEntry> PassiveInvoiceGetEntries(DTOEnums.PassiveInvoiceProvider? providerId = null, DTOEnums.PassiveInvoiceEntryType? entryTypeId = null, string code = null, string description = null, DateTime? validityStart = null, DateTime? validityEnd = null, decimal? unitPriceStart = null, decimal? unitPriceEnd = null, int? currencyId = null)
        {
            return _arubaDeliveryReadDAL.Context.PassiveInvoiceGetEntries((int?)providerId, (int?)entryTypeId, code, description, validityStart, validityEnd, unitPriceStart, unitPriceEnd, currencyId)
                   .Select(entry => new PassiveInvoiceGetEntry
                   {
                       PassiveInvoiceEntryId = entry.PassiveInvoiceEntryId,
                       PassiveInvoiceProviderId = (PassiveInvoiceProvider)entry.PassiveInvoiceProviderId,
                       PassiveInvoiceEntryTypeId = (PassiveInvoiceEntryType)entry.PassiveInvoiceEntryTypeId,
                       EntryModeId = (PassiveInvoiceEntryMode?)entry.PassiveInvoiceEntryModeId,
                       EntryTemporalTypeId = (PassiveInvoiceEntryTemporalType)entry.PassiveInvoiceEntryTemporalTypeId,
                       EntryBoundsStyleId = entry.PassiveInvoiceEntryBoundsStyleId,
                       Code = entry.Code,
                       Description = entry.Description,
                       ValidityStart = entry.ValidityStart,
                       ValidityEnd = entry.ValidityEnd,
                       UnitPrice = entry.UnitPrice,
                       CurrencyId = entry.CurrencyId,
                       CreatedOnUtc = entry.CreatedOnUtc,
                       CreatedByUser = entry.CreatedByUser,
                       LastModificationOnUtc = entry.LastModificationOnUtc,
                       LastModificationByUser = entry.LastModificationByUser
                   }).ToList();
        }

        public PassiveInvoiceGetEntry PassiveInvoiceGetEntry(int entryId)
        {
            return _arubaDeliveryReadDAL.Context.PassiveInvoiceGetEntry(entryId).Select(entry => new PassiveInvoiceGetEntry
            {
                PassiveInvoiceEntryId = entry.PassiveInvoiceEntryId,
                PassiveInvoiceProviderId = (PassiveInvoiceProvider)entry.PassiveInvoiceProviderId,
                PassiveInvoiceEntryTypeId = (PassiveInvoiceEntryType)entry.PassiveInvoiceEntryTypeId,
                EntryModeId = (PassiveInvoiceEntryMode?)entry.PassiveInvoiceEntryModeId,
                EntryTemporalTypeId = (PassiveInvoiceEntryTemporalType)entry.PassiveInvoiceEntryTemporalTypeId,
                EntryBoundsStyleId = entry.PassiveInvoiceEntryBoundsStyleId,
                Code = entry.Code,
                Description = entry.Description,
                ValidityStart = entry.ValidityStart,
                ValidityEnd = entry.ValidityEnd,
                UnitPrice = entry.UnitPrice,
                CurrencyId = entry.CurrencyId,
                CreatedOnUtc = entry.CreatedOnUtc,
                CreatedByUser = entry.CreatedByUser,
                LastModificationOnUtc = entry.LastModificationOnUtc,
                LastModificationByUser = entry.LastModificationByUser
            }).SingleOrDefault();
        }

        public List<PassiveInvoiceGetTemplateEntry> PassiveInvoiceGetTemplateEntries(int templateId, DTOEnums.PassiveInvoiceEntryType? entryTypeId = null, int? priority = null, string code = null, DateTime? validityStart = null, DateTime? validityEnd = null, decimal? unitPriceStart = null, decimal? unitPriceEnd = null, int? exclusionId = null)
        {
            return _arubaDeliveryReadDAL.Context.PassiveInvoiceGetTemplateEntries(templateId, (int?)entryTypeId, priority, code, validityStart, validityEnd, unitPriceStart, unitPriceEnd, exclusionId)
                   .Select(templEntry => new PassiveInvoiceGetTemplateEntry
                   {
                       PassiveInvoiceTemplateEntryId = templEntry.PassiveInvoiceTemplateEntryId,
                       PassiveInvoiceTemplateId = templEntry.PassiveInvoiceTemplateId,
                       PassiveInvoiceEntryId = templEntry.PassiveInvoiceEntryId,
                       PassiveInvoiceEntryTypeId = (PassiveInvoiceEntryType)templEntry.PassiveInvoiceEntryTypeId,
                       Priority = templEntry.Priority,
                       Code = templEntry.Code,
                       Description = templEntry.Description,
                       ValidityStart = templEntry.ValidityStart,
                       ValidityEnd = templEntry.ValidityEnd,
                       UnitPrice = templEntry.UnitPrice,
                       CurrencyId = templEntry.CurrencyId,
                       CreatedOnUtc = templEntry.CreatedOnUtc,
                       CreatedByUser = templEntry.CreatedByUser,
                       LastModificationOnUtc = templEntry.LastModificationOnUtc,
                       LastModificationByUser = templEntry.LastModificationByUser
                   }).ToList();
        }

        public PassiveInvoiceGetTemplateEntry PassiveInvoiceGetTemplateEntry(int templateEntryId)
        {
            return _arubaDeliveryReadDAL.Context.PassiveInvoiceGetTemplateEntry(templateEntryId)
                   .Select(templEntry => new PassiveInvoiceGetTemplateEntry
                   {
                       PassiveInvoiceTemplateEntryId = templEntry.PassiveInvoiceTemplateEntryId,
                       PassiveInvoiceTemplateId = templEntry.PassiveInvoiceTemplateId,
                       PassiveInvoiceEntryId = templEntry.PassiveInvoiceEntryId,
                       PassiveInvoiceEntryTypeId = (PassiveInvoiceEntryType)templEntry.PassiveInvoiceEntryTypeId,
                       Priority = templEntry.Priority,
                       Code = templEntry.Code,
                       Description = templEntry.Description,
                       ValidityStart = templEntry.ValidityStart,
                       ValidityEnd = templEntry.ValidityEnd,
                       UnitPrice = templEntry.UnitPrice,
                       CurrencyId = templEntry.CurrencyId,
                       CreatedOnUtc = templEntry.CreatedOnUtc,
                       CreatedByUser = templEntry.CreatedByUser,
                       LastModificationOnUtc = templEntry.LastModificationOnUtc,
                       LastModificationByUser = templEntry.LastModificationByUser
                   }).SingleOrDefault();
        }

        public PassiveInvoiceGetType PassiveInvoiceGetType(int typeId)
        {
            return _arubaDeliveryReadDAL.Context.PassiveInvoiceGetType(typeId)
                   .Select(type => new PassiveInvoiceGetType
                   {
                       PassiveInvoiceTypeId = type.PassiveInvoiceTypeId,
                       PassiveInvoiceProviderId = (PassiveInvoiceProvider)type.PassiveInvoiceProviderId,
                       Name = type.Name,
                       EtlClassName = type.EtlClassName
                   }).SingleOrDefault();
        }

        public List<PassiveInvoiceGetType> PassiveInvoiceGetTypes(int? providerId)
        {
            return _arubaDeliveryReadDAL.Context.PassiveInvoiceGetTypeByProvider(providerId)
                   .Select(type => new PassiveInvoiceGetType
                   {
                       PassiveInvoiceTypeId = type.PassiveInvoiceTypeId,
                       PassiveInvoiceProviderId = (PassiveInvoiceProvider)type.PassiveInvoiceProviderId,
                       Name = type.Name,
                       EtlClassName = type.EtlClassName
                   }).ToList();
        }

        public PassiveInvoiceGetMatchCriteria PassiveInvoiceGetMatchCriteria(int matchCriteriaId)
        {
            return _arubaDeliveryReadDAL.Context.PassiveInvoiceGetMatchCriteria(matchCriteriaId).Select(matchCriterial => new PassiveInvoiceGetMatchCriteria
            {
                PassiveInvoiceMatchCriteriaId = matchCriterial.PassiveInvoiceMatchCriteriaId,
                PassiveInvoiceProviderId = (PassiveInvoiceProvider)matchCriterial.PassiveInvoiceProviderId,
                PassiveInvoiceEntryTypeId = (PassiveInvoiceEntryType)matchCriterial.PassiveInvoiceEntryTypeId,
                Name = matchCriterial.Name,
                Value = matchCriterial.Value,
                CreatedOnUtc = matchCriterial.CreatedOnUtc,
                CreatedByUser = matchCriterial.CreatedByUser,
                LastModificationOnUtc = matchCriterial.LastModificationOnUtc,
                LastModificationByUser = matchCriterial.LastModificationByUser
            }).SingleOrDefault();
        }

        public List<PassiveInvoiceGetMatchCriteriaByTemplateEntryId> PassiveInvoiceGetMatchCriteriasByTemplateEntryId(int templateEntryId)
        {
            return _arubaDeliveryReadDAL.Context.PassiveInvoiceGetMatchCriteriaByTemplateEntryId(templateEntryId)
                   .Select(templEntry => new PassiveInvoiceGetMatchCriteriaByTemplateEntryId
                   {
                       PassiveInvoiceTemplateEntryId = templEntry.PassiveInvoiceTemplateEntryId,
                       PassiveInvoiceMatchCriteriaId = templEntry.PassiveInvoiceMatchCriteriaId,
                       Name = templEntry.Name,
                       Value = templEntry.Value
                   }).ToList();
        }

        public List<PassiveInvoiceGetMatchCriteria> PassiveInvoiceGetMatchCriterias(DTOEnums.PassiveInvoiceProvider? providerId, DTOEnums.PassiveInvoiceEntryType? entryTypeId, string name, string value)
        {
            return _arubaDeliveryReadDAL.Context.PassiveInvoiceGetMatchCriterias((int?)providerId, (int?)entryTypeId, name, value)
                .Select(matchCriterial => new PassiveInvoiceGetMatchCriteria
                {
                    PassiveInvoiceMatchCriteriaId = matchCriterial.PassiveInvoiceMatchCriteriaId,
                    PassiveInvoiceProviderId = (PassiveInvoiceProvider)matchCriterial.PassiveInvoiceProviderId,
                    PassiveInvoiceEntryTypeId = (PassiveInvoiceEntryType)matchCriterial.PassiveInvoiceEntryTypeId,
                    Name = matchCriterial.Name,
                    Value = matchCriterial.Value,
                    CreatedOnUtc = matchCriterial.CreatedOnUtc,
                    CreatedByUser = matchCriterial.CreatedByUser,
                    LastModificationOnUtc = matchCriterial.LastModificationOnUtc,
                    LastModificationByUser = matchCriterial.LastModificationByUser
                }).ToList();
        }

        public PassiveInvoiceGetTemplate PassiveInvoiceGetTemplate(int passiveInvoiceTemplateId)
        {
            return _arubaDeliveryReadDAL.Context.PassiveInvoiceGetTemplate(passiveInvoiceTemplateId).Select(temp => new PassiveInvoiceGetTemplate
            {
                PassiveInvoiceTemplateId = temp.PassiveInvoiceTemplateId,
                PassiveInvoiceProviderId = (PassiveInvoiceProvider)temp.PassiveInvoiceProviderId,
                PassiveInvoiceTypeId = temp.PassiveInvoiceTypeId,
                Name = temp.Name,
                Description = temp.Description,
                HasExclusions = temp.HasExclusions ?? false,
                CreatedOnUtc = temp.CreatedOnUtc,
                CreatedByUser = temp.CreatedByUser,
                LastModificationOnUtc = temp.LastModificationOnUtc,
                LastModificationByUser = temp.LastModificationByUser
            }).SingleOrDefault();
        }

        public List<PassiveInvoiceGetTemplate> PassiveInvoiceGetTemplates(DTOEnums.PassiveInvoiceProvider? providerId, bool? hasExclusions)
        {
            return _arubaDeliveryReadDAL.Context.PassiveInvoiceGetTemplates((int?)providerId, hasExclusions).Select(temp => new PassiveInvoiceGetTemplate
            {
                PassiveInvoiceTemplateId = temp.PassiveInvoiceTemplateId,
                PassiveInvoiceProviderId = (PassiveInvoiceProvider)temp.PassiveInvoiceProviderId,
                PassiveInvoiceTypeId = temp.PassiveInvoiceTypeId,
                Name = temp.Name,
                Description = temp.Description,
                HasExclusions = temp.HasExclusions ?? false,
                CreatedOnUtc = temp.CreatedOnUtc,
                CreatedByUser = temp.CreatedByUser,
                LastModificationOnUtc = temp.LastModificationOnUtc,
                LastModificationByUser = temp.LastModificationByUser
            }).ToList();
        }

        public List<PassiveInvoiceGetTemplate> PassiveInvoiceGetTemplateByEntryId(int entryId)
        {
            return _arubaDeliveryReadDAL.Context.PassiveInvoiceGetTemplateByEntryId(entryId).Select(temp => new PassiveInvoiceGetTemplate
            {
                PassiveInvoiceTemplateId = temp.PassiveInvoiceTemplateId,
                PassiveInvoiceProviderId = (PassiveInvoiceProvider)temp.PassiveInvoiceProviderId,
                PassiveInvoiceTypeId = temp.PassiveInvoiceTypeId,
                Name = temp.Name,
                Description = temp.Description,
                HasExclusions = temp.HasExclusions ?? false,
                CreatedOnUtc = temp.CreatedOnUtc,
                CreatedByUser = temp.CreatedByUser,
                LastModificationOnUtc = temp.LastModificationOnUtc,
                LastModificationByUser = temp.LastModificationByUser
            }).ToList();
        }

        public List<PassiveInvoiceGetTemplate> PassiveInvoiceGetTemplateByMatchCriteriaId(int matchCriteriaId)
        {
            return _arubaDeliveryReadDAL.Context.PassiveInvoiceGetTemplateByMatchCriteriaId(matchCriteriaId).Select(temp => new PassiveInvoiceGetTemplate
            {
                PassiveInvoiceTemplateId = temp.PassiveInvoiceTemplateId,
                PassiveInvoiceProviderId = (PassiveInvoiceProvider)temp.PassiveInvoiceProviderId,
                PassiveInvoiceTypeId = temp.PassiveInvoiceTypeId,
                Name = temp.Name,
                Description = temp.Description,
                HasExclusions = temp.HasExclusions ?? false,
                CreatedOnUtc = temp.CreatedOnUtc,
                CreatedByUser = temp.CreatedByUser,
                LastModificationOnUtc = temp.LastModificationOnUtc,
                LastModificationByUser = temp.LastModificationByUser
            }).ToList();
        }

        public bool PassiveInvoiceEntryCanEdit(int entryId)
        {
            var templates = PassiveInvoiceGetTemplateByEntryId(entryId);
            foreach (var template in templates)
            {
                var invoices = PassiveInvoiceGetInvoices(templateId: template.PassiveInvoiceTemplateId);
                if (invoices.Any())
                {
                    return false;
                }
            }

            return true;
        }

        public bool PassiveInvoiceEntryCanDelete(int entryId)
        {
            var templates = PassiveInvoiceGetTemplateByEntryId(entryId);
            return !templates.Any();
        }

        public bool PassiveInvoiceMatchCriteriaCanEdit(int matchCriteriaId)
        {
            var templates = PassiveInvoiceGetTemplateByMatchCriteriaId(matchCriteriaId);
            foreach (var template in templates)
            {
                var invoices = PassiveInvoiceGetInvoices(templateId: template.PassiveInvoiceTemplateId);
                if (invoices.Any())
                {
                    return false;
                }
            }

            return true;
        }

        public bool PassiveInvoiceMatchCriteriaCanDelete(int matchCriteriaId)
        {
            var templates = PassiveInvoiceGetTemplateByMatchCriteriaId(matchCriteriaId);
            return !templates.Any();
        }

        public bool PassiveInvoiceTemplateCanEdit(int templateId)
        {
            var template = PassiveInvoiceGetTemplate(templateId);
            var invoices = PassiveInvoiceGetInvoices(templateId: template.PassiveInvoiceTemplateId);
            foreach (var invoice in invoices)
            {
                if (!invoice.LastReconciliationExecutionId.HasValue)
                {
                    continue;
                }

                var execution = PassiveInvoiceGetInvoiceExecution(invoice.LastReconciliationExecutionId.Value);
                var isScheduledOrRunning = execution.ExecutionStatusId == PassiveInvoiceReconciliationExecutionStatus.Scheduled
                    || execution.ExecutionStatusId == PassiveInvoiceReconciliationExecutionStatus.Running;

                if (isScheduledOrRunning)
                {
                    return false;
                }
            }

            return true;
        }

        public bool PassiveInvoiceTemplateCanDelete(int templateId)
        {
            return !PassiveInvoiceGetInvoices(templateId: templateId).Any();
        }

        public bool PassiveInvoiceTemplateEntryCanAddOrEdit(int templateId)
        {
            var template = PassiveInvoiceGetTemplate(templateId);
            var invoices = PassiveInvoiceGetInvoices(templateId: template.PassiveInvoiceTemplateId);

            foreach (var invoice in invoices)
            {
                if (!invoice.LastReconciliationExecutionId.HasValue)
                {
                    continue;
                }

                var execution = PassiveInvoiceGetInvoiceExecution(invoice.LastReconciliationExecutionId.Value);
                var isScheduledOrRunning = execution.ExecutionStatusId == PassiveInvoiceReconciliationExecutionStatus.Scheduled
                    || execution.ExecutionStatusId == PassiveInvoiceReconciliationExecutionStatus.Running;

                if (isScheduledOrRunning)
                {
                    return false;
                }
            }

            return true;
        }

        public bool PassiveInvoiceTemplateEntryCanDelete(int templateId)
        {
            var template = PassiveInvoiceGetTemplate(templateId);
            var invoices = PassiveInvoiceGetInvoices(templateId: template.PassiveInvoiceTemplateId);

            foreach (var invoice in invoices)
            {
                if (!invoice.LastReconciliationExecutionId.HasValue)
                {
                    continue;
                }

                var execution = PassiveInvoiceGetInvoiceExecution(invoice.LastReconciliationExecutionId.Value);
                var isScheduledOrRunning = execution.ExecutionStatusId == PassiveInvoiceReconciliationExecutionStatus.Scheduled
                    || execution.ExecutionStatusId == PassiveInvoiceReconciliationExecutionStatus.Running;

                if (isScheduledOrRunning)
                {
                    return false;
                }
            }

            return true;
        }

        public bool PassiveInvoiceTemplateShouldResetInvoices(int templateId)
        {
            var invoices = PassiveInvoiceGetInvoices(templateId: templateId);

            foreach (var invoice in invoices)
            {
                if (!invoice.LastReconciliationExecutionId.HasValue)
                {
                    continue;
                }

                var execution = PassiveInvoiceGetInvoiceExecution(invoice.LastReconciliationExecutionId.Value);
                var isDone = execution.ExecutionStatusId != PassiveInvoiceReconciliationExecutionStatus.Scheduled
                    && execution.ExecutionStatusId != PassiveInvoiceReconciliationExecutionStatus.Running;

                if (isDone)
                {
                    return true;
                }
            }

            return false;
        }

        public bool PassiveInvoiceCanEdit(int invoiceId)
        {
            var invoice = PassiveInvoiceGetInvoice(invoiceId);
            if (!invoice.LastReconciliationExecutionId.HasValue)
            {
                return true;
            }

            var execution = PassiveInvoiceGetInvoiceExecution(invoice.LastReconciliationExecutionId.Value);
            var isScheduledOrRunning = execution.ExecutionStatusId == PassiveInvoiceReconciliationExecutionStatus.Scheduled
                || execution.ExecutionStatusId == PassiveInvoiceReconciliationExecutionStatus.Running;

            return !isScheduledOrRunning;
        }

        public bool PassiveInvoiceCanDelete(int invoiceId)
        {
            var invoice = PassiveInvoiceGetInvoice(invoiceId);
            if (!invoice.LastReconciliationExecutionId.HasValue)
            {
                return true;
            }

            var execution = PassiveInvoiceGetInvoiceExecution(invoice.LastReconciliationExecutionId.Value);
            var isScheduledOrRunning = execution.ExecutionStatusId == PassiveInvoiceReconciliationExecutionStatus.Scheduled
                || execution.ExecutionStatusId == PassiveInvoiceReconciliationExecutionStatus.Running;

            return !isScheduledOrRunning;
        }

        public List<PassiveInvoiceGetInvoiceItemDetails> PassiveInvoiceGetInvoiceItemDetails(int invoiceItemId, string columnName)
        {
            return _arubaDeliveryReadDAL.Context.PassiveInvoiceGetInvoiceItemDetails(invoiceItemId, columnName).Select(itemDet => new PassiveInvoiceGetInvoiceItemDetails
            {
                PassiveInvoiceItemId = itemDet.PassiveInvoiceItemId,
                ColumnName = itemDet.ColumnName,
                Value = itemDet.Value
            }).ToList();
        }

        public List<PassiveInvoiceGetInvoiceExecutionsScheduled> PassiveInvoiceGetInvoiceExecutionsScheduled()
        {
            return _arubaDeliveryReadDAL.Context.PassiveInvoiceGetInvoiceExecutionsScheduled().Select(exSched => new PassiveInvoiceGetInvoiceExecutionsScheduled
            {
                PassiveInvoiceReconciliationExecutionId = exSched.PassiveInvoiceReconciliationExecutionId,
                PassiveInvoiceId = exSched.PassiveInvoiceId
            }).ToList();
        }

        public List<PassiveInvoiceGetInvoiceExecution> PassiveInvoiceGetInvoiceExecutions(int invoiceId)
        {
            return _arubaDeliveryReadDAL.Context.PassiveInvoiceGetInvoiceExecutions(invoiceId).Select(ex => new PassiveInvoiceGetInvoiceExecution
            {
                PassiveInvoiceReconciliationExecutionId = ex.PassiveInvoiceReconciliationExecutionId,
                PassiveInvoiceId = ex.PassiveInvoiceId,
                ExecutionStatusId = (PassiveInvoiceReconciliationExecutionStatus)ex.ExecutionStatusId,
                StartDate = ex.StartDate,
                EndDate = ex.EndDate,
                ExitCode = ex.ExitCode,
                ExitDescription = ex.ExitDescription,
                CreatedOnUtc = ex.CreatedOnUtc,
                CreatedByUser = ex.CreatedByUser,
                CancelledOnUtc = ex.CancelledOnUtc,
                CancelledByUser = ex.CancelledByUser
            }).ToList();
        }

        public PassiveInvoiceGetInvoice PassiveInvoiceGetInvoice(int passiveInvoiceId)
        {
            return _arubaDeliveryReadDAL.Context.PassiveInvoiceGetInvoice(passiveInvoiceId).Select(inv => new PassiveInvoiceGetInvoice
            {
                PassiveInvoiceId = inv.PassiveInvoiceId,
                PassiveInvoiceTemplateId = inv.PassiveInvoiceTemplateId,
                LastReconciliationExecutionId = inv.LastReconciliationExecutionId,
                ReconciliationStatusId = (PassiveInvoiceReconciliationStatus)inv.ReconciliationStatusId,
                ReconciliationErrorCode = inv.ReconciliationErrorCode,
                ReconciliationErrorDescription = inv.ReconciliationErrorDescription,
                Number = inv.Number,
                Date = inv.Date,
                CurrencyId = inv.CurrencyId,
                TotalNoVat = inv.TotalNoVat,
                VatPercentage = inv.VatPercentage,
                VatValue = inv.VatValue,
                TotalVat = inv.TotalVat,
                FileNamePdf = inv.FileNamePdf,
                FileName = inv.FileName,
                PassiveInvoiceProviderId = (PassiveInvoiceProvider)inv.PassiveInvoiceProviderId,
                HasExclusions = inv.HasExclusions ?? false
            }).SingleOrDefault();
        }

        public PassiveInvoiceGetInvoiceExecution PassiveInvoiceGetInvoiceExecution(int reconciliationExecutionId)
        {
            return _arubaDeliveryReadDAL.Context.PassiveInvoiceGetInvoiceExecution(reconciliationExecutionId).Select(ex => new PassiveInvoiceGetInvoiceExecution
            {
                PassiveInvoiceReconciliationExecutionId = ex.PassiveInvoiceReconciliationExecutionId,
                PassiveInvoiceId = ex.PassiveInvoiceId,
                ExecutionStatusId = (PassiveInvoiceReconciliationExecutionStatus)ex.ExecutionStatusId,
                StartDate = ex.StartDate,
                EndDate = ex.EndDate,
                ExitCode = ex.ExitCode,
                ExitDescription = ex.ExitDescription,
                CreatedOnUtc = ex.CreatedOnUtc,
                CreatedByUser = ex.CreatedByUser,
                CancelledOnUtc = ex.CancelledOnUtc,
                CancelledByUser = ex.CancelledByUser
            }).SingleOrDefault();
        }

        public List<PassiveInvoiceGetInvoice> PassiveInvoiceGetInvoices(DTOEnums.PassiveInvoiceProvider? providerId = null, int? templateId = null, string numberParams = null, DateTime? dateStart = null, DateTime? dateEnd = null, decimal? totalNoVatStart = null, decimal? totalNoVatEnd = null, int? executionStatusId = null, int? reconciliationStatusId = null, string fileNamePdf = null, bool? hasExclusions = null)
        {
            return _arubaDeliveryReadDAL.Context.PassiveInvoiceGetInvoices((int?)providerId, templateId, numberParams, dateStart, dateEnd, totalNoVatStart, totalNoVatEnd, executionStatusId, reconciliationStatusId, fileNamePdf, hasExclusions).Select(inv => new PassiveInvoiceGetInvoice
            {
                PassiveInvoiceId = inv.PassiveInvoiceId,
                PassiveInvoiceTemplateId = inv.PassiveInvoiceTemplateId,
                LastReconciliationExecutionId = inv.LastReconciliationExecutionId,
                ReconciliationStatusId = (PassiveInvoiceReconciliationStatus)inv.ReconciliationStatusId,
                ReconciliationErrorCode = inv.ReconciliationErrorCode,
                ReconciliationErrorDescription = inv.ReconciliationErrorDescription,
                Number = inv.Number,
                Date = inv.Date,
                CurrencyId = inv.CurrencyId,
                TotalNoVat = inv.TotalNoVat,
                VatPercentage = inv.VatPercentage,
                VatValue = inv.VatValue,
                TotalVat = inv.TotalVat,
                FileNamePdf = inv.FileNamePdf,
                FileName = inv.FileName,
                PassiveInvoiceProviderId = (PassiveInvoiceProvider)inv.PassiveInvoiceProviderId,
                HasExclusions = inv.HasExclusions ?? false
            }).ToList();
        }

        public List<PassiveInvoiceGetInvoiceItem> PassiveInvoiceGetInvoiceItems(int passiveInvoiceId, int? entryId = null, DTOEnums.PassiveInvoiceEntryType? entryTypeId = null, DTOEnums.PassiveInvoiceReconciliationStatus? reconciliationStatusId = null, string resourceId = null, DateTime? periodStart = null, DateTime? periodEnd = null, int? exclusionId = null)
        {
            return _arubaDeliveryReadDAL.Context.PassiveInvoiceGetInvoiceItems(passiveInvoiceId, entryId, (int?)entryTypeId, (int?)reconciliationStatusId, resourceId, periodStart, periodEnd, exclusionId).Select(inv => new PassiveInvoiceGetInvoiceItem
            {
                PassiveInvoiceItemId = inv.PassiveInvoiceItemId,
                PassiveInvoiceId = inv.PassiveInvoiceId,
                ReconciliationStatusId = (PassiveInvoiceReconciliationStatus)inv.ReconciliationStatusId,
                ReconciliationErrorCode = inv.ReconciliationErrorCode,
                ReconciliationErrorDescription = inv.ReconciliationErrorDescription,
                PassiveInvoiceTemplateEntryId = inv.PassiveInvoiceTemplateEntryId,
                Code = inv.Code,
                Description = inv.Description,
                ResourceId = inv.ResourceId,
                PeriodStart = inv.PeriodStart,
                PeriodEnd = inv.PeriodEnd,
                Quantity = inv.Quantity,
                UnitPrice = inv.UnitPrice,
                TotalPrice = inv.TotalPrice,
                EntryCode = inv.EntryCode,
                EntryTypeId = (PassiveInvoiceEntryType?)inv.EntryTypeId,
                EntryUnitPrice = inv.EntryUnitPrice,
                ExpectedUnitPrice = inv.ExpectedUnitPrice,
                ExpectedTotalPrice = inv.ExpectedTotalPrice,
                ExclusionIds = inv.ExclusionIds?.Split(',').Select(x => int.Parse(x)).ToList() ?? new List<int>()
            }).ToList();
        }

        public List<PassiveInvoiceTryGetItemMatch> PassiveInvoiceTryGetItemsMatch(int invoiceId, int? invoiceItemId)
        {
            return _arubaDeliveryReadDAL.Context.PassiveInvoiceTryGetItemsMatch(invoiceId, invoiceItemId).Select(it => new PassiveInvoiceTryGetItemMatch
            {
                PassiveInvoiceItemId = it.PassiveInvoiceItemId,
                MatchedTemplateEntryId = it.MatchedTemplateEntryId,
                MatchedEntryId = it.MatchedEntryId
            }).ToList();
        }

        public List<FiberServicesToAnonymize> GetFiberServicesToAnonymize()
        {
            return _arubaDeliveryReadDAL.Context.GetFiberServicesToAnonymize().Select(s => new FiberServicesToAnonymize
            {
                Orderid = (int)s.OrderID,
                ServiceId = s.ServiceId,
                ConnectivityStatus = (ConnectivityServiceStatus)s.ConnectivityServiceStatusId,
                ContactFirstName = s.ContactFirstName,
                ContactLastName = s.ContactLastName,
                ContactPhoneNumber = s.ContactPhoneNumber
            }).ToList();
        }

        public FiberServiceMiseVoucherInfo GetFiberServiceMiseVoucherInfo(int serviceId)
        {
            return _arubaDeliveryReadDAL.Context.GetFiberServiceMiseVoucherInfo(serviceId).Select(info => new FiberServiceMiseVoucherInfo
            {
                Code = info.MiseVoucherCode,
                RequestDate = info.MiseVoucherRequestDate,
                IsMise = info.IsMise,
                IsMiseProcessFinalized = info.IsMiseProcessFinalized
            }).SingleOrDefault();
        }

        public List<FiberServiceVoiceProfile> GetFiberServiceVoiceProfiles()
        {
            return _arubaDeliveryReadDAL.Context.GetFiberServiceVoiceProfiles().Select(profile => new FiberServiceVoiceProfile
            {
                VoiceProfileId = profile.FiberServiceVoiceProfileId,
                MessageNetFlatId = profile.MessageNetFlatId,
                MessageNetPriceListId = profile.MessageNetPriceListId,
                IsDefault = profile.IsDefault
            }).ToList();
        }

        public List<PassiveInvoiceReconciliationExclusion> PassiveInvoiceGetReconciliationExclusions()
        {
            return _arubaDeliveryReadDAL.Context.PassiveInvoiceGetReconciliationExclusions().Select(re => new PassiveInvoiceReconciliationExclusion
            {
                PassiveInvoiceReconciliationExclusionId = re.PassiveInvoiceReconciliationExclusionId,
                ShortName = re.ShortName,
                Description = re.Description
            }).ToList();
        }

        public List<PassiveInvoiceGetExclusionsByTemplateEntryId> PassiveInvoiceGetExclusionsByTemplateEntryId(int? templateEntryId)
        {
            return _arubaDeliveryReadDAL.Context.PassiveInvoiceGetExclusionsByTemplateEntryId(templateEntryId).Select(ex => new PassiveInvoiceGetExclusionsByTemplateEntryId
            {
                PassiveInvoiceTemplateEntryId = ex.PassiveInvoiceTemplateEntryId,
                PassiveInvoiceReconciliationExclusionId = ex.PassiveInvoiceReconciliationExclusionId,
                ShortName = ex.ShortName,
                Description = ex.Description
            }).ToList();
        }

        public List<PassiveInvoiceEntryBoundsStyle> PassiveInvoiceGetEntryBoundsStyles()
        {
            return _arubaDeliveryReadDAL.Context.PassiveInvoiceGetEntryBoundsStyles().Select(ebs => new PassiveInvoiceEntryBoundsStyle
            {
                PassiveInvoiceEntryBoundsStyleId = ebs.PassiveInvoiceEntryBoundsStyleId,
                Name = ebs.Name,
                IsLowerIncluded = ebs.IsLowerIncluded,
                IsUpperIncluded = ebs.IsUpperIncluded
            }).ToList();
        }

        public List<PassiveInvoiceEntryTypeDetails> PassiveInvoiceGetEntryTypes()
        {
            return _arubaDeliveryReadDAL.Context.PassiveInvoiceGetEntryTypes().Select(et => new PassiveInvoiceEntryTypeDetails
            {
                PassiveInvoiceEntryTypeId = et.PassiveInvoiceEntryTypeId,
                Name = et.Name,
                PassiveInvoiceEntryTemporalTypeId = (PassiveInvoiceEntryTemporalType)et.PassiveInvoiceEntryTemporalTypeId
            }).ToList();
        }

        public List<FiberServiceDiscountType> GetFiberServiceDiscountTypes()
        {
            return _arubaDeliveryReadDAL.Context.GetFiberServiceDiscountTypes().Select(discountType => new FiberServiceDiscountType
            {
                DiscountCode = discountType.DiscountCode,
                ApplyDuration = discountType.ApplyDuration,
                IsPromo = discountType.IsPromo,
                IsVoucher = discountType.IsVoucher,
                PromoName = discountType.PromoName,
                MaxOneTimeAmount = discountType.MaxOneTimeAmount,
                IsCustomApply = discountType.IsCustomApply,
                IsBundle = discountType.IsBundle,
                IsReferralCampaign = discountType.IsReferralCampaign ?? false,
                CampaignId = discountType.VoucherCampaignId
            }).ToList();
        }

        public List<FiberServiceFastwebBulkFilesToArchive> GetFiberServiceFastwebBulkFilesToArchive()
        {
            return _arubaDeliveryReadDAL.Context.GetFiberServiceFastwebBulkFilesToArchive().Select(fbf => new FiberServiceFastwebBulkFilesToArchive
            {
                FileId = fbf.Id,
                FileKind = (FiberServiceFastwebBulkFileKinds)fbf.Tipo.Value,
                FileName = fbf.FileName
            }).ToList();
        }

        public List<FiberServiceFastwebBulkOrders> GetFiberServiceFastwebBulkOrdersToExport()
        {
            return _arubaDeliveryReadDAL.Context.GetFiberServiceFastwebBulkOrdersToExport().Select(fbf => new FiberServiceFastwebBulkOrders
            {
                ServiceId = fbf.ServiceId,
                OLORequestId = fbf.OLORequestId,
                WorkOrderId = fbf.WorkOrderId,
                FiberServiceFastwebBulkRequestFileId = fbf.FiberServiceFastwebBulkRequestFileId,
                FiberServiceFastwebBulkResponseFileId = fbf.FiberServiceFastwebBulkResponseFileId,
                RequestFileName = fbf.RequestFileName,
                RequestFileNamePrefix = fbf.RequestFileNamePrefix,
                ResponseFileName = fbf.ResponseFileName,
                ResponseFileNamePrefix = fbf.ResponseFileNamePrefix,
                FiberServiceFastwebBulkFileTypeId = fbf.FiberServiceFastwebBulkFileTypeId
            }).ToList();
        }

        public List<FiberServiceFastwebBulkOrders> GetFiberServiceFastwebBulkProvisioning(int? serviceId = null, string oloRequestId = null, int? fiberServiceFastwebBulkRequestFileId = null, int? fiberServiceFastwebBulkResponseFileId = null)
        {
            return _arubaDeliveryReadDAL.Context.GetFiberServiceFastwebBulkProvisioning(serviceId, oloRequestId, fiberServiceFastwebBulkRequestFileId, fiberServiceFastwebBulkResponseFileId).Select(fbf => new FiberServiceFastwebBulkOrders
            {
                ServiceId = fbf.ServiceId,
                OLORequestId = fbf.OLORequestId,
                WorkOrderId = fbf.WorkOrderId,
                FiberServiceFastwebBulkRequestFileId = fbf.FiberServiceFastwebBulkRequestFileId,
                FiberServiceFastwebBulkResponseFileId = fbf.FiberServiceFastwebBulkResponseFileId,
                RequestFileName = fbf.RequestFileName,
                RequestFileNamePrefix = fbf.RequestFileNamePrefix,
                ResponseFileName = fbf.ResponseFileName,
                ResponseFileNamePrefix = fbf.ResponseFileNamePrefix,
                FiberServiceFastwebBulkFileTypeId = fbf.FiberServiceFastwebBulkFileTypeId
            }).ToList();
        }

        public List<FiberServiceFastwebBulkRequestFilesToUpload> GetFiberServiceFastwebBulkRequestFilesToUpload()
        {
            return _arubaDeliveryReadDAL.Context.GetFiberServiceFastwebBulkRequestFilesToUpload().Select(fbf => new FiberServiceFastwebBulkRequestFilesToUpload
            {
                FileId = fbf.FiberServiceFastwebBulkRequestFileId.Value,
                FileName = fbf.RequestFileName,
                FileNamePrefix = fbf.RequestFileNamePrefix
            }).ToList();
        }

        public List<FiberServiceFastwebBulkRequestFilesToProcess> GetFiberServiceFastwebBulkResponseFilesToProcess()
        {
            return _arubaDeliveryReadDAL.Context.GetFiberServiceFastwebBulkResponseFilesToProcess().Select(fbf => new FiberServiceFastwebBulkRequestFilesToProcess
            {
                FileId = fbf.FiberServiceFastwebBulkResponseFileId.Value,
                FileName = fbf.ResponseFileName,
                FileNamePrefix = fbf.ResponseFileNamePrefix,
                FileType = (FiberServiceFastwebBulkFileTypes)fbf.FiberServiceFastwebBulkFileTypeId
            }).ToList();
        }

        public List<FiberServiceFastwebBulkFilesToDelete> GetFiberServiceFastwebBulkFilesToDelete(int archivationDaysLifetime)
        {
            return _arubaDeliveryReadDAL.Context.GetFiberServiceFastwebBulkFilesToDelete(archivationDaysLifetime).Select(fbf => new FiberServiceFastwebBulkFilesToDelete
            {
                FileId = fbf.Id,
                FileKind = (FiberServiceFastwebBulkFileKinds)fbf.Tipo.Value,
                FileName = fbf.FileName
            }).ToList();
        }

        public FiberServiceMetricDates GetFiberServiceMetricDates(int serviceId)
        {
            return _arubaDeliveryReadDAL.Context.GetFiberServiceMetricDates(serviceId).Select(data => new FiberServiceMetricDates
            {
                CustomerDocumentFirstUploadOnUtc = data.CustomerDocumentFirstUploadOnUtc
            }).SingleOrDefault();
        }

        public List<Business.ReadModel.CUST.ServiceInfo> GetCustomerAreaServiceIdListByIdLogin(string idLogins)
        {

            return _arubaDeliveryReadDAL.Context.USP_GetCustomerAreaServiceIdListByIdLogin(idLogins)
                                             .Select(x => new Business.ReadModel.CUST.ServiceInfo()
                                             {
                                                 Id = x.Serviceid,
                                                 Name = x.ServiceType
                                             }).ToList();

        }

        public List<FiberServiceMetric> GetFiberServiceMetrics(int? providerId, int? serviceId, string resourceId, string orderCodeOlo, DateTime? providerActivationCompleteStartDate, DateTime? providerActivationCompleteEndDate,
            bool? isProviderActivationWithinSla, bool? isArubaActivationWithinSla, string areaCode)
        {
            return _arubaDeliveryReadDAL.Context.GetFiberServiceMetrics(providerId, serviceId, resourceId, orderCodeOlo, providerActivationCompleteStartDate, providerActivationCompleteEndDate,
                isProviderActivationWithinSla, isArubaActivationWithinSla, areaCode).Select(metric => new FiberServiceMetric
            {
                ServiceId = metric.ServiceId,
                Provider = (FiberServiceProvider) metric.FiberServiceProviderId,
                ResourceId = metric.ResourceId,
                OrderCodeOlo = metric.OrderCodeOLO,
                ArubaOrderDate = metric.ArubaOrderDate,
                ArubaActivationRequestDate = metric.ArubaActivationRequestDate,
                ArubaActivationCompleteDate = metric.ArubaActivationCompleteDate,
                ProviderActivationRequestDate = metric.ProviderActivationRequestDate,
                ProviderActivationCompleteDate = metric.ProviderActivationCompleteDate,
                AgreedActivationCompleteDate = metric.AgreedActivationCompleteDate,
                ProviderActivationDurationDays = metric.ProviderActivationDurationDays,
                ArubaActivationDurationDays = metric.ArubaActivationDurationDays,
                ProviderActivationDelayDays = metric.ProviderActivationDelayDays,
                ArubaActivationDelayDays = metric.ArubaActivationDelayDays,
                IsProviderActivationWithinSla = metric.IsProviderActivationWithinSla,
                IsArubaActivationWithinSla = metric.IsArubaActivationWithinSla,
                IsPerformanceMeasurable = metric.IsPerformanceMeasurable,
                ActivationDurationDays = metric.ActivationDurationDays,
                ProviderPerformance = metric.ProviderPerformance,
                NetPerformance = metric.NetPerformance,
                ProviderSuspensionDays = metric.ProviderSuspensionDays,
                OloSuspensionDays = metric.OloSuspensionDays,
                OloDacDelayDays = metric.OloDacDelayDays,
                AreaCode = metric.AreaCode
            }).ToList();
        }

        public List<FiberServicePendingMetric> GetFiberServicePendingMetrics()
        {
            return _arubaDeliveryReadDAL.Context.GetFiberServicePendingMetrics()
                .Select(metric => new FiberServicePendingMetric
                {
                    ServiceId = metric.ServiceId,
                    ArubaActivationRequestDate = metric.ArubaActivationRequestDate,
                    ArubaActivationCompleteDate = metric.ArubaActivationCompleteDate,
                    ProviderActivationCompleteDate = metric.ProviderActivationCompleteDate,
                    AgreedActivationCompleteDate = metric.AgreedActivationCompleteDate,
                    ProviderActivationDurationDays = metric.ProviderActivationDurationDays,
                    ArubaActivationDurationDays = metric.ArubaActivationDurationDays,
                    ProviderActivationDelayDays = metric.ProviderActivationDelayDays,
                    ArubaActivationDelayDays = metric.ArubaActivationDelayDays,
                    LastUpdateDateUtc = metric.LastUpdateDateUtc,
                    IsFinalized = metric.IsFinalized,
                    Errors = metric.Errors
                }).ToList();
        }

        public FiberServiceTechnicalInfo GetFiberServiceTechnicalInfo(int serviceId)
        {
            return _arubaDeliveryReadDAL.Context.GetFiberServiceTechnicalInfo(serviceId).Select(info => new FiberServiceTechnicalInfo
            {
                Technology = (FiberServiceTechnology)info.TechnologyId,
                Provider = (FiberServiceProvider)info.ProviderId,
                ConnectionType = (FiberServiceConnectionType)info.ConnectionTypeId,
                ProviderBandwidthCode = info.ProviderBandwidthCode,
                RadiusProfileCode = info.RadiusProfileCode,
                ProvisioningProfileId = info.ProvisioningProfileId,
                Pop = info.Pop,
                Kit = info.Kit,
                Uvlan = info.Uvlan,
                Svlan = info.Svlan,
                Cvlan = info.Cvlan,
                RadiusUserId = info.RadiusUserId,
                ProviderDeviceCode = info.ProviderDeviceCode,
                ProviderConnectionTypeCode = info.ProviderConnectionTypeCode,
                ProviderInterfaceCode = info.ProviderInterfaceCode,
                MaxDownloadMbps = info.MaxDownloadMbps,
                MaxUploadMbps = info.MaxUploadMbps
            }).SingleOrDefault();
        }

        public List<FiberServiceVoiceModule> GetFiberServiceVoiceModules(int? serviceId = null, string messageNetDocumentId = null, int? customerDocumentFileId = null)
        {
            return _arubaDeliveryReadDAL.Context.GetFiberServiceVoiceModules(serviceId, messageNetDocumentId, customerDocumentFileId).Select(it =>
            {
                var date = it.CreatedOnUtc.HasValue ? it.CreatedOnUtc : null;

                return
                   new FiberServiceVoiceModule
                   {
                       ModuleId = it.FiberServiceVoiceModuleId,
                       FileId = it.ServiceCustomerDocumentFileId,
                       FileStatus = (CustomerDocumentFileStatus)it.ServiceCustomerDocumentFileStatusId,
                       FileType = (CustomerDocumentFileType)it.ServiceCustomerDocumentFileTypeId,
                       RejectionReason = it.RejectionReason,
                       MessageNetDocumentId = it.MessageNetDocumentId,
                       IsReplaced = it.IsReplaced,
                       SourceFileName = it.SourceFileName,
                       CreatedOnUtc = date.Value
                   };
            }).ToList();
        }

        public string GetCityPhonePrefixByIstatCode(string istatCode)
        {
            return _arubaDeliveryReadDAL.Context.GetFiberServiceVoicePhonePrefixByIstatCode(istatCode).FirstOrDefault();
        }

        public List<PassiveInvoiceGetCheckCriteriaParameter> PassiveInvoiceGetCheckCriteriaParameters(int? passiveInvoiceCheckCriteriaId = null, PassiveInvoiceProvider? passiveInvoiceProviderId = null, int? passiveInvoiceCheckCriteriaParameterId = null)
        {
            return _arubaDeliveryReadDAL.Context.PassiveInvoiceGetCheckCriteriaParameters(passiveInvoiceCheckCriteriaId, (int?)passiveInvoiceProviderId, passiveInvoiceCheckCriteriaParameterId)
                   .Select(checkCriteria => new PassiveInvoiceGetCheckCriteriaParameter
                   {
                       PassiveInvoiceCheckCriteriaParameterId = checkCriteria.PassiveInvoiceCheckCriteriaParameterId,
                       PassiveInvoiceCheckCriteriaId = checkCriteria.PassiveInvoiceCheckCriteriaId,
                       PassiveInvoiceProviderId = (PassiveInvoiceProvider)checkCriteria.PassiveInvoiceProviderId,
                       PassiveInvoiceCheckCriteriaParameterType = (PassiveInvoiceCheckCriteriaParameterType)checkCriteria.PassiveInvoiceCheckCriteriaParameterTypeId,
                       Name = checkCriteria.Name,
                       Kind = (PassiveInvoiceCheckCriteriasParameterKind?)checkCriteria.Kind
                   }).ToList();
        }

        public List<PassiveInvoiceGetCheckCriteriaParameterValue> PassiveInvoiceGetCheckCriteriaParameterValues(int? passiveInvoiceCheckCriteriaParameterValueId = null, int? passiveInvoiceCheckCriteriaParameterId = null)
        {
            return _arubaDeliveryReadDAL.Context.PassiveInvoiceGetCheckCriteriaParameterValues(passiveInvoiceCheckCriteriaParameterValueId, passiveInvoiceCheckCriteriaParameterId)
                   .Select(checkCriteria => new PassiveInvoiceGetCheckCriteriaParameterValue
                   {
                       PassiveInvoiceCheckCriteriaParameterValueId = checkCriteria.PassiveInvoiceCheckCriteriaParameterValueId,
                       PassiveInvoiceCheckCriteriaParameterId = checkCriteria.PassiveInvoiceCheckCriteriaParameterId,
                       Name = checkCriteria.Name
                   }).ToList();
        }

        public List<PassiveInvoiceGetCheckCriteria> PassiveInvoiceGetCheckCriterias()
        {
            return _arubaDeliveryReadDAL.Context.PassiveInvoiceGetCheckCriterias()
                   .Select(checkCriteria => new PassiveInvoiceGetCheckCriteria
                   {
                       PassiveInvoiceCheckCriteriaId = checkCriteria.PassiveInvoiceCheckCriteriaId,
                       Name = checkCriteria.Name,
                       Description = checkCriteria.Description,
                       IsImplicit = checkCriteria.IsImplicit,
                       CheckerClassName = checkCriteria.CheckerClassName
                   }).ToList();
        }

        public List<PassiveInvoiceGetTemplateEntryCheckCriteriaParameter> PassiveInvoiceGetTemplateEntryCheckCriteriaParameters(int passiveInvoiceTemplateEntryId)
        {
            return _arubaDeliveryReadDAL.Context.PassiveInvoiceGetTemplateEntryCheckCriteriaParameters(passiveInvoiceTemplateEntryId)
                   .Select(templateEntryCheckCriteriaParameter => new PassiveInvoiceGetTemplateEntryCheckCriteriaParameter
                   {
                       PassiveInvoiceTemplateEntryId = templateEntryCheckCriteriaParameter.PassiveInvoiceTemplateEntryId,
                       PassiveInvoiceCheckCriteriaId = templateEntryCheckCriteriaParameter.PassiveInvoiceCheckCriteriaId,
                       PassiveInvoiceCheckCriteriaParameterId = templateEntryCheckCriteriaParameter.PassiveInvoiceCheckCriteriaParameterId,
                       PassiveInvoiceProviderId = (PassiveInvoiceProvider)templateEntryCheckCriteriaParameter.PassiveInvoiceProviderId,
                       PassiveInvoiceCheckCriteriaParameterType = (PassiveInvoiceCheckCriteriaParameterType)templateEntryCheckCriteriaParameter.PassiveInvoiceCheckCriteriaParameterTypeId,
                       Name = templateEntryCheckCriteriaParameter.Name,
                       Kind = (PassiveInvoiceCheckCriteriasParameterKind?)templateEntryCheckCriteriaParameter.Kind
                   }).ToList();
        }

        public List<PassiveInvoiceGetTemplateEntryCheckCriteriaParameterValue> PassiveInvoiceGetTemplateEntryCheckCriteriaParameterValues(int passiveInvoiceTemplateEntryId, int? passiveInvoiceCheckCriteriaParameterId = null)
        {
            return _arubaDeliveryReadDAL.Context.PassiveInvoiceGetTemplateEntryCheckCriteriaParameterValues(passiveInvoiceTemplateEntryId, passiveInvoiceCheckCriteriaParameterId)
                   .Select(templateEntryCheckCriteriaParameterValue => new PassiveInvoiceGetTemplateEntryCheckCriteriaParameterValue
                   {
                       PassiveInvoiceTemplateEntryId = templateEntryCheckCriteriaParameterValue.PassiveInvoiceTemplateEntryId,
                       PassiveInvoiceCheckCriteriaId = templateEntryCheckCriteriaParameterValue.PassiveInvoiceCheckCriteriaId,
                       PassiveInvoiceCheckCriteriaParameterId = templateEntryCheckCriteriaParameterValue.PassiveInvoiceCheckCriteriaParameterId,
                       PassiveInvoiceCheckCriteriaParameterValueId = templateEntryCheckCriteriaParameterValue.PassiveInvoiceCheckCriteriaParameterValueId,
                       PassiveInvoiceCheckCriteriaValueId = (PassiveInvoiceCheckCriteriaValue)templateEntryCheckCriteriaParameterValue.PassiveInvoiceCheckCriteriaValueId
                   }).ToList();
        }

        public List<PassiveInvoiceGetCheckCriteriaValue> PassiveInvoiceGetCheckCriteriaValues()
        {
            return _arubaDeliveryReadDAL.Context.PassiveInvoiceGetCheckCriteriaValues()
                .Select(checkCriteriaValues => new PassiveInvoiceGetCheckCriteriaValue
                {
                    PassiveInvoiceCheckCriteriaValueId = checkCriteriaValues.PassiveInvoiceCheckCriteriaValueId,
                    Name = checkCriteriaValues.Name
                }).ToList();
        }

        public List<FiberServiceEmptyInterventionPin> FiberServiceEmptyInterventionGetPins(DateTime? creationDateFrom = null, DateTime? creationDateTo = null, string pin = null, int? serviceId = null, string orderCodeOLO = null, DTOEnums.FiberServiceEmptyInterventionPinStatuses? fiberServiceEmptyInterventionStatusId = null, int? fiberServiceEmptyInterventionId = null, DTOEnums.FiberServiceOrderCustomerType? orderCustomerType = null)
        {
            return _arubaDeliveryReadDAL.Context.FiberServiceEmptyInterventionGetPins(creationDateFrom, creationDateTo, pin, serviceId, orderCodeOLO, (int?)fiberServiceEmptyInterventionStatusId, fiberServiceEmptyInterventionId, (int?)orderCustomerType)
                    .Select(ei => new FiberServiceEmptyInterventionPin
                    {
                        FiberServiceEmptyInterventionId = ei.FiberServiceEmptyInterventionId,
                        Pin = ei.Pin,
                        ServiceId = ei.FiberServiceId.Value,
                        FiberServiceWorkOrderId = ei.FiberServiceWorkOrderId,
                        OrderCodeOLO = ei.OrderCodeOLO,
                        CreationDateUtc = ei.CreationDateUtc,
                        CreatedBy = ei.CreatedBy,
                        FiberServiceEmptyInterventionStatusId = (FiberServiceEmptyInterventionPinStatuses)ei.FiberServiceEmptyInterventionStatusId,
                        OperatorReason = ei.OperatorReason,
                        OrderId = ei.OrderId,
                        OrderCreationDateUtc = ei.OrderCreationDateUtc,
                        FiberServiceOperationId = ei.FiberServiceOperationId,
                        RequestNotificationId = ei.RequestNotificationId,
                        RequestReasonCode = ei.RequestReasonCode,
                        RequestReasonMessage = ei.RequestReasonMessage,
                        FiberServiceEventTypeId = (FiberServiceEventType?)ei.FiberServiceEventTypeId
                    }).ToList();
        }

        public List<FiberServiceEmptyInterventionPin> FiberServiceEmptyInterventionGetPendingOrdersCreation()
        {
            return _arubaDeliveryReadDAL.Context.FiberServiceEmptyInterventionGetPendingOrdersCreation()
                    .Select(ei => new FiberServiceEmptyInterventionPin
                    {
                        FiberServiceEmptyInterventionId = ei.FiberServiceEmptyInterventionId,
                        Pin = ei.Pin,
                        ServiceId = ei.FiberServiceId.Value,
                        FiberServiceWorkOrderId = ei.FiberServiceWorkOrderId,
                        OrderCodeOLO = ei.OrderCodeOLO,
                        CreationDateUtc = ei.CreationDateUtc,
                        CreatedBy = ei.CreatedBy,
                        FiberServiceEmptyInterventionStatusId = (FiberServiceEmptyInterventionPinStatuses)ei.FiberServiceEmptyInterventionStatusId,
                        OperatorReason = ei.OperatorReason,
                        OrderId = ei.OrderId,
                        OrderCreationDateUtc = ei.OrderCreationDateUtc,
                        FiberServiceOperationId = ei.FiberServiceOperationId,
                        RequestNotificationId = ei.RequestNotificationId,
                        RequestReasonCode = ei.RequestReasonCode,
                        RequestReasonMessage = ei.RequestReasonMessage,
                        FiberServiceEventTypeId = (FiberServiceEventType?)ei.FiberServiceEventTypeId
                    }).ToList();
        }

        public List<string> GetFiberServiceRouterTasksByModel(string vendor, string model)
        {
            return _arubaDeliveryReadDAL.Context.GetFiberServiceRouterTasksByModel(vendor, model)
                    .ToList();
        }

        public FiberServiceRouterTask GetFiberServiceRouterTask(string taskCode, string vendor, string model)
        {
            return _arubaDeliveryReadDAL.Context.GetFiberServiceRouterTask(taskCode, vendor, model)
                    .Select(rt => new FiberServiceRouterTask
                    {
                        FiberServiceRouterTaskCode = rt.FiberServiceRouterTaskCode,
                        FiberServiceRouterVendor = rt.FiberServiceRouterVendor,
                        FiberServiceRouterModel = rt.FiberServiceRouterModel,
                        AcsTemplateName = rt.AcsTemplateName,
                        AcsTaskName = rt.AcsTaskName
                    }).FirstOrDefault();
        }

        public List<FiberServiceRenewJob> GetFiberServiceRenewJobs(int? batchWorkflowMessageId, DateTime batchExpiresOnUtc)
        {
            Func<GetFiberServiceRenewJobs_Result, FiberServiceRenewJob> mapper = dbResult => new FiberServiceRenewJob
            {
                RenewJobId = dbResult.FiberServiceRenewJobId,
                ServiceId = dbResult.ServiceId.Value,
                ExpireDate = dbResult.ExpireDate.Value,
                FrequencyDuration = dbResult.FrequencyDuration.Value,
                PendingRenewOrderId = dbResult.PendingRenewOrderId,
                OrderCustomerType = (FiberServiceOrderCustomerType)dbResult.OrderCustomerTypeId.Value,
                EInvoicingOrderQueueItemId = dbResult.EInvoicingOrderQueueItemId
            };

            try
            {
                return _arubaDeliveryFullDAL.Context.GetFiberServiceRenewJobs(batchWorkflowMessageId, batchExpiresOnUtc).Select(mapper).ToList();
            }
            catch (EntityCommandExecutionException ex) when ((ex.InnerException as SqlException).ContainsMessageCode())
            {
                throw new WorkflowOperationException(((SqlException)ex.InnerException).GetMessageCode(MessageCodesConnectivity.SqlMessageCodes));
            }
        }
        public List<FiberServiceToSendEndContractCommunication> GetFiberServiceToSendEndContractCommunications()
        {
            return _arubaDeliveryReadDAL.Context.GetFiberServiceToSendEndContractCommunications().Select(service => new FiberServiceToSendEndContractCommunication
            {
                ServiceId = service.ServiceId,
                OFResourceId = service.OFResourceId,
                ContractEndDate = service.ContractEndDate,
                FiberServiceTypeDescription = service.FiberServiceTypeDescription,
                DefaultContractDurationMonths = service.DefaultContractDurationMonths,
                DiscountCode = service.DiscountCode,
                DiscountEndDate = service.DiscountEndDate,
                IsMiseVoucherActive = service.IsMiseVoucherActive == 1
            }).ToList();
        }

        public List<FiberServiceToExtendContract> GetFiberServiceToExtendContract()
        {
            return _arubaDeliveryReadDAL.Context.GetFiberServiceToExtendContract().Select(service => new FiberServiceToExtendContract
            {
                ServiceId = service.ServiceId,
                ContractEndDate = service.ContractEndDate,
                ContractDuration = service.DefaultContractDurationMonths
            }).ToList();
        }

        public List<FiberServiceComplianceCommunications> GetFiberServiceComplianceCommunications(DTOEnums.ServiceNotificationsStatuses? fiberServiceComplianceCommunicationStatusId = null)
        {
            return _arubaDeliveryReadDAL.Context.GetFiberServiceComplianceCommunications((int?)fiberServiceComplianceCommunicationStatusId).Select(fscc => new FiberServiceComplianceCommunications
            {
                FiberServiceComplianceCommunicationId = fscc.FiberServiceComplianceCommunicationId,
                FiberServiceComplianceCommunicationStatusId = (ServiceNotificationsStatuses)fscc.FiberServiceComplianceCommunicationStatusId,
                Year = fscc.Year,
                StartExecutionDateUtc = fscc.StartExecutionDateUtc,
                ErrorMessage = fscc.ErrorMessage,
                CommunicationType = (FiberServiceComplianceCommunicationTypes)fscc.FiberServiceComplianceCommunicationTypeId
            }).ToList();
        }

        public List<FiberServiceComplianceCommunicationDetails> GetFiberServiceComplianceCommunicationDetails(int fiberServiceComplianceCommunicationId, DTOEnums.FiberServiceComplianceCommunicationDetailStatuses? fiberServiceComplianceCommunicationDetailStatusId = null)
        {
            return _arubaDeliveryReadDAL.Context.GetFiberServiceComplianceCommunicationDetails(fiberServiceComplianceCommunicationId, (int?)fiberServiceComplianceCommunicationDetailStatusId).Select(fsccd => new FiberServiceComplianceCommunicationDetails
            {
                FiberServiceComplianceCommunicationDetailId = fsccd.FiberServiceComplianceCommunicationDetailId,
                FiberServiceComplianceCommunicationId = fsccd.FiberServiceComplianceCommunicationId,
                FiberServiceComplianceCommunicationDetailStatusId = (FiberServiceComplianceCommunicationDetailStatuses)fsccd.FiberServiceComplianceCommunicationDetailStatusId,
                SendAtUtc = fsccd.SendAtUtc,
                SendErrorMessage = fsccd.SendErrorMessage,
                FiberServiceComplianceCommunicationServiceTypeId = (FiberServiceComplianceCommunicationServiceTypes)fsccd.FiberServiceComplianceCommunicationServiceTypeId,
                ServiceId = fsccd.ServiceId,
                LineIdentificationCode = fsccd.LineIdentificationCode,
                Login = fsccd.Login,
                CustomerSurname = fsccd.CustomerSurname,
                CustomerName = fsccd.CustomerName,
                Email = fsccd.Email,
                Service = fsccd.Service,
                HasVoice = fsccd.HasVoice,
                ContractRenewDate = fsccd.ContractRenewDate,
                OrderId = fsccd.OrderId,
                PeriodFeePriceList = fsccd.PeriodFeePriceList,
                PeriodFeePromotion = fsccd.PeriodFeePromotion,
                ActivationCost = fsccd.ActivationCost,
                VatRate = fsccd.VatRate,
                PaymentPeriod = fsccd.PaymentPeriod
            }).ToList();
        }

        public List<GetOffice365ForQuadratura> GetOffice365ForQuadratura(out Exception ex)
        {
            ex = null;
            List<GetOffice365ForQuadratura> result = null;
            try
            {
                result = _arubaDeliveryReadDAL.Context.GetOffice365ForQuadratura().Where(x => (Office365Statuses)x.ServiceStatusID != Office365Statuses.Deleted).Select(estrazioneOfficeSQL =>
                {
                    Office365Statuses? statoServizio = null;
                    statoServizio = (Office365Statuses)estrazioneOfficeSQL.ServiceStatusID;
                    return new GetOffice365ForQuadratura
                    {
                        LoginID = estrazioneOfficeSQL.LoginID,
                        TenantId = estrazioneOfficeSQL.TenantId,
                        UsernameAruba = estrazioneOfficeSQL.UsernameAruba,
                        IdSottoscrizione = estrazioneOfficeSQL.IdSottoscrizione,
                        PacchettoAcquistato = estrazioneOfficeSQL.PacchettoAcquistato.Replace("_", " "),
                        DataAttivazione = estrazioneOfficeSQL.DataAttivazione,
                        DataScadenza = estrazioneOfficeSQL.DataScadenza,
                        DominioPrimario = estrazioneOfficeSQL.DominioPrimario,
                        IdUtenteAmministratore = estrazioneOfficeSQL.IdUtenteAmministratore,
                        NumeroLicenzeAcquistate = estrazioneOfficeSQL.NumeroLicenzeAcquistate,
                        StatoSottoscrizione = estrazioneOfficeSQL.StatoSottoscrizione,
                        ServiceStatusID = statoServizio,
                        DominioCliente = estrazioneOfficeSQL.DominioCliente,
                        DurataRinnovoAutomatico = estrazioneOfficeSQL.DurataRinnovoAutomatico,
                        RinnovoAutomatico = estrazioneOfficeSQL.RinnovoAutomatico == 1 ? true :  false
                    };
                }).ToList();
            }
            catch (Exception e)
            {
                ex = e;
            }
            return result;
        }

        public List<FiberServiceRouterType> GetFiberServiceRouterTypes()
        {
            return _arubaDeliveryReadDAL.Context.GetFiberServiceRouterTypes().Select(routerType => new FiberServiceRouterType
            {
                RouterTypeId = routerType.RouterTypeId,
                Code = routerType.Code,
                Description = routerType.Description,
                OFDeviceType = routerType.OFDeviceType,
                Provider = (FiberServiceProvider)routerType.FiberServiceProviderId,
                DefaultCgnatState = routerType.DefaultCgnatState
            }).ToList();
        }

        public List<FiberServicePendingRouterDelivery> GetFiberServicePendingRouterDeliveries()
        {
            return _arubaDeliveryReadDAL.Context.GetFiberServicePendingRouterDeliveries().Select(routerDelivery => new FiberServicePendingRouterDelivery
            {
                ServiceId = routerDelivery.ServiceId,
                WorkOrderId = routerDelivery.WorkOrderId,
                WorkOrderCode = routerDelivery.WorkOrderCode,
                WorkOrderType = (FiberServiceWorkOrderType)routerDelivery.WorkOrderTypeId,
                WorkOrderStatus = (FiberServiceWorkOrderStatus)routerDelivery.WorkOrderStatusId,
                DeliverySdoNotifyOperationId = routerDelivery.DeliverySdoNotifyOperationId,
                DeliverySdoNotifyIssueKey = routerDelivery.DeliverySdoNotifyIssueKey,
                DeliverySdoNotifyProcessingAttempt = routerDelivery.DeliverySdoNotifyProcessingAttempt,
                ReturnSdoNotifyOperationId = routerDelivery.ReturnSdoNotifyOperationId,
                ReturnSdoNotifyProcessingAttempt = routerDelivery.ReturnSdoNotifyProcessingAttempt,
                ReturnSdoNotifyIssueKey = routerDelivery.ReturnSdoNotifyIssueKey
            }).ToList();
        }

        public FiberServiceIpProvisioningState GetFiberServiceIpProvisioningState(int serviceId)
        {
            return _arubaDeliveryFullDAL.Context.GetFiberServiceIpProvisioningState(serviceId).Select(ipProvisioningState => new FiberServiceIpProvisioningState
            {
                StaticIpv4ServiceStatus = ipProvisioningState.StaticIpv4ServiceStatusId.HasValue ? (ServiceStatuses)ipProvisioningState.StaticIpv4ServiceStatusId.Value : ServiceStatuses.NotActive,
                StaticIpv4AdditionalServiceId = ipProvisioningState.StaticIpv4AdditionalServiceId,
                StaticIpv6ServiceStatus = ipProvisioningState.StaticIpv6ServiceStatusId.HasValue ? (ServiceStatuses)ipProvisioningState.StaticIpv6ServiceStatusId.Value : ServiceStatuses.NotActive,
                StaticIpv6AdditionalServiceId = ipProvisioningState.StaticIpv6AdditionalServiceId,
                IsCgnatEnabled = ipProvisioningState.IsCgnatEnabled,
                CgnatPendingWorkOrderId = ipProvisioningState.CgnatPendingWorkOrderId,
                CgnatPendingWorkOrderStatus = (FiberServiceWorkOrderStatus?)ipProvisioningState.CgnatPendingWorkOrderStatusId
            }).FirstOrDefault();
        }

        public List<FiberServiceVoucher> GetFiberServiceVoucherUnprocessed(DTOEnums.FiberServiceVoucherType? voucherType = null, bool includeNotActive = false)
        {
            return _arubaDeliveryReadDAL.Context.GetFiberServiceVoucherUnprocessed((int?)voucherType, includeNotActive).Select(voucher => new FiberServiceVoucher()
            {
                Code = voucher.Code,
                CreatedOnUtc = voucher.CreatedOnUtc,
                FiberServiceVoucherId = voucher.FiberServiceVoucherId,
                NumberOfAttempts = voucher.NumberOfAttempts,
                Processed = voucher.Processed,
                ServiceId = voucher.ServiceId,
                UpdatedOnUtc = voucher.UpdatedOnUtc,
                OrderId = voucher.OrderID,
                FiberServiceVoucherType = (FiberServiceVoucherType)voucher.FiberServiceVoucherTypeId
            }).ToList();
        }

        public List<FiberServiceOpenFiberVoucherCandidate> GetFiberServiceOpenFiberVoucherCandidates(DateTime minLineActivationDate, DateTime maxLineActivationDate)
        {
            return _arubaDeliveryFullDAL.Context.GetFiberServiceOpenFiberVoucherCandidates(minLineActivationDate, maxLineActivationDate).Select(voucherCandidate => new FiberServiceOpenFiberVoucherCandidate
            {
                ServiceId = voucherCandidate.ServiceId,
                ActivationIstatCode = voucherCandidate.ActivationIstatCode
            }).ToList();
        }

        public List<FiberServiceUnpaidOrdersThresholdCandidate> GetFiberServiceUnpaidOrdersThresholdCandidates(string reminderCode)
        {
            return _arubaDeliveryReadDAL.Context.GetFiberServiceUnpaidOrdersThresholdCandidates(reminderCode)
                .Select(s => new FiberServiceUnpaidOrdersThresholdCandidate()
                {
                    CustomerID = s.CustomerID,
                    LastAlertDate = s.LastAlertDate,
                    Login = s.Login,
                    LoginID = s.LoginID,
                    ServiceId = s.ServiceId
                })
                .ToList();
        }

        public FiberServiceOwnership GetFiberServiceOwnership(int serviceId)
        {
            return _arubaDeliveryReadDAL.Context.GetFiberServiceOwnership(serviceId).Select(ownership => new FiberServiceOwnership
            {
                CustomerId = ownership.CustomerID,
                LoginId = ownership.LoginID,
                Login = ownership.Login
            }).SingleOrDefault();
        }

        public FiberServiceParentalControlSetting GetFiberServiceParentalControlSetting(int serviceId)
        {
            FiberServiceParentalControlSetting result = _arubaDeliveryReadDAL.Context.GetFiberServiceParentalControlSetting(serviceId)
                .GroupBy(setting => setting.ServiceId)
                .Select(group => new FiberServiceParentalControlSetting
                {
                    SettingId = group.First().ParentalControlSettingId,
                    Status = (ServiceStatuses?)group.First().ParentalControlStatusId ?? ServiceStatuses.NotActive,
                    DnsServerId = group.First().ParentalControlDnsServerId,
                    FilterIds = group.Where(setting => setting.ParentalControlFilterId.HasValue)
                        .Select(setting => setting.ParentalControlFilterId.Value)
                        .OrderBy(filterId => filterId)
                        .ToList()
                }).SingleOrDefault();

            if (result == null)
            {
                result = new FiberServiceParentalControlSetting
                {
                    Status = ServiceStatuses.NotActive,
                    FilterIds = new List<int>()
                };
            }

            return result;
        }

        public List<FiberServiceParentalControlSettingHistoryEntry> GetFiberServiceParentalControlSettingHistory(int serviceId, int? settingIdLowerThan, int resultsLimit)
        {
            return _arubaDeliveryReadDAL.Context.GetFiberServiceParentalControlSettingHistory(serviceId, settingIdLowerThan, resultsLimit)
                .GroupBy(historyEntry => historyEntry.SettingId)
                .Select(group => new FiberServiceParentalControlSettingHistoryEntry
                {
                    SettingId = group.Key,
                    DnsServerName = group.First().DnsServerName,
                    RequestedBy = group.First().RequestedBy,
                    RequestedOnUtc = group.First().RequestedOnUtc,
                    IsProcessed = group.First().IsProcessed,
                    ProcessingDetails = group.First().ProcessingDetails,
                    RadiusResponse = group.First().RadiusResponse,
                    RadiusRequest = group.First().RadiusRequest,
                    FilterIds = group.Where(setting => setting.ParentalControlFilterId.HasValue)
                        .Select(setting => setting.ParentalControlFilterId.Value)
                        .OrderBy(filterId => filterId)
                        .ToList()
                }).ToList();
        }

        public List<FiberServiceParentalControlDnsServer> GetFiberServiceParentalControlDnsServers()
        {
            return _arubaDeliveryReadDAL.Context.GetFiberServiceParentalControlDnsServers().GroupBy(dnsServer => dnsServer.ParentalControlDnsServerId)
                .Select(group => new FiberServiceParentalControlDnsServer
                {
                    DnsServerId = group.Key,
                    PrimaryIpv4Address = group.First().PrimaryIpv4Address,
                    SecondaryIpv4Address = group.First().SecondaryIpv4Address,
                    PrimaryIpv6Address = group.First().PrimaryIpv6Address,
                    SecondaryIpv6Address = group.First().SecondaryIpv6Address,
                    FilterIds = group.Where(setting => setting.ParentalControlFilterId.HasValue)
                        .Select(setting => setting.ParentalControlFilterId.Value)
                        .OrderBy(filterId => filterId)
                        .ToList()
                }).ToList();
        }

        public List<FiberServiceParentalControlSettingToProcess> GetFiberServiceParentalControlSettingsToProcess(DateTime requestedBeforeUtc)
        {
            return _arubaDeliveryReadDAL.Context.GetFiberServiceParentalControlSettingsToProcess(requestedBeforeUtc).Select(setting => new FiberServiceParentalControlSettingToProcess
            {
                SettingId = setting.ParentalControlSettingId,
                ServiceId = setting.FiberServiceId,
                ProcessingId = setting.ProcessingId
            }).ToList();
        }

        public FiberServiceParentalControlSettingProcessingData GetFiberServiceParentalControlSettingProcessingData(int settingId, string processingId)
        {
            return _arubaDeliveryReadDAL.Context.GetFiberServiceParentalControlSettingProcessingData(settingId, processingId).Select(processingData => new FiberServiceParentalControlSettingProcessingData
            {
                RadiusUserName = processingData.RadiusUserName,
                ConnectivityStatus = (ConnectivityServiceStatus)processingData.ConnectivityServiceStatusId,
                DnsServerId = processingData.ParentalControlDnsServerId,
                PrimaryIpv4Address = processingData.PrimaryIpv4Address,
                SecondaryIpv4Address = processingData.SecondaryIpv4Address,
                PrimaryIpv6Address = processingData.PrimaryIpv6Address,
                SecondaryIpv6Address = processingData.SecondaryIpv6Address
            }).SingleOrDefault();
        }

        public List<FiberServiceDiscountVoucherCampaign> GetFiberServiceDiscountVoucherCampaigns(string code = null)
        {
            return _arubaDeliveryReadDAL.Context.GetFiberServiceDiscountVoucherCampaigns(code).Select(campaign => new FiberServiceDiscountVoucherCampaign
            {
                CampaignId = campaign.DiscountVoucherCampaignId,
                CampaignCode = campaign.CampaignCode,
                CampaignDescription = campaign.CampaignDescription,
                DiscountContext = campaign.DiscountContext,
                VoucherCodePrefix = campaign.VoucherCodePrefix,
                IsGeneric = campaign.IsGeneric,
                IsReferral = campaign.IsReferral
            }).ToList();
        }

        public List<FiberServiceCustomerFlag> GetFiberServiceCustomerFlags(int? customerId = null, string vatNumber = null, string fiscalCode = null)
        {
            return _arubaDeliveryReadDAL.Context.GetFiberServiceCustomerFlags(customerId, vatNumber, fiscalCode)
                .Select(flagId => (FiberServiceCustomerFlag)flagId.Value)
                .ToList();
        }

        public List<FiberServiceAntiFraudServiceData> GetFiberServiceAntiFraudServices(int customerId)
        {
            return _arubaDeliveryReadDAL.Context.GetFiberServiceAntiFraudServices(customerId).Select(service => new FiberServiceAntiFraudServiceData
            {
                DeactivationRequestedOnUtc = service.DeactivationRequestedOnUtc,
                ActivationBuildingId = service.ActivationBuildingId,
                ActivationEgonAddressNumberId = service.ActivationEgonAddressNumberId,
                Provider = (FiberServiceProvider)service.ProviderId
            }).ToList();
        }

        public FiberServiceVoucherUsageSummaryResult GetFiberServiceVouchersUsageSummary(int? campaignId, string voucherCode, bool includeNotActivated,
            string sortBy = null, string sortMode = null, int? currentPage = null, int? pageSize = null)
        {
            var result = new FiberServiceVoucherUsageSummaryResult();

            var totalRecord = new ObjectParameter("TotalRecord", typeof(int));
            var vouchersUsage = _arubaDeliveryReadDAL.Context.GetFiberServiceVouchersUsageSummary(campaignId, voucherCode, includeNotActivated, sortBy, sortMode, currentPage, pageSize, totalRecord);

            result.VouchersUsageSummary = vouchersUsage.Select(voucherUsage => new FiberServiceVoucherUsageSummary
            {
                OrderId = voucherUsage.OrderId.Value,
                CampaignCode = voucherUsage.CampaignCode,
                CampaignDescription = voucherUsage.CampaignDescription,
                Affiliated = voucherUsage.Affiliated,
                VoucherCode = voucherUsage.VoucherCode,
                ConnectivityStatus = (ConnectivityServiceStatus)voucherUsage.ConnectivityStatusId,
                OrderDateUtc = voucherUsage.OrderDateUtc.Value,
                ActivationDateUtc = voucherUsage.ActivationDateUtc
            }).ToList();

            result.CurrentPage = currentPage;
            result.TotalRecord = (int)totalRecord.Value;

            return result;
        }

        public FiberServiceRevertedSddOrderResult GetFiberServiceRevertedSddOrdersInfo(int? orderId = null, int? serviceId = null, string ofResourceId = null, string login = null, DTOEnums.ConnectivityServiceStatus? connectivityStatus = null, bool? isProcessed = null, bool? isResolved = null,
            string sortBy = null, string sortMode = null, int? currentPage = null, int? pageSize = null)
        {
            var result = new FiberServiceRevertedSddOrderResult();

            var totalRecord = new ObjectParameter("TotalRecord", typeof(int));
            var revertedSddOrders = _arubaDeliveryReadDAL.Context.GetFiberServiceRevertedSddOrders(orderId, serviceId, ofResourceId, (int?)connectivityStatus, isProcessed, isResolved, login, sortBy, sortMode, currentPage, pageSize, totalRecord);

            result.Orders = revertedSddOrders.Select(orderData => new FiberServiceRevertedSddOrder
            {
                OrderId = orderData.OrderId.Value,
                ServiceId = orderData.ServiceId.Value,
                OFResourceId = orderData.OfResourceId,
                ActivationDate = orderData.ActivationDate,
                ExpirationDate = orderData.ExpirationDate,
                IsAutoSuspensionEnabled = orderData.IsAutoSuspensionEnabled.Value,
                Login = orderData.Login,
                Customer = orderData.Customer,
                TotalWithVat = orderData.TotalWithVat.Value,
                ConnectivityStatus = (ConnectivityServiceStatus)orderData.ConnectivityStatusId.Value,
                IsProcessed = orderData.IsProcessed.Value,
                SuspensionDate = orderData.SuspensionDate.Value,
                DeactivationDate = orderData.DeactivationDate.Value
            }).ToList();

            result.CurrentPage = currentPage;
            result.TotalRecord = (int)totalRecord.Value;

            return result;
        }

        public List<FiberServiceRevertedSddOrder> GetFiberServiceRevertedSddOrders(int? orderId = null, int? serviceId = null, string ofResourceId = null, string login = null, DTOEnums.ConnectivityServiceStatus? connectivityStatus = null, bool? isProcessed = null, bool? isResolved = null)
        {
            return GetFiberServiceRevertedSddOrdersInfo(
                orderId: orderId,
                serviceId: serviceId,
                ofResourceId: ofResourceId,
                login: login,
                connectivityStatus: connectivityStatus,
                isProcessed: isProcessed,
                isResolved: isResolved).Orders;
        }

        public List<FiberServiceRevertedSddToSuspend> GetFiberServiceRevertedSddToSuspend(DateTime suspensionThresholdDate)
        {
            return _arubaDeliveryReadDAL.Context.GetFiberServiceRevertedSddToSuspend(suspensionThresholdDate).Select(revertedSdd => new FiberServiceRevertedSddToSuspend
            {
                ServiceId = revertedSdd.ServiceId,
                OrderId = revertedSdd.OrderId,
                ExpirationDate = revertedSdd.ExpirationDate.Value,
                IsAutoSuspensionEnabled = revertedSdd.IsAutoSuspensionEnabled
            }).ToList();
        }

        public List<FiberServiceRevertedSddToResume> GetFiberServiceRevertedSddToResume()
        {
            return _arubaDeliveryReadDAL.Context.GetFiberServiceRevertedSddToResume().Select(serviceId => new FiberServiceRevertedSddToResume
            {
                ServiceId = serviceId.Value
            }).ToList();
        }

        public List<FiberServiceTypeChangeLog> GetFiberServiceTypeChangeLog(int serviceId)
        {
            return _arubaDeliveryReadDAL.Context.GetFiberServiceTypeChangeLog(serviceId).Select(changeLog => new FiberServiceTypeChangeLog
            {
                SourceServiceType = (FiberServiceType)changeLog.SourceServiceTypeId,
                DestinationServiceType = (FiberServiceType)changeLog.DestinationServiceTypeId,
                ChangedOnUtc = changeLog.ChangedOnUtc
            }).ToList();
    }

        public FiberXboxGamePassVoucherResult GetFiberXboxGamePassVouchers(int? serviceId = null, string ofResourceId = null, string serialNumber = null, DTOEnums.FiberXboxGamePassVoucherStatus? voucherStatus = null, bool includeNotActiveFibers = false,
            string sortBy = null, string sortMode = null, int? currentPage = null, int? pageSize = null)
        {
            var result = new FiberXboxGamePassVoucherResult();

            var totalRecord = new ObjectParameter("TotalRecord", typeof(int));
            var vouchers = _arubaDeliveryReadDAL.Context.GetFiberXboxGamePassVouchers(serviceId, ofResourceId, serialNumber, (int?)voucherStatus, includeNotActiveFibers, sortBy, sortMode, currentPage, pageSize, totalRecord);

            result.Vouchers = vouchers.Select(voucherData => new FiberXboxGamePassVoucher
            {
                VoucherId = voucherData.VoucherId.Value,
                ServiceId = voucherData.ServiceId.Value,
                OFResourceId = voucherData.OFResourceId,
                OrderId = voucherData.OrderId.Value,
                RequestedOnUtc = voucherData.RequestedOnUtc.Value,
                VoucherStatus = (FiberXboxGamePassVoucherStatus)voucherData.VoucherStatusId.Value,
                SerialNumber = voucherData.SerialNumber,
                PinCode = new SecureString(voucherData.PinCode).SecureData,
                GeneratedOnUtc = voucherData.GeneratedOnUtc,
                RevokedOnUtc = voucherData.RevokedOnUtc,
                IsProcessed = voucherData.IsProcessed.Value,
                IsAborted = voucherData.IsAborted.Value
            }).ToList();

            result.CurrentPage = currentPage;
            result.TotalRecord = (int)totalRecord.Value;

            return result;
}

        public FiberXboxGamePassVoucherProcessingState GetFiberXboxGamePassVoucherProcessingState(int voucherId)
        {
            return _arubaDeliveryFullDAL.Context.GetFiberXboxGamePassVoucherProcessingState(voucherId).Select(processingState => new FiberXboxGamePassVoucherProcessingState
            {
                ServiceId = processingState.ServiceId,
                OrderId = processingState.OrderId,
                VoucherStatus = (FiberXboxGamePassVoucherStatus)processingState.VoucherStatusId,
                SerialNumber = processingState.SerialNumber,
                PinCode = processingState.PinCode,
                GeneratedOnUtc = processingState.GeneratedOnUtc,
                RevokedOnUtc = processingState.RevokedOnUtc,
                IsProcessed = processingState.IsProcessed,
                IsProcessing = processingState.IsProcessing,
                ProcessingStatus = (FiberXboxGamePassVoucherProcessingStatus?)processingState.ProcessingStatusId,
                ProcessingStartedOnUtc = processingState.ProcessingStartedOnUtc,
                ProcessingJobId = processingState.ProcessingJobId,
                IsAborted = processingState.IsAborted,
                GenerationTransactionId = processingState.GenerationTransactionId,
                ReversalTransactionId = processingState.ReversalTransactionId,
                ProcessingAttempt = processingState.ProcessingAttempt,
                GenerationAttempt = processingState.GenerationAttempt,
                ReversalAttempt = processingState.ReversalAttempt,
                ProcessingLockedUntilUtc = processingState.ProcessingLockedUntilUtc
            }).SingleOrDefault();
}

        public List<FiberXboxGamePassVoucherToProcess> GetFiberXboxGamePassVouchersToProcess()
        {
            return _arubaDeliveryFullDAL.Context.GetFiberXboxGamePassVouchersToProcess().Select(voucher => new FiberXboxGamePassVoucherToProcess
            {
                VoucherId = voucher.VoucherId,
                OrderId = voucher.OrderId,
                VoucherStatus = (FiberXboxGamePassVoucherStatus)voucher.VoucherStatusId,
                OFResourceId = voucher.OFResourceId
            }).ToList();
        }

        public List<FiberXboxGamePassVoucherProcessingPendingJob> GetFiberXboxGamePassVoucherProcessingPendingJobs()
        {
            return _arubaDeliveryFullDAL.Context.GetFiberXboxGamePassVoucherProcessingPendingJobs().Select(job => new FiberXboxGamePassVoucherProcessingPendingJob
            {
                VoucherId = job.VoucherId.Value,
                ProcessingJobId = job.ProcessingJobId.Value
            }).ToList();
        }

		public PiracyShieldAgentFileChecksum GetPSAFileChecksum(string type)
        {
            return _arubaDeliveryReadDAL.Context.GetPSAFileChecksum(type).Select(s => new PiracyShieldAgentFileChecksum
            {
                Checksum = s.Checksum,
                LastUpdateOnUtc = s.LastUpdateOnUtc,
                Type = s.Type
            }).FirstOrDefault();
    }

		public PiracyShieldAgentToken GetPSAToken(string type)
        {
            return _arubaDeliveryReadDAL.Context.GetPSAToken(type).Select(s => new PiracyShieldAgentToken
            {
               Type = s.Type,
               Value = s.Value
            }).FirstOrDefault();
}

        public PiracyShieldAgentItemsResult GetPSAItems(string ticketId = null, string type = null, PiracyShieldAgentProcessingStatuses? processingStatusId = null, string value = null, string sortBy = null, string sortMode = null, int? currentPage = null, int? pageSize = null)
        {
            var result = new PiracyShieldAgentItemsResult();

            var totalRecord = new ObjectParameter("TotalRecord", typeof(int));
            var items = _arubaDeliveryFullDAL.Context.GetPSAItems(ticketId, type, (int?)processingStatusId, value, sortBy, sortMode, currentPage, pageSize, totalRecord);

            result.Items = items.Select(s => new PiracyShieldAgentItem
            {
                CreationDate = s.CreationDate,
                ErrorDescription = s.ErrorDescription,
                ExpirationDate = s.ExpirationDate,
                LastUpdateDate = s.LastUpdateDate,
                ProcessingEndDate = s.ProcessingEndDate,
                ProcessingStartDate = s.ProcessingStartDate,
                PSAProcessingStatus = (PiracyShieldAgentProcessingStatuses)s.PSAProcessingStatusId,
                TicketCreationDate = s.TicketCreationDate,
                TicketId = s.TicketId,
                Type = s.Type,
                Value = s.Value
            }).ToList();

            result.CurrentPage = currentPage;
            result.TotalRecord = (int)totalRecord.Value;

            return result;
    }

        public bool PSAItemExist(string ticketId, string ticketType)
        {
            return GetPSAItems(ticketId, ticketType).Items.Count() > 0;
}

        public PiracyShieldAgentItem GetPSAItem(string value)
        {
            return _arubaDeliveryFullDAL.Context.GetPSAItem(value).Select(s => new PiracyShieldAgentItem
            {
                CreationDate = s.CreationDate,
                ErrorDescription = s.ErrorDescription,
                ExpirationDate = s.ExpirationDate,
                LastUpdateDate = s.LastUpdateDate,
                ProcessingEndDate = s.ProcessingEndDate,
                ProcessingStartDate = s.ProcessingStartDate,
                PSAProcessingStatus = (PiracyShieldAgentProcessingStatuses)s.PSAProcessingStatusId,
                TicketCreationDate = s.TicketCreationDate,
                TicketId = s.TicketId,
                Type = s.Type,
                Value = s.Value
            }).First();
        }

        public List<PiracyShieldAgentItem> GetPSAItemsNotRevoked(string itemType)
        {
            return _arubaDeliveryFullDAL.Context.GetPSAItemsNotRevoked(itemType).Select(s => new PiracyShieldAgentItem
            {
                CreationDate = s.CreationDate,
                ErrorDescription = s.ErrorDescription,
                ExpirationDate = s.ExpirationDate,
                LastUpdateDate = s.LastUpdateDate,
                ProcessingEndDate = s.ProcessingEndDate,
                ProcessingStartDate = s.ProcessingStartDate,
                PSAProcessingStatus = (PiracyShieldAgentProcessingStatuses)s.PSAProcessingStatusId,
                TicketCreationDate = s.TicketCreationDate,
                TicketId = s.TicketId,
                Type = s.Type,
                Value = s.Value
            }).ToList();
        }

        public FiberServiceRouterReturnResult GetFiberServiceRouterReturns(string ofResourceId = null, string pickupCode = null, DTOEnums.FiberServiceWorkOrderStatus? routerReturnStatus = null, int? routerReturnOrderId = null, int? serviceId = null, DTOEnums.FiberServiceOrderCustomerType? orderCustomerType = null,
            string sortBy = null, string sortMode = null, int? currentPage = null, int? pageSize = null)
        {
            var result = new FiberServiceRouterReturnResult();

            var totalRecord = new ObjectParameter("TotalRecord", typeof(int));
            var routerReturns = _arubaDeliveryReadDAL.Context.GetFiberServiceRouterReturns(ofResourceId, pickupCode, (int?)routerReturnStatus, routerReturnOrderId, serviceId, (int?)orderCustomerType, sortBy, sortMode, currentPage, pageSize, totalRecord);

            result.RouterReturns = routerReturns.Select(routerReturnData => new FiberServiceRouterReturn
            {
                RouterReturnId = routerReturnData.RouterReturnId.Value,
                ServiceId = routerReturnData.ServiceId.Value,
                OFResourceId = routerReturnData.OFResourceId,
                RouterReturnOrderId = routerReturnData.RouterReturnOrderId,
                ProcessingStartedOnUtc = routerReturnData.ProcessingStartedOnUtc.Value,
                RouterReturnStatus = (FiberServiceWorkOrderStatus)routerReturnData.RouterReturnStatusId.Value,
                PickupCode = routerReturnData.PickupCode,
                PickupScheduledOnUtc = routerReturnData.PickupScheduledOnUtc,
                ReturnedOnUtc = routerReturnData.ReturnedOnUtc,
                IsCustomerUnreachable = routerReturnData.IsCustomerUnreachable ?? false,
                OrderId = routerReturnData.OrderId,
                OrderCustomerType = (FiberServiceOrderCustomerType?)routerReturnData.OrderCustomerTypeId,
                ChangeNumber = routerReturnData.ChangeNumber.Value
            }).ToList();

            result.CurrentPage = currentPage;
            result.TotalRecord = (int)totalRecord.Value;

            return result;
    }

        public FiberServiceRouterReturn GetFiberServiceRouterReturn(int routerReturnId)
        {
            return _arubaDeliveryFullDAL.Context.GetFiberServiceRouterReturnById(routerReturnId).Select(routerReturnData => new FiberServiceRouterReturn
            {
                RouterReturnId = routerReturnData.RouterReturnId,
                WorkOrderId = routerReturnData.WorkOrderId,
                ServiceId = routerReturnData.ServiceId,
                OFResourceId = routerReturnData.OFResourceId,
                OrderId = routerReturnData.OrderId,
                ProcessingStartedOnUtc = routerReturnData.ProcessingStartedOnUtc,
                RouterReturnStatus = (FiberServiceWorkOrderStatus)routerReturnData.RouterReturnStatusId,
                PickupCode = routerReturnData.PickupCode,
                PickupScheduledOnUtc = routerReturnData.PickupScheduledOnUtc,
                ReturnedOnUtc = routerReturnData.ReturnedOnUtc,
                IsCustomerUnreachable = routerReturnData.IsCustomerUnreachable,
                ChangeNumber = routerReturnData.ChangeNumber
            }).SingleOrDefault();
}

        public List<FiberServicePendingRouterReturn> GetFiberServicePendingRouterReturns(DateTime deactivationRequestedBeforeUtc, string reminderCode)
        {
            return _arubaDeliveryFullDAL.Context.GetFiberServicePendingRouterReturns(deactivationRequestedBeforeUtc, reminderCode).Select(routerReturn => new FiberServicePendingRouterReturn
            {
                RouterReturnId = routerReturn.RouterReturnId,
                RouterReturnStatus = (FiberServiceWorkOrderStatus)routerReturn.RouterReturnStatusId,
                ChangeNumber = routerReturn.ChangeNumber,
                PickupScheduledOnUtc = routerReturn.PickupScheduledOnUtc,
                ServiceId = routerReturn.ServiceId,
                OrderId = routerReturn.OrderId,
                WorkOrderId = routerReturn.WorkOrderId,
                DeactivationRequestedOnUtc = routerReturn.DeactivationRequestedOnUtc.Value,
                IsReminderSend = routerReturn.IsReminderSend.Value
            }).ToList();
        }

        public string GetFiberServiceReferralCodeAssigned(int serviceId)
        {
            return _arubaDeliveryFullDAL.Context.GetFiberServiceReferralCodeAssigned(serviceId).SingleOrDefault();
        }

        public List<FiberServiceReferral> GetFiberServiceReferrals(int? referrerServiceId = null, int? referredServiceId = null)
        {
            return _arubaDeliveryFullDAL.Context.GetFiberServiceReferrals(referrerServiceId, referredServiceId).Select(referral => new FiberServiceReferral
            {
                ReferralId = referral.ReferralId,
                ReferrerServiceId = referral.ReferrerServiceId,
                ReferrerReferralCode = referral.ReferrerReferralCode,
                ReferredServiceId = referral.ReferredServiceId,
                CampaignId = referral.VoucherCampaignId,
                PriceListCode = referral.PriceListCode,
                IsEffective = referral.IsEffective,
                EffectiveOnUtc = referral.EffectiveOnUtc,
                IsFinalized = referral.IsFinalized,
                FinalizedOnUtc = referral.FinalizedOnUtc,
                DiscountedAmount = referral.DiscountedAmount
            }).ToList();
        }

        public FiberServiceReferralReferrer GetFiberServiceReferralReferrer(string code)
        {
            return _arubaDeliveryFullDAL.Context.GetFiberServiceReferralReferrer(code).Select(referrer => new FiberServiceReferralReferrer
            {
                ServiceId = referrer.ServiceId,
                ReferralCode = referrer.ReferralCode
            }).SingleOrDefault();
        }

        public List<ReverseHostFormat> GetReverseHostFormats(string domain)
        {
            return _arubaDeliveryFullDAL.Context.GetReverseDnsHostFormats(domain)
                .Select(reverseHostFormat => new ReverseHostFormat
                {
                    HostFormatId = (int)reverseHostFormat.HostFormatId,
                    HostFormat = reverseHostFormat.HostFormat
                }).ToList();
        }

        public List<GetIdentitySubAccountsFromParentServiceId> GetIdentitySubAccountsFromParentServiceId(int serviceId, bool includeDeleted = false)
        {
            var errorDescParam = new ObjectParameter("errorDesc", typeof(string));
            var returnValueParam = new ObjectParameter("returnValue", typeof(int));

            var list = _arubaDeliveryFullDAL.Context.GetIdentitySubAccountsFromParentServiceId(serviceId, includeDeleted, errorDescParam, returnValueParam).ToList();

            if (returnValueParam == null || returnValueParam.Value == null || ((int)returnValueParam.Value) < default(int))
            {
                string errDesc = (string)errorDescParam.Value ?? "Unknown error.";
                throw new InvalidOperationException("An error occours while retriving SPID services data. " + errDesc);
            }

            return list.Select(srv => new GetIdentitySubAccountsFromParentServiceId
            {
                ServiceId = srv.ServiceId,
                Code = srv.Code,
                IdentityId = srv.IdentityId,
                ServiceStatusID = srv.ServiceStatusID,                
            }).ToList();
        }

        public FiberYoloCyberSecurityService GetFiberYoloCyberSecurityService(int? fiberServiceId = null, int? additionalServiceId = null)
        {
            return _arubaDeliveryFullDAL.Context.GetFiberYoloCyberSecurityService(fiberServiceId, additionalServiceId).Select(service => new FiberYoloCyberSecurityService
            {
                AdditionalServiceId = service.AdditionalServiceId,
                ServiceNumber = service.ServiceNumber,
                ServiceNumber2 = service.ServiceNumber2,
                SerialNumber1 = service.SerialNumber1,
                SerialNumber2 = service.SerialNumber2,
                ServiceStatus = (ServiceStatuses)service.ServiceStatusId,
                ActivationWorkOrderStatus = (FiberServiceWorkOrderStatus?)service.ActivationWorkOrderStatusId,
                DeactivationWorkOrderStatus = (FiberServiceWorkOrderStatus?)service.DeactivationWorkOrderStatusId,
                ActivationDate = service.ActivatedOnUtc?.Date ?? service.ActivationStartDate?.Date,
                DeactivationDate = service.DeactivatedOnUtc?.Date ?? service.DeactivationStartDate?.Date,
                InstanceIndex = service.InstanceIndex,
                LastChangeId = service.LastChangeId
            }).SingleOrDefault();
        }

        public FiberYoloHomeAssistanceService GetFiberYoloHomeAssistanceService(int? fiberServiceId = null, int? additionalServiceId = null)
        {
            return _arubaDeliveryFullDAL.Context.GetFiberYoloHomeAssistanceService(fiberServiceId, additionalServiceId).Select(service => new FiberYoloHomeAssistanceService
            {
                AdditionalServiceId = service.AdditionalServiceId,
                ServiceNumber = service.ServiceNumber,
                EgonAddressId = service.EgonAddressId,
                ProvinceCode = service.ProvinceCode,
                ZipCode = service.ZipCode,
                CityName = service.CityName,
                AddressName = service.AddressName,
                AddressNumber = service.AddressNumber,
                AddressNumberExtension = service.AddressNumberExtension,
                ServiceStatus = (ServiceStatuses)service.ServiceStatusId,
                ActivationWorkOrderStatus = (FiberServiceWorkOrderStatus?)service.ActivationWorkOrderStatusId,
                DeactivationWorkOrderStatus = (FiberServiceWorkOrderStatus?)service.DeactivationWorkOrderStatusId,
                ActivationDate = service.ActivatedOnUtc?.Date ?? service.ActivationStartDate?.Date,
                DeactivationDate = service.DeactivatedOnUtc?.Date ?? service.DeactivationStartDate?.Date,
                InstanceIndex = service.InstanceIndex,
                LastChangeId = service.LastChangeId
            }).SingleOrDefault();
        }

        public List<FiberYoloPendingProvisioning> GetFiberYoloPendingProvisionings(DateTime processingDate)
        {
            return _arubaDeliveryFullDAL.Context.GetFiberYoloPendingProvisionings(processingDate).Select(provisioning => new FiberYoloPendingProvisioning
            {
                WorkOrderId = provisioning.WorkOrderId,
                WorkOrderCode = provisioning.WorkOrderCode,
                AdditionalServiceId = provisioning.AdditionalServiceId,
                AdditionalServiceType = (FiberServiceAdditionalServiceType)provisioning.AdditionalServiceTypeId,
                WorkOrderType = (FiberServiceWorkOrderType)provisioning.WorkOrderTypeId,
                ActionDate = provisioning.ActionDate,
                ServiceNumber = provisioning.ServiceNumber,
                ServiceNumber2 = provisioning.ServiceNumber2
            }).ToList();
        }

        public List<FiberYoloProvisioningRequestToSend> GetFiberYoloProvisioningRequestsToSend(DateTime processingDate)
        {
            return _arubaDeliveryFullDAL.Context.GetFiberYoloProvisioningRequestsToSend(processingDate).Select(request => new FiberYoloProvisioningRequestToSend
            {
                RequestId = request.RequestId,
                FiberServiceId = request.FiberServiceId,
                CustomerId = request.CustomerId,
                Login = request.Login,
                AdditionalServiceId = request.AdditionalServiceId,
                AdditionalServiceType = (FiberServiceAdditionalServiceType)request.AdditionalServiceTypeId,
                WorkOrderId = request.WorkOrderId,
                WorkOrderType = (FiberServiceWorkOrderType)request.WorkOrderTypeId,
                ServiceStatus = (ServiceStatuses)request.ServiceStatusId,
                ServiceNumber = request.ServiceNumber,
                ActionType = (FiberYoloProvisioningRequestActionType)request.ActionTypeId,
                ActionTypeCode = request.ActionTypeCode,
                ActionDate = request.ActionDate,
                ProcessingDate = request.ProcessingDate,
                BatchId = request.BatchId
            }).ToList();
        }

        public FiberYoloProvisioningRequestPendingResult GetFiberYoloProvisioningRequestPendingResult(string serviceNumber, FiberYoloProvisioningRequestActionType actionType)
        {
            return _arubaDeliveryFullDAL.Context.GetFiberYoloProvisioningRequestPendingResult(serviceNumber, (int)actionType).Select(pendingResult => new FiberYoloProvisioningRequestPendingResult
            {
                RequestId = pendingResult.RequestId,
                FiberServiceId = pendingResult.FiberServiceId,
                AdditionalServiceId = pendingResult.AdditionalServiceId,
                AdditionalServiceType = (FiberServiceAdditionalServiceType)pendingResult.AdditionalServiceTypeId,
                WorkOrderId = pendingResult.WorkOrderId,
                WorkOrderType = (FiberServiceWorkOrderType)pendingResult.WorkOrderTypeId,
                ServiceStatus = (ServiceStatuses)pendingResult.ServiceStatusId,
                ServiceNumber = pendingResult.ServiceNumber,
                ActionType = (FiberYoloProvisioningRequestActionType)pendingResult.ActionTypeId
            }).SingleOrDefault();
        }

        public List<FiberYoloProvisioningRequestPendingNotification> GetFiberYoloProvisioningRequestsPendingNotification()
        {
            return _arubaDeliveryFullDAL.Context.GetFiberYoloProvisioningRequestsPendingNotification().Select(pendingNotification => new FiberYoloProvisioningRequestPendingNotification
            {
                RequestId = pendingNotification.RequestId,
                RequestActionType = (FiberYoloProvisioningRequestActionType)pendingNotification.RequestActionTypeId,
                FiberServiceId = pendingNotification.FiberServiceId,
                AdditionalServiceType = (FiberServiceAdditionalServiceType)pendingNotification.AdditionalServiceTypeId,
                AdditionalServiceTypeDescription = pendingNotification.AdditionalServiceTypeDescription,
                OFResourceId = pendingNotification.OFResourceId,
                ServiceNumber = pendingNotification.ServiceNumber,
                ResultReason = pendingNotification.ResultReason
            }).ToList();
        }

        public List<string> GetFiberYoloProvisioningResultFilenames(string filename = null)
        {
            return _arubaDeliveryFullDAL.Context.GetFiberYoloProvisioningResultFilenames(filename).ToList();
        }

        public FiberYoloProvisioningJob GetFiberYoloProvisioningJob(DateTime processingDate)
        {
            return _arubaDeliveryFullDAL.Context.GetFiberYoloProvisioningJob(processingDate).Select(provisioningJob => new FiberYoloProvisioningJob
            {
                JobId = provisioningJob.JobId,
                BatchCreatedOnUtc = provisioningJob.BatchCreatedOnUtc
            }).SingleOrDefault();
        }

        public FiberServicesNetCoreResult GetFiberServicesNetCore(string ofServiceId = null, 
            string ofResourceId = null,
            DTOEnums.ConnectivityServiceStatus? connectivityStatus = null,
            string connectionTypeCode = null, 
            string providerCode = null, 
            int? svlan = null, 
            int? cvlan = null, 
            string kit = null, 
            string radiusProfile = null,
            string sortBy = null, 
            string sortMode = null, 
            int? currentPage = null, 
            int? pageSize = null)
        {
            var result = new FiberServicesNetCoreResult();

            var totalRecord = new ObjectParameter("TotalRecord", typeof(int));
            var fiberServices = _arubaDeliveryReadDAL.Context.GetFiberServicesNetCore(ofServiceId, ofResourceId, (int?)connectivityStatus, connectionTypeCode, providerCode, svlan, cvlan, kit, radiusProfile, sortBy, sortMode, currentPage, pageSize, totalRecord);

            result.FiberServices = fiberServices.Select(fiberService => new FiberServicesNetCoreInfo
            {
                OrderId = fiberService.OrderId,
                OFServiceId = fiberService.OfServiceId,
                OFResourceId = fiberService.OfResourceId,
                ConnectivityStatus = (ConnectivityServiceStatus)fiberService.ConnectivityStatusId,
                ConnectionType = (FiberServiceConnectionType)fiberService.ConnectionTypeId,
                Provider = fiberService.Provider,
                Profile = fiberService.Profile,
                RadiusProfile = fiberService.RadiusProfile,
                Kit = fiberService.Kit,
                Svlan = fiberService.Svlan,
                Cvlan = fiberService.Cvlan,
                HasRouter = fiberService.RouterTypeId != null,
                HasStaticIPV4 = fiberService.StaticIpv4AdditionalServiceId != null,
                IsCgnatEnabled = fiberService.IsCgnatEnabled,
            }).ToList();

            result.CurrentPage = currentPage;
            result.TotalRecord = (int)totalRecord.Value;

            return result;
        }

        public bool ForceIbanCheck(string login)
        {
            var result = _arubaDeliveryFullDAL.Context.ForceIbanCheck(login).FirstOrDefault();

            return result.HasValue && result.Value;
        }


        public List<ForceFiscalDataCheckServiceDetail> ForceFiscalDataCheckServices(string login)
        {
            var result = _arubaDeliveryFullDAL.Context.ForceFiscalDataCheckServices(login).Select(service => new ForceFiscalDataCheckServiceDetail()
            {
                ProductType = (int)Aruba.Business.ReadModel.Enums.ProductFamilyCodes.Connectivity,
                ServiceType = (int)Aruba.Business.ReadModel.Enums.ServiceType.Fiber,
                ServiceId = service.Value
            }).ToList();

            return result;
        }

        public List<FiberServiceKit> GetFiberServiceKits(string kit = null)
        {
            return _arubaDeliveryReadDAL.Context.GetFiberServiceKits(kit).Select(data => new FiberServiceKit
            {
                Kit = data.Kit,
                PrimaryNasIdentifier = data.PrimaryNasIdentifier,
                SecondaryNasIdentifier = data.SecondaryNasIdentifier,
                UserPort = data.UserPort,
                ProvisioningPort = data.ProvisioningPort,
                IsPacPalEnabled = data.IsPacPalEnabled
            }).ToList();
        }

        public List<FiberServiceAppointmentSurvey> GetFiberServiceAppointmentSurveys(bool? isSent = null, DateTime? maxAppointmentDay = null)
        {
            return _arubaDeliveryReadDAL.Context.GetFiberServiceAppointmentSurveys(isSent, maxAppointmentDay).Select(data => new FiberServiceAppointmentSurvey
            {
                SurveyId = data.SurveyId,
                FiberServiceId = data.FiberServiceId,
                AppointmentDate = data.AppointmentDate,
                SurveySentOnUtc = data.SurveySentOnUtc
            }).ToList();
        }

        public List<int> GetFiberServicesForAnnualContractCommunication()
        {
            return _arubaDeliveryReadDAL.Context.GetFiberServicesForAnnualContractCommunication()
                .Select(serviceId => (int)serviceId)
                .ToList();
        }

        public List<FiberServiceBillingRate> GetFiberServiceBillingRates(int? serviceId = null)
        {
            return _arubaDeliveryReadDAL.Context.GetFiberServiceBillingRates(serviceId).Select(billingRate => new FiberServiceBillingRate
            {
                RateId = billingRate.RateId,
                Code = billingRate.Code,
                OrderVatRate = billingRate.OrderVatRate,
                OrderVatRateCode = billingRate.OrderVatRateCode,
                DiscountContext = billingRate.DiscountContext,
                IsStandard = billingRate.IsStandard
            }).ToList();
        }

        public PassiveInvoiceGetCostSummaryReportsResult GetFiberServiceCostSummaryReports(
            FiberServiceCostSummaryReportStatuses? costSummaryReportStatus = null,
            int? yearFrom = null,
            int? monthFrom = null,
            int? yearTo = null,
            int? monthTo = null,
            string sortBy = null,
            string sortMode = null,
            int? currentPage = null,
            int? pageSize = null)
        {
            var result = new PassiveInvoiceGetCostSummaryReportsResult();

            var totalRecord = new ObjectParameter("TotalRecord", typeof(int));
            var costSummaryReports = _arubaDeliveryReadDAL.Context.GetFiberServiceCostSummaryReports((int?)costSummaryReportStatus, yearFrom, monthFrom, yearTo, monthTo, sortBy, sortMode, currentPage, pageSize, totalRecord);

            result.CostSummaryReports = costSummaryReports.Select(costSummaryReport => new PassiveInvoiceGetCostSummaryReportResult()
            {
                CostSummaryReportId = (int)costSummaryReport.FiberServiceCostSummaryReportId,
                CostSummaryReportStatus = (FiberServiceCostSummaryReportStatuses)costSummaryReport.FiberServiceCostSummaryReportStatusId,
                CreatedByUser = costSummaryReport.CreatedByUser,
                CreatedOnUtc = (DateTime)costSummaryReport.CreatedOnUtc,
                LastModificationOnUtc = costSummaryReport.LastModificationOnUtc,
                Year = (int)costSummaryReport.Year,
                Month = (int)costSummaryReport.Month,
                ClosedOnUtc = costSummaryReport.ClosedOnUtc,
                LastModificationByUser = costSummaryReport.LastModificationByUser
            }).ToList();

            result.CurrentPage = currentPage;
            result.TotalRecord = (int)totalRecord.Value;

            return result;
        }

        public PassiveInvoiceGetCostSummaryReportResult GetFiberServiceCostSummaryReport(int fiberServiceCostSummaryReportId)
        {
            return _arubaDeliveryReadDAL.Context.GetFiberServiceCostSummaryReport(fiberServiceCostSummaryReportId).Select(costSummaryReport => new PassiveInvoiceGetCostSummaryReportResult
            {
                CostSummaryReportId = (int)costSummaryReport.FiberServiceCostSummaryReportId,
                CostSummaryReportStatus = (FiberServiceCostSummaryReportStatuses)costSummaryReport.FiberServiceCostSummaryReportStatusId,
                CreatedByUser = costSummaryReport.CreatedByUser,
                CreatedOnUtc = (DateTime)costSummaryReport.CreatedOnUtc,
                LastModificationOnUtc = costSummaryReport.LastModificationOnUtc,
                Year = (int)costSummaryReport.Year,
                Month = (int)costSummaryReport.Month,
                ClosedOnUtc = costSummaryReport.ClosedOnUtc,
                LastModificationByUser = costSummaryReport.LastModificationByUser
            }).SingleOrDefault();
        }

        public List<PassiveInvoiceFiberServiceCostSummaryReportInvoice> GetFiberServiceCostSummaryReportInvoiceFiles(int fiberServiceCostSummaryReportId)
        {
            var templatesLookup = LoadFiberServiceCostSummaryReportInvoiceFileTemplates(includeFixedData: false);

            return _arubaDeliveryReadDAL.Context
                .GetFiberServiceCostSummaryReportInvoiceFiles(fiberServiceCostSummaryReportId)
                .Select(costSummaryReportInvoice =>
                {
                    FiberServiceCostSummaryReportInvoiceFileTemplate template;
                    templatesLookup.ByTypeId.TryGetValue(costSummaryReportInvoice.FiberServiceCostSummaryReportInvoiceFileTypeId, out template);

                    return new PassiveInvoiceFiberServiceCostSummaryReportInvoice
                    {
                        CostSummaryReportId = costSummaryReportInvoice.FiberServiceCostSummaryReportId,
                        CostSummaryReportInvoiceFileId = costSummaryReportInvoice.FiberServiceCostSummaryReportInvoiceFileId,
                        CostSummaryReportInvoiceFileStatus = (FiberServiceCostSummaryReportInvoiceFileStatuses)costSummaryReportInvoice.FiberServiceCostSummaryReportInvoiceFileStatusId,
                        FiberServiceCostSummaryReportInvoiceFileTypeId = costSummaryReportInvoice.FiberServiceCostSummaryReportInvoiceFileTypeId,
                        FiberServiceCostSummaryReportInvoiceFileTemplateId = template?.FiberServiceCostSummaryReportInvoiceFileTemplateId ?? 0,
                        FileName = costSummaryReportInvoice.FileName,
                        ReferenceDate = costSummaryReportInvoice.ReferenceDate,
                        Code = costSummaryReportInvoice.Code,
                        UploadedOnUtc = costSummaryReportInvoice.UploadedOnUtc,
                        TotalCost = costSummaryReportInvoice.TotalCost,
                        ArubaCost = costSummaryReportInvoice.ArubaCost,
                        SeflowCost = costSummaryReportInvoice.SeflowCost,
                        EmployeeCost = costSummaryReportInvoice.EmployeeCost,
                        UnknownCost = costSummaryReportInvoice.UnknownCost,
                        Provider = template?.Provider ?? FiberServiceProvider.Unknown,
                        Template = template
                    };
                })
                .ToList();
        }

        public PassiveInvoiceCostSummaryReportInvoiceFileType GetFiberServiceCostSummaryReportInvoiceFileType(int fiberServiceCostSummaryReportInvoiceFileTypeId)
        {
            var fileTypeResult = _arubaDeliveryReadDAL.Context
                .GetFiberServiceCostSummaryReportInvoiceFileTypes(fiberServiceCostSummaryReportInvoiceFileTypeId)
                .FirstOrDefault();

            if (fileTypeResult == null)
            {
                return null;
            }

            var templatesLookup = LoadFiberServiceCostSummaryReportInvoiceFileTemplates(includeFixedData: true);
            FiberServiceCostSummaryReportInvoiceFileTemplate template;
            templatesLookup.ByTypeId.TryGetValue(fiberServiceCostSummaryReportInvoiceFileTypeId, out template);

            var provider = template?.Provider ?? (FiberServiceProvider)fileTypeResult.FiberServiceProviderId;

            return new PassiveInvoiceCostSummaryReportInvoiceFileType
            {
                FiberServiceCostSummaryReportInvoiceFileTypeId = fileTypeResult.FiberServiceCostSummaryReportInvoiceFileTypeId,
                FiberServiceCostSummaryReportInvoiceFileTemplateId = (int)fileTypeResult.FiberServiceCostSummaryReportInvoiceFileTemplateId,
                Provider = provider,
                Description = fileTypeResult.Description,
                Name = fileTypeResult.Name,
                SortOrder = fileTypeResult.SortOrder,
                ExcelSheetName = fileTypeResult.ExcelSheetName,
                Template = template
            };
        }

        public IReadOnlyCollection<PassiveInvoiceCostSummaryReportInvoiceFileType> GetFiberServiceCostSummaryReportInvoiceFileTypes()
        {
            var templatesLookup = LoadFiberServiceCostSummaryReportInvoiceFileTemplates(includeFixedData: true);

            var fileTypeResults = _arubaDeliveryReadDAL.Context
                .GetFiberServiceCostSummaryReportInvoiceFileTypes(null)
                .ToList();

            var fileTypes = new List<PassiveInvoiceCostSummaryReportInvoiceFileType>(fileTypeResults.Count);

            foreach (var fileTypeResult in fileTypeResults)
            {
                FiberServiceCostSummaryReportInvoiceFileTemplate template;
                templatesLookup.ByTypeId.TryGetValue(fileTypeResult.FiberServiceCostSummaryReportInvoiceFileTypeId, out template);

                var provider = template?.Provider ?? (FiberServiceProvider)fileTypeResult.FiberServiceProviderId;

                var fileType = new PassiveInvoiceCostSummaryReportInvoiceFileType
                {
                    FiberServiceCostSummaryReportInvoiceFileTypeId = fileTypeResult.FiberServiceCostSummaryReportInvoiceFileTypeId,
                    FiberServiceCostSummaryReportInvoiceFileTemplateId = (int)fileTypeResult.FiberServiceCostSummaryReportInvoiceFileTemplateId,
                    Provider = provider,
                    Description = fileTypeResult.Description,
                    Name = fileTypeResult.Name,
                    SortOrder = fileTypeResult.SortOrder,
                    ExcelSheetName = fileTypeResult.ExcelSheetName,
                    Template = template
                };

                fileTypes.Add(fileType);
            }

            return fileTypes
                .OrderBy(ft => ft.SortOrder)
                .ThenBy(ft => ft.FiberServiceCostSummaryReportInvoiceFileTypeId)
                .ToList();
        }

        public int GetFiberServiceCostSummaryReportInvoiceFileTypesCount()
        {
            return _arubaDeliveryReadDAL.Context.GetFiberServiceCostSummaryReportInvoiceFileTypes(null).Count();
        }

        private sealed class FiberServiceCostSummaryReportInvoiceFileTemplateLookup
        {
            public FiberServiceCostSummaryReportInvoiceFileTemplateLookup()
            {
                ByTypeId = new Dictionary<int, FiberServiceCostSummaryReportInvoiceFileTemplate>();
                ByTemplateId = new Dictionary<int, FiberServiceCostSummaryReportInvoiceFileTemplate>();
            }

            public Dictionary<int, FiberServiceCostSummaryReportInvoiceFileTemplate> ByTypeId { get; }
            public Dictionary<int, FiberServiceCostSummaryReportInvoiceFileTemplate> ByTemplateId { get; }
        }

        private FiberServiceCostSummaryReportInvoiceFileTemplateLookup LoadFiberServiceCostSummaryReportInvoiceFileTemplates(bool includeFixedData)
        {
            var templateResults = _arubaDeliveryReadDAL.Context
                .GetFiberServiceCostSummaryReportInvoiceFileTemplates(null)
                .ToList();

            var lookup = new FiberServiceCostSummaryReportInvoiceFileTemplateLookup();

            foreach (var templateResult in templateResults)
            {
                FiberServiceCostSummaryReportInvoiceFileTemplate template;
                if (!lookup.ByTemplateId.TryGetValue(templateResult.FiberServiceCostSummaryReportInvoiceFileTemplateId, out template))
                {
                    template = new FiberServiceCostSummaryReportInvoiceFileTemplate
                    {
                        FiberServiceCostSummaryReportInvoiceFileTemplateId = templateResult.FiberServiceCostSummaryReportInvoiceFileTemplateId,
                        Name = templateResult.Name,
                        Description = templateResult.Description,
                        HeaderDescriptor = templateResult.HeaderDescriptor,
                        Provider = (FiberServiceProvider)templateResult.FiberServiceProviderId,
                        FixedAmountBillingObject = templateResult.FixedAmountBillingObject,
                        IsFixedAmountTemplate = templateResult.IsFixedAmountTemplate,
                        FiberServiceCostSummaryReportInvoiceFileTypeIds = new List<int>()
                    };

                    lookup.ByTemplateId[template.FiberServiceCostSummaryReportInvoiceFileTemplateId] = template;
                }

                if (templateResult.FiberServiceCostSummaryReportInvoiceFileTypeId > 0)
                {
                    lookup.ByTypeId[templateResult.FiberServiceCostSummaryReportInvoiceFileTypeId] = template;

                    var associatedTypeIds = template.FiberServiceCostSummaryReportInvoiceFileTypeIds as List<int>;
                    if (!associatedTypeIds.Contains(templateResult.FiberServiceCostSummaryReportInvoiceFileTypeId))
                    {
                        associatedTypeIds.Add(templateResult.FiberServiceCostSummaryReportInvoiceFileTypeId);
                    }
                }
            }

            foreach (var template in lookup.ByTemplateId.Values)
            {
                var associatedTypeIds = template.FiberServiceCostSummaryReportInvoiceFileTypeIds as List<int>;
                if (associatedTypeIds != null)
                {
                    template.FiberServiceCostSummaryReportInvoiceFileTypeIds = associatedTypeIds.AsReadOnly();
                }

                if (template.IsFixedAmountTemplate)
                {
                    var sourceTypes = _arubaDeliveryReadDAL.Context
                        .GetFiberServiceCostSummaryReportInvoiceFileTemplateSourceTypes(template.FiberServiceCostSummaryReportInvoiceFileTemplateId)
                        .Select(source => source.SourceFiberServiceCostSummaryReportInvoiceFileTypeId)
                        .ToList();

                    template.SourceFiberServiceCostSummaryReportInvoiceFileTypeIds = sourceTypes;

                    if (includeFixedData)
                    {
                        var fixedItems = _arubaDeliveryReadDAL.Context
                            .GetFiberServiceCostSummaryReportInvoiceFileTemplateFixedItems(template.FiberServiceCostSummaryReportInvoiceFileTemplateId)
                            .Where(w => w.IsActive)
                            .OrderBy(o => o.SortOrder)
                            .ThenBy(o => o.FiberServiceCostSummaryReportInvoiceFileTemplateFixedItemId)
                            .Select(item => new FiberServiceCostSummaryReportInvoiceFileTemplateFixedItem
                            {
                                FiberServiceCostSummaryReportInvoiceFileTemplateFixedItemId = item.FiberServiceCostSummaryReportInvoiceFileTemplateFixedItemId,
                                FiberServiceCostSummaryReportInvoiceFileTemplateId = item.FiberServiceCostSummaryReportInvoiceFileTemplateId,
                                Name = item.Name,
                                DisplayName = item.DisplayName,
                                UnitAmount = item.UnitAmount,
                                RequiresCgnat = item.RequiresCgnat,
                                MaxMonthsFromActivation = item.MaxMonthsFromActivation,
                                SortOrder = item.SortOrder,
                                IsActive = item.IsActive
                            })
                            .ToList();

                        template.FixedItems = fixedItems;
                    }
                }
            }

            return lookup;
        }

        public List<FiberServiceCostSummaryReportInvoiceFileTemplate> GetFiberServiceCostSummaryReportInvoiceFileTemplates(bool includeFixedData = true)
        {
            return LoadFiberServiceCostSummaryReportInvoiceFileTemplates(includeFixedData).ByTemplateId.Values.ToList();
        }

        public FiberServiceCostSummaryReportInvoiceFileTemplate GetFiberServiceCostSummaryReportInvoiceFileTemplate(int fiberServiceCostSummaryReportInvoiceFileTypeId, bool includeFixedData = true)
        {
            var lookup = LoadFiberServiceCostSummaryReportInvoiceFileTemplates(includeFixedData);
            FiberServiceCostSummaryReportInvoiceFileTemplate template;
            lookup.ByTypeId.TryGetValue(fiberServiceCostSummaryReportInvoiceFileTypeId, out template);

            return template;
        }

        public FiberServiceCostSummaryReportInvoiceFileTemplate GetFiberServiceCostSummaryReportInvoiceFileTemplateByTemplateId(int fiberServiceCostSummaryReportInvoiceFileTemplateId, bool includeFixedData = true)
        {
            var lookup = LoadFiberServiceCostSummaryReportInvoiceFileTemplates(includeFixedData);
            FiberServiceCostSummaryReportInvoiceFileTemplate template;
            lookup.ByTemplateId.TryGetValue(fiberServiceCostSummaryReportInvoiceFileTemplateId, out template);

            return template;
        }

        public List<FiberServiceCostSummaryReportDataCollection> GetFiberServiceCostSummaryReportDataCollections(string costSummaryReportInvoiceFileIds, string itemDescriptionContains = null, FiberServiceOrderCustomerType? customerType = null)
        {
            return _arubaDeliveryReadDAL.Context
                .GetFiberServiceCostSummaryReportDataCollections(costSummaryReportInvoiceFileIds, itemDescriptionContains, (int?)customerType)
                .Select(costSummaryReportDataCollection => new FiberServiceCostSummaryReportDataCollection
                {
                    Amount = costSummaryReportDataCollection.Amount,
                    FiberServiceCostSummaryReportInvoiceFileId = costSummaryReportDataCollection.FiberServiceCostSummaryReportInvoiceFileId,
                    ItemDescription = costSummaryReportDataCollection.ItemDescription,
                    ResourceId = costSummaryReportDataCollection.ResourceId,
                    WorkOrderId = costSummaryReportDataCollection.WorkOrderId,
                    FWe2eId = costSummaryReportDataCollection.FWe2eId,
                    OperatorCode = costSummaryReportDataCollection.OperatorCode,
                    CompetenceDateFrom = costSummaryReportDataCollection.CompetenceDateFrom,
                    CompetenceDateTo = costSummaryReportDataCollection.CompetenceDateTo,
                    CustomerType = (FiberServiceOrderCustomerType?)costSummaryReportDataCollection.CustomerTypeId,
                    ServiceIsCgnat = costSummaryReportDataCollection.ServiceIsCgnat,
                    ActivatedOnUtc = costSummaryReportDataCollection.ActivatedOnUtc
                })
                .ToList();

        }

        public List<FiberServiceEInvoicingOrderQueueItemToProcess> GetFiberServiceEInvoicingOrderQueueItemsToProcess(DateTime processingExpiresOnUtc)
        {
            Func<GetFiberServiceEInvoicingOrderQueueItemsToProcess_Result, FiberServiceEInvoicingOrderQueueItemToProcess> mapper = dbResult => new FiberServiceEInvoicingOrderQueueItemToProcess
            {
                QueueItemId = dbResult.QueueItemId,
                OrderId = dbResult.OrderId,
                FiberServiceId = dbResult.FiberServiceId,
                InvoicePec = dbResult.InvoicePec,
                SdiCode = dbResult.SdiCode,
                InvoiceCustomerType = dbResult.InvoiceCustomerType,
                UpdatedOnUtc = dbResult.UpdatedOnUtc,
                ProcessingId = dbResult.ProcessingId
            };

            try
            {
                return _arubaDeliveryReadDAL.Context.GetFiberServiceEInvoicingOrderQueueItemsToProcess(processingExpiresOnUtc).Select(mapper).ToList();
            }
            catch (EntityCommandExecutionException ex) when ((ex.InnerException as SqlException).ContainsMessageCode())
            {
                throw new WorkflowOperationException(((SqlException)ex.InnerException).GetMessageCode(MessageCodesConnectivity.SqlMessageCodes));
            }
        }

        public FiberServiceIdentityDocumentSelfVerification GetFiberServiceIdentityDocumentSelfVerification(string sessionId, int loginId, string encryptionKey = null)
        {
            return _arubaDeliveryFullDAL.Context.GetFiberServiceIdentityDocumentSelfVerification(sessionId, loginId).Select(documentSelfVerification => new FiberServiceIdentityDocumentSelfVerification
            {
                SessionId = documentSelfVerification.SessionId,
                LoginId = documentSelfVerification.LoginId,
                Login = documentSelfVerification.Login,
                DocumentType = (FiberServiceIdentityDocumentType)documentSelfVerification.DocumentTypeId,
                DocumentNumber = encryptionKey != null ? documentSelfVerification.DocumentNumber.Decrypt(encryptionKey) : documentSelfVerification.DocumentNumber,
                IssueDate = encryptionKey != null ? documentSelfVerification.IssueDate.Decrypt(encryptionKey) : documentSelfVerification.IssueDate,
                ExpirationDate = documentSelfVerification.ExpirationDate,
                FirstName = encryptionKey != null ? documentSelfVerification.FirstName.Decrypt(encryptionKey) : documentSelfVerification.FirstName,
                LastName = encryptionKey != null ? documentSelfVerification.LastName.Decrypt(encryptionKey) : documentSelfVerification.LastName,
                PhoneNumber = encryptionKey != null ? documentSelfVerification.PhoneNumber.Decrypt(encryptionKey) : documentSelfVerification.PhoneNumber,
                VerificationId = documentSelfVerification.VerificationId,
                VerificationAttempt = documentSelfVerification.VerificationAttempt,
                VerificationRequestedOnUtc = documentSelfVerification.VerificationRequestedOnUtc,
                IsVerified = documentSelfVerification.IsVerified,
                VerifiedOnUtc = documentSelfVerification.VerifiedOnUtc,
                OtpAuthRequestId = documentSelfVerification.OtpAuthRequestId
            }).SingleOrDefault();
        }

        public FiberServiceIdentityDocument GetFiberServiceIdentityDocument(int serviceId, string encryptionKey = null)
        {
            return _arubaDeliveryFullDAL.Context.GetFiberServiceIdentityDocument(serviceId).Select(identityDocument => new FiberServiceIdentityDocument
            {
                DocumentType = (FiberServiceIdentityDocumentType)identityDocument.DocumentTypeId,
                DocumentNumber = encryptionKey != null ? identityDocument.DocumentNumber.Decrypt(encryptionKey) : identityDocument.DocumentNumber,
                IssueDate = encryptionKey != null ? identityDocument.IssueDate.Decrypt(encryptionKey) : identityDocument.IssueDate,
                ExpirationDate = identityDocument.ExpirationDate,
                FirstName = encryptionKey != null ? identityDocument.FirstName.Decrypt(encryptionKey) : identityDocument.FirstName,
                LastName = encryptionKey != null ? identityDocument.LastName.Decrypt(encryptionKey) : identityDocument.LastName,
                SelfVerifyOnUtc = identityDocument.SelfVerifyOnUtc,
                SelfVerifyPhoneNumber = encryptionKey != null ? identityDocument.SelfVerifyPhoneNumber.Decrypt(encryptionKey) : identityDocument.SelfVerifyPhoneNumber
            }).SingleOrDefault();
        }

        public FiberCartSavedOfferConfiguration GetFiberCartSavedOfferConfiguration(string configurationCode)
        {
            return _arubaDeliveryFullDAL.Context.GetFiberCartSavedOfferConfiguration(configurationCode).GroupBy(offerConfiguration => offerConfiguration.ConfigurationId)
                .Select(group => new FiberCartSavedOfferConfiguration
                {
                    ConfigurationCode = group.First().ConfigurationCode,
                    SavedOnUtc = group.First().SavedOnUtc,
                    ConfigurationEntries = group.Where(configurationEntry => !string.IsNullOrEmpty(configurationEntry.EntryKey))
                        .Select(configurationEntry => new FiberCartSavedOfferConfiguration.ConfigurationEntry
                        {
                            Key = configurationEntry.EntryKey,
                            Value = configurationEntry.EntryValue
                        }).ToList()
                }).SingleOrDefault();
        }
    }
}