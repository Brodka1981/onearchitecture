using Aruba.Business.DTO.Enums;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ArubaWF.Common;
using Aruba.Workflow.Services.Payment;
using System;
using System.Collections.Generic;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.DcServices.WFAutoRenewSD
{
    public class OPPayDcServiceAutoRenew : OperationBase<DTO.PayDcServiceAutoRenewParameter, ReadModel.MakeDcServiceAutoRenewResult, NullWorkflowOperationValidator<DTO.PayDcServiceAutoRenewParameter>>
    {                
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        private readonly TECHNO_SERV_ReadModelInterface _technorailReadModelInterface;
        private readonly TECHNO_SERV_ModelInterface _technorailModelInterface;

        ReadModel.LoginInfo loginInfo;
        Services.AutoRenew.AutoRenewServiceHelper autoRenewService;
        DTO.TECHNORAIL.ServizioAddebitoAutomatico saa;

        public OPPayDcServiceAutoRenew(DTO.PayDcServiceAutoRenewParameter parameter) : base(parameter)
        {
            this._technorailReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);
            this._technorailModelInterface = new TECHNO_SERV_ModelInterface(UserContext);
        }

        public override void Run()
        {
            try
            {
                
                Result = new ReadModel.MakeDcServiceAutoRenewResult()
                {
                    OrderId = Parameter.OrderId
                };                

                var custReadModelInterface = new CUST_ReadModelInterface(UserContext);
                var technoCommReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
                var technoCustReadModelInterface = new TECHNO_CUST_ReadModelInterface(UserContext);
                                                
                var cbaService = new CbaServiceHelper();
                autoRenewService = new Services.AutoRenew.AutoRenewServiceHelper();                

                var addebitiServiceType = AutoRenewUtilities.GetAddebitiServiceType(Parameter.ServiceType);                

                //Get senority of customer
                int? daysOfSeniority = null;
                loginInfo = technoCustReadModelInterface.GetLoginByLoginId(Parameter.LoginId);

                if (loginInfo == null)
                {                    
                    throw new WorkflowOperationException(MessageCodesDedicatedServer.ERR_DCSERVICE_AUTORENEW_USER_NOT_FOUND.AddPar(Parameter.LoginId));
                }

                daysOfSeniority = technoCustReadModelInterface.GetUserDaysOfSeniority(loginInfo.Login);

                
                saa = _technorailReadModelInterface.GetServizioAddebitoAutomatico((int)addebitiServiceType, Parameter.ServiceId);
                if (saa == null)
                {
                    throw new WorkflowOperationException(MessageCodesDedicatedServer.ERR_DCSERVICE_AUTORENEW_DISABLED_OR_NOT_EXISTS.AddPar(Parameter.ServiceId));
                }

                //Insert order on ServiziAddebitiAutomaticiOrdini
                _technorailModelInterface.SaveAutomaticRenewalOrderId(Parameter.OrderId, saa.IDServizioAddebitoAutomatico);

                if (saa.Blocked)
                {
                    string messageLog = "Servizio di autorinnovo bloccato";                    
                    LogError("Get del servizio di addebito", messageLog);                               
                    throw new WorkflowOperationException(MessageCodesDedicatedServer.ERR_DCSERVICE_AUTORENEW_BLOCKED.AddPar(Parameter.ServiceId));
                }

                //Check ang get order payment details
                var orderTotal = technoCommReadModelInterface.GetOrderTotal(Parameter.OrderId.ToString());
                if (!orderTotal.PaymentId.HasValue)
                {

                    var customerInfo = custReadModelInterface.GetCustomer(loginInfo.Login, orderTotal.CustomerId.ToString());
                    var item = new ReadModel.ServiceAutoRenewItem()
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
                        //RetryUntilDate = DateTime.Now.AddHours(3), removed default 00:00
                        CustomerInfo = customerInfo,
                        DaysOfSeniority = daysOfSeniority,
                        //CustomInfo = new string[] { "notify_order_paid_disabled" } //We need it to block the send payment confirmation email by the framework
                    };

                    try
                    {
                        cbaService.Validate(item);
                    }
                    catch (CBAException ex)
                    {                                                
                        LogError("Validazione pagamento CBA", "Fallita la validazione CBA");
                        throw new WorkflowOperationException(MessageCodesDedicatedServer.ERR_DCSERVICE_AUTORENEW_VALIDATION_CBA_FAILED.AddPar(item.IDOrdine, item.IDCollegamento, ex));
                    }

                    //Enqueue CBA auto payment
                    cbaService.EnqueueAutopay(item);
                    string messageLog = string.Format("Ordine di autorinnovo {0} creato e pagamento accodato correttamente",Parameter.OrderId);                    
                    LogInfo("Accodamento pagamento", messageLog);
                    AutoRenewUtilities.SetTicket(saa, AutoRenewUtilities.TicketStatus.AutoRenewSuccess, messageLog, Parameter.NextRenewDate);
                }
                else
                {
                    Result.OrderJustPaid = true;
                }                

            }catch(WorkflowOperationException)
            {
                SendFailureMail();
                throw;
            }
            catch (Exception ex)
            {
                string errorMessage = string.Format("Errore generico {0}", ex.Message);
                //AutoRenewUtilities.SetTicket(saa, AutoRenewUtilities.TicketStatus.AutoRenewFailed, errorMessage, DateTime.Now.AddDays(1));
                LogError("Errore generico", errorMessage);
                SendFailureMail();
                throw new WorkflowOperationException(MessageCodesDedicatedServer.ERR_DCSERVICE_AUTORENEW_GENERIC_ERROR.AddPar(Parameter.ServiceType, Parameter.ServiceId, ex.Message));
            }
        }        


        private void SendFailureMail()
        {
            var technoReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);

            string serverName = string.Empty;

            switch (Parameter.ServiceType)
            {
                case DcServiceType.DedicatedServer:
                    var dedicatedServerInfo = technoReadModelInterface.GetDedicatedServerDetails(Parameter.ServiceId);
                    serverName = dedicatedServerInfo.Name;
                    break;
                case DcServiceType.Housing:
                    var housingInfo = technoReadModelInterface.GetHousingDetails(Parameter.ServiceId);
                    serverName = housingInfo.Name;
                    break;
            }


            var par = new DTO.SendMailForDcServiceAutoRenewParameter();
            par.NotificationType = NotificationType.DcService_AutoRenew_Make_KO;
            par.UserName = loginInfo != null ? loginInfo.Login : UserContext.UserName;
            par.ServiceId = Parameter.ServiceId;
            par.ServiceType = Parameter.ServiceType;
            par.CustomerID = Parameter.CustomerId;
            par.NotificationEventParameters = new List<DTO.PostNotificationEventParameter>()
            {
                new DTO.PostNotificationEventParameter()
                {
                    Name = "SERVICENAME",
                    Value = serverName
                },
                new DTO.PostNotificationEventParameter()
                {
                    Name = "ANNOCOPYRIGHT",
                    Value = DateTime.Today.Year.ToString()
                }
            };
            ExecuteWorkflowAsync<DTO.SendMailForDcServiceAutoRenewParameter>("Aruba.Workflow.ArubaWF.DcServices", "Aruba.Workflow.ArubaWF.DcServices.WFAutoRenewSD.WFSendMailForDcServiceAutoRenew", par);
        }

        private void LogInfo(string action, string text)
        {
            if (saa != null)
            {
                autoRenewService.SetLog(
                    id: saa.IDServizioAddebitoAutomatico,
                    action: "AutoRenew DcService",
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
                    action: "AutoRenew DcService",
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
