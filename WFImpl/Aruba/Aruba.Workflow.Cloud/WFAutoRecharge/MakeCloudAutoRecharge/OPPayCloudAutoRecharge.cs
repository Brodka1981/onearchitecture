using Aruba.Business.DTO.Enums;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Services.Payment;
using System;
using System.Configuration;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using System.Linq;
using Aruba.Workflow.ArubaWF.Common;

namespace Aruba.Workflow.Cloud
{
    public class OPPayCloudAutoRecharge : OperationBase<DTO.PayCloudAutoRechargeParameter, ReadModel.MakeCloudAutoRechargeResult, NullWorkflowOperationValidator<DTO.PayCloudAutoRechargeParameter>>
    {                
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        private readonly TECHNO_SERV_ReadModelInterface _technorailReadModelInterface;
        private readonly TECHNO_SERV_ModelInterface _technorailModelInterface;        

        public OPPayCloudAutoRecharge(DTO.PayCloudAutoRechargeParameter parameter) : base(parameter)
        {
            this._technorailReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);
            this._technorailModelInterface = new TECHNO_SERV_ModelInterface(UserContext);
        }

        public override void Run()
        {
            var custReadModelInterface = new CUST_ReadModelInterface(UserContext);
            var technoCommReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
            var technoCustReadModelInterface = new TECHNO_CUST_ReadModelInterface(UserContext);
            var orderTotal = technoCommReadModelInterface.GetOrderTotal(Parameter.OrderId.ToString());
            var technorailServ_ReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);

            Result = new ReadModel.MakeCloudAutoRechargeResult()
            {
                OrderId = Parameter.OrderId
            };            
            
            var cbaService = new CbaServiceHelper();
            var autoRenewService = new Services.AutoRenew.AutoRenewServiceHelper();

            var tableNameLink = ConfigurationManager.AppSettings["Cloud.TableNameLink"];//  "CloudComputing";            

            var saa = _technorailReadModelInterface.GetServizioAddebitoAutomatico((int)ServiceType.CloudComputing, Parameter.CloudComputingId);
            if(saa == null)
            {
                throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_AUTORENEW_DISABLED_OR_NOT_EXISTS.AddPar(Parameter.CloudComputingId));
            }
            //else if (saa.Blocked)
            //{
            //    var message = string.Format("Servizio addebiti bloccato");
            //    autoRenewService.SetInfoLog(message, ClientIP, 1, saa.DeviceID, saa.DeviceType, message, UserContext.UserName);

            //    throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_AUTORENEW_BLOCKED.AddPar(Parameter.CloudComputingId));
            //}
            
            //Get senority of customer
            int? daysOfSeniority = null;
            var logins = technoCustReadModelInterface.GetLoginsByIdAnagrafica(orderTotal.CustomerId);                        
            if (logins != null && logins.Any())
            {
                daysOfSeniority = technoCustReadModelInterface.GetUserDaysOfSeniority(logins.FirstOrDefault(), ProductFamily.Cloud);
            }            

            var customerInfo = custReadModelInterface.GetCustomer(null, orderTotal.CustomerId.ToString());
            var item = new ReadModel.ServiceAutoRenewItem()
            {
                CompanyId = saa.Company,
                DeviceID = saa.DeviceID,
                DeviceType = saa.DeviceType,
                IDAnagrafica = Parameter.CustomerId,
                Duration = 0,
                IDCollegamento = Parameter.CloudComputingId,
                IDOrdine = Parameter.OrderId,
                IDService = Parameter.CloudComputingId,
                TotalGrossAmount = orderTotal.TotalWithVat,
                Login = Parameter.Login,
                ProductType = saa.ProductType,
                RetryUntilDate = DateTime.Now.AddHours(3),
                CustomerInfo = customerInfo,
                DaysOfSeniority = daysOfSeniority
            };

            //var existsUnprovisionedRenewOrder = _technorailReadModelInterface.ExistsUnprovisionedRenewOrder(item.IDService, tableNameLink);
            //if (existsUnprovisionedRenewOrder)
            //{
            //    var message = string.Format("Ordine di rinnovo non evaso");
            //    autoRenewService.SetInfoLog(message, ClientIP, item.CompanyId, item.DeviceID, item.DeviceType, message, UserContext.UserName);

            //    throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_AUTORENEW_NOT_EVADED_RENEW_ORDER.AddPar(Parameter.CloudComputingId));
            //}

            try
            {
                cbaService.Validate(item);
            }
            catch (CBAException ex)
            {
                var message = string.Format("Fallita la validazione CBA [IdOrdine:{0}, IdServizio:{1}, Errore:{2}]", item.IDOrdine, item.IDCollegamento, ex);
                autoRenewService.SetInfoLog("cbaService.Validate", ClientIP, item.CompanyId, item.DeviceID, item.DeviceType, message, UserContext.UserName);
                AutoRenewUtilities.SetTicket(saa, AutoRenewUtilities.TicketStatus.AutoRenewFailed, message, null);
                throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_AUTORENEW_VALIDATION_CBA_FAILED.AddPar(item.IDOrdine, item.IDCollegamento, ex));
            }
            
            //Enqueue CBA auto payment
            cbaService.SetQueueCbaAutopay(item);

            //Insert order on ServiziAddebitiAutomaticiOrdini
            _technorailModelInterface.SaveAutomaticRenewalOrderId(Parameter.OrderId, saa.IDServizioAddebitoAutomatico);
            string messageLog = string.Format("Ordine di autorinnovo {0} creato e pagamento accodato correttamente", Parameter.OrderId);
            AutoRenewUtilities.SetTicket(saa, AutoRenewUtilities.TicketStatus.AutoRenewSuccess, messageLog, null);
            //Set ticket blocked
            //saa.Blocked = true;
            //saa.OrderID = Parameter.OrderId.ToString();
            //var successfullyBlocked = _technorailModelInterface.SetOrderIDAndBlockRenew(saa);
        }

        public override void Reverse()
        {
                        
        }        
    }
}
