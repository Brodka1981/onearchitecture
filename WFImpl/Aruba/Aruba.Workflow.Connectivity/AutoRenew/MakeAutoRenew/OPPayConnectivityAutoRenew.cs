using Aruba.Business.DTO.Enums;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ArubaWF.Common;
using Aruba.Workflow.Services.Payment;
using System;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class OPPayConnectivityAutoRenew : OperationBase<DTO.PayConnectivityAutoRenewParameter, ReadModel.MakeConnectivityAutoRenewResult, NullWorkflowOperationValidator<DTO.PayConnectivityAutoRenewParameter>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        private readonly TECHNO_SERV_ReadModelInterface _technorailReadModelInterface;
        private readonly TECHNO_SERV_ModelInterface _technorailModelInterface;

        ReadModel.LoginInfo loginInfo;
        Services.AutoRenew.AutoRenewServiceHelper autoRenewService;
        DTO.TECHNORAIL.ServizioAddebitoAutomatico saa;

        public OPPayConnectivityAutoRenew(DTO.PayConnectivityAutoRenewParameter parameter) : base(parameter)
        {
            this._technorailReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);
            this._technorailModelInterface = new TECHNO_SERV_ModelInterface(UserContext);
        }

        public override void Run()
        {
            Result = new ReadModel.MakeConnectivityAutoRenewResult()
            {
                OrderId = Parameter.OrderId,
                IsAutoPayEnqueued = false
            };

            try
            {
                var custReadModelInterface = new CUST_ReadModelInterface(UserContext);
                var technoCommReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
                var technoCustReadModelInterface = new TECHNO_CUST_ReadModelInterface(UserContext);

                autoRenewService = new Services.AutoRenew.AutoRenewServiceHelper();

                loginInfo = technoCustReadModelInterface.GetLoginByLoginId(Parameter.LoginId);
                if (loginInfo == null)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_AUTORENEW_USER_NOT_FOUND.AddPar(Parameter.LoginId));
                }

                saa = _technorailReadModelInterface.GetServizioAddebitoAutomatico((int)ServiceType.Fiber, Parameter.ServiceId);
                if (saa == null || !saa.Enabled)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_AUTORENEW_DISABLED_OR_NOT_EXISTS.AddPar(Parameter.ServiceId));
                }

                if (Parameter.IsRetry)
                {
                    _technorailModelInterface.SaveFiberServiziAddebitiAutomaticiOrdini(Parameter.OrderId, saa.IDServizioAddebitoAutomatico);
                }
                else
                {
                    _technorailModelInterface.SaveAutomaticRenewalOrderId(Parameter.OrderId, saa.IDServizioAddebitoAutomatico);
                }

                if (saa.Blocked)
                {
                    string messageLog = "Servizio di autorinnovo bloccato";
                    LogError("Get del servizio di addebito", messageLog);
                    throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_AUTORENEW_BLOCKED.AddPar(Parameter.ServiceId));
                }

                ReadModel.FiberOrderInfo orderInfo = _technorailReadModelInterface.GetFiberOrderInfo(Parameter.OrderId);

                bool isUnpaid = !orderInfo.IsPaid && !orderInfo.IsSddPaymentInProgress;
                bool canBePaid = !orderInfo.IsPaymentSet && (saa.DeviceType != (int)DeviceType.Sdd || !orderInfo.IsAnySddPaymentIssued) && !orderInfo.IsCanceled;

                ReadModel.ServiceAutoRenewItem autoPayRequest = null;
                if (isUnpaid && canBePaid)
                {
                    ReadModel.OrderTotal orderTotal = technoCommReadModelInterface.GetOrderTotal(Parameter.OrderId.ToString());

                    if (orderTotal.TotalWithoutVat > 0)
                    {
                        ReadModel.CustomerInfo customerInfo = custReadModelInterface.GetCustomer(loginInfo.Login, orderTotal.CustomerId.ToString());
                        int? daysOfSeniority = technoCustReadModelInterface.GetUserDaysOfSeniority(loginInfo.Login);

                        autoPayRequest = new ReadModel.ServiceAutoRenewItem()
                        {
                            CompanyId = saa.Company,
                            DeviceID = saa.DeviceID,
                            DeviceType = saa.DeviceType,
                            IDAnagrafica = Parameter.CustomerId,
                            Duration = 0,
                            IDCollegamento = Parameter.ServiceId,
                            IDOrdine = Parameter.OrderId,
                            IDService = Parameter.ServiceId,
                            TotalGrossAmount = orderTotal.TotalWithVat,
                            Login = loginInfo.Login,
                            ProductType = saa.ProductType,
                            RetryUntilDate = Parameter.AutoPayRetryUntilDate,
                            CustomerInfo = customerInfo,
                            DaysOfSeniority = daysOfSeniority,
                            //CustomInfo = new string[] { "notify_order_paid_disabled" } //We need it to block the send payment confirmation email by the framework
                        };
                    }
                }

                if (autoPayRequest != null)
                {
                    var cbaService = new CbaServiceHelper();

                    try
                    {
                        cbaService.Validate(autoPayRequest);
                    }
                    catch (CBAException ex)
                    {
                        LogError("Validazione pagamento CBA", "Fallita la validazione CBA");
                        throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_AUTOPAY_CBAVALIDATIONFAILURE.AddPar(autoPayRequest.IDOrdine, ex.Message), ex);
                    }

                    cbaService.EnqueueAutopay(autoPayRequest);
                    Result.IsAutoPayEnqueued = true;
                    Result.AutoPayRetryUntil = autoPayRequest.RetryUntilDate;

                    string messageLog = string.Format("Ordine di autorinnovo {0} creato e pagamento accodato correttamente",Parameter.OrderId);
                    LogInfo("Accodamento pagamento", messageLog);
                    AutoRenewUtilities.SetTicket(saa, AutoRenewUtilities.TicketStatus.AutoRenewSuccess, messageLog, Parameter.NextRenewDate);
                }
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                string errorMessage = string.Format("Errore generico {0}", ex.Message);
                //AutoRenewUtilities.SetTicket(saa, AutoRenewUtilities.TicketStatus.AutoRenewFailed, errorMessage, DateTime.Now.AddDays(1));
                LogError("Errore generico", errorMessage);
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_AUTORENEW_GENERIC_ERROR.AddPar(Parameter.ConnectivityType, Parameter.ServiceId, ex.Message), ex);
            }
        }

        private void LogInfo(string action, string text)
        {
            if (saa != null)
            {
                autoRenewService.SetLog(
                    id: saa.IDServizioAddebitoAutomatico,
                    action: "AutoRenew Connectivity",
                    logType: ServiceReferences.AddebitiService.LogType.info,
                    autoRenewOrderId: Parameter.OrderId.ToString(),
                    clientIp: ClientIP,
                    companyId: saa.Company,
                    deviceId: saa.DeviceID,
                    deviceType: saa.DeviceType,
                    logText: text,
                    errorCode: null,
                    userInsert: loginInfo != null ? loginInfo.Login : UserContext.UserName
                );
            }
        }

        private void LogError(string action, string text)
        {
            if (saa != null)
            {
                autoRenewService.SetLog(
                    id: saa.IDServizioAddebitoAutomatico,
                    action: "AutoRenew Connectivity",
                    logType: ServiceReferences.AddebitiService.LogType.error,
                    autoRenewOrderId: Parameter.OrderId.ToString(),
                    clientIp: ClientIP,
                    companyId: saa.Company,
                    deviceId: saa.DeviceID,
                    deviceType: saa.DeviceType,
                    errorCode: "AUTREWSRV_ERR",
                    logText: text,
                    userInsert: loginInfo != null ? loginInfo.Login : UserContext.UserName
                );
            }
        }

        public override void Reverse()
        {
        }
    }
}
