using System;
using System.Configuration;
using System.Linq;
using Aruba.Business.DTO.ESecurity;
using Aruba.Business.ReadModel;
using Aruba.Business.ReadModel.Enums;
using Aruba.Interfaces.ReadModel;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using System.Collections.Generic;
using System.Web.Http;
using Aruba.Business.ReadModel.DELIVERY.ESecurity;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Business.DTO.ESecurity.DocFly;
using Aruba.Interfaces.Model;

namespace Aruba.WebApi.ESecurity.Controllers.SubConservation
{
    public class SubConservationController : ApiControllerBase
    {
        public ApiResponse<GetSubConservationServiceResult> GetSubConservationServiceRenewDetails(string renewType)
        {
            var response = new ApiResponse<GetSubConservationServiceResult>() { Success = false };

            var apiRequest = Helper.GetApiRequest();
            if (apiRequest == null)
                return response;

            try
            {
                DELIVERY_ReadModelInterface deliveryReadOnly = new DELIVERY_ReadModelInterface(UserContext);
                var subConservationService = deliveryReadOnly.GetSubConservationServicesForCustomer(UserContext.IDAnagraficaTechnorail.Value).FirstOrDefault();

                if (subConservationService == null)
                {
                    response = new ApiResponse<GetSubConservationServiceResult>(MessageCodesPec.WAR_CUSTOMER_SUBCONSERVATION_NO_SERVICE_FOUND);
                }
                else
                {
                    var warningMessageCode = CheckRenewUpgradeActionWarning(subConservationService, renewType);
                    if (warningMessageCode != null)
                    {
                        subConservationService = null;
                        response = new ApiResponse<GetSubConservationServiceResult>(warningMessageCode);
                    }
                }

                response.Success = true;
                response.Body = subConservationService;
            }
            catch (Exception e)
            {
                response = new ApiResponse<GetSubConservationServiceResult>(MessageCodesPec.ERR_CUSTOMER_SUBCONSERVATION_GET_SERVICE_DETAILS_FAILED)
                {
                    ExceptionMessage = e.ToString()
                };
            }

            return response;
        }

        public ApiResponse<RenewInfoSubConservationResponse> GetRenewInfoFromSubConservationUsername(string username, string ipAddress)
        {
            var response = new ApiResponse<RenewInfoSubConservationResponse> { Success = false };

            DELIVERY_ReadModelInterface drm = new DELIVERY_ReadModelInterface(UserContext);
            var subConservationService = drm.GetSubConservationServiceFromUsername(username);

            if (subConservationService == null)
            {
                response = new ApiResponse<RenewInfoSubConservationResponse>(MessageCodesPec.ERR_CUSTOMER_SUBCONSERVATION_NO_SERVICE_FOUND);
                return response;
            }

            var renewInfoUpgrade = new RenewInfo()
            {
                ReferenceID = subConservationService.ServiceID,
                RenewType = "UPGRADE"
            };

            string renewInfoUpgradeEncrypted = null;
            string renewInfoUpgradeSerialized = Newtonsoft.Json.JsonConvert.SerializeObject(renewInfoUpgrade);

            if (CheckRenewUpgradeActionWarning(subConservationService, renewInfoUpgrade.RenewType) == null)
                renewInfoUpgradeEncrypted = DESCryptoExtensions.Encrypt(renewInfoUpgradeSerialized, ConfigurationManager.AppSettings["RenewInfoCryptKey"]);

            var renewInfoRenew = new RenewInfo()
            {
                ReferenceID = subConservationService.ServiceID,
                RenewType = "RENEW"
            };

            string renewInfoRenewEncrypted = null;
            string renewInfoRenewSerialized = Newtonsoft.Json.JsonConvert.SerializeObject(renewInfoRenew);

            if (CheckRenewUpgradeActionWarning(subConservationService, renewInfoRenew.RenewType) == null)
                renewInfoRenewEncrypted = DESCryptoExtensions.Encrypt(renewInfoRenewSerialized, ConfigurationManager.AppSettings["RenewInfoCryptKey"]);

            var renewInfoRenewUpgrade = new RenewInfo()
            {
                ReferenceID = subConservationService.ServiceID,
                RenewType = "RENEWUPGRADE"
            };

            string renewInfoRenewUpgradeEncrypted = null;
            string renewInfoRenewUpgradeSerialized = Newtonsoft.Json.JsonConvert.SerializeObject(renewInfoRenewUpgrade);

            if (CheckRenewUpgradeActionWarning(subConservationService, "RENEW") == null)
                renewInfoRenewUpgradeEncrypted = DESCryptoExtensions.Encrypt(renewInfoRenewUpgradeSerialized, ConfigurationManager.AppSettings["RenewInfoCryptKey"]);

            var infoResponse = new RenewInfoSubConservationResponse()
            {
                RenewInfoRenew = renewInfoRenewEncrypted,
                RenewInfoUpgrade = renewInfoUpgradeEncrypted,
                RenewInfoRenewUpgrade = renewInfoRenewUpgradeEncrypted
            };

            response.Body = infoResponse;
            response.Success = true;

            return response;
        }

        public ApiResponse<TokenSubConservationResponse> GetTokenFromSubConservationUsername(string username, string ipAddress)
        {
            var response = new ApiResponse<TokenSubConservationResponse> { Success = false };

            DELIVERY_ReadModelInterface drm = new DELIVERY_ReadModelInterface(UserContext);
            var subConservationService = drm.GetSubConservationServiceFromUsername(username);

            if (subConservationService == null)
            {
                response = new ApiResponse<TokenSubConservationResponse>(MessageCodesPec.ERR_CUSTOMER_SUBCONSERVATION_NO_SERVICE_FOUND);
                return response;
            }

            string cerberoToken;
            try
            {
                cerberoToken = GetCerberoUserTokenForLogin(subConservationService.Login, ipAddress);
            }
            catch (Exception e)
            {
                response = new ApiResponse<TokenSubConservationResponse>(MessageCodesAuthentication.ERR_AUTHENTICATION_LOGIN_KO)
                {
                    ExceptionMessage = e.ToString()
                };

                return response;
            }

            var authInfo = new
            {
                CompanyCode = UserAuthSsoToken.CompanyCode,
                Username = subConservationService.Login,
                DisplayName = subConservationService.Login,
                CustomerCode = subConservationService.CustomerID.ToString(),
                UserToken = cerberoToken
            };

            var serializedAuthInfo = Newtonsoft.Json.JsonConvert.SerializeObject(authInfo);

            var infoResponse = new TokenSubConservationResponse()
            {
                AuthenticationInfo = serializedAuthInfo,
            };

            response.Body = infoResponse;
            response.Success = true;

            return response;
        }

        public ApiResponse<GenericInfoSubConservationResponse> GetGenericInfoFromSubConservationUsername(string username, string ipAddress)
        {
            var response = new ApiResponse<GenericInfoSubConservationResponse> { Success = false };

            var drm = new DELIVERY_ReadModelInterface(UserContext);
            var trm = new TECHNO_PEC_ReadModelInterface(UserContext);

            var subConservationService = drm.GetSubConservationServiceFromUsername(username);
            if (subConservationService == null)
            {
                response = new ApiResponse<GenericInfoSubConservationResponse>(MessageCodesPec.ERR_CUSTOMER_SUBCONSERVATION_NO_SERVICE_FOUND);
                return response;
            }

            var customerSubConservationOrders = trm.GetSubConservationOrders(subConservationService.ServiceID);
            if (!customerSubConservationOrders.Any())
            {
                response = new ApiResponse<GenericInfoSubConservationResponse>(MessageCodesPec.ERR_CUSTOMER_SUBCONSERVATION_NO_SERVICE_FOUND);
                return response;
            }

            var lastOrder = customerSubConservationOrders.Where(x => x.FlagEvaso && x.IdPagamento.HasValue && (!x.Annullato.HasValue || (x.Annullato.HasValue && !x.Annullato.Value))).OrderByDescending(x => x.IdOrdine).Select(x => x.IdOrdine).FirstOrDefault();

            var infoResponse = new GenericInfoSubConservationResponse()
            {
                OrderId = lastOrder,
                AnagraficId = subConservationService.CustomerID
            };

            response.Body = infoResponse;
            response.Success = true;

            return response;
        }

        private MessageCode CheckRenewUpgradeActionWarning(GetSubConservationServiceResult subConservationService, string renewType)
        {
            if (subConservationService == null)
                return MessageCodesPec.WAR_CUSTOMER_SUBCONSERVATION_NO_SERVICE_FOUND;

            bool isAutoRenew = false;
            bool warning = false;
            switch (renewType.ToUpper())
            {
                case "RENEW":
                    if (!subConservationService.ServiceStatusID.Equals((int)ServiceStatuses.Active) && 
                        !subConservationService.ServiceStatusID.Equals((int)ServiceStatuses.Suspended) &&
                        !subConservationService.ServiceStatusID.Equals((int)ServiceStatuses.Importing))
                        warning = true;

                    TECHNO_SERV_ReadModelInterface technoServRead = new TECHNO_SERV_ReadModelInterface(UserContext);
                    var autoRenewService = technoServRead.GetServizioAddebitoAutomatico((int)ServiceType.ConservazioneSostitutiva, subConservationService.ServiceID);
                    isAutoRenew = autoRenewService != null && autoRenewService.Enabled;
                    break;
                case "UPGRADE":
                    if (!(subConservationService.ServiceStatusID.Equals((int)ServiceStatuses.Active) && subConservationService.ExpiresOnUtc.HasValue && DateTime.Now.Date <= subConservationService.ExpiresOnUtc.Value.Date))
                        warning = true;
                    break;
                default:
                    warning = true;
                    break;
            }

            if (warning)
                return MessageCodesPec.WAR_CUSTOMER_SUBCONSERVATION_RENEW_UPGRADE_INVALID_STATUS;

            TECHNO_PEC_ReadModelInterface technoPecRead = new TECHNO_PEC_ReadModelInterface(UserContext);
            var subConservationServiceOrders = technoPecRead.GetSubConservationOrders(subConservationService.ServiceID);

            if (subConservationServiceOrders.Any(o => !o.FlagEvaso && (o.Annullato == null || !o.Annullato.Value)))
            {
                if (isAutoRenew)
                    return MessageCodesPec.WAR_CUSTOMER_SUBCONSERVATION_RENEW_UPGRADE_ALREADY_PRESENT_AND_AUTORENEW_ENABLED;

                return MessageCodesPec.WAR_CUSTOMER_SUBCONSERVATION_RENEW_UPGRADE_ALREADY_PRESENT;
            }

            if (isAutoRenew)
                return MessageCodesPec.WAR_CUSTOMER_SUBCONSERVATION_RENEW_UPGRADE_AUTORENEW_ENABLED;

            return null;
        }


        public ApiResponse<List<string>> GetArubaLogin(string vatNumber)
        {
            var response = new ApiResponse<List<string>>() { Success = false };
            var apiRequest = Helper.GetApiRequest();
            if (apiRequest == null)
                return response;

            try
            {
                List<string> loginFind = new List<string>();
                TECHNO_PEC_ReadModelInterface techno_pec_model = new TECHNO_PEC_ReadModelInterface(UserContext);

                bool isActive , isActiveWithIT = false;
                int idAnagraficaWithIT = 0, idAnagrafica;
                string vatNumberWithIT = string.Empty;

                vatNumber = vatNumber.ToUpper().Trim();
                if (vatNumber.ToUpper().Contains("IT"))
                {
                    vatNumberWithIT = vatNumber;
                    vatNumber = vatNumber.Replace("IT", string.Empty);
                }
                else
                    vatNumberWithIT = string.Concat("IT", vatNumber);

                idAnagrafica = techno_pec_model.USP_Anagrafica_GeActivetAnagraficaByIVA(vatNumber, out isActive);
                idAnagraficaWithIT = techno_pec_model.USP_Anagrafica_GeActivetAnagraficaByIVA(vatNumberWithIT, out isActiveWithIT);

                if(isActive)
                    loginFind.AddRange(techno_pec_model.USP_Anagrafica_GetLoginByIdAnagrafica(idAnagrafica));
                else if(isActiveWithIT)
                    loginFind.AddRange(techno_pec_model.USP_Anagrafica_GetLoginByIdAnagrafica(idAnagraficaWithIT));

                response.Success = true;
                response.Body = loginFind;
            }
            catch (Exception e)
            {
                response = new ApiResponse<List<string>>(MessageCodesESecurity.ERR_CONSERVATION_SERVICE_GENERIC_ERROR)
                {
                    ExceptionMessage = e.ToString()
                };
            }
            return response;
        }

        public ApiResponse<GetConservationServicesDocFlyImportUserResult> GetConservationServicesDocFlyImportUser(string username)
        {
            var response = new ApiResponse<GetConservationServicesDocFlyImportUserResult>() { Success = false };

            var apiRequest = Helper.GetApiRequest();
            if (apiRequest == null)
                return response;

            try
            {
                DELIVERY_ReadModelInterface deliveryReadOnly = new DELIVERY_ReadModelInterface(UserContext);
                var conservationService = deliveryReadOnly.GetConservationServicesDocFlyImportUser(username);

                response.Success = true;
                response.Body = conservationService;
            }
            catch (Exception e)
            {
                response = new ApiResponse<GetConservationServicesDocFlyImportUserResult>(MessageCodesESecurity.ERR_CONSERVATION_SERVICE_IMPORT_USERNAME_NOT_FOUND)
                {
                    ExceptionMessage = e.ToString()
                };
            }

            return response;
        }

        [HttpPost]
        public ApiResponse<DocFlyLoginResponse> LoginDocFlyUser(DocFlyLoginRequest request)
        {

            var response = new ApiResponse<DocFlyLoginResponse>();
            var secureRequest = new SecureDocFlyLoginRequest() {Username = request.Username, Password = new SecureString(request.Password) };

            try
            {
                response = ExecuteWorkflow<SecureDocFlyLoginRequest, DocFlyLoginResponse>(secureRequest);
                response.Success = true;
            }
            catch (WorkflowOperationException woex)
            {
                response = new ApiResponse<DocFlyLoginResponse>(woex.MessageCode);
            }
            catch (Exception e)
            {
                //TODO Change error code
                response = new ApiResponse<DocFlyLoginResponse>(MessageCodesESecurity.ERR_CONSERVATION_SERVICE_GENERIC_ERROR)
                {
                    ExceptionMessage = e.Message
                };
            }

            return response;
        }

        [HttpPost]
        public ApiResponse<SaveDocFlyImportSubConservationServiceResponse> SaveDocFlyImportSubConservationService(SaveDocFlyImportSubConservationServiceRequest request)
        {

            var response = new ApiResponse<SaveDocFlyImportSubConservationServiceResponse>();

            try
            {
                response = ExecuteWorkflow<SaveDocFlyImportSubConservationServiceRequest, SaveDocFlyImportSubConservationServiceResponse>(request);
                response.Success = true;
            }
            catch (WorkflowOperationException woex)
            {
                response = new ApiResponse<SaveDocFlyImportSubConservationServiceResponse>(woex.MessageCode);
            }
            catch (Exception e)
            {
                //TODO Change error code
                response = new ApiResponse<SaveDocFlyImportSubConservationServiceResponse>(MessageCodesESecurity.ERR_CONSERVATION_SERVICE_GENERIC_ERROR)
                {
                    ExceptionMessage = e.Message
                };
            }

            return response;
        }

        [HttpPost]
        public ApiResponse<CreateSubConservationServicesDocFlyImportResponse> CreateSubConservationServicesDocFlyImport(CreateSubConservationServicesDocFlyImportRequest request)
        {

            var response = new ApiResponse<CreateSubConservationServicesDocFlyImportResponse>();

            try
            {
                response = ExecuteWorkflow<CreateSubConservationServicesDocFlyImportRequest, CreateSubConservationServicesDocFlyImportResponse>(request);
                response.Success = true;
            }
            catch (WorkflowOperationException woex)
            {
                response = new ApiResponse<CreateSubConservationServicesDocFlyImportResponse>(woex.MessageCode);
            }
            catch (Exception e)
            {
                //TODO Change error code
                response = new ApiResponse<CreateSubConservationServicesDocFlyImportResponse>(MessageCodesESecurity.ERR_CONSERVATION_SERVICE_GENERIC_ERROR)
                {
                    ExceptionMessage = e.Message
                };
            }

            return response;
        }

        [HttpPost]
        public ApiResponse<DisableSubConservationServicesDocFlyImportResponse> DisableSubConservationServicesDocFlyImport(DisableSubConservationServicesDocFlyImportRequest request)
        {

            var response = new ApiResponse<DisableSubConservationServicesDocFlyImportResponse>();

            try
            {
                response = ExecuteWorkflow<DisableSubConservationServicesDocFlyImportRequest, DisableSubConservationServicesDocFlyImportResponse>(request);
                response.Success = true;
            }
            catch (WorkflowOperationException woex)
            {
                response = new ApiResponse<DisableSubConservationServicesDocFlyImportResponse>(woex.MessageCode);
            }
            catch (Exception e)
            {
                //TODO Change error code
                response = new ApiResponse<DisableSubConservationServicesDocFlyImportResponse>(MessageCodesESecurity.ERR_CONSERVATION_SERVICE_GENERIC_ERROR)
                {
                    ExceptionMessage = e.Message
                };
            }

            return response;
        }

        [HttpGet]
        public ApiResponse<bool> HasOrderAssociateToSubConservationServicesDocFlyImport(string username)
        {

            var response = new ApiResponse<bool>();

            try
            {
                DELIVERY_ReadModelInterface deliveryReadOnly = new DELIVERY_ReadModelInterface(UserContext);
                TECHNO_PEC_ReadModelInterface techno_pec_model = new TECHNO_PEC_ReadModelInterface(UserContext);

                response.Body = false;

                var docFlyImport = deliveryReadOnly.GetConservationServicesDocFlyImportUser(username);

                if (docFlyImport == null)
                {
                    throw new WorkflowOperationException(
                       MessageCodesESecurity.ERR_SUBCONS_CREATE_DOCFLY_IMPORT,
                       "Unable to retrive request for username: " + username);
                }

                if (docFlyImport.ServiceId.HasValue)
                {
                    var orders = techno_pec_model.GetSubConservationOrders(docFlyImport.ServiceId.Value);
                    if (orders.Any())
                    {
                        response.Body = true;                       
                    }
                }
                
                response.Success = true;
            }
            catch (WorkflowOperationException woex)
            {
                response = new ApiResponse<bool>(woex.MessageCode);
            }
            catch (Exception e)
            {
                //TODO Change error code
                response = new ApiResponse<bool>(MessageCodesESecurity.ERR_CONSERVATION_SERVICE_GENERIC_ERROR)
                {
                    ExceptionMessage = e.Message
                };
            }

            return response;
        }

        /// <summary>
        /// API for SubConservation Service Status update
        /// </summary>
        /// <param name="request">Object containing ServiceID and new ServiceStatusID</param>
        /// <returns>ManageSubConservationServices object containing result data</returns>
        [HttpPost]
        public ApiResponse<ManageSubConservationServices> UpdateSubConservationServiceStatus(UpdateSubConservationServiceStatusRequest request)
        {
            var response = new ApiResponse<ManageSubConservationServices>();

            try
            {
                response = ExecuteWorkflow<UpdateSubConservationServiceStatusRequest, ManageSubConservationServices>(request);
                response.Success = true;
            }
            catch (WorkflowOperationException woex)
            {
                response = new ApiResponse<ManageSubConservationServices>(woex.MessageCode);
            }
            catch (Exception e)
            {
                //TODO Change error code
                response = new ApiResponse<ManageSubConservationServices>(MessageCodesESecurity.ERR_CONSERVATION_SERVICE_GENERIC_ERROR)
                {
                    ExceptionMessage = e.Message
                };
            }

            return response;
        }

        /// <summary>
        /// API to perform SubConservation search in Intranet
        /// </summary>
        /// <param name="request">Object containing input data to perform search</param>
        /// <returns>A list of SubConservationIntranetSearchResult</returns>
        [HttpPost]
        public ApiResponse<List<SubConservationIntranetSearchResult>> GetSubConservationIntranetSearch(SubConservationIntranetSearchRequest request)
        {
            var response = new ApiResponse<List<SubConservationIntranetSearchResult>>() { Success = false };
            
            // if input request is null, returns Success false
            if (request == null)
                return response;

            try
            {
                TECHNO_PEC_ReadModelInterface techno_pec_model = new TECHNO_PEC_ReadModelInterface(UserContext);
                var result = techno_pec_model.USP_SubConservation_IntranetSearch(request);

                response.Success = true;
                response.Body = result;
            }
            catch (Exception e)
            {
                response = new ApiResponse<List<SubConservationIntranetSearchResult>>(MessageCodesESecurity.ERR_CONSERVATION_SERVICE_GENERIC_ERROR)
                {
                    ExceptionMessage = e.ToString()
                };
            }
            
            return response;
        }

        [HttpGet]
        public ApiResponse<ServiceDeleteConfirmationCheckResponse> GetServiceDeleteConfirmationCheck(string username, string channel, DateTime expirationDate)
        {
            var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            var technorailReadModelInterface = new TECHNO_CUST_ReadModelInterface(UserContext);
            var invoiceReadModelInterface = new INVOICE_ReadModelInterface(UserContext);

            try
            {

                if (String.IsNullOrWhiteSpace(username))
                {
                    throw new Exception("Invalid username.");
                }

                Channel channelEnum;
                if (!Enum.TryParse(channel, true, out channelEnum))
                {
                    throw new Exception(String.Format("Invalid channel {0} for service {1}.", channel, username));
                }

                //Recupera il servizio a partire dallo username, considerando anche i cancellati. Per conservazione non esistono servizi cancellati con username uguale ad uno attivo.
                var serviceInfo = deliveryReadModelInterface.GetSubConservationServiceFromUsername(username, true);

                if (serviceInfo == null)
                {
                    if (channelEnum.Equals(Channel.ARUBASPA))
                    {
                        //Il servizio non è stato trovato.
                        return new ApiResponse<ServiceDeleteConfirmationCheckResponse>()
                        {
                            Success = false,
                            ResultCode = "404",
                            ResultMessage = ServiceDeleteConfirmationMessage.NotFound.ToString().ToLower(),
                            Body = null
                        };
                    }
                    else
                    {
                        //Il servizio non è stato trovato e non appartiene ad Aruba Spa perciò viene dato il via libera per la cancellazione definitiva dei contenuti.
                        return new ApiResponse<ServiceDeleteConfirmationCheckResponse>()
                        {
                            Success = true,
                            ResultCode = "200",
                            ResultMessage = null,
                            Body = null
                        };
                    }
                }
                else
                {
                    if (serviceInfo.ServiceStatusID.Equals((int)Business.DTO.Enums.ServiceStatus.NotActive))
                    {
                        //Il servizio è marcato come in revisione (per arubadelivery è stato scelto di utilizzare lo stato già esistente NOTACTIVE) perciò non è consentita alcuna azione su di esso.
                        //Questo stato indica che sul servizio (che precedentemente si trovava in stato cancellato) si stanno effettuando interventi manuali (da parte di SDA / SDO).
                        return new ApiResponse<ServiceDeleteConfirmationCheckResponse>()
                        {
                            Success = false,
                            ResultCode = "400",
                            ResultMessage = ServiceDeleteConfirmationMessage.UnderRevision.ToString().ToLower(),
                            Body = null
                        };
                    }

                    var inactiveServiceStatus = new List<int>() { (int)Business.DTO.Enums.ServiceStatus.Deactivated, (int)Business.DTO.Enums.ServiceStatus.Deleted };

                    if (channelEnum.Equals(Channel.PARTNER) && !inactiveServiceStatus.Contains(serviceInfo.ServiceStatusID))
                    {
                        //Il servizio è presente su Aruba Spa in uno stato ancora valido ma il canale in ingresso è definito come Partner.
                        return new ApiResponse<ServiceDeleteConfirmationCheckResponse>()
                        {
                            Success = false,
                            ResultCode = "400",
                            ResultMessage = ServiceDeleteConfirmationMessage.InvalidChannel.ToString().ToLower(),
                            Body = null
                        };
                    }

                    if (!inactiveServiceStatus.Contains(serviceInfo.ServiceStatusID))
                    {
                        //Il servizio è in uno stato ancora valido.
                        return new ApiResponse<ServiceDeleteConfirmationCheckResponse>()
                        {
                            Success = false,
                            ResultCode = "400",
                            ResultMessage = ServiceDeleteConfirmationMessage.InvalidStatus.ToString().ToLower(),
                            Body = null
                        };
                    }

                    var ownerData = technorailReadModelInterface.GetCustomerByID(serviceInfo.CustomerID);
                    if (ownerData == null)
                    {
                        throw new Exception(String.Format("Unable to retrieve owner data for service {0}.", username));
                    }

                    int fiscalTypeId = (int)ownerData.SubjectLegalTypeID;

                    if (fiscalTypeId == 3)
                    {
                        try
                        {
                            var eInvoicingData = invoiceReadModelInterface.GetInvoicingDataByServiceId(serviceInfo.Login, 1, Business.ReadModel.enums.InvoiceServiceType.ConservazioneSostitutiva, serviceInfo.ServiceID);

                            if (eInvoicingData == null)
                            {
                                //Se non è possibile recuperare la tipologia fiscale dell'intestatario del servizio si adotta una strategia conservativa, sollevando una eccezione, in modo che non venga eliminato.
                                throw new Exception(String.Format("Invoicing data not found for service {0}.", username));
                            }

                            fiscalTypeId = (int)eInvoicingData.CustomerType;

                            if (fiscalTypeId.Equals(5))
                            {
                                //Il servizio è associato ad una pubblica amministrazione.
                                return new ApiResponse<ServiceDeleteConfirmationCheckResponse>()
                                {
                                    Success = false,
                                    ResultCode = "400",
                                    ResultMessage = ServiceDeleteConfirmationMessage.PublicAdministration.ToString().ToLower(),
                                    Body = null
                                };
                            }
                        }
                        catch (Exception ex)
                        {
                            //Se non è possibile recuperare la tipologia fiscale dell'intestatario del servizio si adotta una strategia conservativa, sollevando una eccezione, in modo che non venga eliminato.
                            throw new Exception(String.Format("Unable to retrieve invoicing data for service {0}. {1}", username, ex.Message));
                        }
                    }

                    if (!serviceInfo.ExpiresOnUtc.HasValue)
                    {
                        throw new Exception(String.Format("Expiration date null for service {0}.", username));
                    }


                    //In fase di provisioning viene inserita nel campo ExpiresOnUtc una data nel fuso orario corrente, perciò non serve convertire la data di scadenza passata in input in UTC.
                    if (!expirationDate.Date.Equals(serviceInfo.ExpiresOnUtc.Value.Date))
                    {
                        //Le date di scadenza tra Aruba Spa e Aruba Pec non coincidono.
                        return new ApiResponse<ServiceDeleteConfirmationCheckResponse>()
                        {
                            Success = false,
                            ResultCode = "400",
                            ResultMessage = ServiceDeleteConfirmationMessage.InconsistentExpirationDate.ToString().ToLower(),
                            Body = null
                        };
                    }

                    return new ApiResponse<ServiceDeleteConfirmationCheckResponse>()
                    {
                        Success = true,
                        ResultCode = "200",
                        ResultMessage = null,
                        Body = new ServiceDeleteConfirmationCheckResponse()
                        {
                            Id = serviceInfo.UserName,
                            Channel = Channel.ARUBASPA.ToString().ToLower(),
                            ExpirationDate = serviceInfo.ExpiresOnUtc.Value,
                            ServiceStatus = serviceInfo.ServiceStatusID.ToString(),
                            UserType = ((TsApiFiscalType)fiscalTypeId).ToString().ToLower()
                        }
                    };
                }
            }
            catch(Exception ex)
            {
                return new ApiResponse<ServiceDeleteConfirmationCheckResponse>()
                {
                    Success = false,
                    ResultCode = "500",
                    ExceptionMessage = $"{ex.Message} {ex.StackTrace}",
                    Body = null
                };
            }
        }
    }
}
