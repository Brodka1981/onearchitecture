using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences;
using System;
using CBA = Aruba.ServiceReferences.CBA_ServiceReference;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.WFPayment
{
    public class OPPostDeviceAutomaticPaymentsAuthorization : OperationBase<DTO.DeviceAutomaticPaymentsAuthorizationInternal, ReadModel.DeviceAutomaticPaymentsAuthorizationResult, NullWorkflowOperationValidator<DTO.DeviceAutomaticPaymentsAuthorizationInternal>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public OPPostDeviceAutomaticPaymentsAuthorization(DTO.DeviceAutomaticPaymentsAuthorizationInternal parameter) : base(parameter) { }

        private CUST_ReadModelInterface custReadModelInterface;
        private TECHNO_CUST_ReadModelInterface technoCustReadModelInterface;

        public override void Run()
        {
            try
            {
                custReadModelInterface = new CUST_ReadModelInterface(UserContext);
                technoCustReadModelInterface = new TECHNO_CUST_ReadModelInterface(UserContext);

                RequestType requestType = GetRequestType();

                CBA.CBA_ServiceClient cbaClient = ServiceManager.Get_CBA_ServiceClient();

                CBA.AuthorizeAutomaticPayments_Request request = CreateRequest(requestType);
                CBA.Pay_Response response = cbaClient.AuthorizeAutomaticPayments(request);

                Result = new ReadModel.DeviceAutomaticPaymentsAuthorizationResult
                {
                    TransactionId = response.CBA_Transation_ID?.ToString(),
                    RedirectUrl = response.MerchantAction?.RedirectData?.RedirectURL
                };

                Result.AuthorizationState = GetAuthorizationState(requestType, response);
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesPayment.ERR_PAYMENT_POSTDEVICEAUTOMATICPAYMENTSAUTHORIZATION_FAILED, ex);
            }
        }

        private CBA.AuthorizeAutomaticPayments_Request CreateRequest(RequestType requestType)
        {
            DTO.Enums.ProductFamily productFamily = GetProductFamily(Parameter.ServiceType);

            CBA.AuthorizeAutomaticPayments_Request request = new CBA.AuthorizeAutomaticPayments_Request
            {
                Company_ID = GetCompanyId(),
                Correlation_ID = new Guid(ParentWorkflow.Message.RequestID),
                User_IPAddress = ClientIP,
                User_Login = UserContext.UserName,
                User_Password = Parameter.CerberoToken, 
                Request_Data = new CBA.AuthorizeAutomaticPayments_RequestData
                {
                    Currency = ServiceManager.Get_CBA_Currency_From_CurrencyCode("EUR"),
                    CustomInfo = Parameter.CustomInfo ?? new string[0],
                    Description = "Agreement",
                    Device = CBA.Device.CREDITCARD,
                    Provider = (CBA.Provider)Parameter.DeviceType,
                    ProductTypeId = (int)productFamily,
                    Device_ID = Parameter.DeviceId,
                    Customer = custReadModelInterface.GetCBACustomerInfo(GetCustomerInfo()),
                    FraudFields = new CBA.FraudFields(),
                    CardPaymentMethodSpecificInput = new CBA.CardPaymentMethodSpecificInput
                    {
                        ThreeDSecure = new CBA.ThreeDSecure
                        {
                            AuthenticationAmount = Parameter.AuthenticationAmount
                        }
                    }
                }
            };

            CBA.ThreeDSecure threeDSecureDetails = request.Request_Data.CardPaymentMethodSpecificInput.ThreeDSecure;
            switch (requestType)
            {
                case RequestType.AuthorizationRequest:
                    threeDSecureDetails.RedirectionData = new CBA.RedirectionData
                    {
                        ReturnUrl = Parameter.ReturnUrl
                    };
                    break;

                case RequestType.AuthorizationResult:
                    threeDSecureDetails.ExternalCardholderAuthenticationData = new CBA.ExternalCardholderAuthenticationData
                    {
                        PARes = Parameter.PARes,
                        ReferenceTransaction = Parameter.ReferenceTransaction
                    };
                    break;
            }

            int? daysOfSeniority = technoCustReadModelInterface.GetUserDaysOfSeniority(UserContext.UserName, productFamily);
            if (daysOfSeniority.HasValue)
            {
                request.Request_Data.FraudFields.UserData = new[]
                {
                    new CBA.FraudFieldsUserData
                    {
                        Key = "DaysOfSeniority",
                        Value = daysOfSeniority.ToString()
                    }
                };
            }

            if (!string.IsNullOrWhiteSpace(Parameter.RiskAssessmentOperationId))
            {
                request.Request_Data.FraudFields.RiskAssessmentOperationId = Parameter.RiskAssessmentOperationId;
            }

            return request;
        }

        private static ReadModel.DeviceAutomaticPaymentsAuthorizationResult.State GetAuthorizationState(RequestType requestType, CBA.Pay_Response response)
        {
            CBA.CBA_Result_Data result = response.Result_Data;
            switch (requestType)
            {
                case RequestType.AuthorizationRequest:
                    if (!result.Success && response.MerchantAction?.ActionType != CBA.MerchantActionType.REDIRECT)
                    {
                        throw new WorkflowOperationException(MessageCodesPayment.ERR_PAYMENT_POSTDEVICEAUTOMATICPAYMENTSAUTHORIZATION_AUTHORIZATIONFAILURE.AddPar(result.Code, result.Message));
                    }

                    return result.Success
                        ? ReadModel.DeviceAutomaticPaymentsAuthorizationResult.State.NotRequired
                        : ReadModel.DeviceAutomaticPaymentsAuthorizationResult.State.Required;

                case RequestType.AuthorizationResult:
                    if (!result.Success)
                    {
                        throw new WorkflowOperationException(MessageCodesPayment.ERR_PAYMENT_POSTDEVICEAUTOMATICPAYMENTSAUTHORIZATION_AUTHORIZATIONFAILURE.AddPar(result.Code, result.Message));
                    }

                    return ReadModel.DeviceAutomaticPaymentsAuthorizationResult.State.Completed;
            }

            throw new WorkflowOperationException(MessageCodesPayment.ERR_PAYMENT_POSTDEVICEAUTOMATICPAYMENTSAUTHORIZATION_AUTHORIZATIONSTATEUNKNOWN);
        }

        private RequestType GetRequestType()
        {
            if (!string.IsNullOrWhiteSpace(Parameter.PARes) && Parameter.ReferenceTransaction.HasValue)
                return RequestType.AuthorizationResult;

            else if (!string.IsNullOrWhiteSpace(Parameter.ReturnUrl))
                return RequestType.AuthorizationRequest;

            else
                throw new WorkflowOperationException(MessageCodesPayment.ERR_PAYMENT_POSTDEVICEAUTOMATICPAYMENTSAUTHORIZATION_REQUESTTYPEUNKNOWN);
        }

        private static DTO.Enums.ProductFamily GetProductFamily(DTO.Enums.ServiceType serviceType)
        {
            switch (serviceType)
            {
                case DTO.Enums.ServiceType.SmsTrendoo:
                case DTO.Enums.ServiceType.Office365:
                    return DTO.Enums.ProductFamily.Other; // Office365 = AltriProdotti

                case DTO.Enums.ServiceType.CloudComputing:
                    return DTO.Enums.ProductFamily.Cloud;

                case DTO.Enums.ServiceType.DedicatedServer:
                case DTO.Enums.ServiceType.Housing:
                    return DTO.Enums.ProductFamily.ServerDedicati;

                case DTO.Enums.ServiceType.Fiber:
                case DTO.Enums.ServiceType.ADSL:
                    return DTO.Enums.ProductFamily.Connectivity;

                default:
                    throw new WorkflowOperationException(MessageCodesPayment.ERR_PAYMENT_POSTDEVICEAUTOMATICPAYMENTSAUTHORIZATION_PRODUCTFAMILYUNKNOWN.AddPar(serviceType));
            }
        }

        private ReadModel.CustomerInfo GetCustomerInfo()
        {
            // same as in CreateHostedCheckout

            if (UserContext.SubjectType == Interfaces.Common.SubjectType.Customer)
                return custReadModelInterface.GetCustomer(UserContext.CompanyCode, UserContext.UserName, null);

            else if (UserContext.IDAnagraficaTechnorail.HasValue)
                return custReadModelInterface.GetCustomer(UserContext.CompanyCode, null, UserContext.IDAnagraficaTechnorail.Value.ToString());

            else
                throw new WorkflowOperationException(MessageCodesPayment.ERR_PAYMENT_POSTDEVICEAUTOMATICPAYMENTSAUTHORIZATION_CUSTOMERDATAFAILURE);
        }

        private int GetCompanyId()
        {
            int? companyId = custReadModelInterface.Get_CerberoCompanyId_By_CompanyCode(UserContext.CompanyCode);

            if (companyId == null)
            {
                throw new WorkflowOperationException(MessageCodesCompany.ERR_COMPANY_CERBERO_NOT_EXISTS);
            }

            return companyId.Value;
        }

        public override void Reverse()
        {
        }

        enum RequestType
        {
            AuthorizationRequest,
            AuthorizationResult
        }
    }
}