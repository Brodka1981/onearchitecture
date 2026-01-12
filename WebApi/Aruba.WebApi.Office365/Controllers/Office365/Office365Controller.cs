using Aruba.Business.DTO;
using Aruba.Business.ReadModel;
using Aruba.Business.ReadModel.Enums;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using MySql.Data.MySqlClient.Memcached;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Configuration;
using System.IdentityModel.Tokens.Jwt;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;

namespace Aruba.WebApi.Office365.Controllers.Office365
{
    public partial class Office365Controller : ApiControllerBase
    {
        public ApiResponse<GetOffice365ServiceByStatusResult> GetOffice365ServiceByStatus(string companyCode, int office365ServiceStatusID, int currentPage, int pageSize)
        {
            var response = new ApiResponse<GetOffice365ServiceByStatusResult>() { Success = false };

            try
            {
                var readModel = new DELIVERY_ReadModelInterface(UserContext);
                var dbResults = readModel.GetOffice365Services(null, office365ServiceStatusID, null, null, null, null,
                                                               null, null, null, null, null, null, null, null, null,
                                                               null, null, null, null, null, currentPage, pageSize);

                response.Body = new GetOffice365ServiceByStatusResult();

                response.Body.Items.AddRange(dbResults.Items);
                response.Body.Count = dbResults.Count;
                response.Success = true;
            }
            catch (Exception e)
            {
                response = new ApiResponse<GetOffice365ServiceByStatusResult>(MessageCodesOffice365.ERR_GET_OFFICE365_SERVICE_BY_STATUS_FAILED)
                {
                    ExceptionMessage = e.ToString()
                };
            }

            return response;
        }

        public ApiResponse<GetOffice365Services> GetOffice365Services(int? serviceID, int? office365ServiceStatusID,
                                                                      int? companyID, string primaryDomainName, string emailAddress, string companyName, string firstName, string lastName,
                                                                      int? numberOfSeats, DateTime? createdOnUtc_FROM,
                                                                      DateTime? createdOnUtc_TO, string createdBy,
                                                                      DateTime? provisionedOnUtc_FROM, DateTime? provisionedOnUtc_TO,
                                                                      string provisionedBy, int? classesOfServiceID, int? loginID,
                                                                      DateTime? expireOnUtc_FROM, DateTime? expireOnUtc_TO,
                                                                      DateTime? ordered_FROM, DateTime? ordered_TO,
                                                                      int? orderId, string fiscalCode, int? currentPage, int? pageSize)
        {
            var response = new ApiResponse<GetOffice365Services>() { Success = false };

            try
            {
                var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
                var technorailReadModel = new TECHNO_SERV_ReadModelInterface(UserContext);

                if (expireOnUtc_FROM.HasValue)
                    expireOnUtc_FROM = expireOnUtc_FROM.Value.Date;

                if (expireOnUtc_TO.HasValue)
                    expireOnUtc_TO = expireOnUtc_TO.Value.Date.AddDays(1).AddSeconds(-1);

                //SEARCH LOGINS FOR CUSTOM DETAILS
                var loginIds = default(string);
                var searchCustomersTable = !string.IsNullOrWhiteSpace(companyName)
                                    || !string.IsNullOrWhiteSpace(firstName)
                                    || !string.IsNullOrWhiteSpace(lastName)
                                    || !string.IsNullOrWhiteSpace(fiscalCode)
                                    || !string.IsNullOrWhiteSpace(emailAddress);

                if (searchCustomersTable)
                {
                    List<int> filteredLogins = technorailReadModel.GetIdAnagraficaFromCustDetails(companyName, firstName, lastName, fiscalCode, emailAddress);

                    //in case parameters correspond to nothing loginIds cannot be null
                    loginIds = filteredLogins != null && filteredLogins.Count > 0 ? string.Join(",", filteredLogins) : "0";
                }

                if (orderId.HasValue && orderId.Value != 0)
                {
                    //if user provide value for Orderid, then we must search for coresponding ServiceID(IDCollegamento) in technorail DB
                    var serviceIds = technorailReadModel.GetOffice365ServiceIdByOrderId(orderId.Value);

                    //if serviceID was not set, then assing value from technorail result and set orderid to null(query only by serviceID).
                    if (!serviceID.HasValue && serviceIds.Any())
                    {
                        serviceID = serviceIds.First(x => x.HasValue).Value;
                        orderId = null;
                    }
                }

                var orderIds = default(string);
                if (ordered_FROM != null && ordered_TO != null)
                {
                    List<int?> orderIdList = technorailReadModel.GetOffice365OrderIdsFromDate(ordered_FROM, ordered_TO);
                    orderIds = orderIdList != null && orderIdList.Count > 0 ? string.Join(",", orderIdList) : "0";
                }

                int? customerID = null;//ID Anagrafica
                if (!string.IsNullOrEmpty(fiscalCode))
                {
                    customerID = technorailReadModel.GetIdAnagraficaByFiscalCode(fiscalCode);
                }

                response.Body = deliveryReadModelInterface.GetOffice365Services(serviceID, office365ServiceStatusID,
                                                               companyID, primaryDomainName, emailAddress,
                                                               numberOfSeats, createdOnUtc_FROM,
                                                               createdOnUtc_TO, createdBy,
                                                               provisionedOnUtc_FROM, provisionedOnUtc_TO, provisionedBy,
                                                               classesOfServiceID, loginID, customerID, expireOnUtc_FROM, expireOnUtc_TO, orderId, orderIds, loginIds, currentPage, pageSize);
                response.Success = true;
            }
            catch (Exception e)
            {
                response = new ApiResponse<GetOffice365Services>(MessageCodesOffice365.ERR_GET_OFFICE365_SERVICE_FAILED)
                {
                    ExceptionMessage = e.ToString()
                };
            }

            return response;
        }

        public ApiResponse<GetAnagraficaByLoginIdResult> GetAnagraficaByLoginId(int loginId)
        {
            var response = new ApiResponse<GetAnagraficaByLoginIdResult>() { Success = false };

            try
            {
                var customerReadModel = new TECHNO_CUST_ReadModelInterface(UserContext);
                response.Body = customerReadModel.GetAnagraficaByLoginId(loginId);
                response.Success = true;
            }
            catch (Exception e)
            {
                response = new ApiResponse<GetAnagraficaByLoginIdResult>(MessageCodesCustomer.ERR_CUSTOMER_GET_CUSTOMER_BYLOGINID)
                {
                    ExceptionMessage = e.ToString()
                };
            }

            return response;
        }

        public ApiResponse<GetOffice365ServiceByServiceIDResult> GetOffice365ServiceByServiceID(int serviceID)
        {
            var response = new ApiResponse<GetOffice365ServiceByServiceIDResult>() { Success = false };
            LoginInfo serviceLoginInfo;

            try
            {
                var deliveryReadModel = new DELIVERY_ReadModelInterface(UserContext);
                response.Body = deliveryReadModel.GetOffice365ServiceByServiceID(serviceID);

                var customerReadModel = new TECHNO_CUST_ReadModelInterface(UserContext);
                serviceLoginInfo = customerReadModel.GetLoginByLoginId(response.Body.LoginID.Value);
                response.Body.CustomerID = serviceLoginInfo.IDAnagrafica.Value;
            }
            catch (Exception e)
            {
                return new ApiResponse<GetOffice365ServiceByServiceIDResult>(MessageCodesOffice365.ERR_GET_OFFICE365_SERVICE_BY_ID_FAILED)
                {
                    ExceptionMessage = e.ToString()
                };
            }

            CheckOwnerDataCompanySubject(UserContext.CompanyCode, serviceLoginInfo.IDAnagrafica.ToString());

            response.Success = true;
            return response;
        }

        public ApiResponse<List<GetOffice365OrdersByServiceIDResult>> GetOffice365OrdersByServiceID(int serviceID)
        {
            var response = new ApiResponse<List<GetOffice365OrdersByServiceIDResult>>() { Success = false };

            try
            {
                var technorailReadModel = new TECHNO_SERV_ReadModelInterface(UserContext);
                response.Body = technorailReadModel.GetOffice365OrdersByServiceID(serviceID);
                response.Success = true;
            }
            catch (Exception e)
            {
                response = new ApiResponse<List<GetOffice365OrdersByServiceIDResult>>(MessageCodesOffice365.ERR_GET_OFFICE365_ORDERS_BY_SERVICEID_FAILED)
                {
                    ExceptionMessage = e.ToString()
                };
            }

            return response;
        }

        public ApiResponse<Office365LicenseResult> GetLicenses(string login, int? currentPage, int? pageSize, string sortBy, string sortMode)
        {
            var response = new ApiResponse<Office365LicenseResult> { Success = false };

            try
            {
                var commReadModel = new COMM_ReadModelInterface(UserContext);
                int userId = commReadModel.GetIDLoginByLogin(login);

                var deliveryReadModel = new DELIVERY_ReadModelInterface(UserContext);
                var statusesList = Enum.GetValues(typeof(ServiceStatuses))
                                    .Cast<ServiceStatuses>()
                                    .Where(serviceType =>
                                                serviceType == ServiceStatuses.Activating ||
                                                serviceType == ServiceStatuses.InApproval ||
                                                serviceType == ServiceStatuses.Active ||
                                                serviceType == ServiceStatuses.Suspending ||
                                                serviceType == ServiceStatuses.Suspended ||
                                                serviceType == ServiceStatuses.Deactivating ||
                                                serviceType == ServiceStatuses.ToBeActivated ||
                                                serviceType == ServiceStatuses.ToBeUpgraded ||
                                                serviceType == ServiceStatuses.ActivatingError)
                                    .Select(serviceType => (int)serviceType)
                                    .ToArray();
                var statusesIds = string.Join(",", statusesList);
                var deliveryBody = deliveryReadModel.GetOffice365ServiceByIdUser(userId, statusesIds, sortBy, sortMode, currentPage, pageSize);

                var office365Ids = string.Join(",", deliveryBody.Items.Select(item => item.LicenseId.ToString()).ToArray());

                response.Body = commReadModel.GetOfficeLicenses(login, office365Ids);
                response.Body.TotRec = deliveryBody.Count;

                response.Body.Items = deliveryReadModel.MergeOffice365LicenseDetail<Office365LicenseInfo>(deliveryBody.Items, response.Body.Items);
                response.Body.CurrentPage = currentPage;

                response.Success = true;
            }
            catch (Exception ex)
            {
                response = new ApiResponse<Office365LicenseResult>(
                        MessageCodesOffice365.ERR_GET_OFFICE365_GETLICENSES_FAILED)
                {
                    ExceptionMessage = ex.ToString()
                };
            }

            return response;
        }

        public ApiResponse<List<GetGrantForPlacingOrderItem>> GetGrantForPlacingOfficeOrder(string login, int? licenseId)
        {
            var response = new ApiResponse<List<GetGrantForPlacingOrderItem>> { Success = false };

            try
            {
                var commReadModel = new COMM_ReadModelInterface(UserContext);
                var licenseList = commReadModel.HasUserUnpaidOrderForLicense(login);
                if (licenseId != null)
                {
                    licenseList = licenseList.Where(item => item.LicenseId == licenseId.Value).ToList();

                    if (licenseList.Count == 0)
                        licenseList.Add(new GetGrantForPlacingOrderItem { LicenseId = licenseId.Value, IsAllowed = true });
                }

                response.Body = licenseList;
                response.Success = true;
            }
            catch (Exception ex)
            {
                response = new ApiResponse<List<GetGrantForPlacingOrderItem>>(MessageCodesOffice365.ERR_GET_OFFICE365_LICENSES_RENEW_POSSIBILITY_FAILED)
                {
                    ExceptionMessage = ex.ToString()
                };
            }

            return response;
        }

        public ApiResponse<Office365LicenseDetailsInfo> GetLicenseDetails(int licenseId)
        {
            var response = new ApiResponse<Office365LicenseDetailsInfo> { Success = false };

            try
            {
                var commReadModel = new COMM_ReadModelInterface(UserContext);

                int? ownerId = null;
                if (IsCustomer)
                {
                    ownerId = commReadModel.GetIDLoginByLogin(UserContext.UserName);
                }

                var deliveryReadModel = new DELIVERY_ReadModelInterface(UserContext);
                var deliveryBody = deliveryReadModel.GetOffice365ServiceDetail(licenseId, ownerId);

                if (deliveryBody == null)
                {
                    response.SetMessageCode(MessageCodesOffice365.ERR_GET_OFFICE365_SERVICE_BY_ID_FAILED);
                }
                else
                {
                    var commBody = commReadModel.GetOfficeLicenseDetails(licenseId);

                    if (commBody == null)
                        commBody = new Office365LicenseDetailsInfo();

                    commBody.UnpaidOrder = commReadModel.GetUnpaidOrderForLicense(UserContext.UserName, licenseId);
                    commBody = deliveryReadModel.MergeOffice365LicenseDetail<Office365LicenseDetailsInfo>(deliveryBody, commBody);
                    response.Body = commBody;
                    response.Success = true;
                }
            }
            catch (UnauthorizedAccessException ex)
            {
                response = new ApiResponse<Office365LicenseDetailsInfo>(MessageCodeAuth.ACCESS_FORBIDDEN)
                {
                    ExceptionMessage = ex.ToString(),
                };
            }
            catch (Exception ex)
            {
                response = new ApiResponse<Office365LicenseDetailsInfo>(MessageCodesOffice365.ERR_GET_OFFICE365_GETLICENSEDETAILS_FAILED)
                {
                    ExceptionMessage = ex.ToString()
                };
            }

            return response;
        }

        public ApiResponse<List<Office365License>> GetLicenseTypesByUser(string login)
        {
            var response = new ApiResponse<List<Office365License>> { Success = false };

            try
            {
                var commReadModel = new COMM_ReadModelInterface(UserContext);
                int userId = commReadModel.GetIDLoginByLogin(login);

                var deliveryReadModel = new DELIVERY_ReadModelInterface(UserContext);
                response.Body = deliveryReadModel.GetLicenseTypesByUserId(userId);
                response.Success = true;
            }
            catch (Exception ex)
            {
                response = new ApiResponse<List<Office365License>>(MessageCodesOffice365.ERR_GET_OFFICE365_GETLICENSES_FAILED)
                {
                    ExceptionMessage = ex.ToString()
                };
            }

            return response;
        }

        public ApiResponse<GetOffice365StatisticResult> GetOffice365Statistics(DateTime dateFrom, DateTime dateTo)
        {
            var response = new ApiResponse<GetOffice365StatisticResult> { Success = false };

            try
            {
                //1 GET DATA FROM DELIVERY
                var deliveryReadModel = new DELIVERY_ReadModelInterface(UserContext);
                var deliveryStats = deliveryReadModel.GetOffice365Statistics(dateFrom, dateTo);

                //2 GET DATA FROM TECHNORAIL
                var technorailReadModel = new TECHNO_COMM_ReadModelInterface(UserContext);
                var technorailStats = technorailReadModel.GetOffice365OrderStatistics(dateFrom, dateTo);

                //3 MERGE DATA
                var totStats = deliveryStats;
                totStats.AddRange(technorailStats);

                //4 GET finalStats
                var finalStats = new List<Office365StatisticItem>();

                var offerIds = totStats.GroupBy(s => s.OfferTypeId).Select(g => g.First().OfferTypeId);

                foreach (var offerId in offerIds)
                {
                    var theseStats = totStats.Where(s => s.OfferTypeId == offerId);
                    finalStats.Add(new Office365StatisticItem()
                    {
                        OfferTypeId = offerId,
                        OfferType = theseStats.Select(s => s.OfferType).First(),
                        TotActive = theseStats.Sum(s => s.TotActive),
                        TotSold = theseStats.Sum(s => s.TotSold),
                        SoldAmount = theseStats.Sum(s => s.SoldAmount),
                        TotExpiring = theseStats.Where(s => s.IsExpiring).Sum(s => s.TotActive),
                        TotRenewed = theseStats.Where(s => s.IsRenewed).Sum(s => s.TotSold),
                    });
                }

                response.Body = new GetOffice365StatisticResult() { StatisticItems = finalStats };
                response.Success = true;
            }
            catch (Exception e)
            {
                response = new ApiResponse<GetOffice365StatisticResult>(MessageCodesOffice365.ERR_GET_OFFICE365_STATISTICS_FAILED)
                {
                    ExceptionMessage = e.ToString()
                };
            }

            return response;
        }

        public ApiResponse<GetOffice365AvailableDomainsResult> GetOffice365AvailableDomains(int companyID)
        {
            var response = new ApiResponse<GetOffice365AvailableDomainsResult>() { Success = false };

            try
            {
                var readModel = new DELIVERY_ReadModelInterface(UserContext);
                response.Body = readModel.GetOffice365AvailableDomains(companyID);
                response.Success = true;
            }
            catch (Exception e)
            {
                response = new ApiResponse<GetOffice365AvailableDomainsResult>(MessageCodesOffice365.ERR_GET_OFFICE365_AVAILABLE_DOMAINS_FAILED)
                {
                    ExceptionMessage = e.ToString()
                };
            }

            return response;
        }

        public ApiResponse<GetOffice365DomainsResult> GetOffice365Domains()
        {
            var response = new ApiResponse<GetOffice365DomainsResult>() { Success = false };

            try
            {
                var deliveryReadModel = new DELIVERY_ReadModelInterface(UserContext);
                var technorailReadModel = new TECHNO_COMM_ReadModelInterface(UserContext);

                var domains = new GetOffice365DomainsResult();
                domains.ArubaDomains = deliveryReadModel.GetOffice365AvailableDomains(UserContext.CompanyID).Domains;
                domains.RegisteredDomains = technorailReadModel.GetActiveDomainsByLogin(UserContext.UserName);
                response.Body = domains;
                response.Success = true;
            }
            catch (Exception e)
            {
                response = new ApiResponse<GetOffice365DomainsResult>(MessageCodesOffice365.ERR_GET_OFFICE365_DOMAINS_FAILED)
                {
                    ExceptionMessage = e.ToString()
                };
            }

            return response;
        }

        public ApiResponse<GetServiceNotesResult> GetOffice365Notes(int serviceID, int pageIndex, int pageSize)
        {
            var response = new ApiResponse<GetServiceNotesResult>() { Success = false };

            try
            {
                var readModel = new DELIVERY_ReadModelInterface(UserContext);
                response.Body = readModel.GetServiceNotes(serviceID, pageIndex, pageSize);
                response.Success = true;
            }
            catch (Exception e)
            {
                response = new ApiResponse<GetServiceNotesResult>(MessageCodesOffice365.ERR_GET_OFFICE365_NOTES)
                {
                    ExceptionMessage = e.ToString()
                };
            }

            return response;
        }

        public ApiResponse<GetOffice365Services> GetOffice365UnprovisionedActivation(int? currentPage, int? pageSize)
        {
            var response = new ApiResponse<GetOffice365Services>() { Success = false, Body = new GetOffice365Services() };

            try
            {
                var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
                var provisioningTypeId = (int)Business.DTO.Enums.ProvisioningType.Office365;
                var orderIdList = deliveryReadModelInterface.GetProcessingErrorServiceOrders(provisioningTypeId);

                if (orderIdList != null && orderIdList.Count > 0)
                {
                    var orderIds = string.Join(",", orderIdList);
                    response.Body = deliveryReadModelInterface.GetOffice365Services(null, null,
                                                                   null, null, null, null, null,
                                                                   null, null, null, null, null,
                                                                   null, null, null, null, null, null, orderIds, null, currentPage, pageSize);
                }

                response.Success = true;
            }
            catch (Exception e)
            {
                response = new ApiResponse<GetOffice365Services>(MessageCodesOffice365.ERR_GET_OFFICE365_UNPROVISIONED_ACTIVATION)
                {
                    ExceptionMessage = e.ToString()
                };
            }

            return response;
        }

        public ApiResponse<GetOffice365Services> GetOffice365UnprovisionedUpgrade(int? currentPage, int? pageSize)
        {
            var response = new ApiResponse<GetOffice365Services>() { Success = false, Body = new GetOffice365Services() };

            try
            {
                var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
                var technorailReadModel = new TECHNO_SERV_ReadModelInterface(UserContext);
                var orderIdList = technorailReadModel.GetOffice365UnprovisionedUpgrade();

                if (orderIdList != null && orderIdList.Count > 0)
                {
                    var orderIds = string.Join(",", orderIdList);
                    response.Body = deliveryReadModelInterface.GetOffice365ServicesByOrderIdToProcess(orderIds, currentPage, pageSize);
                }

                response.Success = true;
            }
            catch (Exception e)
            {
                response = new ApiResponse<GetOffice365Services>(MessageCodesOffice365.ERR_GET_OFFICE365_UNPROVISIONED_UPGRADE)
                {
                    ExceptionMessage = e.ToString()
                };
            }

            return response;
        }

        public ApiResponse<AutomaticRenewalSummary> GetAutomaticRenewalSummary(int companyId, int serviceId)
        {
            var response = new ApiResponse<AutomaticRenewalSummary>() { Success = false };

            try
            {
                var serviceManager = new ServiceReferences.ServiceManager();
                using (var paymentService = serviceManager.GetAddebitiService())
                {
                    var result = paymentService.GetServiceCardCbaByServiceTypeAndServiceId(companyId, (int)ServiceType.Office365, serviceId);
                    result.CheckSuccess();

                    response.Body = new AutomaticRenewalSummary() { Exists = result.Value != null };

                    if (response.Body.Exists)
                    {
                        response.Body.Company = result.Value.Company;
                        response.Body.DeviceId = result.Value.DeviceID;
                        response.Body.DeviceType = (DeviceType)result.Value.DeviceType;
                        response.Body.Enable = result.Value.Enabled;
                        response.Body.ProductFamily = (ProductFamilyCodes)result.Value.ProductType;
                        response.Body.Quantity = result.Value.Quantity;
                        response.Body.ServiceId = result.Value.ServiceID;
                        response.Body.ServiceType = (ServiceType)result.Value.ServiceType;
                        response.Body.UserLogin = result.Value.UserLogin;
                        response.Body.UserType = AutomaticRenewalUserType.Login;

                        response.Body.CreationDate = result.Value.CreationDate;
                        response.Body.LastPayDate = result.Value.LastPayDate;
                        response.Body.AutomaticRenewDate = result.Value.AutomaticRenewDate;
                        response.Body.LastEnabledOrDisabledDate = result.Value.LastEnabledOrDisabledDate;
                        response.Body.Blocked = result.Value.Blocked;
                        response.Body.Ticket = MapTicket(result.Value);
                    }
                }

                response.Success = true;
            }
            catch (Exception e)
            {
                response = new ApiResponse<AutomaticRenewalSummary>(MessageCodesOffice365.ERR_GET_OFFICE365_AUTORENEW_INFO)
                {
                    ExceptionMessage = e.ToString()
                };
            }

            return response;
        }

        public ApiResponse<AutomaticRenewalDetails> GetAutomaticRenewalDetails(int companyId, int serviceId)
        {
            var response = new ApiResponse<AutomaticRenewalDetails>() { Success = false };

            try
            {
                var serviceManager = new ServiceReferences.ServiceManager();
                using (var paymentService = serviceManager.GetAddebitiService())
                {
                    var result = paymentService.GetAutoRenewInfoByServiceTypeAndServiceId(companyId, (int)ServiceType.Office365, serviceId);
                    result.CheckSuccess();

                    response.Body = new AutomaticRenewalDetails() { Exists = result.Value != null && result.Value.ServiceCardCba != null };
                    if (response.Body.Exists)
                    {
                        response.Body.Company = result.Value.ServiceCardCba.Company;
                        response.Body.DeviceId = result.Value.ServiceCardCba.DeviceID;
                        response.Body.DeviceType = (DeviceType)result.Value.ServiceCardCba.DeviceType;
                        response.Body.Enable = result.Value.ServiceCardCba.Enabled;
                        response.Body.ProductFamily = (ProductFamilyCodes)result.Value.ServiceCardCba.ProductType;
                        response.Body.Quantity = result.Value.ServiceCardCba.Quantity;
                        response.Body.ServiceId = result.Value.ServiceCardCba.ServiceID;
                        response.Body.ServiceType = (ServiceType)result.Value.ServiceCardCba.ServiceType;
                        response.Body.UserLogin = result.Value.ServiceCardCba.UserLogin;
                        response.Body.UserType = AutomaticRenewalUserType.Login;
                        response.Body.CreationDate = result.Value.ServiceCardCba.CreationDate;
                        response.Body.LastPayDate = result.Value.ServiceCardCba.LastPayDate;
                        response.Body.AutomaticRenewDate = result.Value.ServiceCardCba.AutomaticRenewDate;
                        response.Body.LastEnabledOrDisabledDate = result.Value.ServiceCardCba.LastEnabledOrDisabledDate;
                        response.Body.Blocked = result.Value.ServiceCardCba.Blocked;
                        response.Body.Ticket = MapTicket(result.Value.ServiceCardCba);
                    }

                    if (result.Value != null && result.Value.Logs != null && result.Value.Logs.Length > 0)
                    {
                        foreach (var log in result.Value.Logs)
                        {
                            response.Body.AutomaticRenewalDetailLog.Add(new AutomaticRenewalDetailLog()
                            {
                                Action = log.Action,
                                AutomaticRenewOrderID = log.AutomaticRenewOrderID,
                                IDServizioAddebitoAutomatico = log.IDServizioAddebitoAutomatico,
                                InsertDate = log.InsertDate,
                                IpAddressClient = log.IpAddressClient,
                                IpAddressReferrerSoftware = log.IpAddressReferrerSoftware,
                                IpAddressSoftware = log.IpAddressSoftware,
                                LogText = log.LogText,
                                Software = log.Software,
                                UserLogin = log.UserLogin,
                                Type = log.Type.ToStringEx()
                            });
                        }
                    }

                    if (result.Value != null && result.Value.StateHistory != null && result.Value.StateHistory.Length > 0)
                    {
                        foreach (var history in result.Value.StateHistory)
                        {
                            response.Body.AutomaticRenewalDetailStateHistory.Add(new AutomaticRenewalDetailStateHistory()
                            {
                                ClientIpAddress = history.ClientIpAddress,
                                UserLogin = history.UserLogin,
                                CurrentState = history.CurrentState,
                                CurrentStateToDate = history.CurrentStateToDate,
                                DeviceID = history.DeviceId,
                                DeviceType = history.DeviceType,
                                IDServizioAddebitoAutomatico = history.IdServizioAddebitoAutomatico,
                                InsertDate = history.InsertDate,
                                LastState = history.LastState,
                                LastStateFromDate = history.LastStateFromDate
                            });
                        }
                    }
                }

                response.Success = true;
            }
            catch (Exception e)
            {
                response = new ApiResponse<AutomaticRenewalDetails>(MessageCodesOffice365.ERR_GET_OFFICE365_AUTORENEW_INFO_DETAILS)
                {
                    ExceptionMessage = e.ToString()
                };
            }

            return response;
        }

        public ApiResponse<bool> GetDomainAvailability(string domainName)
        {
            var response = new ApiResponse<bool>() { Success = false };

            try
            {
                var deliveryInterface = new DELIVERY_ReadModelInterface(UserContext);
                var existDeliveryDomainName = deliveryInterface.ExistsOffice365DomainName(domainName);

                response.Body = !existDeliveryDomainName;
                response.Success = true;
            }
            catch (Exception e)
            {
                response = new ApiResponse<bool>(MessageCodesOffice365.ERR_GET_OFFICE365_DOMAIN_NAME_AVAILABILIY)
                {
                    ExceptionMessage = e.ToString()
                };
            }

            return response;
        }

        public ApiResponse<string> GetMSAuthorizationLinkByGuid(Guid guid)
        {
            var response = new ApiResponse<string>();
            response.Success = false;

            var delivery_ReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            try
            {
                Tuple<Office365AuthorizationLink, MessageCode> authorizationLinkWithError = CheckAndGetAuthorizationLinkByGuid(guid);
                Office365AuthorizationLink authorizationLink = authorizationLinkWithError.Item1;
                MessageCode error = authorizationLinkWithError.Item2;

                if (error != null)
                {
                    response.SetMessageCode(error);
                    throw new Exception($"{authorizationLinkWithError.Item2.Message}. Guid:{guid}");
                }
                var serviceData = delivery_ReadModelInterface.GetOffice365ServiceByServiceID(authorizationLink.ServiceID);

                if (serviceData.ServiceStatusID != (int)ServiceStatuses.InApproval && serviceData.ServiceStatusID != (int)ServiceStatuses.ActivatingError)
                {
                    response.Body = "https://customerarea.aruba.it/";
                    return response;
                }

                string authorizationlink = CreateMicrosoftAuthorizationLink(serviceData.PartnerCenterCustomerId, authorizationLink.AuthorizationLinksGuid);

                response.Success = true;
                response.Body = authorizationlink;

            }
            catch (Exception e)
            {
                if (response.ResultCode == null)
                {
                    response.SetMessageCode(MessageCodesOffice365.ERR_AUTHENTICATION365_GENERIC_KO);
                }
                response.ExceptionMessage = e.ToString();
            }
            return response;
        }

        public ApiResponse<string> GetMSAuthorizationLinkByServiceID(int serviceId)
        {
            var response = new ApiResponse<string>();
            response.Success = false;

            var delivery_ReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            try
            {
                var serviceData = delivery_ReadModelInterface.GetOffice365ServiceByServiceID(serviceId);

                if (serviceData.ServiceStatusID != (int)ServiceStatuses.InApproval)
                {
                    response.Body = "https://customerarea.aruba.it/";
                    return response;
                }

                Tuple<Office365AuthorizationLink, MessageCode> authorizationLinkWithError = CheckAndGetAuthorizationLinkByServiceId(serviceId);
                Office365AuthorizationLink authorizationLink = authorizationLinkWithError.Item1;
                MessageCode error = authorizationLinkWithError.Item2;

                if (error != null)
                {
                    response.SetMessageCode(error);
                    throw new Exception($"{authorizationLinkWithError.Item2.Message}. ServiceId:{serviceId}");
                }


                string authorizationlink = CreateMicrosoftAuthorizationLink(serviceData.PartnerCenterCustomerId, authorizationLink.AuthorizationLinksGuid);

                response.Success = true;
                response.Body = authorizationlink;

            }
            catch (Exception e)
            {
                response.ExceptionMessage = e.ToString();
            }
            return response;
        }

        public ApiResponse<string> GetCustomerAreaAuthorizationLinkByServiceID(int serviceId)
        {
            var response = new ApiResponse<string>();
            response.Success = false;
            Guid? guid = null;

            var delivery_ReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            try
            {
                var serviceData = delivery_ReadModelInterface.GetOffice365ServiceByServiceID(serviceId);
                if (serviceData.ServiceStatusID != (int)ServiceStatuses.InApproval)
                {
                    response.Body = "https://customerarea.aruba.it/";
                    return response;
                }

                Tuple<Office365AuthorizationLink, MessageCode> authorizationLinkWithError = CheckAndGetAuthorizationLinkByServiceId(serviceId);
                Office365AuthorizationLink authorizationLink = authorizationLinkWithError.Item1;
                MessageCode error = authorizationLinkWithError.Item2;

                if (error != null)
                {
                    guid = delivery_ReadModelInterface.CreateAuthorizationLinkByServiceID(serviceId);

                    response.SetMessageCode(error);
                    throw new Exception($"{authorizationLinkWithError.Item2.Message}. ServiceId:{serviceId}");
                }
                else
                {
                    guid = authorizationLink.AuthorizationLinksGuid;
                }

                string oneAreaBase = ConfigurationManager.AppSettings["365OneAreaBase"];

                response.Success = true;
                response.Body = $"{oneAreaBase}?guid={guid}";

            }
            catch (Exception e)
            {
                response.ExceptionMessage = e.ToString();
            }
            return response;
        }

        [HttpPost]
        public ApiResponse<bool> SaveAndCreateClientRefreshToken(SaveRefreshTokenClientRequest request)
        {
            var response = new ApiResponse<bool>();
            response.ResultCode = null;
            response.Success = false;

            var delivery_ReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            var delivery_ModelInterface = new DELIVERY_ModelInterface(UserContext);
            var tecno = new TECHNO_SERV_ReadModelInterface(null);
            try
            {
                Tuple<Office365AuthorizationLink, MessageCode> authorizationLinkWithError = CheckAndGetAuthorizationLinkByGuid(request.guid, true);
                Office365AuthorizationLink authorizationLink = authorizationLinkWithError.Item1;
                MessageCode error = authorizationLinkWithError.Item2;

                if (error != null)
                {
                    response.SetMessageCode(error);
                    throw new Exception($"{authorizationLinkWithError.Item2.Message}. Guid:{request.guid}");
                }
                var serviceData = delivery_ReadModelInterface.GetOffice365ServiceByServiceID(authorizationLink.ServiceID);

                if (serviceData == null || serviceData.LoginID == null)
                {
                    response.SetMessageCode(MessageCodesOffice365.ERR_AUTHENTICATION365_SERVICE_NOT_FOUND_KO);
                    throw new Exception($"{MessageCodesOffice365.ERR_AUTHENTICATION365_SERVICE_NOT_FOUND_KO.Message}. Guid:{request.guid}");
                }

                if (serviceData.ServiceStatusID != (int)ServiceStatuses.InApproval)
                {
                    response.SetMessageCode(MessageCodesOffice365.ERR_AUTHENTICATION365_NOT_IN_APPROVAL_KO);
                    return response;
                }

                Office365InternalCerberoTenantsResult office365InternalCerberoTenantResult = delivery_ReadModelInterface.GetOffice365InternalCerberoTenant(serviceData.PartnerCenterCustomerId);

                if (office365InternalCerberoTenantResult == null)
                {
                    response.SetMessageCode(MessageCodesOffice365.ERR_AUTHENTICATION365_CANNOT_FOUND_CERBERO_PASSWORD_KO);
                    throw new Exception($"{MessageCodesOffice365.ERR_AUTHENTICATION365_CANNOT_FOUND_CERBERO_PASSWORD_KO.Message}. ServiceId:{CerberoServiceType.Office365} LoginId/Id:{(int)serviceData.LoginID}, Code:{request.code} Guid:{request.guid}");
                }

                OfficeTokenResponse tokenResponse = GetRefreshAccessTokenAsync(serviceData.PartnerCenterCustomerId, request.code);
                var tid = ExtractTidFromJwtToken(tokenResponse.AccessToken);
                if (!serviceData.PartnerCenterCustomerId.Equals(tid))
                {
                    response.SetMessageCode(MessageCodesOffice365.ERR_AUTHENTICATION365_TENANT_NOT_THE_SAME_KO);
                    throw new Exception($"{MessageCodesOffice365.ERR_AUTHENTICATION365_TENANT_NOT_THE_SAME_KO.Message} Guid:{request.guid}, TenantIdAccess:{tid}, TenantIdCustomer:{serviceData.PartnerCenterCustomerId}");
                }

                int maxLength = 250;

                var refreshTokenArray = Enumerable.Range(0, (tokenResponse.RefreshToken.Length + maxLength - 1) / maxLength)
                                       .Select(i => tokenResponse.RefreshToken.Substring(i * maxLength, Math.Min(maxLength, tokenResponse.RefreshToken.Length - i * maxLength)))
                                       .ToArray();

                bool isCreated = tecno.UpdatePasswordOnCerbero(CerberoServiceType.Office365, office365InternalCerberoTenantResult.InternalCerberoTenantID, refreshTokenArray);
                if (isCreated == false)
                {
                    response.SetMessageCode(MessageCodesOffice365.ERR_AUTHENTICATION365_CANNOT_CREATE_CERBERO_PASSWORD_KO);
                    throw new Exception($"{MessageCodesOffice365.ERR_AUTHENTICATION365_CANNOT_CREATE_CERBERO_PASSWORD_KO.Message}. ServiceId:{CerberoServiceType.Office365} LoginId/Id:{(int)serviceData.LoginID}, Refreshtoken/Password:{tokenResponse.RefreshToken}, Code:{request.code} Guid:{request.guid}");
                }
                delivery_ReadModelInterface.SetOffice365AuthorizationLinksAsUsedByGuid(request.guid);
                delivery_ModelInterface.ChangeOffice365Status(serviceData.ServiceID, (int)ServiceStatuses.Activating, null, null, null, null, null, null, null, null);
               // delivery_ModelInterface.ResetServiceOrderToProcess(serviceData.ServiceID, (int)serviceData.OrderID);
                delivery_ModelInterface.InsertServiceNote(serviceData.ServiceID, "Servizio in activating dopo approvazione", "");
                response.Body = true;
                response.Success = true;
            }
            catch (Exception e)
            {
                if (response.ResultCode == null)
                {
                    response.SetMessageCode(MessageCodesOffice365.ERR_AUTHENTICATION365_GENERIC_KO);
                }
                response.ExceptionMessage = $"Error Message: {e.Message}    \n\nFirst InnerException:{e.InnerException?.Message}    \n\n in Stacktrace: {e.StackTrace}";
            }
            return response;
        }


        #region Private
        private static AutomaticRenewalTicket MapTicket(ServiceReferences.AddebitiService.ServizioAddebitoAutomatico serviceCardCba)
        {
            AutomaticRenewalTicket result = null;
            if (serviceCardCba.Ticket != null)
            {
                result = new AutomaticRenewalTicket()
                {
                    AttemptsToAutoRenew = serviceCardCba.Ticket.AttemptsToAutoRenew,
                    CreationDate = serviceCardCba.Ticket.CreationDate,
                    EditDate = serviceCardCba.Ticket.EditDate,
                    IDServizioAddebitoAutomatico = serviceCardCba.Ticket.IDServizioAddebitoAutomatico,
                    IDServizioAddebitoAutomaticoTicket = serviceCardCba.Ticket.IDServizioAddebitoAutomaticoTicket,
                    LastRenewedDate = serviceCardCba.Ticket.LastRenewedDate,
                    MailToSendPayKO = serviceCardCba.Ticket.MailToSendPayKO,
                    MailToSendPayOK = serviceCardCba.Ticket.MailToSendPayOK,
                    NextDateToRenewRetry = serviceCardCba.Ticket.NextDateToRenewRetry,
                    PaidSuccess = serviceCardCba.Ticket.PaidSuccess,
                    RenewOrderAndPayQueueMessage = serviceCardCba.Ticket.RenewOrderAndPayQueueMessage,
                    RenewOrderAndPayQueueStatus = serviceCardCba.Ticket.RenewOrderAndPayQueueStatus,
                    SetAutoPayCBAMessage = serviceCardCba.Ticket.SetAutoPayCBAMessage,
                    TicketStatus = serviceCardCba.Ticket.TicketStatus.ToString()
                };
            }

            return result;
        }

        private string CreateMicrosoftAuthorizationLink(string partnerCenterCustomerId, Guid guid)
        {

            string clientId = ConfigurationManager.AppSettings["PartnerCenterNativeAppId"];
            string authorizationlinkTemplate = ConfigurationManager.AppSettings["365AuthorizationlinkTemplate"];
            string scopes = ConfigurationManager.AppSettings["365AuthorizationScopes"];
            string redirectUri = ConfigurationManager.AppSettings["365AuthorizationRedirectUri"];
            /*
             https://login.microsoftonline.com/{tenant}/oauth2/v2.0/authorize?
                client_id={clientId}
                &response_type=code
                &redirect_uri={redirectUri}
                &response_mode=query
                &scope={scopes}
                &state=12345
             */
            string authorizationlink = TemplateExpression(authorizationlinkTemplate,
            new Dictionary<string, string>
            {
                    { "tenant", partnerCenterCustomerId },
                    { "clientId", clientId },
                    { "redirectUri", redirectUri },
                    { "scopes", scopes },
                    { "state", guid.ToString() }
                });

            return authorizationlink;
        }
        private static OfficeTokenResponse GetRefreshAccessTokenAsync(string tenant, string code)
        {
            HttpClient client = new HttpClient();
            HttpResponseMessage response;
            var tokenUrl = $"https://login.microsoftonline.com/{tenant}/oauth2/v2.0/token";

            string clientId = ConfigurationManager.AppSettings["PartnerCenterNativeAppId"];
            string clientSecret = ConfigurationManager.AppSettings["PartnerCenterNativeAppSecret"];
            string authorizationlinkTemplate = ConfigurationManager.AppSettings["365AuthorizationlinkTemplate"];
            string scopes = ConfigurationManager.AppSettings["365AuthorizationScopes"];
            string redirectUri = ConfigurationManager.AppSettings["365AuthorizationRedirectUri"];

            var content = new FormUrlEncodedContent(new[]
            {
                new KeyValuePair<string, string>("client_id", clientId),
                new KeyValuePair<string, string>("scope", scopes),
                new KeyValuePair<string, string>("code", code),
                new KeyValuePair<string, string>("redirect_uri", redirectUri),
                new KeyValuePair<string, string>("grant_type", "authorization_code"),
                new KeyValuePair<string, string>("client_secret", clientSecret),
            });
            try
            {
                response = client.PostAsync(tokenUrl, content).GetAwaiter().GetResult();
            }
            catch (OperationCanceledException oce)
            {
                throw new Exception($"ERROR OperationCanceledException in Post for get refresh token in tenant {tenant}, Message: {oce.Message}\n\n   InnerException:{oce.InnerException}\n\n   StackTrace:{oce.StackTrace}");
            }
            catch (Exception exc)
            {
                throw new Exception($"ERROR Exception in Post for get refresh token in tenant {tenant}, Message: {exc.Message}\n\n   InnerException:{exc.InnerException}\n\n   StackTrace:{exc.StackTrace}");
            }

            string jsonResponse = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();

            if (response.IsSuccessStatusCode)
            {
                return JsonConvert.DeserializeObject<OfficeTokenResponse>(jsonResponse);
            }
            else
            {
                throw new Exception($"MS365 call failed: {jsonResponse}"); //TODO REPLACE GENERIC ERROR
            }
        }

        private string TemplateExpression(string expr, IDictionary<string, string> formatArgs)
        {
            Regex formatLikeRegex = new Regex(@"((?<=(?<!\{))(\{))([^{}]*)(\})", RegexOptions.Compiled);
            MatchEvaluator eval = delegate (Match m)
            {
                var key = m.Value.Replace("{", "").Replace("}", "");
                string value;
                return formatArgs.TryGetValue(key, out value) ? value : m.Value;
            };
            var result = formatLikeRegex.Replace(expr, eval).Replace("{{", "{").Replace("}}", "}");

            return result;
        }

        private Tuple<Office365AuthorizationLink, MessageCode> CheckAndGetAuthorizationLinkByGuid(Guid guid, bool skipIsUsed = false)
        {
            try
            {
                DELIVERY_ReadModelInterface delivery = new DELIVERY_ReadModelInterface(UserContext);

                Office365AuthorizationLink authorizationLink = delivery.GetOffice365AuthorizationLinksByGuid(guid);

                return CheckAuthorizationLink(authorizationLink, skipIsUsed);
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        private Tuple<Office365AuthorizationLink, MessageCode> CheckAndGetAuthorizationLinkByServiceId(int serviceId, bool skipIsUsed = false)
        {
            try
            {
                DELIVERY_ReadModelInterface delivery = new DELIVERY_ReadModelInterface(UserContext);

                Office365AuthorizationLink authorizationLink = delivery.GetLastOffice365AuthorizationLinksByServiceId(serviceId);

                return CheckAuthorizationLink(authorizationLink, skipIsUsed);
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        private Tuple<Office365AuthorizationLink, MessageCode> CheckAuthorizationLink(Office365AuthorizationLink authorizationLink, bool skipIsUsed)
        {
            if (authorizationLink == null)
            {
                return new Tuple<Office365AuthorizationLink, MessageCode>(null, MessageCodesOffice365.ERR_AUTHENTICATION365_GUID_NOT_FOUND_KO);
            }

            if (authorizationLink.IsValid == false && !skipIsUsed)
            {
                return new Tuple<Office365AuthorizationLink, MessageCode>(authorizationLink, MessageCodesOffice365.ERR_AUTHENTICATION365_LINK_NOT_VALID_KO);
            }

            if (authorizationLink.IsUsed == true)
            {
                return new Tuple<Office365AuthorizationLink, MessageCode>(authorizationLink, MessageCodesOffice365.ERR_AUTHENTICATION365_LINK_USED_KO);
            }


            if (DateTime.Now.Date >= authorizationLink.ExpirationDate.Date)
            {
                return new Tuple<Office365AuthorizationLink, MessageCode>(authorizationLink, MessageCodesOffice365.ERR_AUTHENTICATION365_LINK_EXPIRED_KO);
            }

            return new Tuple<Office365AuthorizationLink, MessageCode>(authorizationLink, null);
        }
        public static string ExtractTidFromJwtToken(string jwtToken)
        {
            // Split the JWT token to get the payload part
            string payload = jwtToken.Split('.')[1];

            // Replace characters according to base64url specifications
            string output = payload.Replace('-', '+').Replace('_', '/');

            // Add padding if necessary to make the base64 string length a multiple of 4
            switch (output.Length % 4)
            {
                case 0: break; // No padding needed
                case 2: output += "=="; break; // Two padding characters needed
                case 3: output += "="; break; // One padding character needed
                default: throw new Exception("Invalid base64url accessToken");
            }

            // Convert the base64url string to bytes and then to a UTF-8 string
            byte[] converted = Convert.FromBase64String(output);
            string decodedPayload = Encoding.UTF8.GetString(converted);

            // Parse the JSON payload
            var jwtPayload = JObject.Parse(decodedPayload);

            // Extract the 'tid' value
            string tid = jwtPayload["tid"]?.ToString();

            // If 'tid' is not found, throw an exception
            if (tid == null)
            {
                throw new Exception("tid not found in the JWT token payload.");
            }

            return tid;
        }
        #endregion
    }
}