using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ArubaWF.DcServices.WFOrder;
using Aruba.Workflow.ArubaWF.WFInvoice;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.DcServices.WFAutoRenewSD
{
    public class WFMakeDcServiceAutoRenew : WorkflowBase<DTO.MakeDcServiceAutoRenewParameter, ReadModel.MakeDcServiceAutoRenewResult, NullWorkflowOperationValidator<DTO.MakeDcServiceAutoRenewParameter>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        public WFMakeDcServiceAutoRenew(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            var operationPar = Parameter;
            steps.Add(new OPPrepareDcServiceAutoRenew(operationPar));
            if (!Parameter.OrderIdRenew.HasValue)
            {
                steps.Add(new OPSaveOrder(new DTO.DedicatedServerOrder()));
                steps.Add(new OPSetInvoiceData(new DTO.SetInvoicingDataRequest()));
            }            
            steps.Add(new OPPayDcServiceAutoRenew(new DTO.PayDcServiceAutoRenewParameter()));
            return steps;
        }        

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
            if (operation is OPSaveOrder)
            {
                //Service Dedicated Server
                var currentStep = operation as OPSaveOrder;
                var prepareOrderStepResult = GetStepOperation<OPPrepareDcServiceAutoRenew>().Result;                
                currentStep.Parameter.AdditionalCostDuration = prepareOrderStepResult.AdditionalCostDuration;
                currentStep.Parameter.CustomerID = prepareOrderStepResult.CustomerID;
                currentStep.Parameter.Duration = prepareOrderStepResult.Duration;
                currentStep.Parameter.IsRenewal = prepareOrderStepResult.IsRenewal;
                currentStep.Parameter.ListOfProducts = prepareOrderStepResult.ListOfProducts;
                currentStep.Parameter.LoginAttributes = prepareOrderStepResult.LoginAttributes;
                currentStep.Parameter.OrderAttributes = prepareOrderStepResult.OrderAttributes;
                currentStep.Parameter.PaymentID = prepareOrderStepResult.PaymentID;
                currentStep.Parameter.PriceListCode = prepareOrderStepResult.PriceListCode;
                currentStep.Parameter.RootServerCategory = prepareOrderStepResult.RootServerCategory;
                currentStep.Parameter.SendMail = prepareOrderStepResult.SendMail;
                currentStep.Parameter.ServerID = prepareOrderStepResult.ServerID;
                currentStep.Parameter.ServerName = prepareOrderStepResult.ServerName;
                currentStep.Parameter.Signatures = prepareOrderStepResult.Signatures;
                currentStep.Parameter.VoucherCode = prepareOrderStepResult.VoucherCode;
                currentStep.Parameter.LoginID = prepareOrderStepResult.LoginID;
                currentStep.Parameter.IsActive1MonthOffer = prepareOrderStepResult.IsActive1MonthOffer;
                currentStep.Parameter.AutoEvadeArticles = prepareOrderStepResult.AutoEvadeArticles;
            }
            else if (operation is OPSetInvoiceData)
            {                
                var currentStep = operation as OPSetInvoiceData;
                var invoiceDataRequest = GetSetInvoicingDataRequest();
                if (invoiceDataRequest != null)
                {
                    currentStep.Parameter.IDCompany = invoiceDataRequest.IDCompany;
                    currentStep.Parameter.AppName = invoiceDataRequest.AppName;
                    currentStep.Parameter.ClientIP = invoiceDataRequest.ClientIP;
                    currentStep.Parameter.IDCompany = invoiceDataRequest.IDCompany;
                    currentStep.Parameter.Operator = invoiceDataRequest.Operator;
                    currentStep.Parameter.Login = invoiceDataRequest.Login;
                    currentStep.Parameter.Services = invoiceDataRequest.Services;
                    currentStep.Parameter.IsAutoRenew = invoiceDataRequest.IsAutoRenew;
                    currentStep.Parameter.Orders = invoiceDataRequest.Orders;
                }                
            }
            else if (operation is OPPayDcServiceAutoRenew)
            {
                var currentStep = operation as OPPayDcServiceAutoRenew;
                var prepareOrderStepResult = GetStepOperation<OPPrepareDcServiceAutoRenew>().Result;                

                currentStep.Parameter.ServiceId = Parameter.ServiceId;
                currentStep.Parameter.ServiceType = Parameter.ServiceType;
                currentStep.Parameter.CustomerId = prepareOrderStepResult.CustomerID;                
                currentStep.Parameter.LoginId = prepareOrderStepResult.LoginID.Value;
                currentStep.Parameter.NextRenewDate = Parameter.NextRenewDate;

                currentStep.Parameter.OrderId = GetOrderId();                
            }
        }

        private DTO.SetInvoicingDataRequest GetSetInvoicingDataRequest()
        {
            if (!Parameter.OrderIdRenew.HasValue)
            {
                //Save Invoice Data               
                var technoCustReadModelInterface = new Interfaces.ReadModel.TECHNO_CUST_ReadModelInterface(UserContext);
                var prepareOrder_StepResult = GetStepOperation<OPPrepareDcServiceAutoRenew>().Result;                

                if (prepareOrder_StepResult.LoginID.HasValue)
                {
                    var loginInfo = technoCustReadModelInterface.GetLoginByLoginId(prepareOrder_StepResult.LoginID.Value);

                    if (loginInfo != null)
                    {
                        DTO.Enums.InvoiceServiceType serviceType;
                        string serviceDescription = prepareOrder_StepResult.ServerName;

                        if (Parameter.ServiceType == DTO.Enums.DcServiceType.DedicatedServer)
                        {
                            serviceType = DTO.Enums.InvoiceServiceType.ServerDedicati;
                        }
                        else
                        {
                            serviceType = DTO.Enums.InvoiceServiceType.Housing;
                        }

                        var serviceId = Parameter.ServiceId;
                        var orderId = GetOrderId();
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
                            
                            var invoiceParameter = new DTO.SetInvoicingDataRequest();
                            invoiceParameter.IDCompany = 1;
                            invoiceParameter.AppName = Message.AppName;
                            invoiceParameter.ClientIP = ClientIP;
                            invoiceParameter.IDCompany = CompanyID ?? 1;
                            invoiceParameter.Operator = UserContext.UserName;
                            invoiceParameter.Login = loginInfo.Login;
                            invoiceParameter.Services = services;
                            invoiceParameter.IsAutoRenew = true;
                            invoiceParameter.Orders = orders;

                            return invoiceParameter;
                        }
                    }
                }
            }

            return null;
        }

        private int GetOrderId()
        {
            if (Parameter.OrderIdRenew.HasValue)
            {
                return Parameter.OrderIdRenew.Value;
            }
            else
            {
                var orderStepResult = GetStepOperation<OPSaveOrder>().Result;
                return orderStepResult.OrderID;
            }
        }        
    }
}
