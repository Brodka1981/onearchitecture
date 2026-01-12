using System.Collections.ObjectModel;
using Aruba.Business.DTO;
using Aruba.Business.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Cloud.WFOrder;
using System.Collections.Generic;
using DTO = Aruba.Business.DTO;
using System.Linq;

namespace Aruba.Workflow.Cloud
{
    public class WFRephraseOrdersCloud : WorkflowBase<CloudRephraseOrdersRequest, RephraseOrdersCloudResponse, NullWorkflowOperationValidator<CloudRephraseOrdersRequest>>
    {
        public WFRephraseOrdersCloud(MessageBrokerRequest message) : base(message)
        {
        }

        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }
        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            var operationPar = Parameter;
            steps.Add(new OPRephraseOrdersCloud(operationPar));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        { }

        public override void ExecuteNextWorkflowAsync()
        {
            //Save Invoice Data   
            var saveOrders_StepResult = GetStepOperation<OPRephraseOrdersCloud>().Result;
            var serviceType = Business.ReadModel.enums.InvoiceServiceType.CloudComputing;
            var orders = saveOrders_StepResult.Orders;

            if (orders.Any())
            {
                var Logins = orders
                    .Select(x => x.Login)
                    .Distinct().ToList();
                foreach (var Login in Logins)
                {
                    var serviceIds = orders
                        .Where(x => x.Login == Login)
                        .Select(x => x.ServiceID)
                        .Distinct().ToList();
                    foreach (var serviceId in serviceIds)
                    {
                        var orderIds = orders
                            .Where(x => x.ServiceID == serviceId && x.Login == Login && x.RephrasedOrder > 0)
                            .Select(x => x.RephrasedOrder).ToList();
                        if (orderIds.Any())
                        {
                            var services = new System.Collections.Generic.List<DTO.InvoiceDataService>() {
                                new DTO.InvoiceDataService()
                                {
                                    IdService = serviceId,
                                    ServiceType = (DTO.Enums.InvoiceServiceType)serviceType,
                                    ServiceDescription = "Ricarica Cloud"
                                }
                            };
                            SetInvoiceData(Login, serviceId, serviceType, services, orderIds);
                        };
                    }
                }
            }
        }

        private void SetInvoiceData(string login, int serviceId, Business.ReadModel.enums.InvoiceServiceType serviceType, List<DTO.InvoiceDataService> services, List<int> orders)
        {
            string invoicePec = null;
            string sdiCode = null;

            //if (UserContext == null)
            //{
            //    UserContext = new Aruba.Interfaces.Common.UserContext()
            //    {
            //        UserName = Parameter.Operator
            //    };
            //}

            //If null it will be get from prev Invoice data
            if (Parameter.CustomerInvoiceIdentity != null)
            {
                invoicePec = Parameter.CustomerInvoiceIdentity.InvoicePec;
                sdiCode = Parameter.CustomerInvoiceIdentity.SdiCode;
            }

            var invoiceParameter = new DTO.SetInvoicingDataRequest();
            invoiceParameter.IDCompany = 1;
            invoiceParameter.AppName = Message.AppName;            
            invoiceParameter.ClientIP = ClientIP;
            invoiceParameter.IDCompany = CompanyID ?? 1;
            invoiceParameter.Operator = UserContext.UserName;
            invoiceParameter.InvoicePec = invoicePec;
            invoiceParameter.SdiCode = sdiCode;
            invoiceParameter.Login = login;

            invoiceParameter.Services = services;

            invoiceParameter.Orders = orders;
            base.ExecuteWorkflowAsync("Aruba.Workflow.ArubaWF", "Aruba.Workflow.ArubaWF.WFInvoice.WFSetInvoiceData", invoiceParameter);
        }
    }
}