using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.Linq;
using Aruba.Business.DTO;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using NTF = Aruba.WebApi.Client.Notifications;

namespace Aruba.Workflow.Cloud
{
    public class OPSuspendedOrdersCloudReport : OperationBase<SuspendedOrdersCloudReport, bool, NullWorkflowOperationValidator<SuspendedOrdersCloudReport>>
    {
        public OPSuspendedOrdersCloudReport(SuspendedOrdersCloudReport parameter) : base(parameter)
        {
        }

        public override bool CanReverse { get; }

        public override bool CanRetry { get; }

        public override void Run()
        {
            Result = false;

            try
            {

                var cloudModelInterface = new TECHNO_CLOUD_ReadModelInterface(UserContext);

                var cloudSuspendedOrdersReportOrder = new List<CloudSuspendedOrdersReportOrder>();

                var suspendedOrders = cloudModelInterface.GetOrdersIntranet(
                    orderId: null
                    , serviceStatus: null
                    , paymentStatus: null
                    , fromDate: null
                    , toDate: null
                    , login: null
                    , name: null
                    , surname: null
                    , businessName: null
                    , vatNumber: null
                    , email: null
                    , taxCode: null
                    , userId: null
                    , account: null
                    , country: null
                    , voucherCode: null
                    , orderStatus: ((int)Business.ReadModel.CloudRechargeStatus.Suspended)
                    , isFirstOrder: null
                    , orderType: null
                    , companyId: null
                    , salesArea: null
                    , isAutoRecharge: null
                    , currentPage: 1
                    , pageSize: 1000
                    , userIds: null
                );

                cloudSuspendedOrdersReportOrder.AddRange(suspendedOrders.IntranetOrderList.Select(x => new CloudSuspendedOrdersReportOrder
                {
                    Id = x.IDOrdine,
                    Amount = x.ImportoRicarica,
                    Date = x.DataOrdine,
                    Login = x.Login,
                    PaymentDate = x.DataPagamento
                }));

                var recepients = ConfigurationManager.AppSettings["CloudSuspendedOrdersReport_to_recepients"]
                    .Split(';')
                    .Select(x => x.Trim()).Where(x => !String.IsNullOrWhiteSpace(x))
                    .ToList();

                var parameters = cloudSuspendedOrdersReportOrder.Select(x => new
                {
                    AMOUNT = x.Amount.ToString("C", new CultureInfo("it-IT")),
                    DATE = x.Date.ToString("dd/MM/yyyy"),
                    ID = x.Id.ToString(),
                    LOGIN = x.Login.ToString(),
                    PAYMENTDATE = x.Date.ToString("dd/MM/yyyy")
                }).ToList();

                NTF.NotificationsCaller.SendNotification(
                    NTF.ServiceTypes.CLOUD,
                    NTF.NotificationTypes.SuspendedOrdersCloudReport, 
                    recepients,
                    new List<NTF.Parameter>() 	/* Parametri della notifica */
                    {
                        new NTF.Parameter("REPORTDATE", DateTime.Now.ToString("dd/MM/yyyy")),
                        new NTF.Parameter("SUSPENDEDORDERSLIST", parameters)
                    },
                    "it",  /* lingua del template */
                    new NTF.AdditionalInfo  /* informazioni aggiuntive a fini di ricerca (opzionali) */
                    {
                        UniqueContextCode = DateTime.Now.ToString($"SuspendedOrdersCloudReport_{DateTime.Now.AddMonths(-1):MMyyyyy}")  /* generalmente usato nei WorkFlow di reminder */
                    } 	
                );

                Result = true;
            }
            catch (WorkflowOperationException wex)
            {
                throw wex;
            }
            catch (Exception e)
            {
                // todo : use 
                throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_SEND_SUSPENDED_ORDERS_REPORT)
                {
                    SystemException = e
                };
            }

        }

        public override void Reverse()
        {
            throw new NotImplementedException();
        }

        public class CloudSuspendedOrdersReportOrder
        {
            public int Id { get; set; }
            public string Login { get; set; }
            public DateTime Date { get; set; }
            public DateTime? PaymentDate { get; set; }
            public decimal Amount { get; set; }
        }
    }
}
