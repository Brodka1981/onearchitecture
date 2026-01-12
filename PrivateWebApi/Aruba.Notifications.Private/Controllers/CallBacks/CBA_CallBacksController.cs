using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

using Aruba.Workflow.WebApi.Entities;

using Aruba.Private.DTO.Billing.CallBacks.CBA;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.MessageBrokerSystem.Client;
using Aruba.Business.DTO;
using Aruba.Interfaces.ReadModel;
using Aruba.Interfaces.Common;
using Newtonsoft.Json;

namespace Aruba.Notifications.Private.Controllers.CallBacks
{
    public class CBA_CallBacksController : ApiController
    {
        public SetPaid_CallBack_Response SetPaid([FromBody] SetPaid_CallBack_Request request)
        {
            if (request.Request_Data.Transaction_Items.Count > 1)
            {
                throw new NotImplementedException("multiple transaction item is not implemented");
            }

            var setPaid_CallBack_Response = new SetPaid_CallBack_Response();
            var signalledPayment = MapSignalledPayment(request);

            var messageBrokerRequest = CreateMessageBrokerRequest(signalledPayment);
            var brokerResponse = new Producer().EnqueueMessage(messageBrokerRequest);
            if (!brokerResponse.Success)
            {
                throw new WorkflowOperationException(MessageCodesPayment.ERR_SETPAID_CALLBACK_FAILED, brokerResponse.ResultSystemMessage);
            }

            setPaid_CallBack_Response.Result_Data.Result = CBA_Result_Data.Response_Result.Success;
            return setPaid_CallBack_Response;
        }        

        public PayedFailed_CallBack_Response PayedFailed(PayedFailed_CallBack_Request request)
        {
            var payedFailed_CallBack_Response = new PayedFailed_CallBack_Response();
            payedFailed_CallBack_Response.Result_Data.Result = CBA_Result_Data.Response_Result.Warning;
            payedFailed_CallBack_Response.Result_Data.Message = "PayedFailed: nothing to do";
            return payedFailed_CallBack_Response;
        }

        public PayedSkypped_CallBack_Response PayedSkypped(PayedSkypped_CallBack_Request request)
        {
            var payedSkypped_CallBack_Response = new PayedSkypped_CallBack_Response();
            payedSkypped_CallBack_Response.Result_Data.Result = CBA_Result_Data.Response_Result.Warning;
            payedSkypped_CallBack_Response.Result_Data.Message = "PayedSkypped: nothing to do";
            return payedSkypped_CallBack_Response;
        }

        public AlertAutopayDeviceOutBalance_CallBack_Response AlertAutopayDeviceOutBalance(AlertAutopayDeviceOutBalance_CallBack_Request request)
        {
            var alertAutopayDeviceOutBalance_CallBack_Response = new AlertAutopayDeviceOutBalance_CallBack_Response();
            alertAutopayDeviceOutBalance_CallBack_Response.Result_Data.Result = CBA_Result_Data.Response_Result.Warning;
            alertAutopayDeviceOutBalance_CallBack_Response.Result_Data.Message = "AlertAutopayDeviceOutBalance: nothing to do";
            return alertAutopayDeviceOutBalance_CallBack_Response;             
        }

        public VerifyOrderIsToPay_CallBack_Response VerifyOrderIsToPay(VerifyOrderIsToPay_CallBack_Request request)
        {
            var verifyOrderIsToPay_CallBack_Response = new VerifyOrderIsToPay_CallBack_Response();
            verifyOrderIsToPay_CallBack_Response.Result_Data.Result = CBA_Result_Data.Response_Result.Warning;
            verifyOrderIsToPay_CallBack_Response.Result_Data.Message = "VerifyOrderIsToPay: nothing to do";
            return verifyOrderIsToPay_CallBack_Response; 
        }

        public AddDevice_Response AddDevice(AddDevice_Request request)
        {
            var addDevice_Response = new AddDevice_Response();
            addDevice_Response.Result_Data.Result = CBA_Result_Data.Response_Result.Warning;
            addDevice_Response.Result_Data.Message = "AddDevice: nothing to do";
            return addDevice_Response; 
        }

        public DeleteDevice_Response DeleteDevice(DeleteDevice_Request request)
        {
            var deleteDevice_Response = new DeleteDevice_Response();
            deleteDevice_Response.Result_Data.Result = CBA_Result_Data.Response_Result.Warning;
            deleteDevice_Response.Result_Data.Message = "DeleteDevice: nothing to do";
            return deleteDevice_Response; 
        }
        

        private SignalledPayment MapSignalledPayment(SetPaid_CallBack_Request request)
        {
            var transaction_Item = request.Request_Data.Transaction_Items.Single();

            var readModelComm = new COMM_ReadModelInterface(new UserContext());
            var readModelCust = new CUST_ReadModelInterface(new UserContext());
            var companyCode = readModelCust.GetCompanyCodeById(request.Company_ID);
            var serializerSettings = new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.Auto, MissingMemberHandling = MissingMemberHandling.Ignore };
            var paymentCustomInfo = JsonConvert.DeserializeObject<PaymentCustomInfo>(request.Request_Data.CustomInfo.First(), serializerSettings);

            var signalledPayment = new SignalledPayment()
            {
                CompanyCode = companyCode,
                UserName = request.User_Login,
                PaymentTypeCode = paymentCustomInfo.PaymentTypeCode,
                PaymentTypeSubCode = paymentCustomInfo.PaymentTypeSubCode,
                SignalledPaymentStatusID = (int)Aruba.Business.DTO.Enums.SignalledPaymentStatus.Signalled,
                OrderCode = request.Request_Data.Order_ID,
                Description = request.Request_Data.Description,
                CurrencyCode = MapCurrencyCode(request.Request_Data.Currency),
                Amount = request.Request_Data.Amount,
                ShopCode = transaction_Item.ShopTransactionId,
                AuthorizationCode = transaction_Item.AuthorizationCode,
                //PayerName = request.Request_Data.PayerName,
                //PayerEmail = request.Request_Data.PayerEmail,
                PaymentDate = transaction_Item.Paid_Date,
            };
            return signalledPayment;
        }

        private string MapCurrencyCode(Currency cba_Currency)
        {
            string currencyCode;

            switch (cba_Currency)
            {
                case Currency.EURO:
                    currencyCode = "EUR";
                    break;
                case Currency.DOLLAR:
                    currencyCode = "USD";
                    break;
                default:
                    throw new NotImplementedException("CBA_NotImplemented_Currency: " + cba_Currency.ToString());
            }

            return currencyCode;
        }
        
        private static MessageBrokerRequest CreateMessageBrokerRequest(SignalledPayment parameter)
        {
            var messageBrokerRequest = new MessageBrokerRequest();

            messageBrokerRequest.UserContext = ModelInterfaceBase.GetUserContext(parameter.CompanyCode, parameter.UserName);

            messageBrokerRequest.Controller = "CBA_CallBacks_Private"; // Should be ignored
            messageBrokerRequest.Action = "POST"; // Should be ignored

            messageBrokerRequest.WorkflowClassAssembly = "Aruba.Workflow.ArubaWF";
            messageBrokerRequest.WorkflowClassName = "Aruba.Workflow.ArubaWF.WFPayment.WFSignalledPostPayment";

            messageBrokerRequest.AddWorkflowParameter(parameter);

            messageBrokerRequest.IsAsync = true;

            messageBrokerRequest.ClientIP = "127.0.0.1"; //HttpContext.Current.Request.UserHostAddress;
            messageBrokerRequest.AppName = "PrivateWebApi";
       
            messageBrokerRequest.SessionID = Guid.NewGuid().ToString();
            messageBrokerRequest.RequestID = Guid.NewGuid().ToString();                   

            return messageBrokerRequest;
        }

    }
}
