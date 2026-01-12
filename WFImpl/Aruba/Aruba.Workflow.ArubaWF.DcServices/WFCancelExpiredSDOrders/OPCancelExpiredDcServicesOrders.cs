using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using System;
using System.Collections.Generic;
using DTO = Aruba.Business.DTO;
using RM = Aruba.Business.ReadModel;
using NTF = Aruba.WebApi.Client.Notifications;
using System.Configuration;
using Aruba.MessageBrokerSystem.Entities;
using System.Linq;

namespace Aruba.Workflow.ArubaWF.DcServices
{
    internal class OPCancelExpiredDcServicesOrders : OperationBase<DTO.CancelExpiredDcServicesOrdersParameter, RM.CancelExpiredDcServicesOrdersResponse, NullWorkflowOperationValidator<DTO.CancelExpiredDcServicesOrdersParameter>>
    {
        private readonly string MAIN_ARTICLE_IDS = "35,374,375";//ConfigurationManager.AppSettings["MYDC.CancelExpiredOrders.Main.ArticleIDs"];

        public override bool CanReverse { get { return true; } }

        public override bool CanRetry { get { return true; } }

        public OPCancelExpiredDcServicesOrders(DTO.CancelExpiredDcServicesOrdersParameter parameter) : base(parameter) { }

        public override void Reverse()
        {
            
        }

        public override void Run()
        {
            var technoCommModelInterface = new TECHNO_COMM_ModelInterface(UserContext);
            var technoServReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);
            var tcustReadModel = new TECHNO_CUST_ReadModelInterface(UserContext);
            var tcReadModel = new TECHNO_COMM_ReadModelInterface(UserContext);

            Result = new RM.CancelExpiredDcServicesOrdersResponse();

            List<RM.DedicatedServersExpiredOrder> ordersToCancel = technoServReadModelInterface.GetDedicatedServersExpiredOrders(Parameter.NumDaysBefore, Parameter.NumRecMax, MAIN_ARTICLE_IDS);


           


            foreach (var orderToCancel in ordersToCancel)
            {
                string error = null;
                try
                {

                    string login = "";
                    string nomeCognomeOragioneSociale = "";
                    var orderDet  = tcReadModel.GetOrderDetail(orderToCancel.OrderId);
                    if (orderDet != null)
                    {
                        var anagraficaID = (int)orderDet.IDAnagrafica;

                        //Get Customer Data
                        var loginID = tcustReadModel.GetIdLoginByIdAnagrafica((int)anagraficaID).FirstOrDefault();
                        var customerInfo = tcustReadModel.GetAnagraficaByLoginId((int)loginID);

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

                        login = tcustReadModel.GetLoginByLoginId((int)loginID).Login;

                        var resultCancelOrder = technoCommModelInterface.CancelOrder(orderToCancel.OrderId);
                        if (resultCancelOrder.ReturnValue != 1)
                        {
                            error = resultCancelOrder.DescErrore;
                        }

                        var recipients = new List<NTF.Recipient>
                        {
                            new NTF.Recipient(orderToCancel.Email, NTF.AddressTypes.Mail)
                        };
                        var parameters = new List<NTF.Parameter>
                        {
                            new NTF.Parameter("ORDERID", orderToCancel.OrderId),
                            new NTF.Parameter("DATAORDINE", orderToCancel.DateOrder.Value.ToString("dd-MM-yyyy")),
                            new NTF.Parameter("NOMECOGNOMEORAGIONESOCIALE", nomeCognomeOragioneSociale),
                            new NTF.Parameter("P:LOGIN", login)
                        };

                        NTF.NotificationsCaller.SendNotification(
                            serviceType: NTF.ServiceTypes.DCSERVICE,
                            notificationType: NTF.NotificationTypes.AnnullamentoAutoSDC,
                            recipients: recipients,
                            parameters: parameters,
                            languageIsoCode: customerInfo.CommLanguage
                        );

                    }
                    else
                    {
                        throw new WorkflowOperationException(MessageCodesMyDatacenter.ERR_MYDC_IDLOGIN_NOT_VALID);
                    }

                }
                catch (Exception ex)
                {
                    error = ex.ToString();
                }
                finally
                {
                    Result.Details.Add(new RM.CancelExpiredDcServicesOrdersDetail()
                    {
                        OrderId = orderToCancel.OrderId.ToString(),
                        OrderDate = orderToCancel.DateOrder,
                        Error = error
                    });
                }
            }
        }
    }
}
