using Aruba.Business.DTO;
using Aruba.Business.ReadModel;
using Aruba.Business.ReadModel.COMM;
using Aruba.Business.ReadModel.Enums;
using Aruba.Interfaces.Common.Extensions;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences.CBA_ServiceReference;
using Aruba.Technorail.DAL;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Http;

using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.WebApi.Controllers.Payment
{
    public class PaymentController : ApiControllerBase
    {
        [Obsolete("Use GetPaymentRedirectUrl instead")]
        public ApiResponse<GetPaymentTypeRedirectUrlResult> GetPaymentTypeRedirectUrl(string paymentTypeCode, string paymentTypeSubCode, string orderCode = null, bool register = false)
        {
            return this.CreateHostedCheckout(
                paymentTypeCode,
                orderCode,
                register,
                null,
                null,
                null,
                null,
                null);
        }

        [HttpGet]
        public ApiResponse<OpenTaskIfPaymentFailedResult> OpenTaskIfPaymentFailed(int orderId)
        {
            var apiResponse = new ApiResponse<OpenTaskIfPaymentFailedResult>();

            try
            {
                var technorailComm_ReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
                string serviceName = null;
                bool result = false;

                var o = technorailComm_ReadModelInterface.GetOrderDetail(orderId);

                switch ((int)o.IDArticolo)
                {
                    case 35:
                    case 375:
                    case 374:
                        var technorailServ_ReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);
                        var item = technorailComm_ReadModelInterface.GetItemDetails(orderId).FirstOrDefault();

                        if (item == null || !item.LinkID.HasValue)
                        {
                            apiResponse.SetMessageCode(MessageCodesPayment.ERR_GET_PAYMENTSLIP_FOR_ORDER_ORDER_NOTFOUND.AddPar(orderId));
                            return apiResponse;
                        }

                        var res = o.IDArticolo == 374 ?
                            technorailServ_ReadModelInterface.GetHousingName(item.LinkID.Value) :
                            technorailServ_ReadModelInterface.GetServerNameAndOwner(item.LinkID.Value, DcServiceType.DedicatedServer).Item1;

                        serviceName = "DcService";
                        result = res.Contains(orderId.ToString());

                        break;
                }

                apiResponse.Body = new OpenTaskIfPaymentFailedResult
                {
                    ServiceName = serviceName,
                    Result = result
                };
                apiResponse.Success = true;
            }
            catch (Exception e)
            {
                apiResponse.SetMessageCode(MessageCodesPayment.ERR_GET_PAYMENTS_FAILED);
                apiResponse.ExceptionMessage = e.ToString();
            }

            return apiResponse;
        }

        [HttpGet]
        public ApiResponse<bool> SddPaymentPermissionByLogin(int loginId)
        {
            var apiResponse = new ApiResponse<bool>
            {
                Success = true,
                Body = false
            };

            try
            {
                var technorailComm_ReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);

                //Dc services
                var res = technorailComm_ReadModelInterface.CheckUserEnableForDcService(loginId);
                if (res)
                {
                    apiResponse.Body = res;
                    return apiResponse;
                }

                //Fiber
                res = technorailComm_ReadModelInterface.CheckUserEnableForFiberService(loginId);
                if (res)
                {
                    apiResponse.Body = res;
                    return apiResponse;
                }
            }
            catch (Exception e)
            {
                apiResponse.Success = false;
                apiResponse.SetMessageCode(MessageCodesPayment.ERR_GET_PAYMENTS_FAILED);
                apiResponse.ExceptionMessage = e.ToString();
            }

            return apiResponse;
        }

        [HttpGet]
        public ApiResponse<GetPaymentTypeRedirectUrlResult> CreateHostedCheckout(
            string paymentTypeCode,
            string orderCode = null,
            bool register = false,
            string callbackUrl = null,
            string cancelUrl = null,
            string variant = null,
            string language = null,
            string customInfo = null,
            string paymentProductRestrictLst = null,
            bool? use3DSecure = null,
            string riskAssessmentOperationId = null,
            int? deviceId = null,
            decimal? authenticationAmount = null
        )
        {
            try
            {
                return CreateHostedCheckoutInternal(
                    paymentTypeCode,
                    orderCode,
                    register,
                    callbackUrl,
                    cancelUrl,
                    variant,
                    language,
                    customInfo,
                    paymentProductRestrictLst,
                    use3DSecure,
                    riskAssessmentOperationId,
                    deviceId,
                    authenticationAmount);
            }
            catch (CbaLoginNotEnabledException)
            {
                if (orderCode == null)
                {
                    return new ApiResponse<GetPaymentTypeRedirectUrlResult>(MessageCodesOrder.ERR_PAYMENT_DISABLED_TOKENIZATION);
                }

                return CreateHostedCheckoutInternal(
                    paymentTypeCode,
                    orderCode,
                    false,
                    callbackUrl,
                    cancelUrl,
                    variant,
                    language,
                    customInfo,
                    paymentProductRestrictLst,
                    use3DSecure,
                    riskAssessmentOperationId,
                    deviceId,
                    authenticationAmount);
            }
        }

        private ApiResponse<GetPaymentTypeRedirectUrlResult> CreateHostedCheckoutInternal(
            string paymentTypeCode,
            string orderCode = null,
            bool register = false,
            string callbackUrl = null,
            string cancelUrl = null,
            string variant = null,
            string language = null,
            string customInfo = null,
            string paymentProductRestrictLst = null,
            bool? use3DSecure = null,
            string riskAssessmentOperationId = null,
            int? deviceId = null,
            decimal? authenticationAmount = null
        )
        {
            var apiResponse = new ApiResponse<GetPaymentTypeRedirectUrlResult> { Success = false };
            apiResponse.Body = new GetPaymentTypeRedirectUrlResult();

            try
            {
                List<Business.DTO.Enums.PaymentProductRestrict> paymentProductRestrict = null;
                if (!string.IsNullOrWhiteSpace(paymentProductRestrictLst))
                {
                    paymentProductRestrict = paymentProductRestrictLst.Split(',').Select(p => (Business.DTO.Enums.PaymentProductRestrict)p.ToInt()).ToList();
                }

                var technorailComm_ReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
                var technoCustReadModelInterface = new TECHNO_CUST_ReadModelInterface(UserContext);
                var technorailServ_ReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);
                var cust_ReadModelInterface = new CUST_ReadModelInterface(UserContext);

                var orderTotal = technorailComm_ReadModelInterface.GetOrderTotal(orderCode);
                if (!register && orderTotal == null) //Payment
                {
                    throw new WorkflowOperationException(MessageCodesOrder.ERR_PAYMENT_ORDER_NOT_FOUND.AddPar(orderCode));
                }
                else if (register && orderTotal != null && orderTotal.PaymentId.HasValue) //Token registration
                {
                    throw new WorkflowOperationException(MessageCodesOrder.ERR_PAYMENT_ORDER_JUST_PAYED.AddPar(orderCode));
                }

                var apiRequest = Helper.GetApiRequest();
                CustomerInfo customer;

                if (orderTotal != null)
                    customer = cust_ReadModelInterface.GetCustomer(UserContext.CompanyCode, null, orderTotal.CustomerId.ToString());
                else if (UserContext.SubjectType == Interfaces.Common.SubjectType.Customer)
                    customer = cust_ReadModelInterface.GetCustomer(UserContext.CompanyCode, UserContext.UserName, null);
                else if (UserContext.IDAnagraficaTechnorail.HasValue)
                    customer = cust_ReadModelInterface.GetCustomer(UserContext.CompanyCode, null, UserContext.IDAnagraficaTechnorail.Value.ToString());
                else
                    throw new ApplicationException("Unable to set CustomerInfo");

                var orderProductFamily = technorailServ_ReadModelInterface.GetProductFamilyByOrderId(orderCode);
                if (!register && orderProductFamily == null)
                {
                    throw new WorkflowOperationException(MessageCodesOrder.ERR_PRODUCTFAMILY_ORDER_NOT_FOUND.AddPar(orderCode));
                }

                var cba_Language = default(Language);
                var cultureInfo = new System.Globalization.CultureInfo("IT-it");
                if (!string.IsNullOrWhiteSpace(language))
                    cultureInfo = new System.Globalization.CultureInfo(language);

                switch (cultureInfo.TwoLetterISOLanguageName.ToUpperInvariantSmart())
                {
                    case "IT":
                        cba_Language = Language.Italian;
                        break;
                    case "EN":
                        cba_Language = Language.English;
                        break;
                    case "ES":
                        cba_Language = Language.Spanish;
                        break;
                    case "FR":
                        cba_Language = Language.French;
                        break;
                    case "DE":
                        cba_Language = Language.German;
                        break;
                    default:
                        throw new NotImplementedException("CBA_Language_NotImplemented: " + language);
                }

                Business.DTO.Enums.ProductFamily? orderProductFamilyEnum = orderProductFamily != null ?
                    (Business.DTO.Enums.ProductFamily)orderProductFamily.ServiceFamilyId :
                    (Business.DTO.Enums.ProductFamily?)null;

                //Get senority of customer
                int? daysOfSeniority = technoCustReadModelInterface.GetUserDaysOfSeniority(UserContext.UserName, orderProductFamilyEnum);

                var currencyCode = string.Empty;
                if (orderTotal != null)
                    currencyCode = orderTotal.CurrencyCode;

                var cba_Description = orderCode ?? "Agreement";
                var cba_ProductTypeId = default(int);
                if (orderProductFamily != null)
                    cba_ProductTypeId = orderProductFamily.ServiceFamilyId;

                var cba_Currency = ServiceReferences.ServiceManager.Get_CBA_Currency_From_CurrencyCode(currencyCode);
                if (!cba_Currency.HasValue)
                {
                    apiResponse.SetMessageCode(MessageCodesPayment.ERR_CBA_CURRENCY_NOTSUPPORTED_FAILED.AddPar(currencyCode));
                    return apiResponse;
                }

                var serializerSettings = new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.Auto, MissingMemberHandling = MissingMemberHandling.Ignore };

                var cba_CustomInfo = new List<string>();
                if (!string.IsNullOrWhiteSpace(customInfo))
                {
                    var splittedCustomInfo = customInfo.Split('|');
                    foreach (var item in splittedCustomInfo)
                    {
                        cba_CustomInfo.Add(item);
                    }
                }

                var cba_ServiceClient = ServiceReferences.ServiceManager.Get_CBA_ServiceClient();
                switch (paymentTypeCode.ToUpperInvariantSmart())
                {
                    case Consts.PaymentTypeCodes.CreditCard:
                    case Consts.PaymentTypeCodes.CreditCard_Short:
                        try
                        {
                            apiResponse = this.SetCreditCardPaymentUrl(cba_CustomInfo, register, apiRequest, customer, cba_Description, cba_ProductTypeId,
                                cba_Language, orderTotal, cba_Currency, cba_ServiceClient, orderCode, callbackUrl, daysOfSeniority, use3DSecure, riskAssessmentOperationId, authenticationAmount);
                        }
                        catch (CbaLoginNotEnabledException)
                        {
                            throw;
                        }
                        catch (WorkflowOperationException wex)
                        {
                            apiResponse.SetMessageCode(wex.MessageCode);
                            apiResponse.ExceptionMessage = wex.SystemException.ToStringEx();
                        }
                        catch (Exception exc)
                        {
                            apiResponse.SetMessageCode(MessageCodesPayment.ERR_PAYMENT_GETCREDITCARDREDIRECTURL_FAILED);
                            apiResponse.ExceptionMessage = exc.ToString();
                        }
                        break;
                    case Consts.PaymentTypeCodes.PayPal:
                    case Consts.PaymentTypeCodes.PayPal_Short:
                        try
                        {
                            apiResponse = this.SetPayPalPaymentUrl(cba_CustomInfo, register, apiRequest, customer, cba_Description, cba_ProductTypeId,
                                cba_Language, orderTotal, cba_Currency, cba_ServiceClient, orderCode, callbackUrl, cancelUrl, daysOfSeniority, riskAssessmentOperationId);
                        }
                        catch (CbaLoginNotEnabledException)
                        {
                            throw;
                        }
                        catch (WorkflowOperationException wex)
                        {
                            apiResponse.SetMessageCode(wex.MessageCode);
                            apiResponse.ExceptionMessage = wex.SystemException.ToStringEx();
                        }
                        catch (Exception exc)
                        {
                            apiResponse.SetMessageCode(MessageCodesPayment.ERR_PAYMENT_GETPAYPALREDIRECTURL_FAILED);
                            apiResponse.ExceptionMessage = exc.ToString();
                        }
                        break;
                    case Consts.PaymentTypeCodes.Ingenico:
                    case Consts.PaymentTypeCodes.Ingenico_Short:
                        try
                        {
                            apiResponse = this.SetIngenicoPaymentUrl(cba_CustomInfo, register, apiRequest, customer, cba_Description, cba_ProductTypeId,
                                cba_Language, orderTotal, cba_Currency, cba_ServiceClient, callbackUrl, variant, orderCode, daysOfSeniority, paymentProductRestrict, riskAssessmentOperationId, deviceId, authenticationAmount);
                        }
                        catch (CbaLoginNotEnabledException)
                        {
                            throw;
                        }
                        catch (WorkflowOperationException wex)
                        {
                            apiResponse.SetMessageCode(wex.MessageCode);
                            apiResponse.ExceptionMessage = wex.SystemException.ToStringEx();
                        }
                        catch (Exception exc)
                        {
                            apiResponse.SetMessageCode(MessageCodesPayment.ERR_PAYMENT_GETINGENICOREDIRECTURL_FAILED);
                            apiResponse.ExceptionMessage = exc.ToString();
                        }
                        break;
                    default:
                        throw new NotImplementedException("PaymentTypeCode not implemented: " + paymentTypeCode);
                }
            }
            catch (CbaLoginNotEnabledException)
            {
                throw;
            }
            catch (WorkflowOperationException wex)
            {
                apiResponse.SetMessageCode(wex.MessageCode);
                apiResponse.ExceptionMessage = wex.SystemException.ToStringEx();
            }
            catch (Exception e)
            {
                apiResponse.SetMessageCode(MessageCodesPayment.ERR_PAYMENT_GETPAYMENTTYPEREDIRECTURL_FAILED);
                apiResponse.ExceptionMessage = e.ToString();
            }

            return apiResponse;
        }

        [HttpPost]
        public ApiResponse<ConfirmHostedCheckoutResult> ConfirmHostedCheckout(ConfirmHostedCheckoutRequest request)
        {
            var result = new ApiResponse<ConfirmHostedCheckoutResult>() { Body = new ConfirmHostedCheckoutResult() };
            try
            {
                switch (request.PaymentTypeCode.ToUpperInvariantSmart())
                {
                    case Consts.PaymentTypeCodes.PayPal:
                    case Consts.PaymentTypeCodes.PayPal_Short:
                        var cba_ServiceClient = ServiceReferences.ServiceManager.Get_CBA_ServiceClient();
                        var apiRequest = Helper.GetApiRequest();
                        var response = cba_ServiceClient.CompleteTransaction_PayPal(request.Token, request.PayerID, request.TransactionItemID, request.CorrelationID);
                        if (!response.Result_Data.Success)
                        {
                            result.SetMessageCode(MessageCodesPayment.ERR_CBA_CONFIRMHOSTEDCHECKOUT_FAILED.AddPar(response.Result_Data.Message));
                        }
                        else
                        {
                            result.Success = true;
                        }
                        result.Body.ErrorCode = response.ProviderErrorCode;

                        if (response.Transation_ID.HasValue)
                            result.Body.TransactionId = response.Transation_ID.Value.ToString();
                        break;
                    default:
                        throw new NotImplementedException("PaymentTypeCode not supported yet:" + request.PaymentTypeCode);
                }
            }
            catch (Exception ex)
            {
                result.SetMessageCode(MessageCodesPayment.ERR_PAYMENT_CONFIRMHOSTEDCHECKOUT_FAILED);
                result.ExceptionMessage = ex.ToString();
            }

            return result;
        }

        [HttpGet]
        public ApiResponse<HostedCheckoutGetResult> GetHostedCheckout(Guid transactionItemId)
        {
            var result = new ApiResponse<HostedCheckoutGetResult>();
            try
            {
                var cba_ServiceClient = ServiceReferences.ServiceManager.Get_CBA_ServiceClient();
                var apiRequest = Helper.GetApiRequest();
                var request = new HostedCheckoutGet_Request()
                {
                    Correlation_ID = Guid.Parse(apiRequest.RequestID),
                    Company_ID = UserContext.CompanyID,
                    User_IPAddress = apiRequest.ClientIP,
                    Transaction_Item_ID = transactionItemId
                };

                var response = cba_ServiceClient.HostedCheckoutGet(request);
                if (!response.Result_Data.Success)
                {
                    result.SetMessageCode(MessageCodesPayment.ERR_CBA_GETHOSTEDCHECKOUT_FAILED.AddPar(response.Result_Data.Message));
                }
                else
                {
                    result.Body = new HostedCheckoutGetResult()
                    {
                        PaymentStatus = MapPaymentStatus(response.Status)
                    };

                    var _ingenico = response.Ingenico;
                    if (_ingenico != null)
                    {
                        result.Body.AmountPaid = _ingenico.AmountPaid;
                        result.Body.StatusCode = _ingenico.StatusCode;
                        result.Body.PaymentMethod = _ingenico.PaymentMethod;
                        result.Body.PaymentStatusCategory = _ingenico.StatusCategory;
                    }

                    var _transactionInfo = response.TransactionInfo;
                    if (response.TransactionInfo != null)
                    {
                        result.Body.TransactionResult = _transactionInfo.Success;
                        result.Body.TransactionState = _transactionInfo.State.ToStringEx();
                        result.Body.TransactionCustomInfo = _transactionInfo.CustomInfo.SplitEx('|');

                        var transactionInfo_Item = _transactionInfo.TransactionInfo_Items.FirstOrDefault();
                        if (transactionInfo_Item != null)
                        {
                            result.Body.Message = transactionInfo_Item.Error_Message;
                            result.Body.TransactionInfo = MapTransactionInfo(_transactionInfo);
                        }
                    }
                    result.Success = true;
                }
            }
            catch (Exception ex)
            {
                result.SetMessageCode(MessageCodesPayment.ERR_CBA_GETHOSTEDCHECKOUT_FAILED.AddPar(transactionItemId));
                result.ExceptionMessage = ex.ToString();
            }

            return result;
        }

        public ApiResponse<GetCreditCardsResult> GetCreditCards()
        {
            var apiResponse = new ApiResponse<GetCreditCardsResult> { Success = false };
            apiResponse.Body = new GetCreditCardsResult();

            try
            {
                var apiRequest = Helper.GetApiRequest();
                var cba_ServiceClient = ServiceReferences.ServiceManager.Get_CBA_ServiceClient();

                var getCards_Request = new GetDevices_Request()
                {
                    User_Password = UserAuthSsoToken.CerberoToken,
                    Request_Data = new GetDevices_RequestData()
                    {
                        State = DeviceState.Active
                    }
                };

                Set_CBA_Request(getCards_Request, apiRequest, UserContext.CompanyID);

                var getCards_Response = cba_ServiceClient.GetDevices(getCards_Request);
                if (!getCards_Response.Result_Data.Success)
                {
                    if (getCards_Response.Result_Data.Code != CBA_Result_Codes.Login_Not_Exists)
                    {
                        apiResponse.SetMessageCode(MessageCodesPayment.ERR_CBA_GETCARDS_FAILED.AddPar(getCards_Response.Result_Data.Message));
                        return apiResponse;
                    }
                }

                if (getCards_Response.Cards != null)
                {
                    apiResponse.Body.CreditCardInfos = getCards_Response.Cards.Select(c => new CreditCardInfo
                    {
                        ID = c.ID,
                        Description = c.Description,
                        TokenExpiryDate = c.TokenExpiryDate,
                        TokenMasked = c.TokenMasked,
                    }).ToList();
                }

                apiResponse.Success = true;
            }
            catch (Exception e)
            {
                apiResponse.SetMessageCode(MessageCodesPayment.ERR_PAYMENT_GETCREDITCARDS_FAILED);
                apiResponse.ExceptionMessage = e.ToString();
            }

            return apiResponse;
        }

        public ApiResponse<CreditCardPaymentResult> PostCreditCardPayment(CreditCardPayment creditCardPayment)
        {
            var apiRequest = Helper.GetApiRequest();

            var creditCardPaymentInternal = new CreditCardPaymentInternal();
            creditCardPaymentInternal.CreditCardID = creditCardPayment.CreditCardID;
            creditCardPaymentInternal.OrderCode = creditCardPayment.OrderCode;
            creditCardPaymentInternal.CerberoToken = UserAuthSsoToken.CerberoToken;

            return ExecuteWorkflow<CreditCardPaymentInternal, CreditCardPaymentResult>(creditCardPaymentInternal);
        }

        public ApiResponse<DevicePaymentResult> PostDevicePayment(DevicePayment devicePayment)
        {
            var apiRequest = Helper.GetApiRequest();

            var devicePaymentInternal = new DevicePaymentInternal();
            devicePaymentInternal.DeviceID = devicePayment.DeviceID;
            devicePaymentInternal.OrderId = devicePayment.OrderId;
            devicePaymentInternal.CerberoToken = UserAuthSsoToken.CerberoToken;
            devicePaymentInternal.DeviceType = devicePayment.DeviceType;
            devicePaymentInternal.ServiceType = devicePayment.ServiceType;
            devicePaymentInternal.CustomInfo = devicePayment.CustomInfo;
            devicePaymentInternal.RiskAssessmentOperationId = devicePayment.RiskAssessmentOperationId;
            devicePaymentInternal.ReturnURL = devicePayment.ReturnURL;
            devicePaymentInternal.PARes = devicePayment.PARes;
            devicePaymentInternal.ReferenceTransaction = devicePayment.ReferenceTransaction;
            return ExecuteWorkflow<DevicePaymentInternal, DevicePaymentResult>(devicePaymentInternal);
        }

        public ApiResponse<GetTransactionInfoResult> GetTransactionInfo(string paymentTransactionID)
        {
            var apiResponse = new ApiResponse<GetTransactionInfoResult> { Success = false };
            apiResponse.Body = new GetTransactionInfoResult();

            var cust_ReadModelInterface = new CUST_ReadModelInterface(UserContext);

            var cerbero_CompanyId = cust_ReadModelInterface.Get_CerberoCompanyId_By_CompanyCode(UserContext.CompanyCode);
            if (cerbero_CompanyId == null)
            {
                apiResponse.SetMessageCode(MessageCodesCompany.ERR_COMPANY_CERBERO_NOT_EXISTS);
                return apiResponse;
            }

            var apiRequest = Helper.GetApiRequest();
            var cba_ServiceClient = ServiceReferences.ServiceManager.Get_CBASEC_ServiceClient();
            var cbaRequest = new ServiceReferences.CBASEC_ServiceReference.GetTransactionInfo_Request()
            {
                Transaction_ID = new Guid(paymentTransactionID),
                Company_ID = cerbero_CompanyId.Value,
                Correlation_ID = new Guid(apiRequest.RequestID),
                User_IPAddress = apiRequest.ClientIP
            };

            var getTransactionInfoResult = cba_ServiceClient.GetTransactionInfo(cbaRequest);
            if (!getTransactionInfoResult.Result_Data.Success)
            {
                apiResponse.SetMessageCode(MessageCodesPayment.ERR_CBA_GETTRANSACTIONINFO_FAILED);
                return apiResponse;
            }

            apiResponse.Body.TransactionInfo = MapTransactionInfo(getTransactionInfoResult.TransactionInfo);
            apiResponse.Success = true;

            return apiResponse;
        }

        [HttpDelete]
        public ApiResponse DeleteCreditCard(int creditCardID)
        {
            var apiRequest = Helper.GetApiRequest();

            var deleteCreditCardInternal = new DeleteCreditCardInternal();
            deleteCreditCardInternal.CreditCardID = creditCardID;
            deleteCreditCardInternal.CerberoToken = UserAuthSsoToken.CerberoToken;

            return ExecuteWorkflow<DeleteCreditCardInternal, bool>(deleteCreditCardInternal);
        }

        [HttpDelete]
        public ApiResponse DeleteDevice(int deviceId, Aruba.Business.DTO.Enums.DeviceType deviceType)
        {
            var apiRequest = Helper.GetApiRequest();

            var deleteDeviceInternal = new DeleteDeviceInternal
            {
                DeviceId = deviceId,
                DeviceType = deviceType,
                CerberoToken = UserAuthSsoToken.CerberoToken,
                AddressIp = Helper.GetApiRequest().ClientIP
            };

            return ExecuteWorkflow<DeleteDeviceInternal, bool>(deleteDeviceInternal);
        }

        public ApiResponse<CompanyPaymentType[]> GetPaymentTypes(string companyCode, string orderCode = null)
        {
            var response = new ApiResponse<CompanyPaymentType[]>() { Success = false };
            var request = Helper.GetApiRequest();
            var paymentTypes = new List<CompanyPaymentType>();

            try
            {
                var readModel = new COMM_ReadModelInterface(UserContext);
                paymentTypes = readModel.GetCompanyPaymentType(companyCode, true, null, null, true);
            }
            catch (Exception e)
            {
                return new ApiResponse<CompanyPaymentType[]>(MessageCodesOrder.ERR_ORDER_PAYMENT_TYPES_FETCH_FAILED)
                {
                    ExceptionMessage = e.ToString()
                };
            }
            response.Body = paymentTypes.ToArray();
            response.Success = true;
            return response;
        }

        public ApiResponse<CompanyPaymentType[]> GetPaymentTypesByServiceType(int serviceTypes)
        {
            var response = new ApiResponse<CompanyPaymentType[]>() { Success = false };
            var request = Helper.GetApiRequest();
            var paymentTypes = new List<CompanyPaymentType>();

            try
            {
                var readModel = new COMM_ReadModelInterface(UserContext);
                var technoReadModel = new TECHNO_COMM_ReadModelInterface(UserContext);
                paymentTypes = readModel.GetCompanyPaymentType(UserContext.CompanyCode, true, null, null, true);

                var authInfo = new AUTH_ReadModelInterface(UserContext);
                var customerInfo = authInfo.GetCustomerInfo(UserContext.UserName);

                if (customerInfo != null)
                {
                    if (customerInfo.CloudCompanyId.HasValue && customerInfo.CloudCompanyId.Value != 1 && customerInfo.ParentCloudCompanyId != 1)
                    {
                        paymentTypes.RemoveAll(e => e.PaymentTypeID != (int)Business.ReadModel.Enums.PaymentType.CreditCard
                                                && e.PaymentTypeID != (int)Business.ReadModel.Enums.PaymentType.PayPal
                                                && e.PaymentTypeID != (int)Business.ReadModel.Enums.PaymentType.WireTransfer);
                    }
                }
                if(serviceTypes== 7)
                {
                    var technorailDal = new ArubaTechnorailDAL();
                    var orderList = technorailDal.ArubaTechnorailContext.USP_GetOrdersForCloud(null, customerInfo.Username, null, null).FirstOrDefault();
                    var articleIds = orderList.ArticleIDs.Split(',');
                    foreach (var article in articleIds)
                    {
                        var result = technoReadModel.Get_CloudArticoliCreditoExtra_ByID(article.ToString());
                        if (result != null && (result.DescrizioneArt == "ArubaCloud Start" || result.DescrizioneArt == "ArubaCloud Start PRO"))
                            paymentTypes.RemoveAll(e => e.PaymentTypeID != (int)Business.ReadModel.Enums.PaymentType.CreditCard
                                                    && e.PaymentTypeID != (int)Business.ReadModel.Enums.PaymentType.PayPal);
            }
                }
               
                
            }
            catch (Exception e)
            {
                return new ApiResponse<CompanyPaymentType[]>(MessageCodesOrder.ERR_ORDER_PAYMENT_TYPES_FETCH_FAILED)
                {
                    ExceptionMessage = e.ToString()
                };
            }
            response.Body = paymentTypes.ToArray();
            response.Success = true;
            return response;
        }

        public ApiResponse<CompanyPaymentType[]> GetPaymentTypesAdmin(string companyCode, string orderCode = null)
        {
            var response = new ApiResponse<CompanyPaymentType[]>() { Success = false };
            var request = Helper.GetApiRequest();
            var paymentTypes = new List<CompanyPaymentType>();

            try
            {
                var readModel = new COMM_ReadModelInterface(UserContext);
                paymentTypes = readModel.GetCompanyPaymentType(companyCode, true, null, null, null);
            }
            catch (Exception e)
            {
                return new ApiResponse<CompanyPaymentType[]>(MessageCodesOrder.ERR_ORDER_PAYMENT_TYPES_FETCH_FAILED)
                {
                    ExceptionMessage = e.ToString()
                };
            }
            response.Body = paymentTypes.ToArray();
            response.Success = true;
            return response;
        }

        public ApiResponse<int> PostPayment(Aruba.Business.DTO.Payment paymentDTO)
        {
            return ExecuteWorkflow<Aruba.Business.DTO.Payment, int>(paymentDTO, new PostPaymentValidator(this));
        }

        public ApiResponse<PaymentInfoResult> GetPayments(string customerCode = null, string orderCode = null, string transactionID = null,
                                string paymentStatusIDs = null, string paymentTypeCode = null, string paymentTypeSubCode = null,
                                DateTime? paymentDateUtcBegin = null, DateTime? paymentDateUtcEnd = null,
                                int? paymentID = null, string companyCode = null, string currencyCode = null,
                                decimal? amount = null, decimal? amountFrom = null, decimal? amountTo = null,
                                int? currentPage = null, int? pageSize = null)
        {
            var response = new ApiResponse<PaymentInfoResult> { Success = false };

            var request = Helper.GetApiRequest();
            if (request == null)
                return response;

            var paymentResult = new PaymentInfoResult();

            try
            {
                var readModel = new COMM_ReadModelInterface(UserContext);
                paymentResult = readModel.GetPayments(customerCode, orderCode, transactionID, paymentStatusIDs, paymentTypeCode, paymentTypeSubCode,
                                paymentDateUtcBegin, paymentDateUtcEnd,
                                paymentID, companyCode, currencyCode,
                                amount, amountFrom, amountTo,
                                currentPage, pageSize);
            }
            catch (Exception e)
            {
                return new ApiResponse<PaymentInfoResult>(MessageCodesPayment.ERR_GET_PAYMENTS_FAILED)
                {
                    ExceptionMessage = e.ToString()
                };
            }

            response.Body = paymentResult;
            response.Success = true;

            return response;
        }

        public ApiResponse<Aruba.Business.ReadModel.Payment> GetPaymentDetails(int paymentID)
        {
            var response = new ApiResponse<Aruba.Business.ReadModel.Payment> { Success = false };

            var request = Helper.GetApiRequest();
            if (request == null)
                return response;

            var payment = new Aruba.Business.ReadModel.Payment();

            try
            {
                var readModel = new COMM_ReadModelInterface(UserContext);
                payment = readModel.GetPaymentDetail(paymentID);
            }
            catch (Exception e)
            {
                return new ApiResponse<Aruba.Business.ReadModel.Payment>(MessageCodesPayment.ERR_GET_PAYMENT_FAILED.AddPar(paymentID))
                {
                    ExceptionMessage = e.ToString(),
                    Success = false
                };
            }

            response.Body = payment;
            response.Success = true;

            return response;
        }

        public ApiResponse<CompanyPaymentCondition[]> GetPaymentConditions(string companyCode, string companyPaymentConditionCode = null, bool? isDefault = null)
        {
            var response = new ApiResponse<CompanyPaymentCondition[]>() { Success = false };
            var request = Helper.GetApiRequest();
            var paymentConditions = new List<CompanyPaymentCondition>();

            try
            {
                var readModel = new COMM_ReadModelInterface(UserContext);
                paymentConditions = readModel.GetCompanyPaymentCondition(companyCode, companyPaymentConditionCode, isDefault);
            }
            catch (Exception e)
            {
                return new ApiResponse<CompanyPaymentCondition[]>(MessageCodesOrder.ERR_ORDER_COMPANY_PAYMENT_CONDITIONS_FETCH_FAILED)
                {
                    ExceptionMessage = e.ToString()
                };
            }
            response.Body = paymentConditions.ToArray();
            response.Success = true;
            return response;
        }

        public ApiResponse<int> PostPaymentFile(Aruba.Business.DTO.PaymentFile paymentFile)
        {
            var response = new ApiResponse<int>() { Success = false };

            try
            {
                //Validate the file before storing it
                try
                {
                    PostPaymentFileValidator objValidator = new PostPaymentFileValidator(this);
                    objValidator.Validate(paymentFile);
                }
                catch (WorkflowOperationException ex)
                {
                    response.Success = false;
                    response.SetMessageCode(ex.MessageCode);
                    response.ExceptionMessage = ex.ToString();

                    return response;

                }

                //We need to store the file on a network share and if sucessful then call the WF

                int companyID = UserContext.CompanyID;
                string filePath = Path.Combine(ConfigurationManager.AppSettings["PaymentFileStoragePath"], companyID.ToString());

                //Check if the directory exists locally if not create it ,else store in existing

                if (!Directory.Exists(filePath))
                {
                    Directory.CreateDirectory(filePath);
                }

                string filename = Path.Combine(filePath, paymentFile.Filename);
                File.WriteAllBytes(filename, paymentFile.Contents);
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.SetMessageCode(MessageCodesPayment.ERR_PAYMENT_POSTPAYMENTFILE_STORAGE_FAILED);
                response.ExceptionMessage = ex.ToString();
                return response;
            }

            //if the file is stored sucessfully then
            try
            {
                //Calling the workflow without the validator , as it has already been validated before
                response = ExecuteWorkflow<Aruba.Business.DTO.PaymentFile, int>(paymentFile, null);
            }
            catch (WorkflowOperationException wex)
            {
                response.Success = false;
                response.SetMessageCode(wex.MessageCode);
                response.ExceptionMessage = wex.SystemException.ToStringEx();
                return response;
            }

            response.Success = true;
            return response;
        }

        public ApiResponse<PaymentFileType[]> GetPaymentFileTypes()
        {
            var response = new ApiResponse<PaymentFileType[]>() { Success = false };
            var request = Helper.GetApiRequest();
            var paymentFileTypes = new List<PaymentFileType>();

            try
            {
                var readModel = new COMM_ReadModelInterface(UserContext);
                paymentFileTypes = readModel.GetPaymentFileTypes();
            }
            catch (WorkflowOperationException wex)
            {
                response.Success = false;
                response.SetMessageCode(wex.MessageCode);
                response.ExceptionMessage = wex.SystemException.ToStringEx();
                return response;
            }

            response.Body = paymentFileTypes.ToArray();
            response.Success = true;
            return response;
        }

        public ApiResponse<PaymentFileInfoResult> GetPaymentFiles(int? paymentFileStatusID = null,
                                                           int? paymentFileTypeID = null,
                                                           DateTime? uploadedSinceUtc = null,
                                                           int? currentPage = null,
                                                           int? pageSize = null)
        {
            var response = new ApiResponse<PaymentFileInfoResult>() { Success = false };
            var request = Helper.GetApiRequest();

            try
            {
                var readModel = new COMM_ReadModelInterface(UserContext);
                response.Body = readModel.GetPaymentFiles(paymentFileStatusID, paymentFileTypeID, uploadedSinceUtc, currentPage, pageSize);
            }
            catch (Exception e)
            {
                return new ApiResponse<PaymentFileInfoResult>(MessageCodesPayment.ERR_PAYMENT_GETPAYMENTFILES_FAILED)
                {
                    ExceptionMessage = e.ToString()
                };
            }

            response.Success = true;
            return response;
        }

        public ApiResponse<EnabledDevicesForPayment> GetDevicesForAutomaticPayments()
        {
            var response = new ApiResponse<EnabledDevicesForPayment> { Success = false };

            try
            {
                var cba = ServiceReferences.ServiceManager.Get_CBASEC_ServiceClient();
                var request = new ServiceReferences.CBASEC_ServiceReference.GetDevices_Request
                {
                    Company_ID = UserContext.CompanyID,
                    Correlation_ID = new Guid(),
                    UserType_ID = 0,
                    User_IPAddress = HttpContext.Current.Request.ServerVariables["HTTP_X_FORWARDED_FOR"] ?? HttpContext.Current.Request.ServerVariables["REMOTE_ADDR"],
                    User_Login = UserContext.UserName
                };
                var devices = cba.GetDevices(request);

                if (!devices.Result_Data.Success)
                {
                    if (devices.Result_Data.Code == 2012)
                    {
                        response.Success = true;
                        response.Body = new EnabledDevicesForPayment { Devices = new List<EnabledDevice>() };
                        return response;
                    }
                    else
                    {
                        throw new Exception(devices.Result_Data.Message);
                    }
                }

                response.Success = true;
                List<EnabledDevice> enabledDevices = new List<EnabledDevice>();
                if (devices.Cards != null)
                    enabledDevices.AddRange(devices.Cards.Select(c => new EnabledDevice { ID = c.ID, DeviceType = (int)Aruba.Business.DTO.Enums.DeviceType.CreditCard, Name = string.Format("{0} {1}", c.Description, c.TokenMasked) }));
                if (devices.PayPalAgreements != null)
                    enabledDevices.AddRange(devices.PayPalAgreements.Select(c => new EnabledDevice { ID = c.ID, DeviceType = (int)Aruba.Business.DTO.Enums.DeviceType.PayPal, Name = string.Format("PAYPAL {0}", c.Login) }));

                response.Body = new EnabledDevicesForPayment
                {
                    Devices = enabledDevices
                };

            }
            catch (Exception e)
            {
                return new ApiResponse<EnabledDevicesForPayment>(MessageCodesPayment.ERR_PAYMENT_GETDEVICES_FAILED)
                {
                    ExceptionMessage = e.ToString()
                };
            }
            return response;
        }

        [HttpGet]
        public ApiResponse<List<CustomerPaymentDevice>> GetCustomerDevices(bool enrichProviderData = false)
        {
            var response = new ApiResponse<List<CustomerPaymentDevice>> { Success = false };

            try
            {
                var technoReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);

                var cba = ServiceReferences.ServiceManager.Get_CBASEC_ServiceClient();
                var request = new ServiceReferences.CBASEC_ServiceReference.GetDevices_Request
                {
                    Company_ID = UserContext.CompanyID,
                    Correlation_ID = new Guid(),
                    //if Provider is CLOUD || CLOUD_RSCST then UserType_ID is 4 and we login with ProviderLogin
                    UserType_ID = UserContext.IsCloudUser() ? 4 : 0, 
                    User_Login = UserContext.IsCloudUser() ? UserContext.ProviderLogin : UserContext.UserName, 
                    User_IPAddress = HttpContext.Current.Request.ServerVariables["HTTP_X_FORWARDED_FOR"] ?? HttpContext.Current.Request.ServerVariables["REMOTE_ADDR"],
                    Request_Data = new ServiceReferences.CBASEC_ServiceReference.GetDevices_RequestData {
                        EnrichProviderData = enrichProviderData, //If EnrichProviderData is true, the Balance and (Overdraft)Limit are returned set to their current values, otherwise these data are returned set to 0.0
                    }
                };
                var devices = cba.GetDevices(request);

                if (!devices.Result_Data.Success)
                {
                    if (devices.Result_Data.Code == 2012 || devices.Result_Data.Code == 2013)
                    {
                        response.Success = true;
                        response.Body = new List<CustomerPaymentDevice>();
                        return response;
                    }
                    else
                    {
                        throw new Exception(devices.Result_Data.Message);
                    }
                }

                response.Success = true;
                var enabledDevices = new List<CustomerPaymentDevice>();

                if (devices.Mandates != null)
                    enabledDevices.AddRange(devices.Mandates.Select(c => new CustomerPaymentDevice
                    {
                        ID = c.ID,
                        DeviceType = Business.ReadModel.Enums.DeviceType.Sdd,
                        Name = string.Format("{0}", c.IBANMasked),
                        ExpireDate = null,
                        TokenMasked = c.IBANMasked,
                        ProviderName = "CONTO CORRENTE",
                        ServiceCount = technoReadModelInterface.GetCustomerDeviceServices(c.ID, Business.ReadModel.Enums.DeviceType.Sdd).Count,
                        Status = TECHNO_SERV_ReadModelInterface.GetPaymentDeviceStatus(c.State),
                        AccountHolder = c.DebitorName,
                        IbanTrusted = c.IbanTrusted
                    }));

                if (devices.Cards != null)
                    enabledDevices.AddRange(devices.Cards.Select(c => new CustomerPaymentDevice
                    {
                        ID = c.ID,
                        DeviceType = Business.ReadModel.Enums.DeviceType.CreditCard,
                        Name = string.Format("{0} {1}", c.Description, c.TokenMasked),
                        ExpireDate = c.TokenExpiryDate,
                        TokenMasked = c.TokenMasked,
                        ProviderName = c.Description,
                        ServiceCount = technoReadModelInterface.GetCustomerDeviceServices(c.ID, Business.ReadModel.Enums.DeviceType.CreditCard).Count,
                        Status = TECHNO_SERV_ReadModelInterface.GetPaymentDeviceStatus(c.State),
                        AuthenticationAmount = c.AuthenticationAmount
                    }));

                if (devices.PayPalAgreements != null)
                    enabledDevices.AddRange(devices.PayPalAgreements.Select(c => new CustomerPaymentDevice
                    {
                        ID = c.ID,
                        DeviceType = Business.ReadModel.Enums.DeviceType.PayPal,
                        Name = string.Format("PAYPAL {0}", c.Login),
                        ExpireDate = null,
                        TokenMasked = c.Login,
                        ProviderName = "PAYPAL",
                        ServiceCount = technoReadModelInterface.GetCustomerDeviceServices(c.ID, Business.ReadModel.Enums.DeviceType.PayPal).Count,
                        Status = TECHNO_SERV_ReadModelInterface.GetPaymentDeviceStatus(c.State)
                    }));

                if (devices.IngenicoTokens != null)
                    enabledDevices.AddRange(devices.IngenicoTokens.Select(c => new CustomerPaymentDevice
                    {
                        ID = c.ID,
                        DeviceType = Business.ReadModel.Enums.DeviceType.Ingenico,
                        Name = string.Format("{0}", c.Description),
                        ExpireDate = c.ExpiryDate,
                        TokenMasked = c.Description,
                        ProviderName = c.Description,
                        ServiceCount = technoReadModelInterface.GetCustomerDeviceServices(c.ID, Business.ReadModel.Enums.DeviceType.Ingenico).Count,
                        Status = TECHNO_SERV_ReadModelInterface.GetPaymentDeviceStatus(c.State),
                        AuthenticationAmount = c.AuthenticationAmount
                    }));


                if (devices.ArubaCloudWallets != null) {

                    bool? isTrial = null;
                    if (enrichProviderData) {
                        var cloudReadModelInterface = new TECHNO_CLOUD_ReadModelInterface(UserContext);
                        isTrial = cloudReadModelInterface.IsTrialUser();
                    }

                    enabledDevices.AddRange(devices.ArubaCloudWallets.Select(c => new CustomerPaymentDevice
                    {
                        ID = c.ID,
                        DeviceType = Business.ReadModel.Enums.DeviceType.WalletArubaCloud,
                        Name = "Wallet",
                        ExpireDate = null,
                        TokenMasked = c.AccountCloud_Masked,
                        ProviderName = "CLOUD WALLET",
                        ServiceCount = technoReadModelInterface.GetCustomerDeviceServices(c.ID, Business.ReadModel.Enums.DeviceType.WalletArubaCloud).Count,
                        Status = TECHNO_SERV_ReadModelInterface.GetPaymentDeviceStatus(c.State),
                        WalletAmount = Math.Round(c.Balance.ToDecimal(), 2),
                        WalletOvedraftLimit = Math.Round(c.Limit.ToDecimal(), 2),
                        IsTrial = isTrial
                    }));
                }

                response.Body = enabledDevices;

            }
            catch (Exception e)
            {
                return new ApiResponse<List<CustomerPaymentDevice>>(MessageCodesPayment.ERR_PAYMENT_GETDEVICES_FAILED)
                {
                    ExceptionMessage = e.ToString()
                };
            }
            return response;
        }

        [HttpGet]
        public ApiResponse<CustomerDeviceInfo> GetCustomerDeviceInfo(int deviceID, DTO.Enums.DeviceType deviceType)
        {
            var result = new ApiResponse<CustomerDeviceInfo> { Success = false };

            try
            {
                var technoReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
                var customerDevice = technoReadModelInterface.GetCustomerDeviceInfo(deviceID, deviceType);
                result.Body = customerDevice;

            }
            catch (Exception e)
            {
                return new ApiResponse<CustomerDeviceInfo>(MessageCodesPayment.ERR_PAYMENT_GETDEVICE_FAILED)
                {
                    ExceptionMessage = e.ToString()
                };
            }

            return result;
        }



        [HttpGet]
        public ApiResponse<List<CustomerDeviceService>> GetCustomerDeviceServices(int deviceId, DeviceType deviceType)
        {
            var response = new ApiResponse<List<CustomerDeviceService>> { Success = true };

            try
            {
                var technoReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
                var technoServerReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);
                var cloudReadModelInterface = new TECHNO_CLOUD_ReadModelInterface(UserContext);
                var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
                var connectivityReadModelInterface = new CONNECTIVITY_ReadModelInterface(UserContext);
                var cba = ServiceReferences.ServiceManager.Get_CBASEC_ServiceClient();
                var request = new ServiceReferences.CBASEC_ServiceReference.GetDevices_Request
                {
                    Company_ID = UserContext.CompanyID,
                    Correlation_ID = new Guid(),
                    UserType_ID = 0,
                    User_IPAddress = HttpContext.Current.Request.ServerVariables["HTTP_X_FORWARDED_FOR"] ?? HttpContext.Current.Request.ServerVariables["REMOTE_ADDR"],
                    User_Login = UserContext.UserName
                };
                var devices = cba.GetDevices(request);
                if (!devices.Result_Data.Success)
                {
                    throw new Exception(devices.Result_Data.Message);
                }
                if ((deviceType == DeviceType.CreditCard && devices.Cards.SingleOrDefault(c => c.ID == deviceId) == null) ||
                    (deviceType == DeviceType.Ingenico && devices.IngenicoTokens.SingleOrDefault(c => c.ID == deviceId) == null) ||
                    (deviceType == DeviceType.PayPal && devices.PayPalAgreements.SingleOrDefault(c => c.ID == deviceId) == null) ||
                    (deviceType == DeviceType.Sdd && devices.Mandates.SingleOrDefault(c => c.ID == deviceId) == null)
                    )
                {
                    throw new InvalidOperationException();
                }


                var list = technoReadModelInterface.GetCustomerDeviceServices(deviceId, deviceType);
                list.ForEach(s =>
                {
                    if (s.ServiceType == ServiceType.CloudComputing)
                    {
                        var cloudDetails = cloudReadModelInterface.GetCloudDetailsEntity(UserContext.UserName);
                        if (cloudDetails != null)
                            s.ServiceName = cloudDetails.Username;
                    }
                    if (s.ServiceType == ServiceType.Office365)
                    {
                        var officeDetails = deliveryReadModelInterface.GetOffice365ServiceDetail(s.ServiceId);
                        if (officeDetails != null)
                        {
                            s.ServiceName = officeDetails.PrimaryDomainName;
                            s.ExpireDate = officeDetails.ExpirationDate;
                        }
                    }
                    if (s.ServiceType == ServiceType.DedicatedServer)
                    {
                        var serverDetails = technoServerReadModelInterface.GetDedicatedServerDetails(s.ServiceId);
                        if (serverDetails != null)
                        {
                            s.ServiceName = serverDetails.Name;
                            s.ExpireDate = serverDetails.ExpiringOnUTC;
                        }
                    }
                    if (s.ServiceType == ServiceType.Housing)
                    {
                        var housingDetails = technoServerReadModelInterface.GetHousingDetails(s.ServiceId);
                        if (housingDetails != null)
                        {
                            s.ServiceName = housingDetails.Name;
                            s.ExpireDate = housingDetails.ExpiringOnUTC;
                        }
                    }

                    if (s.ServiceType == ServiceType.Fiber)
                    {
                        var fiberDetails = connectivityReadModelInterface.GetFiberService(UserContext.UserName, s.ServiceId, Helper.GetApiRequest().ClientIP);
                        if (fiberDetails != null)
                        {
                            if (fiberDetails.ActivationAddress != null)
                            {
                                var address = fiberDetails.ActivationAddress;
                                s.ServiceName = $"{address.ZipCode} {address.City}, {address.Address}, {address.AddressNumber}";
                            }
                            s.ExpireDate = fiberDetails.ExpireDate;
                        }
                    }
                });

                response.Body = list;

            }
            catch (InvalidOperationException e)
            {
                return new ApiResponse<List<CustomerDeviceService>>(MessageCodesPayment.ERR_PAYMENT_GETDEVICESERVICES_WRONG_OWNER)
                {
                    ExceptionMessage = e.ToString()
                };
            }
            catch (Exception e)
            {
                return new ApiResponse<List<CustomerDeviceService>>(MessageCodesPayment.ERR_PAYMENT_GETDEVICESERVICES_FAILED)
                {
                    ExceptionMessage = e.ToString()
                };
            }
            return response;
        }


        public ApiResponse<bool> PutAutomaticRenewal(AutomaticRenewal autoRenewal)
        {
            var response = new ApiResponse<bool> { Success = false };

            try
            {
                autoRenewal.AddressIp = Helper.GetApiRequest().ClientIP;
                autoRenewal.Quantity = 1;
                autoRenewal.UserType = Business.DTO.Enums.UserType.Login;

                return ExecuteWorkflow<AutomaticRenewal, bool>(autoRenewal);

            }
            catch (WorkflowOperationException wex)
            {
                response.SetMessageCode(wex.MessageCode);
                response.ExceptionMessage = wex.SystemException.ToStringEx();
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesPayment.ERR_PAYMENT_PUTAUTOMATICRENEWAL_FAILED);
                response.ExceptionMessage = ex.ToStringEx();
            }
            return response;
        }

        [HttpPut]
        public ApiResponse<bool> PutReplaceDevicePayment(ReplaceDevicePayment replaceDevicePayment)
        {
            var response = new ApiResponse<bool> { Success = false };

            try
            {
                PutReplaceDevicePaymentValidator validator = new PutReplaceDevicePaymentValidator(this);
                validator.Validate(replaceDevicePayment);

                ReplaceDevicePaymentInternal internalModel = new ReplaceDevicePaymentInternal(replaceDevicePayment);

                internalModel.Company = UserContext.CompanyID;
                internalModel.AddressIp = Helper.GetApiRequest().ClientIP;
                internalModel.UserType = Business.DTO.Enums.UserType.Login;
                internalModel.UserLogin = UserContext.UserName;
                internalModel.CerberoToken = UserAuthSsoToken.CerberoToken;

                return ExecuteWorkflow<ReplaceDevicePayment, bool>(internalModel);

            }
            catch (WorkflowOperationException wex)
            {
                response.SetMessageCode(wex.MessageCode);
                response.ExceptionMessage = wex.SystemException.ToStringEx();
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesPayment.ERR_PAYMENT_REPLACEDEVICEPAYMENT_FAILED);
                response.ExceptionMessage = ex.ToStringEx();
            }
            return response;
        }

        private Business.ReadModel.TransactionInfo MapTransactionInfo(ServiceReferences.CBASEC_ServiceReference.TransactionInfo transaction)
        {
            var result = default(Business.ReadModel.TransactionInfo);

            if (transaction != null)
            {
                result = new Business.ReadModel.TransactionInfo()
                {
                    ID = transaction.ID,
                    Success = transaction.Success,
                    State = transaction.State.ToString(),
                    Username = transaction.Username,
                    Company_ID = transaction.Company_ID,
                    UserType_ID = transaction.UserType_ID,
                    ProductType_ID = transaction.ProductType_ID,
                    User_Certified = transaction.User_Certified,
                    Holder = transaction.Holder,
                    Amount = transaction.Amount,
                    Currency = ServiceReferences.ServiceManager.Get_CurrencyCode_From_CBA_Currency(transaction.Currency),
                    Order_ID = transaction.Order_ID,
                    Description = transaction.Description,
                    CustomInfo = transaction.CustomInfo,
                    Paid_Date = transaction.Paid_Date,
                    AutomaticPayment = transaction.AutomaticPayment,
                    TestPayment = transaction.TestPayment,
                    Date_Ins = transaction.Date_Ins,
                    User_Ins = transaction.User_Ins,
                    Date_Mod = transaction.Date_Mod,
                    User_Mod = transaction.User_Mod,
                };

                if (transaction.TransactionInfo_Items != null)
                {
                    result.TransactionInfo_Items = new List<Business.ReadModel.TransactionInfo_Item>();
                    foreach (var item in transaction.TransactionInfo_Items)
                    {
                        var transactionInfo_Item = new Business.ReadModel.TransactionInfo_Item()
                        {
                            ID = item.ID,
                            State = item.State.ToString(),
                            Provider = item.Provider.ToString(),
                            Device = item.Device.ToString(),
                            Device_ID = item.Device_ID,
                            Amount = item.Amount,
                            ShopTransactionId = item.ShopTransactionId,
                            BankTransactionId = item.BankTransactionId,
                            Paid_Date = item.Paid_Date,
                            Error_Code = item.Error_Code,
                            Error_Message = item.Error_Message,
                            Date_Ins = item.Date_Ins,
                            User_Ins = item.User_Ins,
                            Date_Mod = item.Date_Mod,
                            User_Mod = item.User_Mod,
                        };
                        result.TransactionInfo_Items.Add(transactionInfo_Item);
                    }
                }
            }

            return result;
        }


        private Business.ReadModel.TransactionInfo MapTransactionInfo(ServiceReferences.CBA_ServiceReference.TransactionInfo transaction)
        {
            var result = default(Business.ReadModel.TransactionInfo);

            if (transaction != null)
            {
                result = new Business.ReadModel.TransactionInfo()
                {
                    ID = transaction.ID,
                    Success = transaction.Success,
                    State = transaction.State.ToString(),
                    Username = transaction.Username,
                    Company_ID = transaction.Company_ID,
                    UserType_ID = transaction.UserType_ID,
                    ProductType_ID = transaction.ProductType_ID,
                    User_Certified = transaction.User_Certified,
                    Holder = transaction.Holder,
                    Amount = transaction.Amount,
                    Currency = ServiceReferences.ServiceManager.Get_CurrencyCode_From_CBA_Currency(transaction.Currency),
                    Order_ID = transaction.Order_ID,
                    Description = transaction.Description,
                    CustomInfo = transaction.CustomInfo,
                    Paid_Date = transaction.Paid_Date,
                    AutomaticPayment = transaction.AutomaticPayment,
                    TestPayment = transaction.TestPayment,
                    Date_Ins = transaction.Date_Ins,
                    User_Ins = transaction.User_Ins,
                    Date_Mod = transaction.Date_Mod,
                    User_Mod = transaction.User_Mod,
                };

                if (transaction.TransactionInfo_Items != null)
                {
                    result.TransactionInfo_Items = new List<Business.ReadModel.TransactionInfo_Item>();
                    foreach (var item in transaction.TransactionInfo_Items)
                    {
                        var transactionInfo_Item = new Business.ReadModel.TransactionInfo_Item()
                        {
                            ID = item.ID,
                            State = item.State.ToString(),
                            Provider = item.Provider.ToString(),
                            Device = item.Device.ToString(),
                            Device_ID = item.Device_ID,
                            Amount = item.Amount,
                            ShopTransactionId = item.ShopTransactionId,
                            BankTransactionId = item.BankTransactionId,
                            Paid_Date = item.Paid_Date,
                            Error_Code = item.Error_Code,
                            Provider_Error_Code = item.Provider_Error_Code,
                            Error_Message = item.Error_Message,
                            Date_Ins = item.Date_Ins,
                            User_Ins = item.User_Ins,
                            Date_Mod = item.Date_Mod,
                            User_Mod = item.User_Mod,
                        };
                        result.TransactionInfo_Items.Add(transactionInfo_Item);
                    }
                }
            }

            return result;
        }

        private ApiResponse<GetPaymentTypeRedirectUrlResult> SetCreditCardPaymentUrl(
            IEnumerable<string> customInfo,
            bool register,
            ApiRequest apiRequest,
            CustomerInfo customerInfo,
            string cba_Description,
            int cba_ProductTypeId,
            Language cba_Language,
            OrderTotal orderInfo,
            ServiceReferences.CBA_ServiceReference.Currency? cba_Currency,
            CBA_ServiceClient cba_ServiceClient,
            string orderCode,
            string callbackUrl,
            int? daysOfSeniority,
            bool? use3DSecure,
            string riskAssessmentOperationId,
            decimal? authenticationAmount
        )
        {
            var result = new ApiResponse<GetPaymentTypeRedirectUrlResult>() { Success = false, Body = new GetPaymentTypeRedirectUrlResult() };
            var cba_holder = GetCBAHolder(customerInfo, apiRequest);

            var customInfoList = new List<string>();

            //Add the callbakUrl
            if (!string.IsNullOrWhiteSpace(callbackUrl) && !customInfo.Contains("FromCBA", StringComparer.InvariantCultureIgnoreCase))
            {
                customInfoList.Add("FromCBA");

                if (register)
                {
                    customInfoList.Add("addcard");
                }
                else
                {
                    customInfoList.Add("notaddcard");
                }

                customInfoList.Add(callbackUrl);
                customInfoList.Add("BANCASELLA");
            }
            customInfoList.AddRange(customInfo);

            var cbaRequest = GetHostedCheckoutCreateRequest(customInfoList, register, cba_Description, cba_ProductTypeId, cba_Language, orderInfo, cba_Currency, orderCode, callbackUrl, null,
                customerInfo, apiRequest, daysOfSeniority, riskAssessmentOperationId, authenticationAmount);
            cbaRequest.Request_Data.Provider = Provider.SELLA;
            cbaRequest.Request_Data.Sella = new HostedCheckoutCreateSella();

            //Set 3DSecure
            if (customerInfo.ContactData.CountryCode.ToUpper() != "IT" || use3DSecure == true)
            {
                cbaRequest.Request_Data.Sella.SecureType = 1;
            }

            var response = cba_ServiceClient.HostedCheckoutCreate(cbaRequest);
            if (HasCbaLoginNotEnabledException(cbaRequest, response))
            {
                throw new CbaLoginNotEnabledException();
            }

            if (!response.Result_Data.Success)
            {
                result.SetMessageCode(MessageCodesPayment.ERR_CBA_PAYANDREGISTERCREDITCARD_FAILED.AddPar(response.Result_Data.Message));
            }
            else
            {
                result.Body.Url = response.Payment_Url;
                result.Body.TransactionId = response.CBA_Transation_ID;
                result.Success = true;
            }

            return result;
        }

        private bool HasCbaLoginNotEnabledException(HostedCheckoutCreate_Request request, HostedCheckoutCreate_Response response)
        {
            return !response.Result_Data.Success && response.Result_Data.Code == 2013 && request.Request_Data.Tokenize;
        }

        private ApiResponse<GetPaymentTypeRedirectUrlResult> SetPayPalPaymentUrl(
            IEnumerable<string> customInfo,
            bool register,
            ApiRequest apiRequest,
            CustomerInfo customerInfo,
            string cba_Description,
            int cba_ProductTypeId,
            Language cba_Language,
            OrderTotal orderInfo,
            ServiceReferences.CBA_ServiceReference.Currency? cba_Currency,
            CBA_ServiceClient cba_ServiceClient,
            string orderCode,
            string returnUrl,
            string cancelUrl,
            int? daysOfSeniority,
            string riskAssessmentOperationId
        )
        {
            var result = new ApiResponse<GetPaymentTypeRedirectUrlResult>() { Success = false, Body = new GetPaymentTypeRedirectUrlResult() };
            var request = GetHostedCheckoutCreateRequest(customInfo, register, cba_Description, cba_ProductTypeId, cba_Language, orderInfo, cba_Currency, orderCode, returnUrl, cancelUrl,
                customerInfo, apiRequest, daysOfSeniority, riskAssessmentOperationId, null);
            request.Request_Data.Provider = Provider.PAYPAL;
            request.Request_Data.PayPal = new HostedCheckoutCreatePayPal() { CancelURL = cancelUrl, ReturnURL = returnUrl };

            Set_CBA_Request(request, apiRequest, UserContext.CompanyID);

            var response = cba_ServiceClient.HostedCheckoutCreate(request);
            if (HasCbaLoginNotEnabledException(request, response))
            {
                throw new CbaLoginNotEnabledException();
            }

            if (!response.Result_Data.Success)
            {
                result.SetMessageCode(MessageCodesPayment.ERR_CBA_GETPAYPALURL_FAILED.AddPar(response.Result_Data.Message));
            }
            else
            {
                result.Success = true;
                result.Body.Url = response.Payment_Url;
                result.Body.TransactionId = response.CBA_Transation_ID;
            }

            return result;
        }

        private ApiResponse<GetPaymentTypeRedirectUrlResult> SetIngenicoPaymentUrl(
            IEnumerable<string> customInfo,
            bool register,
            ApiRequest apiRequest,
            CustomerInfo customerInfo,
            string cba_Description,
            int cba_ProductTypeId,
            Language cba_Language,
            OrderTotal orderInfo,
            ServiceReferences.CBA_ServiceReference.Currency? cba_Currency,
            CBA_ServiceClient cba_ServiceClient,
            string callbackUrl,
            string variant,
            string orderCode,
            int? daysOfSeniority,
            List<Business.DTO.Enums.PaymentProductRestrict> paymentProductRestrict,
            string riskAssessmentOperationId,
            int? deviceId,
            decimal? authenticationAmount
        )
        {
            var result = new ApiResponse<GetPaymentTypeRedirectUrlResult>() { Success = false, Body = new GetPaymentTypeRedirectUrlResult() };

            var request = GetHostedCheckoutCreateRequest(customInfo, register, cba_Description, cba_ProductTypeId, cba_Language, orderInfo, cba_Currency, orderCode, callbackUrl, null,
                customerInfo, apiRequest, daysOfSeniority, riskAssessmentOperationId, authenticationAmount);
            request.Request_Data.Provider = Provider.INGENICO;
            request.Request_Data.Ingenico = new HostedCheckoutCreateIngenico()
            {
                ReturnURL = callbackUrl,
                Variant = variant,
                ShowResultPage = false,
            };

            if (deviceId.HasValue)
            {
                request.Request_Data.Ingenico.DeviceRestrictTo = new HostedCheckoutCreateIngenicoDevice()
                {
                    Device = Device.CREDITCARD,
                    Device_ID = deviceId
                };
            }

            if (paymentProductRestrict != null && paymentProductRestrict.Any())
            {
                request.Request_Data.Ingenico.PaymentProductGroupsRestrictTo = paymentProductRestrict.Select(p => (ServiceReferences.CBA_ServiceReference.PaymentProductGroup)p).ToArray();
            }

            Set_CBA_Request(request, apiRequest, UserContext.CompanyID);

            var response = cba_ServiceClient.HostedCheckoutCreate(request);
            if (HasCbaLoginNotEnabledException(request, response))
            {
                throw new CbaLoginNotEnabledException();
            }

            if (!response.Result_Data.Success)
            {
                result.SetMessageCode(MessageCodesPayment.ERR_CBA_GETINGENICOURL_FAILED.AddPar(response.Result_Data.Message));
            }
            else
            {
                result.Success = true;
                result.Body.Url = response.Payment_Url;
                result.Body.TransactionId = response.CBA_Transation_ID;
            }

            return result;
        }

        private HostedCheckoutCreate_Request GetHostedCheckoutCreateRequest(
            IEnumerable<string> customInfo,
            bool register,
            string cba_Description,
            int cba_ProductTypeId,
            Language cba_Language,
            OrderTotal orderInfo,
            ServiceReferences.CBA_ServiceReference.Currency? cba_Currency,
            string orderCode,
            string returnUrl,
            string cancelUrl,
            CustomerInfo customerInfo,
            ApiRequest apiRequest,
            int? daysOfSeniority,
            string riskAssessmentOperationId,
            decimal? authenticationAmount
        )
        {
            var cba_holder = GetCBAHolder(customerInfo, apiRequest);
            var custreadModelInterface = new CUST_ReadModelInterface(UserContext);
            var customer = custreadModelInterface.GetCBACustomerInfo(customerInfo);

            var result = new HostedCheckoutCreate_Request()
            {
                Correlation_ID = Guid.Parse(apiRequest.RequestID),
                Company_ID = UserContext.CompanyID,
                User_Secret = UserAuthSsoToken.CerberoToken,
                User_Login = apiRequest.ContextUsername,
                User_IPAddress = apiRequest.ClientIP,
                Request_Data = new HostedCheckoutCreate_RequestData()
                {
                    Amount = (orderInfo != null) ? orderInfo.TotalWithVat : 0M,
                    Currency = cba_Currency,
                    CustomInfo = customInfo.ToArray(),
                    Description = cba_Description,
                    Holder = cba_holder,
                    Language = cba_Language,
                    ProductTypeId = cba_ProductTypeId,
                    OrderId = orderCode,
                    Tokenize = register,
                    Customer = customer,
                    FraudFields = new FraudFields()
                    {
                        UserData = new List<FraudFieldsUserData>()
                        {
                            new FraudFieldsUserData()
                            {
                                Key = "DaysOfSeniority",
                                Value = daysOfSeniority.ToString()
                            }
                        }.ToArray(),
                        RiskAssessmentOperationId = riskAssessmentOperationId
                    }
                }
            };

            if (authenticationAmount.HasValue)
            {
                result.Request_Data.CardPaymentMethodSpecificInput = new CardPaymentMethodSpecificInputBase
                {
                    ThreeDSecure = new ThreeDSecureBase
                    {
                        AuthenticationAmount = authenticationAmount.Value
                    }
                };
            }

            return result;
        }

        private static void Set_CBA_Request(ServiceReferences.CBA_ServiceReference.CBA_Request cba_Request, ApiRequest apiRequest, int cerbero_CompanyId)
        {
            cba_Request.Company_ID = cerbero_CompanyId;
            cba_Request.Correlation_ID = new Guid(apiRequest.RequestID);
            cba_Request.User_IPAddress = apiRequest.ClientIP;
            cba_Request.User_Login = apiRequest.ContextUsername;
            cba_Request.UserType_ID = 0;
        }

        private static string GetCBAHolder(CustomerInfo customer, ApiRequest apiRequest)
        {
            var cba_Holder = apiRequest.ContextUsername;
            if (customer != null && customer.ContactData != null)
            {
                if (!string.IsNullOrWhiteSpace(customer.ContactData.BusinessName))
                {
                    cba_Holder = customer.ContactData.BusinessName;
                }
                else
                {
                    cba_Holder = customer.ContactData.LastName + " " + customer.ContactData.FirstName;
                }
            }

            return cba_Holder;
        }

        private IngenicoPaymentStatus MapPaymentStatus(HostedCheckoutStatus? paymentStatus)
        {
            if (paymentStatus.HasValue)
            {
                switch (paymentStatus.Value)
                {
                    case HostedCheckoutStatus.PAYMENT_CREATED:
                        return IngenicoPaymentStatus.Created;
                    case HostedCheckoutStatus.IN_PROGRESS:
                        return IngenicoPaymentStatus.In_Progress;
                    case HostedCheckoutStatus.NOT_FOUND:
                        return IngenicoPaymentStatus.NotFound;
                    default:
                        throw new NotSupportedException("paymentStatus not recognized: " + paymentStatus);
                }
            }
            else
            {
                return IngenicoPaymentStatus.NotFound;
            }
        }

        private static class CBA_Result_Codes
        {
            public const int Login_Not_Exists = 2012;
            public const int Login_AlreadyExists = 2011;
            public const int Account_AlreadyExists = 4002;
        }


        [HttpGet]
        public ApiResponse<byte[]> GetPrecompiledPaymentSlipForOrder(int orderId, string multiOrderId = null)
        {
            var response = new ApiResponse<byte[]> { Success = false };

            try
            {
                var validator = new GetPrecompiledPaymentSlipForOrderValidator(this);
                var orderToCheck = !string.IsNullOrWhiteSpace(multiOrderId) ? multiOrderId : orderId.ToString();
                validator.Validate(orderToCheck);

                var technoCommReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
                response.Body = technoCommReadModelInterface.GetPrecompiledPaymentSlipForOrder(orderId, multiOrderId);
                if (response.Body != null)
                {
                    response.Success = true;
                }
                return response;
            }
            catch (Exception e)
            {
                return new ApiResponse<byte[]>(MessageCodesPayment.ERR_PAYMENT_GETDEVICES_FAILED)
                {
                    ExceptionMessage = e.ToString()
                };
            }
        }

        [HttpGet]
        public ApiResponse<List<Aruba.Business.ReadModel.Enums.PaymentProductGroup>> GetAllowedPaymentTypes(string countryCode, PaymentCurrency currency, PaymentProvider paymentProvider, bool tokenize)
        {
            var response = new ApiResponse<List<Aruba.Business.ReadModel.Enums.PaymentProductGroup>> { Success = false };

            try
            {
                var commReadModelInterface = new COMM_ReadModelInterface(UserContext);
                response.Body = commReadModelInterface.GetAllowedPaymentTypes(countryCode, currency, paymentProvider, tokenize);
                response.Success = true;
                return response;
            }
            catch (Exception e)
            {
                return new ApiResponse<List<Aruba.Business.ReadModel.Enums.PaymentProductGroup>>(MessageCodesPayment.ERR_PAYMENT_GETALLOWEDPAYMENTTYPES_FAILED)
                {
                    ExceptionMessage = e.ToString()
                };
            }
        }

        [HttpGet]
        public ApiResponse<GetFraudRiskAssessmentResponse> GetFraudRiskAssessment([FromUri] GetFraudRiskAssessmentRequest data)
        {
            var response = new ApiResponse<GetFraudRiskAssessmentResponse> { Success = false };

            try
            {
                var apiRequest = Helper.GetApiRequest();
                var commReadModelInterface = new COMM_ReadModelInterface(UserContext);
                response.Body = commReadModelInterface.GetFraudRiskAssessment(data, apiRequest.ClientIP, apiRequest.AppName);
                response.Success = true;
                return response;
            }
            catch (Exception e)
            {
                return new ApiResponse<GetFraudRiskAssessmentResponse>(MessageCodesPayment.ERR_GETFRAUDRISKASSESSMENT_FAILED)
                {
                    ExceptionMessage = e.ToString()
                };
            }
        }

        [HttpGet]
        public ApiResponse<GetFraudRiskAssessmentResponse> GetFraudRiskAssessmentWithCache([FromUri] GetFraudRiskAssessmentRequest data)
        {
            var response = new ApiResponse<GetFraudRiskAssessmentResponse> { Success = false };

            try
            {
                var apiRequest = Helper.GetApiRequest();
                var commReadModelInterface = new COMM_ReadModelInterface(UserContext);
                response.Body = commReadModelInterface.GetFraudRiskAssessmentWithCache(data, apiRequest.ClientIP, apiRequest.AppName);
                response.Success = true;
                return response;
            }
            catch (Exception e)
            {
                return new ApiResponse<GetFraudRiskAssessmentResponse>(MessageCodesPayment.ERR_GETFRAUDRISKASSESSMENT_FAILED)
                {
                    ExceptionMessage = e.ToString()
                };
            }
        }

        [HttpPost]
        public ApiResponse<bool> SetRiskAssessmentOrder([FromBody] SetRiskAssessmentOrderRequest data)
        {
            var response = new ApiResponse<bool> { Success = false };

            try
            {
                var apiRequest = Helper.GetApiRequest();
                var commReadModelInterface = new COMM_ReadModelInterface(UserContext);
                response.Body = commReadModelInterface.RiskAssessmentAddOrder(data);
                response.Success = true;
                return response;
            }
            catch (Exception e)
            {
                return new ApiResponse<bool>(MessageCodesPayment.ERR_GETFRAUDRISKASSESSMENT_FAILED)
                {
                    ExceptionMessage = e.ToString()
                };
            }
        }

        public ApiResponse<ServiceAutomaticPaymentsAuthAmount> GetServiceAutomaticPaymentsAuthAmount(int serviceId, DTO.Enums.ServiceType serviceType)
        {
            var response = new ApiResponse<ServiceAutomaticPaymentsAuthAmount>();

            try
            {
                var commReadModelInterface = new COMM_ReadModelInterface(UserContext);

                response.Body = commReadModelInterface.GetServiceAutomaticPaymentsAuthAmount(serviceId, serviceType);
                response.Success = true;
            }
            catch (WorkflowOperationException wex)
            {
                response.SetMessageCode(wex.MessageCode);
                response.ExceptionMessage = wex.SystemException.ToStringEx();
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesPayment.ERR_PAYMENT_GETSERVICEAUTOMATICPAYMENTSAUTHAMOUNT_FAILED);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        [HttpPost]
        public ApiResponse<DeviceAutomaticPaymentsAuthorizationResult> PostDeviceAutomaticPaymentsAuthorization([FromBody] DeviceAutomaticPaymentsAuthorization request)
        {
            return ExecuteWorkflow<DeviceAutomaticPaymentsAuthorizationInternal, DeviceAutomaticPaymentsAuthorizationResult>(new DeviceAutomaticPaymentsAuthorizationInternal
            {
                AuthenticationAmount = request.AuthenticationAmount,
                CerberoToken = UserAuthSsoToken.CerberoToken,
                CustomInfo = request.CustomInfo,
                DeviceId = request.DeviceId,
                DeviceType = request.DeviceType,
                PARes = request.PARes,
                ReferenceTransaction = request.ReferenceTransaction,
                ReturnUrl = request.ReturnUrl,
                RiskAssessmentOperationId = request.RiskAssessmentOperationId,
                ServiceType = request.ServiceType
            });
        }

        public ApiResponse<DeviceAutomaticPaymentsAuthAmount> GetDeviceAutomaticPaymentsAuthAmount(int deviceId)
        {
            var response = new ApiResponse<DeviceAutomaticPaymentsAuthAmount>();

            try
            {
                var commReadModelInterface = new COMM_ReadModelInterface(UserContext);

                response.Body = commReadModelInterface.GetDeviceAutomaticPaymentsAuthAmount(deviceId);
                response.Success = true;
            }
            catch (WorkflowOperationException wex)
            {
                response.SetMessageCode(wex.MessageCode);
                response.ExceptionMessage = wex.SystemException.ToStringEx();
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesPayment.ERR_PAYMENT_GETDEVICEAUTOMATICPAYMENTSAUTHAMOUNT_FAILED);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        public ApiResponse<LoginAutomaticPaymentsAuthAmount> GetLoginAutomaticPaymentsAuthAmount()
        {
            var response = new ApiResponse<LoginAutomaticPaymentsAuthAmount>();

            try
            {
                var commReadModelInterface = new COMM_ReadModelInterface(UserContext);

                response.Body = commReadModelInterface.GetLoginAutomaticPaymentsAuthAmount(UserContext.UserName);
                response.Success = true;
            }
            catch (WorkflowOperationException wex)
            {
                response.SetMessageCode(wex.MessageCode);
                response.ExceptionMessage = wex.SystemException.ToStringEx();
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesPayment.ERR_PAYMENT_GETLOGINAUTOMATICPAYMENTSAUTHAMOUNT_FAILED);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        [HttpPost]
        public ApiResponse<CreateMandateSddResponse> PostCreateMandateSdd([FromBody] CreateMandateSddRequest request)
        {
            return ExecuteWorkflow<CreateMandateSddRequest, CreateMandateSddResponse>(request);
        }

        [HttpGet]
        public ApiResponse<DeviceInfoResponse<MandateDeviceInfoResponse>> GetSddDeviceInfo([FromUri] SddDeviceInfoRequest data)
        {
            var response = new ApiResponse<DeviceInfoResponse<MandateDeviceInfoResponse>>() { Success = false };

            try
            {
                var cba = ServiceReferences.ServiceManager.Get_CBASEC_ServiceClient();

                var request = new ServiceReferences.CBASEC_ServiceReference.GetDeviceInfo_Request
                {
                    Company_ID = UserContext.CompanyID,
                    Correlation_ID = data.Correlation_ID ?? Guid.NewGuid(),
                    User_IPAddress = HttpContext.Current.Request.ServerVariables["HTTP_X_FORWARDED_FOR"] ?? HttpContext.Current.Request.ServerVariables["REMOTE_ADDR"],
                    Provider = ServiceReferences.CBASEC_ServiceReference.Provider.FABRICK,
                    Device_ID = data.DeviceId,
                };


                ServiceReferences.CBASEC_ServiceReference.GetDeviceInfo_Response deviceInfoResponse = cba.GetDeviceInfo(request);

                if (!deviceInfoResponse.Result_Data.Success)
                {
                    throw new Exception(deviceInfoResponse.Result_Data.Message);
                }

                if (deviceInfoResponse.Device != null)
                {

                    if (data.IsCustomerRequest && !deviceInfoResponse.Device.Logins.Any(l => l.User_CBA == UserContext.UserName))
                    {
                        throw new UnauthorizedAccessException();
                    }

                    if (!(deviceInfoResponse.Device is ServiceReferences.CBASEC_ServiceReference.GetDeviceInfo_ResponseDeviceDataOfGetDeviceInfo_ResponseMandateInfox1hpqbwX))
                    {
                        throw new InvalidCastException("Can not cast SDD device metedata");
                    }

                    var device = (ServiceReferences.CBASEC_ServiceReference.GetDeviceInfo_ResponseDeviceDataOfGetDeviceInfo_ResponseMandateInfox1hpqbwX)deviceInfoResponse.Device;

                    response.Body = new DeviceInfoResponse<MandateDeviceInfoResponse>()
                    {
                        Description = device.Description,
                        ExpiryDate = device.ExpiryDate,
                        State = TECHNO_SERV_ReadModelInterface.GetPaymentDeviceStatus(device.State),
                        Metedata = new MandateDeviceInfoResponse()
                        {
                            CancelledDatetime = device.Metedata.CancelledDatetime,
                            ExpiredDatetime = device.Metedata.ExpiredDatetime,
                            DebitorName = device.Metedata.DebitorName,
                            DebitorIban = device.Metedata.DebitorIban,
                            MandateType = device.Metedata.MandateType,
                            LastRequestedPaymentDate = device.Metedata.LastRequestedPaymentDate,
                            PaymentFrequency = device.Metedata.PaymentFrequency,
                            PreSignedDocumentUrl = device.Metedata.PreSignedDocumentUrl,
                            StoredDatetime = device.Metedata.StoredDatetime,
                        }
                    };
                }

                response.Success = true;
            }
            catch (UnauthorizedAccessException ex)
            {
                return new ApiResponse<DeviceInfoResponse<MandateDeviceInfoResponse>>(MessageCodeAuth.ACCESS_FORBIDDEN)
                {
                    ExceptionMessage = ex.ToString(),
                };
            }

            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesPayment.ERR_PAYMENT_GETSDDDEVICEINFO_FAILED);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        [HttpPost]
        public ApiResponse<CancelPaymentOrderSDDResponse> CancelPaymentOrderSDD([FromBody] CancelPaymentOrderSDDRequest request)
        {
            return ExecuteWorkflow<CancelPaymentOrderSDDRequest, CancelPaymentOrderSDDResponse>(request);
        }

        [HttpGet]
        public ApiResponse<List<PSD2DeviceAlert>> GetPSD2Alerts([FromUri] GetPSD2AlertsRequest request)
        {
            var response = new ApiResponse<List<PSD2DeviceAlert>>() { Success = false };

            try
            {
                GetPSD2AlertsValidator validator = new GetPSD2AlertsValidator(this);
                validator.Validate(request);
                var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);
                List<PSD2DeviceAlert> alertList = new List<PSD2DeviceAlert>();

                List<DTO.Enums.PSD2AlertType> alertTypes = request.AlertTypes
                  .Split(',')
                  .ToList()
                  .ConvertAll(item =>
                  {
                      return (DTO.Enums.PSD2AlertType)Enum.Parse(typeof(DTO.Enums.PSD2AlertType), item);
                  });

                foreach (var alertType in alertTypes)
                {
                    var list = readModel.GetPSD2DeviceAlerts(UserContext.CompanyID, UserContext.UserName, Helper.GetApiRequest().ClientIP, alertType);
                    if (list != null)
                        alertList.AddRange(list);
                }

                response.Body = alertList.Count > 0 ? alertList : null;
                response.Success = true;
            }
            catch (Exception e)
            {
                return new ApiResponse<List<PSD2DeviceAlert>>(MessageCodesPayment.ERR_PAYMENT_GETPSD2ALERTS_FAILED)
                {
                    ExceptionMessage = e.ToString()
                };
            }

            return response;
        }

        [HttpGet]
        public ApiResponse<SddPaymentPermissionResponse> SddPaymentPermission([FromUri] SddPaymentPermissionRequest request)
        {
            var apiResponse = new ApiResponse<SddPaymentPermissionResponse>
            {
                Success = true,
                Body = new SddPaymentPermissionResponse()
                {
                    ForceFiscalDataCheck = false,
                    ForceFiscalDataCheckServiceList = null,
                    ForceIbanCheck = false,
                    SddPaymentAllowed = false
                }
            };

            if (string.IsNullOrWhiteSpace(request.Login))
            {
                return new ApiResponse<SddPaymentPermissionResponse>(MessageCodesOrder.ERR_PAYMENT_SDDPAYMENTPERMISSION_EMPTYLOGIN);
            }

            try
            {
                var technoCustReadmodelInterface = new TECHNO_CUST_ReadModelInterface(UserContext);
                var technorailCommReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
                var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);

                var loginId = technoCustReadmodelInterface.GetLoginFromAnagrafica(request.Login);

                if (!loginId.HasValue)
                {
                    return new ApiResponse<SddPaymentPermissionResponse>(MessageCodesOrder.ERR_PAYMENT_SDDPAYMENTPERMISSION_LOGINOTFOUND);
                }

                #region SddPaymentAllowed
                //check dc-services
                var checkUserEnableForDcServiceResult = technorailCommReadModelInterface.CheckUserEnableForDcService((int)loginId);
                if (checkUserEnableForDcServiceResult)
                {
                    apiResponse.Body.SddPaymentAllowed = true;
                }
                else
                {
                    //check fiber
                    var checkUserEnableForFiberServiceResult = technorailCommReadModelInterface.CheckUserEnableForFiberService((int)loginId);
                    if (checkUserEnableForFiberServiceResult)
                    {
                        apiResponse.Body.SddPaymentAllowed = true;
                    }
                }
                #endregion

                var loginHasFiberService = deliveryReadModelInterface.ForceIbanCheck(request.Login);

                apiResponse.Body.ForceIbanCheck = loginHasFiberService;

                //return always ForceFiscalDataCheck false for new directives
                //if (loginHasFiberService)
                //{
                //    var loginHasOnlyFiberServices = !technorailCommReadModelInterface.CheckUserEnableForDcService((int)loginId);

                //    apiResponse.Body.ForceFiscalDataCheck = loginHasOnlyFiberServices;
                //}

                if (request.IncludeForceFiscalDataServiceList)
                {
                    apiResponse.Body.ForceFiscalDataCheckServiceList = deliveryReadModelInterface.ForceFiscalDataCheckServices(request.Login);
                }
            }
            catch (Exception e)
            {
                apiResponse.Success = false;
                apiResponse.SetMessageCode(MessageCodesPayment.ERR_PAYMENT_SDDPAYMENTPERMISSION_FAILED);
                apiResponse.ExceptionMessage = e.ToString();
            }

            return apiResponse;
        }
    }
}