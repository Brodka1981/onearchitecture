using System;
using System.Collections.Generic;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using NTF = Aruba.WebApi.Client.Notifications;
using Aruba.Interfaces.ReadModel;

namespace Aruba.Workflow.ArubaWF.DcServices.WFOrder
{
    public class OPSendMailForCancelOrder : OperationBase<DTO.SendMailForCancelOrderInfo, DTO.SendMailForCancelOrderResult, NullWorkflowOperationValidator<DTO.SendMailForCancelOrderInfo>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPSendMailForCancelOrder(DTO.SendMailForCancelOrderInfo parameter) : base(parameter) { }

        public override void Run()
        {
            try
            {
                var technoCommReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
                var tcustReadModel = new TECHNO_CUST_ReadModelInterface(UserContext);
                var customerData = tcustReadModel.GetAnagraficaDetails(Parameter.CustomerId);
                var multiOrderDetail = technoCommReadModelInterface.GetMultiorderdetail(Parameter.OrderId);
                string dataOrdine = "";
                if (multiOrderDetail.Orders.Count>0)
                {
                    int idOrdine = multiOrderDetail.Orders[0].OrderId;
                    //c'è da prender eil singolo ordine perchè in GetMultiorderdetail non c'è la dataordine
                    var order = technoCommReadModelInterface.GetOrderDetail(idOrdine);
                    if (order.DataOrdine.HasValue) 
                    {
                        dataOrdine = order.DataOrdine.Value.ToShortDateString();
                    };
                    
                }
                string nomeCognomeOragioneSociale = "";
                string login = "";
               
                

                if (customerData.FirstName != "" ) { nomeCognomeOragioneSociale = customerData.FirstName + " " + customerData.BusinessName; }
                else { nomeCognomeOragioneSociale = customerData.BusinessName; }
                if (!string.IsNullOrEmpty(ContextUserName))
                {
                    login = ContextUserName;
                }
                else
                    throw new WorkflowOperationException(MessageCodesDcsOrder.ERR_DCSORDER_SAVEORDER_GET_LOGIN);

                var recipients = new List<NTF.Recipient>
                        {
                            new NTF.Recipient(customerData.Email, NTF.AddressTypes.Mail)
                        };
                var parameters = new List<NTF.Parameter>
                        {
                            //Master Template variables:
                            new NTF.Parameter("P:LOGIN", login),

                            new NTF.Parameter("ORDERID", Parameter.OrderId),
                            new NTF.Parameter("NOMECOGNOMEORAGIONESOCIALE", nomeCognomeOragioneSociale),
                            new NTF.Parameter("DATAORDINE", dataOrdine)

                        };

                NTF.NotificationsCaller.SendNotification(
                    serviceType: NTF.ServiceTypes.DCSERVICE,
                    notificationType: NTF.NotificationTypes.CancellazioneACSC,
                    recipients: recipients,
                    parameters: parameters,
                    languageIsoCode: customerData.CommLanguage
                );
            }
            catch (WorkflowOperationException wex)
            {
                throw wex;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesDcsOrder.ERR_DCSORDER_SEND_MAIL_FAILED,e);
            }
        }

        public override void Reverse()
        {

        }
    }
}
