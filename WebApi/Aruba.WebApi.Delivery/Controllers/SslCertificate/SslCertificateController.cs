using Aruba.Business.DTO.Enums;
using Aruba.Business.DTO.SslCertificate;
using Aruba.Business.ReadModel;
using Aruba.Business.ReadModel.SslCertificate;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.Workflow;
using Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate;
using Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.ServiceWrapper;
using Aruba.Workflow.WebApi.Common.Attributes;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web.Http;

namespace Aruba.WebApi.Delivery.Controllers.SslCertificate
{
    public partial class SslCertificateController : ApiControllerBase
    {
        public ApiResponse<bool> GetTEST()
        {
            return new ApiResponse<bool>() { Body = true, Success = true };
        }

        /// <summary>
        /// Get a report of utilization of certificate service
        /// </summary>
        /// <param name="companyCode"></param>
        /// <param name="utcMin"></param>
        /// <param name="utcMax"></param>
        /// <returns></returns>
        public ApiResponse<List<SslMonthlyReport>> GetSslMonthlyReport(string companyCode, DateTime? utcMin, DateTime? utcMax)
        {
            var response = new ApiResponse<List<SslMonthlyReport>>() { Success = false };
            var request = Helper.GetApiRequest();

            try
            {
                var readModel = new DELIVERY_ReadModelInterface(UserContext);
                response.Body = readModel.GetSslMonthlyReport(companyCode, utcMin, utcMax);
            }
            catch (Exception e)
            {
                return new ApiResponse<List<SslMonthlyReport>>(MessageCodesSslCertificate.ERR_GET_SSL_MONTHLY_REPORT_FAILED)
                {
                    ExceptionMessage = e.ToString()
                };
            }
            response.Success = true;
            return response;
        }

        /// <summary>
        /// Get all valid installations hosting type on domain
        /// </summary>
        /// <param name="domainName"></param>
        /// <returns></returns>
        public ApiResponse<List<SslInstallationsOnDomain>> GetSslInstallationsOnDomain(string domainName)
        {
            var response = new ApiResponse<List<SslInstallationsOnDomain>>() { Success = false };
            var request = Helper.GetApiRequest();

            try
            {
                var readModel = new DELIVERY_ReadModelInterface(UserContext);
                /* All certificates on domain */
                var certificates = readModel.GetSslCertificateServicesByDomainName(domainName);
                if (certificates == null || certificates.Count() == 0)
                {
                    response.ResultMessage = $"SSL Certificate ({(certificates == null ? "NULL" : "EMPTY")}) not found for domain " + domainName;
                    return response;
                }

                var certificateService = certificates.OrderByDescending(p => p.ServiceID).FirstOrDefault();
                List<SslCertificateInstallServicesResult> SslCertificateInstallServicesResultList = readModel.GetSslCertificateInstallServices(null, null, null, certificateService.ServiceID);
                if (SslCertificateInstallServicesResultList == null)
                {
                    response.ResultMessage = string.Format("SSL certificate seems not installed on domain {0}", domainName);
                    return response;
                }

                var certificateInstallation = SslCertificateInstallServicesResultList
                        .OrderByDescending(p => p.ServiceID);

                if (certificateInstallation == null || certificateInstallation.Count() == 0)
                {
                    response.ResultMessage = string.Format("No installation found on domain {0}", domainName);
                    return response;
                }

                response.Success = true;
                response.Body = certificateInstallation.Select(x => new SslInstallationsOnDomain()
                {
                    ServiceID = x.ServiceID,
                    DomainName = x.DomainName,
                    SslCertificateInstallServiceHostingTypeID = x.SslCertificateInstallServiceHostingTypeID,
                    SslCertificateInstallServiceStatusID = x.SslCertificateInstallServiceStatusID,
                    HostyngType = x.HostyngType,
                    ExpiresOnUtc = x.ExpiresOnUtc
                }
                ).ToList();
                return response;

            }
            catch (Exception ex)
            {
                response.ExceptionMessage = ex.ToString();
                return response;
            }
        }

        /// <summary>
        /// Get a report of utilization of certificate service
        /// </summary>
        /// <param name="utcMin"></param>
        /// <param name="utcMax"></param>
        /// <returns></returns>
        public ApiResponse<List<SslReportDomainActive>> GetSslCertificateGeneratedOnDomain(DateTime? utcMin, DateTime? utcMax)
        {
            var response = new ApiResponse<List<SslReportDomainActive>>() { Success = false };
            var request = Helper.GetApiRequest();

            try
            {
                var readModel = new DELIVERY_ReadModelInterface(UserContext);
                var deliveryDomainCertificates = readModel.GetSslCertificateGeneratedOnDomain(utcMin, utcMax);
                var productStatistics = deliveryDomainCertificates
                    .Select(ac => new SslReportDomainActive
                    {
                        StatusDescription = ac.StatusDescription,
                        Number = ac.Number
                    });

                List<SslReportDomainActive> items = productStatistics.ToList();
                foreach (SslReportDomainActive itm in items)
                {
                    switch (itm.StatusDescription.ToLower())
                    {
                        case "generating":
                            itm.StatusDescription = "In Generazione";
                            break;
                        case "generated":
                            itm.StatusDescription = "Generati";
                            break;
                        case "revoking":
                            itm.StatusDescription = "In Revoca";
                            break;
                        case "revoked":
                            itm.StatusDescription = "Revocati";
                            break;
                        case "renewed":
                            itm.StatusDescription = "Rinnovati";
                            break;
                        case "generatingerror":
                            itm.StatusDescription = "Errore In Generazione";
                            break;
                        case "revokingerror":
                            itm.StatusDescription = "Errore In Revoca";
                            break;
                        case "generatingerrorblacklist":
                            itm.StatusDescription = "Errore Black List";
                            break;
                    }
                }
                response.Body = items;

            }
            catch (Exception e)
            {
                return new ApiResponse<List<SslReportDomainActive>>(MessageCodesSslCertificate.ERR_GET_SSL_REPORT_GENERATED_DOMAIN_FAILED)
                {
                    ExceptionMessage = e.ToString()
                };
            }
            response.Success = true;
            return response;
        }

        /// <summary>
        /// Get a report of utilization of certificate service
        /// </summary>
        /// <param name="utcMin"></param>
        /// <param name="utcMax"></param>
        /// <returns></returns>
        public ApiResponse<List<SslReportDomainInstalled>> GetSslCertificateInstalledReport(DateTime? utcMin, DateTime? utcMax)
        {
            var response = new ApiResponse<List<SslReportDomainInstalled>>() { Success = false };
            var request = Helper.GetApiRequest();
            try
            {
                var readModel = new DELIVERY_ReadModelInterface(UserContext);
                var deliveryDomainCertificatesInstalled = readModel.GetSslReportDomainInstalled(utcMin, utcMax);
                // No result ... return 
                if (deliveryDomainCertificatesInstalled.Count < 1)
                {
                    response.Success = true;
                    return response;
                }

                List<SslReportDomainInstalled> items = deliveryDomainCertificatesInstalled.ToList();
                foreach (SslReportDomainInstalled itm in items)
                {
                    switch (itm.StatusDescription.ToLower())
                    {
                        case "provisioning":
                            itm.StatusDescription = "In Installazione";
                            break;
                        case "provisioned":
                            itm.StatusDescription = "Installati";
                            break;
                        case "unprovisioning":
                            itm.StatusDescription = "In Disinstallazione";
                            break;
                        case "unprovisioned":
                            itm.StatusDescription = "Disinstallati";
                            break;
                        case "provisioningerror":
                            itm.StatusDescription = "Errore Installazione";
                            break;
                        case "unprovisioningerror":
                            itm.StatusDescription = "Errore Disinstallazione";
                            break;
                    }
                }

                response.Body = items;

            }
            catch (Exception e)
            {
                return new ApiResponse<List<SslReportDomainInstalled>>(MessageCodesSslCertificate.ERR_GET_SSL_REPORT_STATUS_FAILED)
                {
                    ExceptionMessage = e.ToString()
                };
            }
            response.Success = true;
            return response;
        }

        /// <summary>
        /// Get Ssl Report Installed By Product
        /// </summary>
        /// <param name="utcMin"></param>
        /// <param name="utcMax"></param>
        /// <returns></returns>
        public ApiResponse<List<SslReportStatusGroupByProduct>> GetSslReportInstalledByProduct(DateTime? utcMin, DateTime? utcMax)
        {
            var response = new ApiResponse<List<SslReportStatusGroupByProduct>>() { Success = false };
            var request = Helper.GetApiRequest();

            try
            {
                var readModel = new DELIVERY_ReadModelInterface(UserContext);
                var deliveryDomainCertificatesStatus = readModel.GetSslReportInstalledByProduct(utcMin, utcMax);

                if (deliveryDomainCertificatesStatus.Count < 1)
                {
                    response.Success = true;
                    return response;
                }

                var commReadModel = new COMM_ReadModelInterface(UserContext);
                var domainsProductType = commReadModel.GetDomainsProductType();

                deliveryDomainCertificatesStatus.ForEach(x =>
                {
                    SslReportProductType newSource = domainsProductType.Find(s => s.IdArticolo == x.ProductId);
                    if (newSource != null)
                    {
                        x.ProductName = newSource.DescrizioneArt;
                    }

                });

                var productStatistics = deliveryDomainCertificatesStatus
                   .Select(ac => new SslReportStatusGroupByProduct
                   {
                       ProductId = ac.ProductId,
                       ProductName = ac.ProductName,
                       StatusDescription = ac.StatusDescription,
                       TotalStatusCount = ac.TotalStatusCount

                   }).ToList();

                foreach (SslReportStatusGroupByProduct itm in productStatistics)
                {
                    switch (itm.StatusDescription.ToLower())
                    {
                        case "provisioning":
                            itm.StatusDescription = "In Installazione";
                            itm.StatusId = (int)SslCertificateInstallServiceStatus.Provisioning;
                            break;
                        case "provisioned":
                            itm.StatusDescription = "Installati";
                            itm.StatusId = (int)SslCertificateInstallServiceStatus.Provisioned;
                            break;
                        case "unprovisioning":
                            itm.StatusDescription = "In Disinstallazione";
                            itm.StatusId = (int)SslCertificateInstallServiceStatus.Unprovisioning;
                            break;
                        case "unprovisioned":
                            itm.StatusDescription = "Disinstallati";
                            itm.StatusId = (int)SslCertificateInstallServiceStatus.Unprovisioned;
                            break;
                        case "provisioningerror":
                            itm.StatusDescription = "Errore Installazione";
                            itm.StatusId = (int)SslCertificateInstallServiceStatus.ProvisioningError;
                            break;
                        case "unprovisioningerror":
                            itm.StatusDescription = "Errore Disinstallazione";
                            itm.StatusId = (int)SslCertificateInstallServiceStatus.UnprovisioningError;
                            break;
                    }
                }


                response.Body = productStatistics.ToList();

            }
            catch (Exception e)
            {
                return new ApiResponse<List<SslReportStatusGroupByProduct>>(MessageCodesSslCertificate.ERR_GET_SSL_REPORT_STATUS_FAILED)
                {
                    ExceptionMessage = e.ToString()
                };
            }
            response.Success = true;
            return response;
        }

        /// <summary>
        /// Get state of a single ssl certificate service
        /// </summary>
        /// <param name="serviceID"></param>
        /// <param name="includeAborted"></param>
        /// <returns></returns>
        public ApiResponse<SslCertificateServicesResult> GetSslCertificateService(int serviceID, bool includeAborted = false)
        {
            var response = new ApiResponse<SslCertificateServicesResult>() { Success = false };
            var request = Helper.GetApiRequest();

            try
            {
                var readModel = new DELIVERY_ReadModelInterface(UserContext);
                response.Body = readModel.GetSslCertificateService(serviceID, includeAborted);
            }
            catch (Exception e)
            {
                return new ApiResponse<SslCertificateServicesResult>(MessageCodesSslCertificate.ERR_GET_SSL_CERTIFICATE_SERVICE_FAILED)
                {
                    ExceptionMessage = e.ToString()
                };
            }
            response.Success = true;
            return response;
        }

        /// <summary>
        /// Get Ssl certificate notes
        /// </summary>
        /// <param name="serviceID"></param>
        /// <param name="serviceInstallIds"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public ApiResponse<GetServiceNotesResult> GetSslCertificateNotes(int serviceID, string serviceInstallIds, int pageIndex, int pageSize)
        {
            var response = new ApiResponse<GetServiceNotesResult>() { Success = false };
            var request = Helper.GetApiRequest();

            try
            {
                var readModel = new DELIVERY_ReadModelInterface(UserContext);
                response.Body = readModel.GetServiceNotes(serviceID, pageIndex, pageSize, serviceInstallIds);
            }
            catch (Exception e)
            {
                return new ApiResponse<GetServiceNotesResult>(MessageCodesSslCertificate.ERR_GET_SSL_CERTIFICATE_SERVICE_FAILED)
                {
                    ExceptionMessage = e.ToString()
                };
            }
            response.Success = true;
            return response;
        }

        /// <summary>
        /// Get state of installation a ssl certificate service
        /// </summary>
        /// <param name="serviceID"></param>
        /// <param name="parentServiceID"></param>
        /// <returns></returns>
        public ApiResponse<IEnumerable<SslCertificateInstallServicesResult>> GetSslCertificateInstallServices(int? serviceID = null, int? parentServiceID = null)
        {
            var response = new ApiResponse<IEnumerable<SslCertificateInstallServicesResult>>() { Success = false };
            var request = Helper.GetApiRequest();

            try
            {
                var readModel = new DELIVERY_ReadModelInterface(UserContext);
                response.Body = readModel.GetSslCertificateInstallServices(null, null, serviceID, parentServiceID);
            }
            catch (Exception e)
            {
                return new ApiResponse<IEnumerable<SslCertificateInstallServicesResult>>(MessageCodesSslCertificate.ERR_GET_SSL_CERTIFICATE_INSTALL_SERVICE_STATUS_FAILED)
                {
                    ExceptionMessage = e.ToString()
                };
            }
            response.Success = true;
            return response;
        }

        /// <summary>
        /// Get history of a single ssl certificate service
        /// </summary>
        /// <param name="serviceID"></param>
        /// <param name="currentPage"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public ApiResponse<GetSslCertificateServiceHistoryResult> GetSslCertificateServiceHistory(int serviceID, int currentPage, int pageSize)
        {
            var response = new ApiResponse<GetSslCertificateServiceHistoryResult>() { Success = false };
            var request = Helper.GetApiRequest();

            try
            {
                var readModel = new DELIVERY_ReadModelInterface(UserContext);
                response.Body = readModel.GetSslCertificateServiceHistory(serviceID, currentPage, pageSize); ;
            }
            catch (Exception e)
            {
                return new ApiResponse<GetSslCertificateServiceHistoryResult>(MessageCodesSslCertificate.ERR_GET_SSL_CERTIFICATE_SERVICE_FAILED)
                {
                    ExceptionMessage = e.ToString()
                };
            }
            response.Success = true;
            return response;
        }

        /// <summary>
        /// Get history of installation a ssl certificate service
        /// </summary>
        /// <param name="parentServiceID"></param>
        /// <param name="currentPage"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public ApiResponse<GetSslCertificateInstallServicesHistoryResult> GetSslCertificateInstallServicesHistory(int parentServiceID, int currentPage, int pageSize)
        {
            var response = new ApiResponse<GetSslCertificateInstallServicesHistoryResult>() { Success = false };
            var request = Helper.GetApiRequest();

            try
            {
                var readModel = new DELIVERY_ReadModelInterface(UserContext);
                response.Body = readModel.GetSslCertificateInstallServicesHistory(parentServiceID, currentPage, pageSize);
            }
            catch (Exception e)
            {
                return new ApiResponse<GetSslCertificateInstallServicesHistoryResult>(MessageCodesSslCertificate.ERR_GET_SSL_CERTIFICATE_SERVICE_FAILED)
                {
                    ExceptionMessage = e.ToString()
                };
            }
            response.Success = true;
            return response;
        }

        /// <summary>
        /// Get list of ssl certificate services filtered by input parameters
        /// </summary>
        /// <param name="companyCode"></param>
        /// <param name="domainName"></param>
        /// <param name="generatingUtcMin"></param>
        /// <param name="generatingUtcMax"></param>
        /// <param name="generatedUtcMin"></param>
        /// <param name="generatedUtcMax"></param>
        /// <param name="disableUtcMin"></param>
        /// <param name="disableUtcMax"></param>
        /// <param name="generatingBy"></param>
        /// <param name="sslCertificateServiceStatusID"></param>
        /// <param name="currentPage"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public ApiResponse<GetSslCertificateServicesWithItemSearchResult> GetSslCertificateServicesWithItemSearch(string companyCode, string domainName, DateTime? generatingUtcMin, DateTime? generatingUtcMax,
            DateTime? generatedUtcMin, DateTime? generatedUtcMax, DateTime? disableUtcMin, DateTime? disableUtcMax, string generatingBy, int? sslCertificateServiceStatusID,
            int currentPage, int pageSize)
        {
            var response = new ApiResponse<GetSslCertificateServicesWithItemSearchResult>() { Success = false };

            try
            {
                var readModel = new DELIVERY_ReadModelInterface(UserContext);
                response.Body = readModel.GetSslCertificateServicesWithItemSearch(companyCode, domainName, generatingUtcMin, generatingUtcMax,
                generatedUtcMin, generatedUtcMax, disableUtcMin, disableUtcMax, generatingBy, sslCertificateServiceStatusID,
                    currentPage, pageSize);
            }
            catch (Exception e)
            {
                return new ApiResponse<GetSslCertificateServicesWithItemSearchResult>(MessageCodesSslCertificate.ERR_GET_SSL_CERTIFICATE_SERVICE_WITH_ITEM_SEARCH_FAILED)
                {
                    ExceptionMessage = e.ToString()
                };
            }
            response.Success = true;
            return response;
        }

        /// <summary>
        /// Get state of ssl certificate services on domain name
        /// </summary>
        /// <param name="domainName"></param>
        /// <returns></returns>
        public ApiResponse<IEnumerable<SslCertificateServicesResult>> GetSslCertificateServicesByDomainName(string domainName)
        {
            var response = new ApiResponse<IEnumerable<SslCertificateServicesResult>>() { Success = false };
            try
            {
                var readModel = new DELIVERY_ReadModelInterface(UserContext);
                response.Body = readModel.GetSslCertificateServicesByDomainName(domainName);
            }
            catch (Exception e)
            {
                return new ApiResponse<IEnumerable<SslCertificateServicesResult>>(MessageCodesSslCertificate.ERR_GET_SSL_CERTIFICATE_SERVICE_BY_DOMAIN_FAILED)
                {
                    ExceptionMessage = e.ToString()
                };
            }
            response.Success = true;
            return response;
        }

        /// <summary>
        /// Get SslCertificate Services Report
        /// </summary>
        /// <param name="companyCode"></param>
        /// <param name="generatingDateMin"></param>
        /// <param name="generatingDateMax"></param>
        /// <param name="sslCertificateServiceStatusesList"></param>
        /// <param name="currentPage"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public ApiResponse<GetSslCertificateServicesReportResult> GetSslCertificateServicesReport(
            string companyCode, DateTime? generatingDateMin, DateTime? generatingDateMax,
            string sslCertificateServiceStatusesList,
            int currentPage, int pageSize)
        {
            var response = new ApiResponse<GetSslCertificateServicesReportResult>() { Success = false };

            try
            {
                var readModel = new DELIVERY_ReadModelInterface(UserContext);
                response.Body = readModel.GetSslCertificateServicesReport(companyCode, generatingDateMin, generatingDateMax,
                sslCertificateServiceStatusesList, currentPage, pageSize);
            }
            catch (Exception e)
            {
                return new ApiResponse<GetSslCertificateServicesReportResult>(MessageCodesSslCertificate.ERR_GET_SSL_CERTIFICATE_SERVICES_REPORT_FAILED)
                {
                    ExceptionMessage = e.ToString()
                };
            }
            response.Success = true;
            return response;
        }

        /// <summary>
        /// Get SslCertificate Install Services Report
        /// </summary>
        /// <param name="companyCode"></param>
        /// <param name="provisioningDateMin"></param>
        /// <param name="provisioningDateMax"></param>
        /// <param name="installServiceStatusesList"></param>
        /// <param name="currentPage"></param>
        /// <param name="pageSize"></param>
        /// <param name="installServiceHostingTypeID"></param>
        /// <returns></returns>
        public ApiResponse<GetSslCertificateInstallServicesReportResult> GetSslCertificateInstallServicesReport(
           string companyCode, DateTime? provisioningDateMin, DateTime? provisioningDateMax,
           string installServiceStatusesList,
           int currentPage, int pageSize, int? installServiceHostingTypeID)
        {
            var response = new ApiResponse<GetSslCertificateInstallServicesReportResult>() { Success = true };

            try
            {
                var readModel = new DELIVERY_ReadModelInterface(UserContext);
                response.Body = readModel.GetSslCertificateInstallServicesReport(companyCode, provisioningDateMin, provisioningDateMax, installServiceStatusesList, currentPage, pageSize, installServiceHostingTypeID);
            }
            catch (Exception e)
            {
                return new ApiResponse<GetSslCertificateInstallServicesReportResult>(MessageCodesSslCertificate.ERR_GET_SSL_CERTIFICATE_INSTALL_SERVICES_REPORT_FAILED)
                {
                    ExceptionMessage = e.ToString()
                };
            }

            return response;
        }

        /// <summary>
        /// Get Stored SslCertificate
        /// </summary>
        /// <param name="domainName"></param>
        /// <returns></returns>
        [FilterIP]
        public ApiResponse<SslCertificateStoredQueryResult> GetSslCertificateStored(string domainName)
        {
            var sslCertificateStoredQuery = new SslCertificateStoredQuery();

            try
            {
                var readModel = new DELIVERY_ReadModelInterface(UserContext);
                var sslCertificateServices = readModel.GetSslCertificateServicesByDomainName(domainName);
                var maxSSLCertificateServices = sslCertificateServices.OrderByDescending(x => x.GeneratedOnUtc).First();
                var id = maxSSLCertificateServices.CSR_ID;

                sslCertificateStoredQuery = new SslCertificateStoredQuery()
                {
                    CSR_ID = id.Value,
                    DomainName = domainName
                };
            }
            catch (Exception e)
            {
                return new ApiResponse<SslCertificateStoredQueryResult>(MessageCodesSslCertificate.ERR_CSR_GET_STORED_CERTIFICATE_FAILED)
                {
                    ExceptionMessage = e.ToString()
                };
            }

            return ExecuteWorkflow<SslCertificateStoredQuery, SslCertificateStoredQueryResult>(sslCertificateStoredQuery);
        }

        public ApiResponse<GetSslCertificateRenewBulkPreviewPagedResult> GetSslCertificateRenewBulkPreviewPaged(
             DateTime? fromGeneratedOnUtc, DateTime? toGeneratedOnUtc, DateTime? fromExpiresOnUtc, DateTime? toExpiresOnUtc,
             SslCertificateServiceStatus? sslCertificateServiceStatus, [FromUri] IEnumerable<string> certificatesPolicies, 
             int? maxCount, string sortField, bool sortAscending, int currentPage, int pageSize)

        {
            var response = new ApiResponse<GetSslCertificateRenewBulkPreviewPagedResult>() { Success = true };

            try
            {
                var readModel = new DELIVERY_ReadModelInterface(UserContext);
                response.Body = readModel.GetSslCertificateRenewBulkPreviewPaged(
                   new GetSslCertificateRenewBulkQuery()
                   {
                       FromExpiresOnUtc = fromExpiresOnUtc,
                       ToExpiresOnUtc = toExpiresOnUtc,
                       FromGeneratedOnUtc = fromGeneratedOnUtc,
                       ToGeneratedOnUtc = toGeneratedOnUtc,
                       SslCertificateServiceStatus = sslCertificateServiceStatus,
                       CertificatesPolicies = certificatesPolicies
                   },
                   maxCount, sortField, sortAscending, currentPage, pageSize);
            }
            catch (Exception e)
            {
                return new ApiResponse<GetSslCertificateRenewBulkPreviewPagedResult>(
                    MessageCodesSslCertificate.ERR_GET_SSL_CERTIFICATE_RENEW_BULK_PREVIEW_PAGED_FAILED)
                {
                    ExceptionMessage = e.ToString()
                };
            }

            return response;
        }


        public ApiResponse<GetSslCertificateInstallationBulkPreviewPagedResult> GetSslCertificateInstallationBulkPreviewPaged(
             DateTime? fromProvisioningOnUtc, DateTime? toProvisioningOnUtc,
             SslCertificateInstallServiceStatus? sslCertificateInstallServiceStatus,
             SslCertificateInstallServiceHostingType? sslCertificateInstallServiceHostingType,
             string sortField, bool sortAscending, int currentPage, int pageSize)

        {
            var response = new ApiResponse<GetSslCertificateInstallationBulkPreviewPagedResult>() { Success = true };

            try
            {
                var readModel = new DELIVERY_ReadModelInterface(UserContext);
                response.Body = readModel.GetSslCertificateInstallationBulkPreviewPaged(
                   new GetSslCertificateInstallationBulkQuery()
                   {
                       FromProvisioningOnUtc = fromProvisioningOnUtc,
                       ToProvisioningOnUtc = toProvisioningOnUtc,
                       SslCertificateInstallServiceStatus = sslCertificateInstallServiceStatus,
                       SslCertificateInstallServiceHostingType = sslCertificateInstallServiceHostingType,
                   },
                   sortField, sortAscending,
                   currentPage, pageSize);
            }
            catch (Exception e)
            {
                return new ApiResponse<GetSslCertificateInstallationBulkPreviewPagedResult>(
                    MessageCodesSslCertificate.ERR_GET_SSL_CERTIFICATE_INSTALLATION_BULK_PREVIEW_PAGED_FAILED)
                {
                    ExceptionMessage = e.ToString()
                };
            }

            return response;
        }

        /// <summary>
        /// Returns list of SSL certificate installation errors with verification of current certificate
        /// </summary>
        /// <param name="domainName">(optional) Installed domain name</param>
        /// <param name="dateFrom">(optional) Provisioning start date (datetime)</param>
        /// <param name="dateTo">(optional) Provisioning start date (datetime)</param>
        /// <param name="fixStatus">(optional)if true then update current installation status (if certificate verified) </param>
        /// <returns>a list of domain details with updated status or verification error message</returns>
        public ApiResponse<List<SslCertificateInstallData>> GetFixSslInstallationsErrors(string domainName = null, DateTime? dateFrom = null, DateTime? dateTo = null, bool fixStatus = false)
        {
            var response = new ApiResponse<List<SslCertificateInstallData>>() { Success = true };
            var currentDomain = "";
            var verified = true;
            try
            {
                // get domains list with installation errors
                var readModel = new DELIVERY_ReadModelInterface(UserContext);
                var domains = readModel.GetSslIntallErrors(dateFrom, dateTo, domainName);
                if (domains == null || domains.Count() == 0)
                {
                    response.ResultMessage = string.Format("SSL Certificate install errors not found for domain={0}, dateFrom={1}, dateTo={2}", domainName, dateFrom, dateTo);
                    return response;
                }

                // for each domain check 
                foreach (var item in domains)
                {
                    currentDomain = item.DomainInstall;

                    verified = true;                   

                    // verify SSL certificate
                    var sslCertificateProvisionVerification = new SslCertificateProvisionVerification()
                    {
                        ServiceID_Install = item.ServiceID,
                        DomainName_Install = item.DomainInstall,
                        DomainName = item.DomainName,
                        HostingType = (SslCertificateInstallServiceHostingType)item.SslCertificateInstallServiceHostingTypeID,
                        Certificate_SerialNumber = item.Certificate_SerialNumber
                    };

                     var opVerifySslCertificateProvision = 
                        new OPVerifySslCertificateProvision(sslCertificateProvisionVerification, 1);

                    try
                    {
                        opVerifySslCertificateProvision.Run();
                    }
                    catch (Exception ex)
                    {
                        // ignore exception to continue check other domains
                        verified = false;
                        item.ErrorMessage = ex.ToString();
                    }

                    // check result of verification
                    if (verified)
                    {
                        var codes = opVerifySslCertificateProvision.Result.StatusCodes;
                        if (codes.Count > 0 && codes[codes.Count - 1].Value == (int)HttpStatusCode.OK)
                        {
                            // verified - update certificate install status (only in report)
                            item.SslCertificateInstallServiceStatusID = (int)SslCertificateInstallServiceStatus.Provisioned;
                            if (fixStatus)
                            {
                                // update status if certificate installed
                                var db = new DELIVERY_ModelInterface(UserContext);
                                // update install service
                                db.ChangeSslCertificateInstallServiceStatus(new SslCertificateInstallServiceChangeStatus()
                                {
                                    ServiceID_Install = item.ServiceID,
                                    Status = SslCertificateInstallServiceStatus.Provisioned
                                });
                                // update delivery status
                                db.SetServiceDeliveryStatus(new ServiceDeliveryStatusSetting()
                                {
                                    ServiceID = item.ServiceID,
                                    DeliveryStatus = ServiceDeliveryStatus.Success,
                                    DeliveryMessage = ""
                                });
                            }
                        }
                        else
                        {
                            if (opVerifySslCertificateProvision.Result.Exceptions.Count > 0)
                            {
                                item.ErrorMessage = opVerifySslCertificateProvision.Result.Exceptions[opVerifySslCertificateProvision.Result.Exceptions.Count - 1];
                            }
                            else
                            {
                                if (opVerifySslCertificateProvision.Result.Messages.Count > 0)
                                {
                                    item.ErrorMessage = opVerifySslCertificateProvision.Result.Messages[opVerifySslCertificateProvision.Result.Messages.Count - 1];
                                }
                            }
                        }
                    }
                }
                response.Body = domains;
            }
            catch (Exception ex)
            {
                response.ExceptionMessage = currentDomain + ": " + ex.ToString();
                response.Success = false;
            }
            return response;
        }

        public ApiResponse<List<string>> GetCertificatesPolicies()
        {
            var response = new ApiResponse<List<string>>() { Success = true };

            try
            {
                var readModel = new DELIVERY_ReadModelInterface(UserContext);
                response.Body = readModel.GetCertificatesPolicies();
            }
            catch (Exception e)
            {
                return new ApiResponse<List<string>>(
                    MessageCodesSslCertificate.ERR_GET_CERTIFICATES_POLICIES_FAILED)
                {
                    ExceptionMessage = e.ToString()
                };
            }

            return response;
        }
    }
}