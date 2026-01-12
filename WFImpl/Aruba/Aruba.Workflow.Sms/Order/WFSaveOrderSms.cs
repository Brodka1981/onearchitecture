using Aruba.MessageBrokerSystem.Entities;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Sms
{
    public class WFSaveOrderSms : WorkflowBase<DTO.SmsOrder, ReadModel.SmsOrderResult, NullWorkflowOperationValidator<DTO.SmsOrder>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public WFSaveOrderSms(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            var operationPar = Parameter;
            steps.Add(new OPSaveOrderSms(operationPar));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }

        public override void ExecuteNextWorkflowAsync()
        {
            // https://jira.aruba.it/browse/SWALSD-1483
            // 14/11/2022 disattivato invio notifica "Sms Order Saved Recharge Client" in quanto viene rieseguita piu dardi (SendOrderSavedRechargeNotification).
            // Ne risultava un doppio invio della stessa email al cliente.

            //var par = new DTO.SendMailForSmsOrderInfo
            //{
            //    CustomerId = Parameter.CustomerId,
            //    Login = Parameter.Login,
            //    OrderId = Result.OrderID,
            //    Price = Result.TotalPrice,
            //    SmsQuantity = Result.SmsQuantity,
            //    CompanyCode = Parameter.CompanyCode,
            //    BrandCode = Parameter.BrandCode,
            //    SmsProfileId = Parameter.SmsProfileId
            //};
            //base.ExecuteWorkflowAsync("Aruba.Workflow.Sms", "Aruba.Workflow.Sms.WFSendMailForOrderSms", par);

            //Save Invoice Data               
            var saveOrder_StepResult = GetStepOperation<OPSaveOrderSms>().Result;
            DTO.Enums.InvoiceServiceType serviceType = Business.DTO.Enums.InvoiceServiceType.SMS;            

            var serviceId = saveOrder_StepResult.ServiceID;
            var serviceDescription = string.Format("Sms{0}",serviceId);
            var orderId = saveOrder_StepResult.OrderID;
            var login = Parameter.Login; // ContextUserName;
            if (serviceId > 0 && orderId > 0)
            {
                var services = new System.Collections.Generic.List<DTO.InvoiceDataService>() {
                    new DTO.InvoiceDataService()
                    {
                        IdService = serviceId,
                        ServiceType = serviceType,
                        ServiceDescription = serviceDescription
                    }
                };

                var orders = new List<int>() { orderId };
                SetInvoiceData(login, serviceId, services, orders);
            }

        }

        private void SetInvoiceData(string login, int serviceId, List<DTO.InvoiceDataService> services, List<int> orders)
        {
            var invoiceParameter = new DTO.SetInvoicingDataRequest();
            invoiceParameter.IDCompany = 1;
            invoiceParameter.AppName = Message.AppName;            
            invoiceParameter.ClientIP = ClientIP;
            invoiceParameter.IDCompany = CompanyID ?? 1;
            invoiceParameter.Operator = UserContext.UserName;
            invoiceParameter.CustomerInvoiceIdentity = Parameter.CustomerInvoiceIdentity;
            invoiceParameter.Login = login;
            invoiceParameter.Services = services;
            invoiceParameter.Orders = orders;

            base.ExecuteWorkflowAsync("Aruba.Workflow.ArubaWF", "Aruba.Workflow.ArubaWF.WFInvoice.WFSetInvoiceData", invoiceParameter);
        }
    }
}