using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.DcServices.WFOrder
{
    public class WFSaveOrderDedicatedServers : WorkflowBase<DTO.DedicatedServerOrder, ReadModel.DcServiceOrderResult, NullWorkflowOperationValidator<DTO.DedicatedServerOrder>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public WFSaveOrderDedicatedServers(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            var operationPar = Parameter;
            steps.Add(new OPSaveOrder(operationPar));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {

        }

        public override void ExecuteNextWorkflowAsync()
        {
            var stepResult = GetStepOperation<OPSaveOrder>().Result;

            if (!Parameter.SendMail.HasValue || Parameter.SendMail == true)
            {                
                var par = new DTO.SendMailForOrderInfo();
                par.IDOrder = Result.OrderID;
                par.PaymentID = Parameter.PaymentID;
                par.CustomerID = Parameter.CustomerID;
                par.OrderVatValue = stepResult.OrderVatValue;
                par.ListOfProducts = Parameter.ListOfProducts;
                par.IsRenewal = Parameter.IsRenewal;
                par.ServerName = Result.ServerName;
                par.ServerID = Parameter.ServerID;
                par.Duration = Parameter.Duration;
                par.AdjustUpgradeDuration = Parameter.AdditionalCostDuration;
                par.ExpirationDate = Parameter.ExpirationDate;

                if(stepResult.DiscountsApplied!= null && stepResult.DiscountsApplied.Any())
                {
                    par.DiscountApplied = stepResult.DiscountsApplied.Select(da =>
                       new DTO.DiscountApplied()
                       {
                           IsTotalDiscount = da.IsTotalDiscount,
                           DiscountAmount = da.DiscountAmount,
                           DiscountArticleId = da.DiscountArticleId,
                           DiscountProductCode = da.DiscountProductCode,
                           DiscountProductName = da.DiscountProductName
                       }
                    ).ToList();
                }

                if (stepResult.VoucherDetails != null)
                {
                    par.VoucherDetails = new Business.DTO.VoucherUsedDetails()
                    {
                        TotalDiscountAmount = stepResult.VoucherDetails.TotalDiscountAmount,
                        VoucherCode = stepResult.VoucherDetails.VoucherCode
                    };
                }
                

                base.ExecuteWorkflowAsync("Aruba.Workflow.ArubaWF.DcServices", "Aruba.Workflow.ArubaWF.DcServices.WFOrder.WFSendMailForOrder", par);
            }

            //Save Invoice Data               

            DTO.Enums.InvoiceServiceType serviceType;
            string serviceDescription;

            if (stepResult.DcServiceType == ReadModel.Enums.DcServiceType.DedicatedServer)
            {
                serviceType = DTO.Enums.InvoiceServiceType.ServerDedicati;
                serviceDescription = Result.ServerName;
            }
            else
            {
                serviceType = DTO.Enums.InvoiceServiceType.Housing;
                serviceDescription = Result.ServerName;
            }

            var serviceId = stepResult.ServiceID;
            var orderId = stepResult.OrderID;
            var login = ContextUserName;
            if (serviceId.HasValue && orderId > 0)
            {
                var services = new System.Collections.Generic.List<DTO.InvoiceDataService>() {
                    new DTO.InvoiceDataService()
                    {
                        IdService = serviceId.Value,
                        ServiceType = serviceType,
                        ServiceDescription = serviceDescription
                    }
                };

                var orders = new List<int>() { orderId };

                SetInvoiceData(login, serviceId.Value, services, orders);
            }

        }

        private void SetInvoiceData(string login, int serviceId, List<DTO.InvoiceDataService> services, List<int> orders)
        {            
            var invoiceParameter = new DTO.SetInvoicingDataRequest();
            invoiceParameter.CustomerInvoiceIdentity = Parameter.CustomerInvoiceIdentity;
            invoiceParameter.IDCompany = 1;
            invoiceParameter.AppName = Message.AppName;            
            invoiceParameter.ClientIP = ClientIP;
            invoiceParameter.IDCompany = CompanyID ?? 1;
            invoiceParameter.Operator = UserContext.UserName;            
            invoiceParameter.Login = login;
            invoiceParameter.Services = services;
            invoiceParameter.Orders = orders;

            base.ExecuteWorkflowAsync("Aruba.Workflow.ArubaWF", "Aruba.Workflow.ArubaWF.WFInvoice.WFSetInvoiceData", invoiceParameter);
        }

    }
}
