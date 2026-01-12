using Aruba.Business.DTO.Enums;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences.WsAdminService;
using Aruba.Workflow.ArubaWF.Common;
using Aruba.Workflow.Services.Payment;
using System;
using System.Collections.Generic;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;


namespace Aruba.Workflow.Connectivity.Order
{
    public class OPPayVoiceRecharge : OperationBase<DTO.FiberServiceVoicePayRechargeRequestParameters,
                                                        ReadModel.FiberServiceVoiceRechargeResponse,
                                                        NullWorkflowOperationValidator<DTO.FiberServiceVoicePayRechargeRequestParameters>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public OPPayVoiceRecharge(DTO.FiberServiceVoicePayRechargeRequestParameters parameter) : base(parameter)
        {
            this._technorailReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);
        }

        private readonly TECHNO_SERV_ReadModelInterface _technorailReadModelInterface;
        private DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private CUST_ReadModelInterface custReadModelInterface;
        private TECHNO_COMM_ReadModelInterface technoCommReadModelInterface;
        private TECHNO_CUST_ReadModelInterface technoCustReadModelInterface;
        private TECHNO_SERV_ReadModelInterface technoServReadModelInterface;

        private ReadModel.LoginInfo loginInfo;
        //private Services.AutoRenew.AutoRenewServiceHelper autoRenewService;
        private DTO.ConnectivityOrder connectivityOrder;

        public override void Run()
        {
            Result = new ReadModel.FiberServiceVoiceRechargeResponse();

            try
            {
                custReadModelInterface = new CUST_ReadModelInterface(UserContext);
                technoCommReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
                technoCustReadModelInterface = new TECHNO_CUST_ReadModelInterface(UserContext);
                technoServReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);
                deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);

                connectivityOrder = PrepareConnectivityOrder();
                Result = PayOrder();
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                string errorMessage = string.Format("Errore generico {0}", ex.Message);
                LogError("Errore generico", errorMessage);
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_FIBERSERVICE_PAY_VOICE_RECHARGE.AddPar(Parameter.ServiceId, ex.Message));
            }
        }

        private ReadModel.FiberServiceVoiceRechargeResponse PayOrder()
        {
            var result = new ReadModel.FiberServiceVoiceRechargeResponse();
            result.OrderId = Parameter.OrderId;

            var cbaService = new CbaServiceHelper();
            //autoRenewService = new Services.AutoRenew.AutoRenewServiceHelper(); // TODO

            int? daysOfSeniority = GetDaysOfSeniority();

            ReadModel.FiberOrderInfo orderInfo = _technorailReadModelInterface.GetFiberOrderInfo(Parameter.OrderId);
            var serviceInfo = deliveryReadModelInterface.GetFiberService(orderInfo.ServiceId);

            bool isUnpaid = !orderInfo.IsPaid && !orderInfo.IsSddPaymentInProgress;
            bool canBePaid = !orderInfo.IsPaymentSet && (Parameter.PaymentDeviceType != (int)DeviceType.Sdd || !orderInfo.IsAnySddPaymentIssued);
            if (isUnpaid && canBePaid)
            {
                var item = CreateAutoRenewItem(serviceInfo.CompanyID, daysOfSeniority);

                try
                {
                    cbaService.Validate(item);
                }
                catch (CBAException ex)
                {
                    LogError("Validazione pagamento CBA", "Fallita la validazione CBA");
                    throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_AUTOPAY_CBAVALIDATIONFAILURE.AddPar(item.IDOrdine, ex));
                }

                ////Enqueue CBA auto payment
                //cbaService.EnqueueAutopay(item);

                //string messageLog = string.Format("Ordine di ricarica voce {0} creato e pagamento accodato correttamente", Parameter.OrderId);
                //LogInfo("Accodamento pagamento", messageLog);

                result.Success = true;
            }
            else
            {
                result.Success = false;
            }

            return result;
        }

        private int? GetDaysOfSeniority()
        {
            int? daysOfSeniority = null;
            loginInfo = technoCustReadModelInterface.GetLoginByLoginId(connectivityOrder.LoginId);

            if (loginInfo == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_FIBERSERVICE_PAY_VOICE_RECHARGE_USER_NOT_FOUND.AddPar(connectivityOrder.LoginId));
            }
            daysOfSeniority = technoCustReadModelInterface.GetUserDaysOfSeniority(loginInfo.Login);

            return daysOfSeniority;
        }

        private ReadModel.ServiceAutoRenewItem CreateAutoRenewItem(int companyID, int? daysOfSeniority)
        {
            var orderTotal = technoCommReadModelInterface.GetOrderTotal(Parameter.OrderId.ToString());
            var customerInfo = custReadModelInterface.GetCustomer(loginInfo.Login, orderTotal.CustomerId.ToString());
            return new ReadModel.ServiceAutoRenewItem()
            {
                CompanyId = companyID,
                DeviceID = Parameter.PaymentDeviceId,
                DeviceType = Parameter.PaymentDeviceType,
                IDAnagrafica = connectivityOrder.CustomerId,
                Duration = 0,
                IDCollegamento = Parameter.ServiceId,
                IDOrdine = Parameter.OrderId,
                IDService = Parameter.ServiceId,
                TotalGrossAmount = orderTotal.TotalWithVat,
                Login = loginInfo.Login,
                ProductType = (int)DTO.Enums.ProductFamily.Connectivity,
                RetryUntilDate = DateTime.Now.AddHours(3),
                CustomerInfo = customerInfo,
                DaysOfSeniority = daysOfSeniority,
                //CustomInfo = new string[] { "notify_order_paid_disabled" } //We need it to block the send payment confirmation email by the framework
            };
        }

        private DTO.ConnectivityOrder PrepareConnectivityOrder()
        {
            DTO.ConnectivityOrder connectivityOrder = new DTO.ConnectivityOrder();

            var fiberService = deliveryReadModelInterface.GetFiberService(Parameter.ServiceId);

            if (fiberService != null)
            {
                connectivityOrder.ProductCode = fiberService.FiberServiceTypeCode;
                connectivityOrder.ActivationMainProductCode = fiberService.ActivationMainProductCode;
                connectivityOrder.ActivationExtraProductCode = fiberService.ActivationExtraProductCode;
                connectivityOrder.SupportProductCode = fiberService.SupportTypeCode;
                connectivityOrder.RouterProductCode = fiberService.RouterTypeCode;
                connectivityOrder.Duration = fiberService.Duration;
                connectivityOrder.CustomerId = fiberService.CustomerID;
                connectivityOrder.LoginId = fiberService.LoginID;
            }

            return connectivityOrder;
        }

        private void LogInfo(string action, string text)
        {
            //autoRenewService.SetLog(
            //    id: saa.IDServizioAddebitoAutomatico,
            //    action: "AutoRenew Connectivity",
            //    logType: ServiceReferences.AddebitiService.LogType.info,
            //    autoRenewOrderId: Parameter.OrderId.ToString(),
            //    clientIp: ClientIP,
            //    companyId: saa.Company,
            //    deviceId: saa.DeviceID,
            //    deviceType: saa.DeviceType,
            //    logText: text,
            //    errorCode: null,
            //    userInsert: loginInfo != null ? loginInfo.Login : UserContext.UserName
            //);

        }

        private void LogError(string action, string text)
        {
            //autoRenewService.SetLog(
            //    id: saa.IDServizioAddebitoAutomatico,
            //    action: "AutoRenew Connectivity",
            //    logType: ServiceReferences.AddebitiService.LogType.error,
            //    autoRenewOrderId: Parameter.OrderId.ToString(),
            //    clientIp: ClientIP,
            //    companyId: saa.Company,
            //    deviceId: saa.DeviceID,
            //    deviceType: saa.DeviceType,
            //    errorCode: "AUTREWSRV_ERR",
            //    logText: text,
            //    userInsert: loginInfo != null ? loginInfo.Login : UserContext.UserName
            //);
        }

        public override void Reverse()
        {
        }

    }
}
