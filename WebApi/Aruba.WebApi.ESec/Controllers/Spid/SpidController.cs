using Aruba.Business.DTO;
using Aruba.Business.DTO.ESecurity;
using Aruba.Business.Entities.Mapping.Esecurity.Spid;
using Aruba.Business.Entities.Mapping.Esecurity.Spid.Interface;
using Aruba.Business.ReadModel;
using Aruba.Business.ReadModel.SSO;
using Aruba.Interfaces.Esecurity;
using Aruba.Interfaces.Esecurity.Interfaces;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences;
using Aruba.ServiceReferences.AreaClientiArubapec;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;

namespace Aruba.WebApi.ESecurity.Controllers.Spid
{
    public class SpidController : ApiControllerBase
    {
        private readonly IProviderMapper _providerMapper;
        private readonly IBusinessMapper _businessMapper;

        private ISpidBusinessLayer _spidBusinessLayer;

        private readonly string exentricaApiDomain = ConfigurationManager.AppSettings["Spid.ExentricaApiDomain"] ?? "";
        private readonly string exentricaApiUserName = ConfigurationManager.AppSettings["Spid.ExentricaApiUserName"] ?? "";
        private readonly string exentricaApiPassword = ConfigurationManager.AppSettings["Spid.ExentricaApiPassword"] ?? "";
        private readonly string conventionCodeImportBE = ConfigurationManager.AppSettings["Spid.Import.ConventionCodeImportBE"] ?? "";
        private readonly string conventionCodeRenewImportBE = ConfigurationManager.AppSettings["Spid.Import.ConventionCodeRenewImportBE"] ?? "";
        private readonly string daysBeforeExpire = ConfigurationManager.AppSettings["Spid.Renew.DaysBeforeExpire"] ?? "";
        private readonly string spidAdminBuildTokenLink = ConfigurationManager.AppSettings["SpidAdminBuildTokenLink"] ?? "";
        private readonly string spidAdminPanelLinkWithToken = ConfigurationManager.AppSettings["SpidAdminPanelLinkWithToken"] ?? "";
        private readonly SpidBusinessConfiguration _spidBlconfig;

        public SpidController()
        {
            _providerMapper = new ProviderMapper();
            _businessMapper = new BusinessMapper();

            int spidRenewDaysLimit;
            if (!int.TryParse(daysBeforeExpire, out spidRenewDaysLimit))
                throw new NullReferenceException("Missing Config key \"Spid.Renew.DaysBeforeExpire\" ");

            if (string.IsNullOrWhiteSpace(conventionCodeImportBE))
                throw new NullReferenceException("Missing Config key \"Spid.Import.ConventionCodeImportBE\" ");

            if (string.IsNullOrWhiteSpace(conventionCodeRenewImportBE))
                throw new NullReferenceException("Missing Config key \"Spid.Import.ConventionCodeRenewImportBE\" ");

            if (string.IsNullOrWhiteSpace(exentricaApiDomain))
                throw new NullReferenceException("Missing Config key \"Spid.ExentricaApiDomain\" ");

            if (string.IsNullOrWhiteSpace(exentricaApiUserName))
                throw new NullReferenceException("Missing Config key \"Spid.ExentricaApiUserName\" ");

            if (string.IsNullOrWhiteSpace(exentricaApiPassword))
                throw new NullReferenceException("Missing Config key \"Spid.ExentricaApiPassword\" ");

            if (string.IsNullOrWhiteSpace(spidAdminBuildTokenLink))
                throw new NullReferenceException("Missing Config key \"SpidAdminBuildTokenLink\" ");

            if (string.IsNullOrWhiteSpace(spidAdminPanelLinkWithToken))
                throw new NullReferenceException("Missing Config key \"SpidAdminPanelLinkWithToken\" ");

            _spidBlconfig = new SpidBusinessConfiguration(conventionCodeImportBE, conventionCodeRenewImportBE, spidRenewDaysLimit);
        }

        private void SetContext()
        {
            _spidBusinessLayer = new SPIDBL(_providerMapper, _businessMapper, UserContext, _spidBlconfig);
        }

        public ApiResponse<GetCgnCounterListResult> GetCgnCounterList(
            string region,
            string provinceAbbreviation,
            string postalCode,
            int pageNum = 1,
            int pageSize = 2500)
        {
            var response = new ApiResponse<GetCgnCounterListResult>() { Success = false, Body = null };

            var areaClientiArubapecService = new ServiceManager().GetAreaClientiArubapecService();

            var cdrlManagerWSClient = areaClientiArubapecService.cdrlManagerWSClient;

            int idCdrl;
            if (!int.TryParse(ConfigurationManager.AppSettings["AreaClientiArubapecService_idCdrl"], out idCdrl))
                throw new Exception(string.Format("Not valid idCdrl code in config file"));

            const int wsPagesize = 2500;
            const int wsPageNum = 1;

            string capToSend = postalCode, capToCheck = postalCode;

            if (postalCode != null && postalCode.ToUpper().Contains('X'))
            {
                capToSend = null;
                capToCheck = postalCode.ToUpper().RemoveCharInString("X");
            }

            try
            {
                var res = cdrlManagerWSClient.ElencoSportelliWeb(
                    areaClientiArubapecService.AuthHeader
                    , new ElencoSportelliWebRequest
                    {
                        idCdrl = idCdrl,
                        regione = ConvertRegionCode(region),
                        siglaProvincia = provinceAbbreviation == null ? provinceAbbreviation : provinceAbbreviation.Trim(),
                        cap = capToSend,
                        pageNum = wsPageNum,
                        pageSize = wsPagesize,
                        pageSizeSpecified = true,
                    }
                );

                if (res.@out.errorNum != "0")
                    throw new Exception(string.Format("Service has returned error code {0}: {1}", res.@out.errorNum, res.@out.errorDesc));

                if (res.datiSportello != null)
                {

                    // Get active element
                    var listDs = res.datiSportello.Where(dS => dS.attivoPiattaformaSpid.Equals(DatiSportelloAttivoPiattaformaSpid.S));

                    // filter for cap if use a generic
                    if (!string.IsNullOrWhiteSpace(capToCheck))
                        listDs = listDs.Where(dS => dS.cap.StartsWith(capToCheck));

                    int founded = listDs.Count();

                    // Take only requested elements 
                    var datiSportelli =
                      listDs.Skip(pageSize * (pageNum - 1))
                            .Take(pageSize)
                            .Select(x => new Aruba.Business.ReadModel.DatiSportello
                            {
                                IdCdrl = x.idCdrl,
                                IdSportello = x.idSportello,
                                Nome = x.nome,
                                Regione = x.regione,
                                Provincia = x.provincia,
                                Cap = x.cap,
                                Comune = x.comune,
                                Indirizzo = x.indirizzo,
                                Telefono1 = x.telefono1,
                                Telefono2 = x.telefono2
                            }).ToArray();

                    response.Body = new GetCgnCounterListResult
                    {
                        DatiSportello = datiSportelli,
                        ReturnValue = listDs.Count(),
                    };

                }
                response.Success = true;
            }
            catch (Exception e)
            {
                response = new ApiResponse<GetCgnCounterListResult>(MessageCodesPec.ERR_CUSTOMER_SPID_GET_CGN_LIST_FAILED)
                {
                    ExceptionMessage = e.ToString()
                };
            }

            return response;
        }

        private string ConvertRegionCode(string arg)
        {
            string[] oldValues = { " ", "-", "d'" };
            string newValue = "_";
            string retValue = arg.Trim().ToUpper();

            foreach (string oldValue in oldValues)
            {
                retValue = retValue.Replace(oldValue.ToUpper(), newValue);
            }

            //delete double "_"
            while (retValue != retValue.Replace(newValue + newValue, newValue))
            {
                retValue = retValue.Replace(newValue + newValue, newValue);
            }

            return retValue;
        }

        public ApiResponse<List<GetSpidStatusByOrderIdResult>> GetSpidStatusByOrderId(string orderId)
        {
            SetContext();

            var response = _spidBusinessLayer.GetServicesStatusByOrderIdOrMultiorder(orderId);
            if (response.Any())
            {
                return new ApiResponse<List<GetSpidStatusByOrderIdResult>>()
                {
                    Success = true,
                    Body = response
                };
            }

            return new ApiResponse<List<GetSpidStatusByOrderIdResult>>(MessageCodesESecurity.ERR_SPID_ORDER_NOT_FOUND.AddPar("Order not found for OrderId : " + orderId));

        }

        /// <summary>
        /// Recupera il dettaglio della credenziale richiesta
        /// </summary>
        /// <param name="serviceId"></param>
        /// <returns></returns>
        public ApiResponse<GetSpidIdentityServiceResult> GetSpidServiceDetails(int serviceId) // dovrebbe essere chiamata solo da onecart e soltanto referenziata in intranet spid
        {
            SetContext();

            if (!UserContext.IDAnagraficaTechnorail.HasValue)
                return new ApiResponse<GetSpidIdentityServiceResult>(MessageCodesESecurity.ERR_SPID_GENERIC_ERROR.AddPar("Missing context.IDAnagraficaTechnorail"));

            // update from provider
            try
            {
                UpdateSpidFromProvider(UserContext.IDAnagraficaTechnorail.Value);
            }
            catch (Exception ex)
            {
                return new ApiResponse<GetSpidIdentityServiceResult>(MessageCodesESecurity.ERR_SPID_GENERIC_ERROR.AddPar(ex.Message + " StackTrace: " + ex.StackTrace));
            }

            GetSpidIdentityServiceResult result = null;

            try
            {

                result = _spidBusinessLayer.GetSpidServiceDetails(UserContext.IDAnagraficaTechnorail.Value, serviceId);

            }
            catch (Exception e)
            {
                return new ApiResponse<GetSpidIdentityServiceResult>(MessageCodesPec.ERR_CUSTOMER_SPID_GET_SERVICE_DETAILS_FAILED.AddPar(e.Message + " StackTrace: " + e.StackTrace));
            }

            Business.DTO.ExternalServices.Exentrica.Spid fromProvider = null;

            try
            {
                // senza aidp non posso recuperare i dati da spidbe
                if (result != null)
                    fromProvider = GetDataFromSpidBE(result.ParentServiceID ?? result.ServiceID);
            }
            catch (Exception e)
            {
                return new ApiResponse<GetSpidIdentityServiceResult>(MessageCodesESecurity.ERR_SPID_GET_FROM_EXT_PROVIDER.AddPar(e.Message, e.StackTrace));
            }

            //Loading provisiong result data
            if (result != null && fromProvider != null)
            {
                if (result.OtpServices != null && fromProvider.OTPs != null)
                {
                    foreach (var otp in result.OtpServices)
                    {
                        var p = fromProvider.OTPs.FirstOrDefault(o => o.CredentialID.Equals(otp.CredentialID));
                        if (p != null)
                            otp.Serial = p.Serial;
                    }
                }

                if (result.L3Services != null && fromProvider.L3s != null)
                {
                    foreach (var l3 in result.L3Services)
                    {
                        var t = fromProvider.L3s.FirstOrDefault(o => o.CredentialID.Equals(l3.CredentialID));
                        if (t != null)
                            l3.SerialSmartCard = t.SerialSmartCard;
                    }
                }

                if (fromProvider.SpidIdentityRenewabilityData != null)
                {
                    result.SpidIdentityIsRenewable = fromProvider.SpidIdentityRenewabilityData.IsRenewable;
                }

            }

            return new ApiResponse<GetSpidIdentityServiceResult>() { Success = true, Body = result };
        }

        public ApiResponse<string> GetUserFromSPIDID(string spidIdentityId)
        {
            SetContext();
            GetSpidCustomerDataByIdentityIdResult result;
            try
            {
                //Getting userData from SpidIdentityID
                result = _spidBusinessLayer.GetSpidCustomerDataByIdentityId(spidIdentityId);

                if (result == null)
                    return new ApiResponse<string>(MessageCodesESecurity.ERR_SPID_GENERIC_ERROR.AddPar("User data not found for IdentityId : " + spidIdentityId));
            }
            catch (Exception ex)
            {
                return new ApiResponse<string>(MessageCodesESecurity.ERR_SPID_GENERIC_ERROR.AddPar("Error retrieving user info from SPID code: " + spidIdentityId))
                {
                    ExceptionMessage = string.Concat(ex.Message, "StackTrace: ", ex.StackTrace)
                };
            }

            return new ApiResponse<string> { Success = true, Body = result.Login };
        }

        public ApiResponse<string> GetTokenFromSpidID(string spidIdentityId, string ipAdress)
        {
            SetContext();

            //Getting userData from SpidIdentityID
            var spidUserData = _spidBusinessLayer.GetSpidCustomerDataByIdentityId(spidIdentityId);

            if (spidUserData == null)
                return new ApiResponse<string>(MessageCodesESecurity.ERR_SPID_GENERIC_ERROR.AddPar("SpidIdentityId not found for IdentityId : " + spidIdentityId));

            string cerToken;

            //Getting access token
            try
            {
                cerToken = GetCerberoUserTokenForLogin(spidUserData.Login, ipAdress);
            }
            catch (Exception ex)
            {
                return new ApiResponse<string>(MessageCodesESecurity.ERR_SPID_GENERIC_ERROR.AddPar(
                    string.Concat(
                        "Error creating cerbero Token for IdentityId : ", spidIdentityId, ex.Message, " StackTrace:", ex.StackTrace)))
                {
                    ExceptionMessage = string.Concat(ex.Message, ex.StackTrace),
                };
            }

            return new ApiResponse<string>
            {
                Success = true,
                Body = Newtonsoft.Json.JsonConvert.SerializeObject(new SsoAuthenticationInfo()
                {
                    CompanyCode = this.UserAuthSsoToken.CompanyCode,
                    Username = spidUserData.Login,
                    CustomerCode = spidUserData.CustomerID.ToString(),
                    UserToken = cerToken,
                    DisplayName = spidUserData.Login
                }),
            };
        }

        /// <summary>
        /// Mark specified Spid OTP services as Delivered
        /// </summary>
        /// <param name="request">A List of PostDeliveredSpidOtpServices object with properties:
        /// - ServiceID
        /// - DurationInMonth
        /// </param>
        /// <returns>Result report</returns>
        public ApiResponse<PostDeliveredSpidOtpServicesResponse> PostDeliveredSpidOtpServices(PostDeliveredSpidOtpServicesRequest request)
        {
            try
            {
                return ExecuteWorkflow<PostDeliveredSpidOtpServicesRequest, PostDeliveredSpidOtpServicesResponse>(request, new PostDeliveredSpidOtpServicesValidator(this));
            }
            catch (WorkflowOperationException wex)
            {
                return new ApiResponse<PostDeliveredSpidOtpServicesResponse>(wex.MessageCode)
                {
                    ExceptionMessage = wex.SystemException.ToStringEx(),
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<PostDeliveredSpidOtpServicesResponse>(MessageCodesESecurity.ERR_SPID_POST_DELIVERED_SPID_OTP_SERVICES_FAILED)
                {
                    ExceptionMessage = ex.Message + " StackTrace: " + ex.StackTrace
                };
            }

        }

        public ApiResponse<ChangeSPIDIdentificationTypeResponse> PostChangeSpidIdentificationType(int serviceID, int newIdentificationType)
        {
            try
            {
                //Execute workflow
                return ExecuteWorkflow<ChangeSPIDIdentificationTypeRequest, ChangeSPIDIdentificationTypeResponse>(new ChangeSPIDIdentificationTypeRequest()
                {
                    ListOfServiceID = new List<int>() { serviceID },
                    NewIdentificationTypeId = newIdentificationType
                });
            }
            catch (WorkflowOperationException wex)
            {
                return new ApiResponse<ChangeSPIDIdentificationTypeResponse>(wex.MessageCode)
                {
                    ExceptionMessage = wex.SystemException.ToStringEx(),
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<ChangeSPIDIdentificationTypeResponse>(MessageCodesESecurity.ERR_SPID_CHANGE_IDENTIFICATIONTYPE_ERROR)
                {
                    ExceptionMessage = ex.Message
                };
            }

        }

        public ApiResponse<string> PostImportSpidService(PostImportSpidServiceRequest importRequest)
        {
            if (importRequest == null)
                return new ApiResponse<string>(MessageCodesESecurity.ERR_SPID_IMPORTERROR.AddPar("ImportRequest is not valid or null."));

            SetContext();

            var response = new ApiResponse<string>()
            {
                Success = false,
                Body = null,
                ExceptionMessage = null,
                IsAsync = false,
                MessageId = null,
                ResultCode = null,
                ResultMessage = null,
                ResultMessageParameters = null,
                ValidationResultSummary = null,
                Version = "2"
            };

            try
            {

                if (string.IsNullOrWhiteSpace(importRequest.RequestClientIp))
                    importRequest.RequestClientIp = System.Web.HttpContext.Current.Request.UserHostAddress;

                //Execute workflow
                var wfResult = ExecuteWorkflow<WFPostImportSpidServiceRequest, WFImportSpidServicesResult>(new WFPostImportSpidServiceRequest()
                {
                    Contracts = importRequest.Contracts,
                    ConventionCode = importRequest.ConventionCode,
                    CustomerData = importRequest.CustomerData,
                    IdentityService = importRequest.IdentityService,
                    L3Services = importRequest.L3Services,
                    OptServices = importRequest.OptServices,
                    RequestClientIp = importRequest.RequestClientIp,
                    SendMailNewCustomerCredentials = importRequest.SendMailNewCustomerCredentials,
                    SendMailOrderConfirm = importRequest.SendMailOrderConfirm,
                    UseCustomTemplateForNotifications = importRequest.UseCustomTemplateForNotifications,
                });

                if (wfResult.Success && wfResult.Body != null)
                {
                    response.Success = wfResult.Body.Success;

                    if (wfResult.Body.Success)
                    {
                        response.Body = wfResult.Body.Result.ComposedKey; // CustomerID-ServiceID identity

                        if (wfResult.Body.Result.OnImportRetrying)
                        {
                            response.ResultMessage = MessageCodesESecurity.ERR_SPID_SERVICE_ALREADY_PRESENT_RETRY.Message;
                            response.ResultCode = MessageCodesESecurity.ERR_SPID_SERVICE_ALREADY_PRESENT_RETRY.Code;
                        }
                    }
                    else
                    {
                        response = new ApiResponse<string>(MessageCodesESecurity.ERR_SPID_IMPORTERROR.AddPar(wfResult.Body.Errors))
                        {
                            ResultCode = MessageCodesESecurity.ERR_SPID_IMPORTERROR.Code,
                            ExceptionMessage = wfResult.Body.Errors,
                            ResultMessage = wfResult.Body.Errors,
                        };
                    }
                }
                else
                {
                    response = new ApiResponse<string>(
                        MessageCodesESecurity.ERR_SPID_IMPORTERROR.AddPar(
                            string.IsNullOrWhiteSpace(wfResult.ExceptionMessage)
                            ? "WorkFlow WFImportSpidServices return null"
                            : wfResult.ExceptionMessage
                            ));
                }

            }
            catch (Exception ex)
            {
                response = new ApiResponse<string>(
                           MessageCodesESecurity.ERR_SPID_IMPORTERROR.AddPar(
                              ex.Message + " StackTrace : " + ex.StackTrace
                               ));
            }

            return response;
        }

        public ApiResponse<DeleteSpidServiceResponse> PostDeleteSpidServices(int serviceID)
        {
            try
            {
                //Execute workflow
                return ExecuteWorkflowEx<DeleteSpidServiceRequest, DeleteSpidServiceResponse>
                    (
                      new DeleteSpidServiceRequest()
                      {
                          ListOfServiceID = new List<int>() { serviceID }
                      },
                      "Aruba.Workflow.ESecurity",
                      "Aruba.Workflow.ESecurity.Spid.WFDeleteSpidService",
                      false,
                      new DeleteSpidServiceValidator(this)
                    );
            }
            catch (WorkflowOperationException wex)
            {
                return new ApiResponse<DeleteSpidServiceResponse>(wex.MessageCode)
                {
                    ExceptionMessage = wex.SystemException.ToStringEx()
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<DeleteSpidServiceResponse>(MessageCodesESecurity.ERR_SPID_DELETE_SERVICE_ERRORS)
                {
                    ExceptionMessage = string.Concat(ex.Message.ToStringEx(), " - StackTrace: ", ex.StackTrace)
                };
            }
        }

        public ApiResponse<int> GetTecnoArticleIDFromCommsysCode(string productCode)
        {
            SetContext();
            var response = new ApiResponse<int>();

            try
            {
                int? idArt = _spidBusinessLayer.GetTechnorailArticleIdByCommSysProductCode(productCode);
                if (idArt.HasValue)
                {
                    response.Success = true;
                    response.Body = idArt.Value;
                }
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.ExceptionMessage = ex.Message;
            }

            return response;
        }

        public ApiResponse<Business.DTO.ExternalServices.Exentrica.Spid> GetSpidProvisioningDetail(int serviceID)
        {
            SetContext();

            GetSpidServiceDetailResult serviceDetails;

            try
            {
                serviceDetails = _spidBusinessLayer.GetSpidServiceDetail(serviceID);
            }
            catch (Exception ex)
            {
                return new ApiResponse<Business.DTO.ExternalServices.Exentrica.Spid>(MessageCodesESecurity.ERR_SPID_GENERIC_ERROR.AddPar(ex.Message));
            }

            try
            {
                //Update SPID data on delivery database.
                UpdateSpidFromProvider(serviceDetails.CustomerID);
            }
            catch (Exception ex)
            {
                return new ApiResponse<Business.DTO.ExternalServices.Exentrica.Spid>(MessageCodesESecurity.ERR_SPID_GENERIC_ERROR.AddPar(ex.Message + " StackTrace: " + ex.StackTrace));
            }

            Business.DTO.ExternalServices.Exentrica.Spid updated = null;
            try
            {
                if (serviceDetails != null)
                    updated = GetDataFromSpidBE(serviceDetails.ParentServiceID ?? serviceDetails.ServiceID);

                return new ApiResponse<Business.DTO.ExternalServices.Exentrica.Spid>()
                {
                    Success = updated != null,
                    Body = updated
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<Business.DTO.ExternalServices.Exentrica.Spid>(
                    MessageCodesESecurity.ERR_SPID_GET_FROM_EXT_PROVIDER.AddPar(
                        ex.Message, ex.StackTrace
                        ));
            }


        }

        /// <summary>
        /// Check locking condition on Spid renew order.
        /// </summary>
        /// <param name="serviceID">ServiceID (parent or child to check)</param>
        /// <param name="articleID">Article to check if a renew order to be processed exist. If Null no check is done</param>
        public ApiResponse<RenewLockingCondition> GetRenewServicesCheck(int serviceID, int? articleID, bool updateFromProvider = true)
        {
            SetContext();

            GetSpidServiceDetailResult serviceDetails;

            try
            {
                serviceDetails = _spidBusinessLayer.GetSpidServiceDetail(serviceID);

                if (serviceDetails != null && updateFromProvider)
                    UpdateSpidFromProvider(serviceDetails.CustomerID);
            }
            catch (Exception wex)
            {
                return new ApiResponse<RenewLockingCondition>(MessageCodesESecurity.ERR_SPID_CHECK_RENEWCONDITIONS_ERROR.AddPar(serviceID.ToString(), wex.Message + " StackTrace: " + wex.StackTrace));
            }

            Business.DTO.ExternalServices.Exentrica.Spid spidUpdated = null;

            try
            {
                if (serviceDetails != null)
                    spidUpdated = GetDataFromSpidBE(serviceDetails.ParentServiceID ?? serviceDetails.ServiceID);
            }
            catch (Exception ex)
            {
                return new ApiResponse<RenewLockingCondition>(MessageCodesESecurity.ERR_SPID_GET_FROM_EXT_PROVIDER.AddPar(ex.Message, ex.StackTrace));
            }

            try
            {
                return new ApiResponse<RenewLockingCondition>()
                {
                    Success = true,
                    Body = _spidBusinessLayer.GetSpidRenewLockingConditions(serviceID, articleID, spidUpdated)
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<RenewLockingCondition>(MessageCodesESecurity.ERR_SPID_CHECK_RENEWCONDITIONS_ERROR.AddPar(serviceID.ToString(), ex.Message + " StackTrace: " + ex.StackTrace));
            }
        }

        public ApiResponse<List<ConventionData>> GetConventionData(string conventionCode, DateTime? validInDate)
        {
            SetContext();

            try
            {
                var convsData = _spidBusinessLayer.GetConventionData(conventionCode, validInDate);
                if (convsData == null)
                    throw new Exception("Error on retrieve Convention with Code: " + conventionCode);

                return new ApiResponse<List<ConventionData>>()
                {
                    Success = true,
                    Body = convsData.ToList()
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<List<ConventionData>>(MessageCodesESecurity.ERR_SPID_GETCONVENTION_ERROR.AddPar(ex.Message + " StackTrace: " + ex.StackTrace));
            }

        }

        public ApiResponse<List<RegionITA>> GetITRegions()
        {
            SetContext();
            List<RegionITA> regions;
            try
            {
                regions = _spidBusinessLayer.GetITRegions();
            }
            catch (Exception ex)
            {
                var errPar = new List<object>() { ex.Message };
                var code = MessageCodesESecurity.ERR_SPID_GENERIC_ERROR.AddPar(errPar.ToArray());
                return new ApiResponse<List<RegionITA>>(code) { Success = false };
            }

            return new ApiResponse<List<RegionITA>>() { Success = true, Body = regions };
        }

        public ApiResponse<List<ProvinceITA>> GetITProvinces(int? regionID, bool includeCancelled)
        {
            SetContext();
            List<ProvinceITA> provinces;
            try
            {
                provinces = _spidBusinessLayer.GetProvince(regionID, includeCancelled);
            }
            catch (Exception ex)
            {
                var errPar = new List<object>() { ex.Message };
                var code = MessageCodesESecurity.ERR_SPID_GENERIC_ERROR.AddPar(errPar.ToArray());

                return new ApiResponse<List<ProvinceITA>>(code) { Success = false };
            }

            return new ApiResponse<List<ProvinceITA>>() { Success = true, Body = provinces };
        }

        public ApiResponse<List<CityITA>> GetITCities(int? provinceID, bool includeCancelled)
        {
            SetContext();
            List<CityITA> cities;
            try
            {
                cities = _spidBusinessLayer.GetCity(provinceID, includeCancelled);
            }
            catch (Exception ex)
            {
                var errPar = new List<object>() { ex.Message };
                var code = MessageCodesESecurity.ERR_SPID_GENERIC_ERROR.AddPar(errPar.ToArray());

                return new ApiResponse<List<CityITA>>(code) { Success = false };
            }

            return new ApiResponse<List<CityITA>>() { Success = true, Body = cities };

        }

        /// <summary>
        /// Get List of Spid's orders that are ready to send
        /// </summary>
        /// <returns>List<SPIDOrderNotDelivered></returns>
        public ApiResponse<List<SPIDOrderNotDelivered>> GetSpidOrdersNotDelivered()
        {
            SetContext();

            var response = new ApiResponse<List<SPIDOrderNotDelivered>>();

            try
            {
                response.Body = _spidBusinessLayer.GetSpidOrderNotDelivered();
                response.Success = true;
                response.ResultCode = "0";
            }
            catch (Exception ex)
            {
                string err = ex.Message + " StackTrace: " + ex.StackTrace;
                response.Success = false;
                response.Body = null;
                response.ResultCode = "-1";
                response.ResultMessage = err;
                response.ExceptionMessage = err;
            }

            return response;
        }

        /// <summary>
        /// Get details List of Spid orders that ship has inserted before
        /// </summary>
        /// <returns>List<SPIDOrderNotDelivered></returns>
        public ApiResponse<List<SpidShipmentOrderDetails>> GetRequestedSpidShipmentDetails(SpidShipmentFilterPIRequest request)
        {
            SetContext();

            try
            {

                if (request == null)
                    throw new ArgumentNullException(nameof(request));

                var result = _spidBusinessLayer.GetRequestedSpidShipment(request);

                return new ApiResponse<List<SpidShipmentOrderDetails>>()
                {
                    Success = true,
                    ResultCode = "0",
                    Body = _spidBusinessLayer.GetRequestedSpidShipment(request)
                };

            }
            catch (Exception ex)
            {
                string err = ex.Message + " StackTrace: " + ex.StackTrace;
                return new ApiResponse<List<SpidShipmentOrderDetails>>(MessageCodesESecurity.ERR_SPID_GENERIC_ERROR.AddPar(err))
                {
                    ResultCode = "-1",
                    ResultMessage = err,
                    ExceptionMessage = err
                };
            }

        }


        /// <summary>
        /// Insert in Procedure_Interne the informations of delivery
        /// </summary>
        /// <param name="request">SpidSpedizionePIRequest</param>
        /// <returns>SpidSpedizionePIResponse</returns>
        public ApiResponse<SpidShipmentPIResponse> InsertSpidShipmentPI(SpidShipmentPIRequest request)
        {
            try
            {
                if (request == null)
                    throw new ArgumentNullException(nameof(request));

                return ExecuteWorkflow<SpidShipmentPIRequest, SpidShipmentPIResponse>(request, new InsertSpidShipmentPIValidator(this));

            }
            catch (Exception ex)
            {
                string err = ex.Message + " StackTrace: " + ex.StackTrace;
                return new ApiResponse<SpidShipmentPIResponse>(MessageCodesESecurity.ERR_SPID_INSERT_SHIPMENT_INFORMATIONS_FAILED.AddPar(err))
                {
                    ResultCode = "-1",
                    ResultMessage = err,
                    ExceptionMessage = err,
                };
            }
        }

        /// <summary>
        /// Insert in Procedure_Interne the informations of delivery
        /// </summary>
        /// <param name="request">SpidSpedizionePIRequest</param>
        /// <returns>SpidSpedizionePIResponse</returns>
        public ApiResponse<UpdateSpidShipmentOrderPIResponse> UpdateSpidShipmentPI(UpdateSpidShipmentOrderPIRequest request)
        {
            ApiResponse<UpdateSpidShipmentOrderPIResponse> resultWork;

            try
            {

                if (request == null)
                    throw new ArgumentNullException(nameof(request));

                resultWork = ExecuteWorkflow<UpdateSpidShipmentOrderPIRequest, UpdateSpidShipmentOrderPIResponse>(request, new UpdateSpidShipmentPIValidator(this));

                if (!resultWork.Success)
                    throw new Exception(resultWork.ExceptionMessage);

            }
            catch (Exception ex)
            {
                string err = ex.Message + " StackTrace: " + ex.StackTrace;
                resultWork = new ApiResponse<UpdateSpidShipmentOrderPIResponse>(MessageCodesESecurity.ERR_SPID_GENERIC_ERROR.AddPar(err))
                {
                    ResultCode = "-1",
                    ResultMessage = err,
                    ExceptionMessage = err
                };
            }

            return resultWork;
        }

        /// <summary>
        /// Get Spid AdminPanel Link with token
        /// </summary>
        /// <returns>ApiResponse<string></returns>
        public ApiResponse<string> GetSpidAdminPanelLink()
        {
            SetContext();
            try
            {
                return new ApiResponse<string>()
                {
                    Success = true,
                    ResultCode = "0",
                    Body = _spidBusinessLayer.GetSpidAdminPanelLink(spidAdminBuildTokenLink, spidAdminPanelLinkWithToken),
                };
            }
            catch (Exception ex)
            {
                string err = ex.Message + " StackTrace: " + ex.StackTrace;
                return new ApiResponse<string>(MessageCodesESecurity.ERR_SPID_GENERIC_ERROR.AddPar())
                {
                    ResultCode = "-1",
                    Body = string.Empty,
                    ResultMessage = err,
                    ExceptionMessage = err
                };

            }
        }

        public ApiResponse<SpidIdentityResponse> GetServiceStatus(int serviceID)
        {
            var response = new ApiResponse<SpidIdentityResponse>
            {
                Body = null,
                MessageId = null,
                ResultMessageParameters = null,
                ValidationResultSummary = null,
                Version = "0.4",
                ResultCode = "0",
                ExceptionMessage = string.Empty,
                ResultMessage = string.Empty,
            };

            SetContext();

            try
            {

                var patState = Business.DTO.Enums.SpidStatesForPAT.DA_ATTIVARE;

                // check input
                if (serviceID <= 0)
                    throw new Exception("Invalid ServiceID: " + serviceID);

                // Find service's details
                var serviceDetails = _spidBusinessLayer.GetSpidServiceDetail(serviceID);

                // if not exists, then return 404
                if (serviceDetails == null)
                {
                    response.Body = null;
                    response.ResultCode = "404";
                    response.Success = true;
                    response.ResultMessage = "Service not found with ServiceID: " + serviceID;
                    return response;
                }

                //update from SPID BE
                UpdateSpidFromProvider(serviceDetails.CustomerID);

                //get new data after update
                // usp get only order not cancelled
                var listServices = _spidBusinessLayer.GetSpidServiceFromCustomerId(serviceDetails.CustomerID);

                if (listServices == null || !listServices.Any())
                    throw new Exception("No SPID services found for CustomerID: " + serviceDetails.CustomerID);

                var spidServiceData = listServices.FirstOrDefault(o => o.ServiceID.Equals(serviceID));

                if (spidServiceData == null)
                    throw new Exception("ServiceID: " + serviceID + " not found for CustomerID: " + serviceDetails.CustomerID);

                bool activeOrder = spidServiceData.Orders != null // exists list
                                && spidServiceData.Orders.Any(); // exists orders

                // Get Spid Service from Provider
                var spidFromProvider = GetDataFromSpidBE(spidServiceData.ParentServiceId ?? spidServiceData.ServiceID);

                string aidp = string.Empty;
                // Get SPIDBE Description Label
                if (spidFromProvider != null)
                {
                    if (!spidServiceData.ParentServiceId.HasValue)
                        patState = _spidBusinessLayer.GetIdentityPATState(spidFromProvider.Identity.Status);
                    else if (spidServiceData.OTPExternalID.HasValue && spidFromProvider.OTPs != null && spidFromProvider.OTPs.Any())
                    {
                        var otp = spidFromProvider.OTPs.FirstOrDefault(o => o.CredentialID.Equals(spidServiceData.OTPExternalID));

                        if (otp != null)
                            patState = _spidBusinessLayer.GetCredentialPATState(otp.Status);
                    }
                    else if (spidServiceData.L3ExternalId.HasValue && spidFromProvider.L3s != null && spidFromProvider.L3s.Any())
                    {
                        var l3 = spidFromProvider.L3s.FirstOrDefault(l => l.CredentialID.Equals(spidServiceData.L3ExternalId));
                        if (l3 != null)
                            patState = _spidBusinessLayer.GetCredentialPATState(l3.Status);
                    }

                    aidp = spidFromProvider.Identity.AIDP;
                }
                // not exists on SPID BE,
                // all orders is canceled
                else if (!activeOrder)
                    patState = Business.DTO.Enums.SpidStatesForPAT.REVOCATA;
                //not provisioned, then check is to pay
                else
                {
                    var orderToPay = spidServiceData.Orders.Where(p => p.Costo.HasValue && p.Costo.Value > 0).Select(i => i.IdOrdine).ToList();
                    if (orderToPay != null && orderToPay.Any() && _spidBusinessLayer.ExistOrderNotPayed(orderToPay).ExistOrderNotPayed)
                        patState = Business.DTO.Enums.SpidStatesForPAT.ATTESA_PAGAMENTO;
                }

                // Get AIDP from service or search with ParentServiceId 
                if (string.IsNullOrWhiteSpace(aidp))
                {
                    aidp = !string.IsNullOrWhiteSpace(spidServiceData.SpidId) // if contains AIDP
                        || !spidServiceData.ParentServiceId.HasValue // or it's identity service
                         ? spidServiceData.SpidId
                         : _spidBusinessLayer.GetSpidIdentityIdFromServiceId(spidServiceData.ParentServiceId.Value);
                }

                response.Body = new SpidIdentityResponse()
                {
                    AIDP = aidp,
                    StatusID = (int)patState,
                    Status = patState.ToString().Replace("_", " ")
                };
                response.Success = true;
            }
            catch (Exception ex)
            {
                string errorMessage = ex.Message + " StackTrace: " + ex.StackTrace;
                var msgCode = MessageCodesESecurity.ERR_SPID_SERVICE_GET_DETAILS_FAILED.AddPar(serviceID.ToString(), errorMessage);
                response.SetMessageCode(msgCode);
                response.ExceptionMessage = msgCode.Message;
                response.ResultCode = "500";
                response.Body = null;
                response.Success = false;
            }

            return response;

        }

        public ApiResponse<IList<UpdateSpidDataResponse>> UpdateSpidData(IList<UpdateSpidDataRequest> request)
        {
            SetContext();

            if (request == null || !request.Any())
                return new ApiResponse<IList<UpdateSpidDataResponse>>(
                    MessageCodesESecurity.ERR_SPID_GENERIC_ERROR.AddPar("No data provided")
                    );

            var response = new ApiResponse<IList<UpdateSpidDataResponse>>
            {
                Body = new List<UpdateSpidDataResponse>(),
                IsAsync = false
            };

            foreach (var requestItem in request)
            {
                try
                {

                    var wfResponse = ExecuteWorkflowEx<UpdateSpidDataRequest, UpdateSpidDataResponse>(
                        requestItem,
                        "Aruba.Workflow.ESecurity",
                        "Aruba.Workflow.ESecurity.Spid.WFUpdateSpidServiceData",
                        false
                    );

                    if (wfResponse == null || wfResponse.Body == null)
                        response.Body.Add(new UpdateSpidDataResponse()
                        {
                            ResultCode = -1,
                            IdentityId = requestItem.IdentityId,
                            ResultMessage = string.Format("Error on update IdentityId: '{0}'", requestItem.IdentityId),
                        });
                    else
                        response.Body.Add(wfResponse.Body);
                }
                catch (Exception ex)
                {
                    response.Body.Add(new UpdateSpidDataResponse()
                    {
                        ResultCode = -1,
                        IdentityId = requestItem.IdentityId,
                        ResultMessage = string.Format("Error on update IdentityId: '{0}' - Error {0} - StackTrace: {1}", requestItem.IdentityId, ex.Message, ex.StackTrace),
                    });
                }
            }

            //Success
            response.Success = true;
            response.ResultCode = "200";

            return response;
        }

        private void UpdateSpidFromProvider(int customerId)
        {
            if (customerId <= 0)
                throw new Exception("customerId not valid");

            string errorFormat = "Error on Update SPID Service from Provider for CustomerId: {0} - Error : {1}";
            string errorMessage = string.Empty;

            //Update SPID data on delivery database.
            ApiResponse<WFUpdateSpidServiceFromProviderResponse> respWf =
                ExecuteWorkflowEx<WFUpdateSpidDataFromProviderRequest, WFUpdateSpidServiceFromProviderResponse>(
            new WFUpdateSpidDataFromProviderRequest() { IDAnagraficaTechnorail = customerId },
            "Aruba.Workflow.ESecurity",
            "Aruba.Workflow.ESecurity.Spid.WFUpdateSpidServiceFromProvider",
            false);

            if (respWf == null)
                errorMessage = "result operation is null";

            if (!respWf.Success)
                errorMessage = !string.IsNullOrWhiteSpace(respWf.ResultMessage) ? respWf.ResultMessage : respWf.ExceptionMessage;

            if (respWf.Body.Severity > Business.DTO.Enums.SeverityType.INFO)
                errorMessage = respWf.Body.Message;

            if (!string.IsNullOrWhiteSpace(errorMessage))
                throw new Exception(string.Format(errorFormat, customerId, errorMessage));
        }

        private Business.DTO.ExternalServices.Exentrica.Spid GetDataFromSpidBE(int serviceid)
        {

            string aidp = _spidBusinessLayer.GetSpidIdentityIdFromServiceId(serviceid);
            if (string.IsNullOrEmpty(aidp))
                return null;

            var identificationType = _spidBusinessLayer.GetSpidIdentificationTypeFromParentServiceID(serviceid);

            Business.DTO.ExternalServices.Exentrica.Spid spid = null;

            using (var provider = new ExentricaSpidProvider(
                _providerMapper,
                _businessMapper,
                exentricaApiDomain,
                exentricaApiUserName,
                exentricaApiPassword))
            {
                spid = provider.GetEntireSpidService(aidp, identificationType);
            }

            return spid;
        }

        public ApiResponse<Business.DTO.ESecurity.Response.SpidImportCheckResponse> GetConditionsImport(PostImportSpidServiceRequest request)
        {
            SetContext();

            // Prepare result
            var response = new ApiResponse<Business.DTO.ESecurity.Response.SpidImportCheckResponse>()
            {
                Success = true,
                IsAsync = false,
                Version = "1",
                ResultCode = "0",
                ExceptionMessage = string.Empty,
                ResultMessage = string.Empty,
                MessageId = null,
                ValidationResultSummary = null,
                ResultMessageParameters = null,
                Body = null,
            };

            try
            {
                response.Body = _spidBusinessLayer.GetConditionsImport(request);
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesESecurity.ERR_SPID_CHECK_IMPORT_ERROR.AddPar(
                    ex.Message + " StackTrace: " + ex.StackTrace
                    ));
                response.Success = false;
                response.ResultCode = MessageCodesESecurity.ERR_SPID_CHECK_IMPORT_ERROR.Code;
                response.ExceptionMessage = ex.StackTrace;
            }

            return response;
        }

        public ApiResponse<List<GetSpidInfoByFiscalCodeResult>> GetSpidInfoByFiscalCode(string fiscalCode)
        {

            SetContext();
            try
            {

                if (string.IsNullOrEmpty(fiscalCode) || !Utils.FiscalValidator.IsFormalFiscalCodeValid(fiscalCode, "IT"))
                    throw new ArgumentException("Il codice fiscale inserito non è valido");

                var result = new List<GetSpidInfoByFiscalCodeResult>();

                using (var provider = new ExentricaSpidProvider(_providerMapper,
                _businessMapper,
                exentricaApiDomain,
                exentricaApiUserName,
                exentricaApiPassword))
                {
                    ServiceReferences.ExentricaSignUpService.tipoStatoIdentitaEnum[] statusToSearch = { ServiceReferences.ExentricaSignUpService.tipoStatoIdentitaEnum.ATTIVA, ServiceReferences.ExentricaSignUpService.tipoStatoIdentitaEnum.SOSPESA };

                    ServiceReferences.ExentricaSignUpService.tipoIdentitaEnum[] identityToSearch = {
                        ServiceReferences.ExentricaSignUpService.tipoIdentitaEnum.PERSONA_FISICA,
                        ServiceReferences.ExentricaSignUpService.tipoIdentitaEnum.PERSONA_GIURIDICA,
                        ServiceReferences.ExentricaSignUpService.tipoIdentitaEnum.PERSONA_FISICA_PROFESSIONALE
                    };

                    var tempIdStatusMapper = new Dictionary<ServiceReferences.ExentricaSignUpService.tipoStatoIdentitaEnum, string>() {
                        { ServiceReferences.ExentricaSignUpService.tipoStatoIdentitaEnum.ATTIVA,"ATT" },
                        { ServiceReferences.ExentricaSignUpService.tipoStatoIdentitaEnum.SOSPESA,"SOS" }
                    };

                    var tempIdentityMapper = new Dictionary<ServiceReferences.ExentricaSignUpService.tipoIdentitaEnum, string>() {
                        { ServiceReferences.ExentricaSignUpService.tipoIdentitaEnum.PERSONA_FISICA,"personal" },
                        { ServiceReferences.ExentricaSignUpService.tipoIdentitaEnum.PERSONA_GIURIDICA,"business" },
                        { ServiceReferences.ExentricaSignUpService.tipoIdentitaEnum.PERSONA_FISICA_PROFESSIONALE,"professional" }
                    };

                    foreach (var identityType in identityToSearch)
                    {

                        var serviceInfo = provider.GetSpidServiceByFiscalCode(fiscalCode, identityType, statusToSearch);
                        if (serviceInfo.status != "OK")
                        {
                            throw new Exception(string.Format("GetSpidServiceByFiscalCode identity: {0} (AIDP signupclient) failed: {1} fiscal code: {2}", identityType.ToString(), serviceInfo.message, fiscalCode));
                        }

                        foreach (var status in statusToSearch)
                        {

                            var resultInfo = new GetSpidInfoByFiscalCodeResult();
                            var resultCredentialMinLevel = 3;

                            resultInfo.IdentityType = tempIdentityMapper[identityType];
                            resultInfo.FiscalCode = fiscalCode;
                            resultInfo.Status = tempIdStatusMapper[status];

                            resultInfo.Channels = new List<string>();
                            foreach (var utente in serviceInfo.listaUtenti.Where(x => x.tipiStatiIdentita.codiceEnum.Equals(status)))
                            {
                                resultInfo.idspid += utente.idSpid + ";";
                                resultInfo.IdentityIsActive = utente.tipiStatiIdentita.codiceEnumSpecified
                                                              && utente.tipiStatiIdentita.codiceEnum.Equals(ServiceReferences.ExentricaSignUpService.tipoStatoIdentitaEnum.ATTIVA);

                                if (!resultInfo.Channels.Contains(utente.sysDomains.code))
                                    resultInfo.Channels.Add(utente.sysDomains.code);


                                // credenziali
                                var resultCred = provider.GetIdentityCredentialsRaw(utente.idSpid);

                                if (resultCred.status == "OK" && resultCred.listaLivelli.Length > 0)
                                {

                                    var credEnum = resultCred.listaLivelli.SelectMany(x => x.listaCredenziali)
                                        .Where(x => x.tipoStatoCredenziale.codiceEnum.Equals(ServiceReferences.ExentricaSignUpService.tipoStatoCredenzialeEnum.ATTIVA))
                                        .ToList();

                                    if (credEnum.Any(x => x.tipoLivelloSpid.codice.Equals("SPID3", StringComparison.OrdinalIgnoreCase)))
                                        resultInfo.CredentialLevel = Math.Min(resultCredentialMinLevel, 3);
                                    else if (credEnum.Any(x => x.tipoLivelloSpid.codice.Equals("SPID2", StringComparison.OrdinalIgnoreCase)))
                                        resultInfo.CredentialLevel = Math.Min(resultCredentialMinLevel, 2);
                                    else
                                        resultInfo.CredentialLevel = Math.Min(resultCredentialMinLevel, 1);
                                }
                                else
                                {
                                    resultInfo.CredentialLevel = 0;
                                }
                            }

                            if (serviceInfo.listaUtenti.Where(x => x.tipiStatiIdentita.codiceEnum.Equals(status)).Any())
                            {
                                result.Add(resultInfo);
                            }
                        }
                    }
                }


                //var resultService = _spidBusinessLayer.GetSpidInfoByFiscalCode(fiscalCode);
                return new ApiResponse<List<GetSpidInfoByFiscalCodeResult>>()
                {
                    Body = result,
                    Success = true,
                    ResultMessage = result != null && result.Count == 0 ? "No result" : ""
                };
            }
            catch (ArgumentException aex)
            {
                return new ApiResponse<List<GetSpidInfoByFiscalCodeResult>>(MessageCodesESecurity.ERR_SPID_GET_INFO_BY_FISCAL_CODE_INVALID_FISCALCODE.AddPar(fiscalCode, aex.Message, aex.StackTrace));
            }
            catch (Exception ex)
            {
                return new ApiResponse<List<GetSpidInfoByFiscalCodeResult>>(MessageCodesESecurity.ERR_SPID_GET_INFO_BY_FISCAL_CODE.AddPar(fiscalCode, ex.Message, ex.StackTrace));
            }
        }

        public ApiResponse<Business.DTO.ESecurity.Result.PostConversionResult> PostConversionService(PostImportSpidServiceRequest request)
        {
            if (request == null)
                return new ApiResponse<Business.DTO.ESecurity.Result.PostConversionResult>(MessageCodesESecurity.ERR_SPID_IMPORTERROR.AddPar("Request is null."));

            SetContext();

            var response = new ApiResponse<Business.DTO.ESecurity.Result.PostConversionResult>()
            {
                Success = false,
                Body = null,
                ExceptionMessage = null,
                IsAsync = false,
                MessageId = null,
                ResultCode = null,
                ResultMessage = null,
                ResultMessageParameters = null,
                ValidationResultSummary = null,
                Version = "1"
            };

            try
            {

                if (string.IsNullOrWhiteSpace(request.RequestClientIp))
                    request.RequestClientIp = System.Web.HttpContext.Current.Request.UserHostAddress;

                //Execute workflow
                var wfResult = ExecuteWorkflowEx<WFPostImportSpidServiceRequest, WFConversionSpidServicesResult>(
                new WFPostImportSpidServiceRequest()
                {
                    Contracts = request.Contracts,
                    ConventionCode = request.ConventionCode,
                    CustomerData = request.CustomerData,
                    IdentityService = request.IdentityService,
                    L3Services = request.L3Services,
                    OptServices = request.OptServices,
                    RequestClientIp = request.RequestClientIp,
                    SendMailNewCustomerCredentials = request.SendMailNewCustomerCredentials,
                    SendMailOrderConfirm = request.SendMailOrderConfirm,
                    UseCustomTemplateForNotifications = request.UseCustomTemplateForNotifications,
                },
                "Aruba.Workflow.ESecurity",
                "Aruba.Workflow.ESecurity.Spid.WFConversionSpidServices",
                false);

                if (wfResult.Success && wfResult.Body != null)
                {
                    response.Success = wfResult.Body.Success;

                    if (wfResult.Body.Success)
                    {
                        if (wfResult.Body.Result.IsRetry)
                        {
                            response.ResultMessage = MessageCodesESecurity.ERR_SPID_SERVICE_ALREADY_PRESENT_RETRY.Message;
                            response.ResultCode = MessageCodesESecurity.ERR_SPID_SERVICE_ALREADY_PRESENT_RETRY.Code;
                        }

                        response.Success = true;

                        response.Body = new Business.DTO.ESecurity.Result.PostConversionResult()
                        {
                            OrderID = wfResult.Body.Result.OrderID,
                            ExternalID = wfResult.Body.Result.ComposedKey, // CustomerID-ServiceID identity
                            IsRetry = wfResult.Body.Result.IsRetry,
                            NewCustomerCreated = wfResult.Body.Result.NewCustomerCreated
                        };
                    }
                    else
                    {
                        response = new ApiResponse<Business.DTO.ESecurity.Result.PostConversionResult>(MessageCodesESecurity.ERR_SPID_CONVERSION.AddPar(wfResult.Body.Errors))
                        {
                            ResultCode = MessageCodesESecurity.ERR_SPID_CONVERSION.Code,
                            ExceptionMessage = wfResult.Body.Errors,
                            ResultMessage = wfResult.Body.Errors,
                        };
                    }
                }
                else
                {
                    response = new ApiResponse<Business.DTO.ESecurity.Result.PostConversionResult>(
                        MessageCodesESecurity.ERR_SPID_CONVERSION.AddPar(
                            string.IsNullOrWhiteSpace(wfResult.ExceptionMessage)
                            ? "WorkFlow WFConversionSpidServices return null"
                            : wfResult.ExceptionMessage
                            ));
                }

            }
            catch (Exception ex)
            {
                response = new ApiResponse<Business.DTO.ESecurity.Result.PostConversionResult>(
                           MessageCodesESecurity.ERR_SPID_CONVERSION.AddPar(
                              ex.Message + " StackTrace : " + ex.StackTrace
                               ));
            }

            return response;
        }

    }
}
