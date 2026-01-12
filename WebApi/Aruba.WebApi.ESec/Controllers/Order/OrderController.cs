using Aruba.Business.DTO;
using Aruba.Business.DTO.ESecurity;
using Aruba.Business.Entities.Mapping.Esecurity.Spid;
using Aruba.Business.Entities.Mapping.Esecurity.Spid.Interface;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.Esecurity;
using Aruba.Interfaces.Esecurity.Interfaces;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using System;
using System.Configuration;
using System.Web.Http;

namespace Aruba.WebApi.ESecurity.Controllers.Order
{
    public class OrderController : ApiControllerBase
    {
        private ISpidBusinessLayer spidBl;
        private ISubConservationBL subConservationBL;
        private readonly ISpidProvisioningProvider spidProvider;
        private readonly IProviderMapper _providerMapper;
        private readonly IBusinessMapper _businessMapper;

        private readonly string exentricaApiDomain = ConfigurationManager.AppSettings["Spid.ExentricaApiDomain"] ?? "";
        private readonly string exentricaApiUserName = ConfigurationManager.AppSettings["Spid.ExentricaApiUserName"] ?? "";
        private readonly string exentricaApiPassword = ConfigurationManager.AppSettings["Spid.ExentricaApiPassword"] ?? "";
        private readonly string conventionCodeImportBE = ConfigurationManager.AppSettings["Spid.Import.ConventionCodeImportBE"] ?? "";
        private readonly string conventionCodeRenewImportBE = ConfigurationManager.AppSettings["Spid.Import.ConventionCodeRenewImportBE"] ?? "";
        private readonly string daysBeforeExpire = ConfigurationManager.AppSettings["Spid.Renew.DaysBeforeExpire"] ?? "";
        private readonly SpidBusinessConfiguration _spidBlconfig;

        public OrderController()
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

            spidProvider = new ExentricaSpidProvider(
                                        _providerMapper,
                                        _businessMapper,
                                         exentricaApiDomain,
                                        exentricaApiUserName,
                                        exentricaApiPassword);

            _spidBlconfig = new SpidBusinessConfiguration(conventionCodeImportBE, conventionCodeRenewImportBE, spidRenewDaysLimit);
        }

        private void SetContext()
        {
            spidBl = new SPIDBL(_providerMapper, _businessMapper, UserContext, _spidBlconfig);
            subConservationBL = new SubConservationBL(UserContext);
        }

        public ApiResponse<ESecurityOrderResult> PostOrderESecurity([FromBody] CustomerOrder value, bool? validateOnly = null, int? idRivAna = null)
        {
            SetContext();

            var response = new ApiResponse<ESecurityOrderResult>() { Success = false };
            var orderHelper = new OrderHelper(spidBl, spidProvider, UserContext);

            try
            {
                // allineamento da spidBE dopo il login/registrazione, quando salvo l'ordine l'allineamento viene fatto nel WF di salvataggio
                if (   validateOnly.GetValueOrDefault() 
                    && orderHelper.ContainsSpidProduct(value)
                    && orderHelper.CheckOwner(value.Order.CustomerCode)
                )
                {
                    //Update SPID data on delivery database.
                    var respWf = ExecuteWorkflowEx<WFUpdateSpidDataFromProviderRequest, WFUpdateSpidServiceFromProviderResponse>(
                                 new WFUpdateSpidDataFromProviderRequest() { 
                                     IDAnagraficaTechnorail = Convert.ToInt32(value.Order.CustomerCode)
                                 },
                                 "Aruba.Workflow.ESecurity",
                                 "Aruba.Workflow.ESecurity.Spid.WFUpdateSpidServiceFromProvider",
                                 false);

                    string errorMessage = string.Empty;

                    if (respWf == null)
                        response.ExceptionMessage = "result operation is null";

                    if (!respWf.Success)
                        errorMessage = !string.IsNullOrWhiteSpace(respWf.ResultMessage) ? respWf.ResultMessage : respWf.ExceptionMessage;

                    if (respWf.Body != null && respWf.Body.Severity > Business.DTO.Enums.SeverityType.INFO)
                        errorMessage = respWf.Body.Message;

                    if (!string.IsNullOrWhiteSpace(errorMessage))
                        throw new Exception(string.Format(
                            "Error on Update SPID Service from Provider for CustomerId: {0} - Error : {1}", 
                            Convert.ToInt32(value.Order.CustomerCode),
                            errorMessage)
                        );
                }

                var eSecurityOrder = orderHelper.MapCustomerOrderToESecurityOrder(value);

                if (eSecurityOrder != null)
                {
                    // check order
                    new OrderValidator(spidBl, spidProvider, subConservationBL, this).Validate(eSecurityOrder);

                    // order is valid, then if validateOnly
                    if (validateOnly.HasValue && validateOnly.Value)
                        response.Success = true;
                    else
                        // insert order
                        response =  ExecuteWorkflowEx<ESecurityOrder, ESecurityOrderResult>(
                                     eSecurityOrder,
                                     "Aruba.Workflow.ESecurity",
                                     "Aruba.Workflow.ESecurity.WFSaveOrderESecurity",
                                     false);
                }                
                
            }
            catch (WorkflowOperationException wfe)
            {
                return new ApiResponse<ESecurityOrderResult>(wfe.MessageCode)
                {
                    ExceptionMessage = $"{wfe.Message} - {wfe.StackTrace}"
                };
            }
            catch (Exception ex)
            {
                response = new ApiResponse<ESecurityOrderResult>(MessageCodesESecurity.ERR_ORDER_PROCESSING_FAILED)
                {
                    ExceptionMessage = $"{ex.Message} - { ex.StackTrace}"
                };
            }

            return response;
        }

        public ApiResponse<bool> PostValidateEsecurityOrder([FromBody] ESecurityOrder order)
        {
            SetContext();

            try
            {
                if (order != null)
                {
                    var validator = new OrderValidator(spidBl, spidProvider, subConservationBL, this);
                    validator.Validate(order);
                    return new ApiResponse<bool>()
                    {
                        Success = true,
                        Body = true
                    };
                }
                else
                {
                    return new ApiResponse<bool>()
                    {
                        Success = false,
                        Body = false,
                        ResultMessage = "Order data is null"
                    };
                }

            }
            catch (WorkflowOperationException wfEx)
            {
                return new ApiResponse<bool>(wfEx.MessageCode)
                {
                    ExceptionMessage = $"{wfEx.Message} - {wfEx.StackTrace}"
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<bool>(MessageCodesESecurity.ERR_ORDER_PROCESSING_FAILED)
                {
                    ExceptionMessage = $"{ex.Message} - {ex.StackTrace}"
                };
            }
        }

        public ApiResponse<AutoRenewOrderPriceResult> GetAutoRenewOrderPrice(int serviceId, int duration, string conventionCode)
        {
            SetContext();

            var response = new ApiResponse<AutoRenewOrderPriceResult>();
            var help = new OrderHelper(spidBl, spidProvider, UserContext);

            try
            {
                decimal totalPrice;
                var classOfService = new DELIVERY_ReadModelInterface(UserContext).GetClassIdOfService(serviceId);

                switch (classOfService)
                {
                    case Business.DTO.Enums.ClassOfService.SubConservation:
                        totalPrice = help.GetSubConservationAutoRenewPrice(serviceId, duration);
                        break;
                    case Business.DTO.Enums.ClassOfService.Spid:
                        totalPrice = help.GetSpidAutoRenewPrice(serviceId, duration, conventionCode);
                        break;
                    default:
                        throw new Exception(MessageCodesESecurity.ERR_PRODUCT_TYPE_NOT_MANAGED.Message);
                }

                response.Body = new AutoRenewOrderPriceResult()
                {
                    TotalPrice = totalPrice
                };

                response.Success = true;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Body = null;
                response.ExceptionMessage = $"{ex.Message} - { ex.StackTrace}";
            }

            return response;
        }

        public ApiResponse<ESecurityOrderResult> PostESecuritySpidProcessedRenewOrder([FromBody] ESecuritySpidProcessedOrder value, bool? validateOnly = null, int? idRivAna = null)
        {
            SetContext();

            var resp = new ApiResponse<ESecurityOrderResult>() { Success = false };
            var orderHelper = new OrderHelper(spidBl, spidProvider, UserContext);

            try
            {
                var eSecurityOrder = orderHelper.MapESecurityAutomaticOrderToESecurityOrder(value);

                if (value != null)
                {
                    new OrderValidator(spidBl, spidProvider, subConservationBL, this).Validate(eSecurityOrder);

                    if (validateOnly.HasValue && validateOnly.Value)
                        resp.Success = true;
                    else
                        resp = ExecuteWorkflow<ESecurityOrder, ESecurityOrderResult>(eSecurityOrder);
                }
            }
            catch (Exception ex)
            {
                resp = new ApiResponse<ESecurityOrderResult>(MessageCodesESecurity.ERR_ORDER_PROCESSING_FAILED)
                {
                    ExceptionMessage = $"{ex.Message} - { ex.StackTrace}"
                };
            }

            return resp;
        }

    }
}
