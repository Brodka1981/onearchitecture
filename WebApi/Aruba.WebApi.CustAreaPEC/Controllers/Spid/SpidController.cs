using Aruba.Business.DTO;
using Aruba.Business.DTO.ESecurity;
using Aruba.Business.DTO.ExternalServices.Exentrica;
using Aruba.Business.Entities.Mapping.Esecurity.Spid;
using Aruba.Business.Entities.Mapping.Esecurity.Spid.Interface;
using Aruba.Business.ReadModel;
using Aruba.Business.ReadModel.Enums;
using Aruba.Interfaces.Esecurity;
using Aruba.Interfaces.Esecurity.Interfaces;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;

namespace Aruba.WebApi.CustAreaPec.Controllers
{
    public class SpidController : ApiControllerBase
    {
        private ISpidBusinessLayer _spidBusinessLayer;
        private readonly IProviderMapper _providerMapper;
        private readonly IBusinessMapper _businessMapper;
        private readonly string exentricaApiDomain = ConfigurationManager.AppSettings["Spid.ExentricaApiDomain"] ?? "";
        private readonly string exentricaApiUserName = ConfigurationManager.AppSettings["Spid.ExentricaApiUserName"] ?? "";
        private readonly string exentricaApiPassword = ConfigurationManager.AppSettings["Spid.ExentricaApiPassword"] ?? "";
        private readonly string conventionCodeImportBE = ConfigurationManager.AppSettings["Spid.Import.ConventionCodeImportBE"] ?? "";
        private readonly string conventionCodeRenewImportBE = ConfigurationManager.AppSettings["Spid.Import.ConventionCodeRenewImportBE"] ?? "";
        private readonly string daysBeforeExpire = ConfigurationManager.AppSettings["Spid.Renew.DaysBeforeExpire"] ?? "";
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

            _spidBlconfig = new SpidBusinessConfiguration(conventionCodeImportBE, conventionCodeRenewImportBE, spidRenewDaysLimit);
        }

        private void SetContext()
        {
            _spidBusinessLayer = new SPIDBL(_providerMapper, _businessMapper, UserContext, _spidBlconfig);
        }

        public ApiResponse<List<SpidServiceData>> GetSpidService(int idCustomer, bool updateFromProvider = true)
        {
            SetContext();

            var response = new ApiResponse<List<SpidServiceData>>();

            try
            {
                if (updateFromProvider)
                    UpdateSpidFromProvider(idCustomer);

                response.Body = _spidBusinessLayer.GetSpidServiceFromCustomerId(idCustomer);
                response.Success = true;
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesPec.ERR_CUSTOMER_SPID_GET_SERVICE_DETAILS_FAILED);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        public ApiResponse<Spid> GetSpidServiceStatus(int spidServiceID, bool updateFromProvider = true)
        {
            SetContext();
            // SpidServiceID=id del servizio primario dell'identità
            //Recupero i dati del servizio passato            
            var srv = _spidBusinessLayer.GetSpidServiceDetail(spidServiceID);

            if (srv == null)
                return new ApiResponse<Spid>(MessageCodesESecurity.ERR_SPID_SERVICE_GET_DETAILS_FAILED.AddPar(spidServiceID.ToString(), "Service not found"));

            try
            {
                if (updateFromProvider)
                    UpdateSpidFromProvider(srv.CustomerID);
            }
            catch (Exception ex)
            {
                return new ApiResponse<Spid>(MessageCodesESecurity.ERR_SPID_GENERIC_ERROR.AddPar(ex.Message + " StackTrace: " + ex.StackTrace));
            }

            //Recupero la idendityServiceID
            int parentServiceID = srv.ParentServiceID ?? srv.ServiceID;

            string resIS = _spidBusinessLayer.GetSpidIdentityIdFromServiceId(parentServiceID);

            if (string.IsNullOrEmpty(resIS))
            {
                if (srv.ServiceStatusID != 1)
                {
                    return new ApiResponse<Spid>(MessageCodesESecurity.ERR_SPID_SERVICE_GET_DETAILS_FAILED.AddPar(
                        spidServiceID.ToString(),
                       string.Format("IdentityServiceId not found")))
                    {
                        ExceptionMessage = string.Format("IdentityServiceId not found for SPID service {0}", spidServiceID)
                    };

                }
                //se il servizio è in attivazione (ServiceStatusID==1) considero la mancanza dello spidIdentity una
                //condizione plausibile -> non sollevo eccezione.

                return new ApiResponse<Spid>()
                {
                    Body = null,
                    ResultCode = "404",
                    Success = true,
                };
            }

            try
            {
                var identification = _spidBusinessLayer.GetSpidIdentificationTypeFromParentServiceID(parentServiceID);
                var updated = GetDataFromSpidBE(resIS, identification);
                return new ApiResponse<Spid>()
                {
                    Body = updated,
                    Success = updated != null,
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<Spid>(MessageCodesESecurity.ERR_SPID_GET_FROM_EXT_PROVIDER.AddPar(ex.Message, ex.StackTrace));
            }

        }

        public ApiResponse<CustAreaOrderResponse> PutCancelUnpaidOrder([System.Web.Http.FromBody] int orderId)
        {
            try
            {
                //Update SPID data on delivery database.
                var result = ExecuteWorkflowEx<CustAreaOderRequest, List<CustAreaOrderResponse>>(
                    new CustAreaOderRequest()
                    {
                        IDOrders = new List<int>() { orderId }
                    },
                    "Aruba.Workflow.ESecurity",
                    "Aruba.Workflow.ESecurity.WFOrder.WFCancelUnpaidOrder",
                    false);
                CustAreaOrderResponse deleted = null;

                // find order equal input and check if exists a unSucceeded
                if (result != null
                    && result.Success
                    && result.Body != null
                    && result.Body.Any())
                    deleted = result.Body.FirstOrDefault(o => o.OrderId.Equals(orderId));

                return new ApiResponse<CustAreaOrderResponse>()
                {
                    Body = new CustAreaOrderResponse()
                    {
                        OrderId = orderId,
                        Succeeded = deleted != null && deleted.Succeeded,
                        ErrorMessage = deleted == null ? "order not found" : deleted.ErrorMessage
                    },
                    Success = true,
                    ResultCode = "0",
                    ExceptionMessage = result.ExceptionMessage,
                    MessageId = result.MessageId,
                    ResultMessage = result.ResultMessage,
                    Version = result.Version,
                    ResultMessageParameters = result.ResultMessageParameters,
                    IsAsync = result.IsAsync,
                    ValidationResultSummary = result.ValidationResultSummary,
                };

            }
            catch (Exception ex)
            {
                string err = string.Concat("Message : ", ex.Message, " StackTrace: ", ex.StackTrace);
                return new ApiResponse<CustAreaOrderResponse>(MessageCodesESecurity.ERR_ORDER_CANCELUNPAID)
                {
                    Body = null,
                    Success = false,
                    ResultMessage = err,
                    ExceptionMessage = err,
                    ResultCode = "-1"
                };
            }

        }

        private void UpdateSpidFromProvider(int customerID)
        {
            string errorFormat = "Error on Update SPID Service from Provider for CustomerId: {0} - Error : {1}";
            string errorMessage = string.Empty;

            //Update SPID data on delivery database.
            var respWf = ExecuteWorkflowEx<WFUpdateSpidDataFromProviderRequest, WFUpdateSpidServiceFromProviderResponse>(
                new WFUpdateSpidDataFromProviderRequest() { IDAnagraficaTechnorail = customerID },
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
                throw new Exception(string.Format(errorFormat, customerID, errorMessage));
        }

        public ApiResponse<List<GetSpidServiceAggregateInfoResponse>> GetSpidServiceAggregateInfo(int idCustomer, string login, bool updateFromProvider = true)
        {

            var responseObjs = new List<GetSpidServiceAggregateInfoResponse>();
            //var response = new ApiResponse<GetSpidServiceAggregateInfoResponse>();
            var response = new ApiResponse<List<GetSpidServiceAggregateInfoResponse>>();

            SetContext();

            // Allineo i dati
            if (updateFromProvider)
                try
                {
                    UpdateSpidFromProvider(idCustomer);
                }
                catch (Exception ex)
                {
                    // l'update se richiesto è propedeutico al resto della chimata
                    return new ApiResponse<List<GetSpidServiceAggregateInfoResponse>>(MessageCodesESecurity.ERR_SPID_UPDATE_WORKFLOW.AddPar(idCustomer, ex.Message + " StackTrace: " + ex.StackTrace));
                }

            List<SpidServiceData> listOfService = null;

            try
            {
                listOfService = _spidBusinessLayer.GetSpidServiceFromCustomerId(idCustomer).Where(x => x.Login == login && x.IdServiceState != (int)ServiceStatuses.Deleted).ToList();

                if (listOfService == null || !listOfService.Any())
                {
                    response.Body = new List<GetSpidServiceAggregateInfoResponse>();
                    response.Success = true;
                    return response;
                }
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesPec.ERR_CUSTOMER_SPID_GET_SERVICE_DETAILS_FAILED);
                response.ExceptionMessage = ex.ToString();
            }

            var primaryServices = listOfService.Where(x => !x.ParentServiceId.HasValue);

            foreach (var primaryService in primaryServices)
            {
                var responseObj = new GetSpidServiceAggregateInfoResponse();
                var filteredListOfService = listOfService.Where(x => x.ServiceID == primaryService.ServiceID || x.ParentServiceId == primaryService.ServiceID).ToList();
                responseObj.SpidServicesData = filteredListOfService;
                GetSpidServiceDetailResult serviceDetail = null;
                Spid spidServiceStatus = null;

                // Aggiungo dati subaccount
                var subAccounts = _spidBusinessLayer.GetSpidSubAccountByServiceId(primaryService.ServiceID).Select(x => new CustomerSubAccount()
                {
                    Nome = x.Nome,
                    ServiceId = x.ServiceId,
                    ParentIdentityId = x.ParentIdentityId
                });

                if (subAccounts != null && subAccounts.Any())
                {
                    if (responseObj.SubAccounts == null)
                        responseObj.SubAccounts = new List<CustomerSubAccount>();
                    responseObj.SubAccounts.AddRange(subAccounts);

                }


                try
                {
                    var spidServiceId = primaryService.ServiceID;

                    //Recupero i dati del servizio passato
                    serviceDetail = _spidBusinessLayer.GetSpidServiceDetail(spidServiceId);
                }
                catch (Exception ex)
                {
                    // dovrei loggare
                    responseObj.partialExceptionsMessages.Add("SpidDetail - " + ex.Message + " - " + ex.InnerException);
                }

                var addInfoError = new StringBuilder();

                try
                {

                    if (serviceDetail != null)
                    {
                        //Recupero la idendityServiceID
                        int parentServiceId = serviceDetail.ParentServiceID ?? serviceDetail.ServiceID;
                        addInfoError.AppendLine(string.Format("parentServiceId: {0}", parentServiceId));

                        var aidp = _spidBusinessLayer.GetSpidIdentityIdFromServiceId(serviceDetail.ServiceID);
                        var identification = _spidBusinessLayer.GetSpidIdentificationTypeFromParentServiceID(serviceDetail.ParentServiceID.HasValue ? serviceDetail.ParentServiceID.Value : serviceDetail.ServiceID);
                        addInfoError.AppendLine(string.Format("identification: {0}", identification.ToString()));
                        //ATT resID può essere null
                        spidServiceStatus = GetDataFromSpidBE(aidp, identification);

                        addInfoError.AppendLine("status processed");

                        responseObj.SpidServiceStatus = spidServiceStatus;
                    }
                }
                catch (Exception ex)
                {
                    // dovrei loggare
                    responseObj.partialExceptionsMessages.Add("SpidServiceStatus - " + ex.Message + " - " + ex.InnerException + " - " + addInfoError.ToString());
                }

                //4. setto le renew locking conditions
                if (spidServiceStatus != null)
                {
                    try
                    {
                        var conditionsList = GetRenewConditions(filteredListOfService, serviceDetail, spidServiceStatus);
                        responseObj.RenewConditions = conditionsList;
                    }
                    catch (Exception ex)
                    {
                        // dovrei loggare
                        responseObj.partialExceptionsMessages.Add("RenewConditions - " + ex.Message);
                    }
                }

                responseObjs.Add(responseObj);
            }

            response.Body = responseObjs;
            response.Success = true;
            return response;
        }

        private Spid GetDataFromSpidBE(string aidp, Business.DTO.Enums.SpidDevisuType identification)
        {
            Spid spidServiceStatus = null;
            using (var provider = new ExentricaSpidProvider(
                _providerMapper,
                _businessMapper,
                exentricaApiDomain,
                exentricaApiUserName,
                exentricaApiPassword))
            {
                spidServiceStatus = provider.GetEntireSpidService(aidp, identification);
            }

            return spidServiceStatus;
        }



        private List<SpidPurchaseConditionsResponse> GetRenewConditions(List<SpidServiceData> services, GetSpidServiceDetailResult serviceDetails, Spid spidServiceStatus)
        {
            List<SpidPurchaseConditionsResponse> conditionsList = new List<SpidPurchaseConditionsResponse>();

            // for any services
            foreach (var item in services)
            {

                // get last order for each service
                var order = item.Orders.Where(j => j.Annullato.HasValue && !j.Annullato.Value).OrderByDescending(f => f.IdOrdine).FirstOrDefault();

                // get conditions
                if (order != null)
                {
                    try
                    {

                        // aggiungo info per un solo ordine con stessi ServiceID e ItemArticleID per volta
                        if (!conditionsList.Where(x => x.ItemArticleID == order.IdArticoloItems && x.ServiceID == order.ServiceId.Value).Any())
                        {
                            RenewLockingCondition conditions = _spidBusinessLayer.GetSpidRenewLockingConditions(order.ServiceId.Value, order.IdArticoloItems, spidServiceStatus);

                            conditionsList.Add(new SpidPurchaseConditionsResponse()
                            {
                                ItemArticleID = order.IdArticoloItems,
                                ServiceID = order.ServiceId.Value,
                                ArticleLockingOrder = conditions.ArticleLockingOrder,
                                ArticleOrderToProcessExist = conditions.ArticleOrderToProcessExist,
                                ExpireDateLock = conditions.ExpireDateLock,
                                ExpireDateLockValue = conditions.ExpireDateLockValue,
                                IdentityLockingOrder = conditions.IdentityLockingOrder,
                                IdentityOrderToProcessExist = conditions.IdentityOrderToProcessExist,
                                StatusLock = conditions.StatusLock,
                                StatusLockDescription = conditions.StatusLockDescription
                            });
                        }
                    }
                    catch //(Exception ex)
                    {
                        //Utility.WriteErrorLog(ex.Message, ex.StackTrace);
                        //renewConditions = null;
                    }
                }

            }

            return conditionsList;
        }


    }
}
