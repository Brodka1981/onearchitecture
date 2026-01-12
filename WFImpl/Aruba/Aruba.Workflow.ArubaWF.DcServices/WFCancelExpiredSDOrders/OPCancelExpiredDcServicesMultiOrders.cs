using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using NTF = Aruba.WebApi.Client.Notifications;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using System.Transactions;
using Aruba.MessageBrokerSystem.Entities;
using System.Configuration;

namespace Aruba.Workflow.ArubaWF.DcServices
{
    internal class OPCancelExpiredDcServicesMultiOrders : OperationBase<DTO.CancelExpiredDcServicesOrdersParameter, ReadModel.CancelExpiredDcServicesOrdersResponse, NullWorkflowOperationValidator<DTO.CancelExpiredDcServicesOrdersParameter>>
    {
        private readonly string MAIN_ARTICLE_IDS = ConfigurationManager.AppSettings["MYDC.CancelExpiredOrders.Main.ArticleIDs"];

        public override bool CanReverse { get { return true; } }

        public override bool CanRetry { get { return true; } }
        public OPCancelExpiredDcServicesMultiOrders(DTO.CancelExpiredDcServicesOrdersParameter parameter) : base(parameter) { }

        public override void Reverse()
        {

        }

        public override void Run()
        {
            //TODO: spostare in web.config

            var technoCommModelInterface = new TECHNO_COMM_ModelInterface(UserContext);
            var technoCommReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);

            //from this context i get only the list of Multiorders to be deleted
            var technoServReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);
            var technoCustReadModelInterface = new TECHNO_CUST_ReadModelInterface(UserContext); //needed to retrieve customer details

            Result = new ReadModel.CancelExpiredDcServicesOrdersResponse();

            //TODO: Aggiungere Try/Catch

            List<ReadModel.DedicatedServersExpiredMultiOrder> multiOrdersToCancel = technoServReadModelInterface.GetDedicatedServersExpiredMultiOrders(Parameter.NumDaysBefore, Parameter.NumRecMax, MAIN_ARTICLE_IDS);

            foreach(var multiOrderToCancel in multiOrdersToCancel)
            {
                string error = null;
                try
                {
                    using (var transaction = new TransactionScope())
                    {
                        ReadModel.MultiOrderDetail multiOrderDetail = technoCommReadModelInterface.GetMultiorderdetail(multiOrderToCancel.MultiOrderId);

                        foreach (var orderToCancel in multiOrderDetail.Orders)
                        {
                            var resultCancelOrder = technoCommModelInterface.CancelOrder(orderToCancel.OrderId, null, false);
                            if (resultCancelOrder.ReturnValue != 1)
                            {
                                error = $"Error on order {orderToCancel.OrderId}:  {resultCancelOrder.DescErrore}";
                                throw new WorkflowOperationException(MessageCodesDedicatedServer.ERR_DCSERVICE_CANCELORDER.AddPar(orderToCancel.OrderId).AddPar(error));
                            }

                        }

                        transaction.Complete();
                    }
                    string login = "";
                    string nomeCognomeOragioneSociale = "";
                    var services = technoServReadModelInterface.GetMyDatacenterMultiOrderDataForNotification(multiOrderToCancel.MultiOrderId);
                    //Get Customer Data

                    if (services != null)
                    {
                        int loginID = services.First().LoginID;
                        var customerInfo = technoCustReadModelInterface.GetAnagraficaByLoginId(loginID);
                        if (customerInfo != null)
                        {
                            //dati cliente
                            if (customerInfo.FirstName != "") { nomeCognomeOragioneSociale = customerInfo.FirstName + " " + customerInfo.BusinessName; }
                            else { nomeCognomeOragioneSociale = customerInfo.BusinessName; }
                        }
                        else
                        {
                            throw new WorkflowOperationException(MessageCodesMyDatacenter.ERR_MYDC_IDLOGIN_NOT_VALID.AddPar(loginID));
                        }

                        login = technoCustReadModelInterface.GetLoginByLoginId((int)loginID).Login;

                        var recipients = new List<NTF.Recipient>
                        {
                            new NTF.Recipient(multiOrderToCancel.Email, NTF.AddressTypes.Mail)
                        };

                        var parameters = new List<NTF.Parameter>
                    {
                        new NTF.Parameter("ORDERID", multiOrderToCancel.MultiOrderId),
                        new NTF.Parameter("DATAORDINE", multiOrderToCancel.DateOrder.Value.ToString("dd-MM-yyyy")),
                        new NTF.Parameter("NOMECOGNOMEORAGIONESOCIALE", nomeCognomeOragioneSociale),
                        new NTF.Parameter("P:LOGIN",login)
                    };

                        //TODO: Verificare serviceType e notificationType.
                        NTF.NotificationsCaller.SendNotification(
                            serviceType: NTF.ServiceTypes.DCSERVICE,
                            notificationType: NTF.NotificationTypes.AnnullamentoAutoSDC,
                            recipients: recipients,
                            parameters: parameters,
                            languageIsoCode: customerInfo.CommLanguage
                        );
                    }

                    else
                        throw new WorkflowOperationException(MessageCodesDcsOrder.ERR_DCSORDER_SAVEORDER_GET_LOGIN);
                }

                catch (Exception ex)
                {
                    error = ex.Message;
                }

                finally
                {
                    Result.Details.Add(new ReadModel.CancelExpiredDcServicesOrdersDetail()
                    {
                        OrderId = multiOrderToCancel.MultiOrderId,
                        OrderDate = multiOrderToCancel.DateOrder,
                        Error = error
                    });
                }
            }
        }

    }
}
