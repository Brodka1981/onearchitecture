using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ArubaWF.WFInvoice;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Cloud
{
    public class WFMakeCloudAutoRecharge : WorkflowBase<DTO.MakeCloudAutoRechargeParameter, ReadModel.MakeCloudAutoRechargeResult, NullWorkflowOperationValidator<DTO.MakeCloudAutoRechargeParameter>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public WFMakeCloudAutoRecharge(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            var operationPar = Parameter;
            steps.Add(new OPPrepareCloudAutoRecharge(operationPar));
            if (!Parameter.OrderId.HasValue)
            {
                steps.Add(new OPSaveOrderCloud(new DTO.CloudOrder()));
            }

            steps.Add(new OPSetInvoiceData(new DTO.SetInvoicingDataRequest()));
            steps.Add(new OPPayCloudAutoRecharge(new DTO.PayCloudAutoRechargeParameter()));
            return steps;
        }

        private DTO.SetInvoicingDataRequest GetSetInvoicingDataRequest()
        {
            var prepareOrder_StepResult = GetStepOperation<OPPrepareCloudAutoRecharge>().Result;
            ReadModel.CloudOrderResult saveOrder_StepResult = null;
            if (!Parameter.OrderId.HasValue)
                saveOrder_StepResult = GetStepOperation<OPSaveOrderCloud>().Result;
            
            var serviceType = Business.ReadModel.enums.InvoiceServiceType.CloudComputing;
            var serviceId = Parameter.CloudComputingId;
            var orderId = Parameter.OrderId.HasValue ? Parameter.OrderId : (saveOrder_StepResult != null ? saveOrder_StepResult.OrderID : 0);
            var login = prepareOrder_StepResult.Login;
            if (serviceId > 0 && orderId > 0)
            {
                var services = new System.Collections.Generic.List<DTO.InvoiceDataService>() {
                    new DTO.InvoiceDataService()
                    {
                        IdService = serviceId,
                        ServiceType = (DTO.Enums.InvoiceServiceType)serviceType,
                        ServiceDescription = "Ricarica Cloud"
                    }
                };

                var orders = new List<int>() { orderId.Value };

                var invoiceParameter = new DTO.SetInvoicingDataRequest();
                invoiceParameter.IDCompany = 1;
                invoiceParameter.AppName = Message.AppName;
                invoiceParameter.ClientIP = ClientIP;
                invoiceParameter.IDCompany = CompanyID ?? 1;
                invoiceParameter.Operator = UserContext.UserName;
                invoiceParameter.Login = login;
                invoiceParameter.Services = services;
                invoiceParameter.IsAutoRenew = true;
                invoiceParameter.Orders = orders;

                return invoiceParameter;
            }

            return null;

        }


        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
            if (operation is OPSaveOrderCloud)
            {
                //Service Dedicated Server
                var currentStep = operation as OPSaveOrderCloud;
                var prepareOrderStepResult = GetStepOperation<OPPrepareCloudAutoRecharge>().Result;
                currentStep.Parameter.CloudCompanyID = prepareOrderStepResult.CloudCompanyID;
                currentStep.Parameter.CloudParentCompanyID = prepareOrderStepResult.CloudParentCompanyID;
                currentStep.Parameter.CustomerID = prepareOrderStepResult.CustomerID;
                currentStep.Parameter.ForceDefaultVatRate = prepareOrderStepResult.ForceDefaultVatRate;
                currentStep.Parameter.FriendCode = prepareOrderStepResult.FriendCode;
                currentStep.Parameter.IdRivAna = prepareOrderStepResult.IdRivAna;
                currentStep.Parameter.Login = prepareOrderStepResult.Login;
                currentStep.Parameter.PaymentTypeId = prepareOrderStepResult.PaymentTypeId;
                currentStep.Parameter.RechargeCredit = prepareOrderStepResult.RechargeCredit;
                currentStep.Parameter.RechargeCreditProductCode = prepareOrderStepResult.RechargeCreditProductCode;
                currentStep.Parameter.ResellerInfo = prepareOrderStepResult.ResellerInfo;
                currentStep.Parameter.ResellerOwnerData = prepareOrderStepResult.ResellerOwnerData;
                currentStep.Parameter.SendMail = prepareOrderStepResult.SendMail;
                currentStep.Parameter.UserType = prepareOrderStepResult.UserType;
                currentStep.Parameter.VoucherCode = prepareOrderStepResult.VoucherCode;
            }
            else if (operation is OPSetInvoiceData)
            {
                var currentStep = operation as OPSetInvoiceData;
                var invoiceDataRequest = GetSetInvoicingDataRequest();
                currentStep.Parameter.IDCompany = invoiceDataRequest.IDCompany;
                currentStep.Parameter.AppName = invoiceDataRequest.AppName;
                currentStep.Parameter.ClientIP = invoiceDataRequest.ClientIP;
                currentStep.Parameter.IDCompany = invoiceDataRequest.IDCompany;
                currentStep.Parameter.Operator = invoiceDataRequest.Operator;
                currentStep.Parameter.Login = invoiceDataRequest.Login;
                currentStep.Parameter.Services = invoiceDataRequest.Services;
                currentStep.Parameter.IsAutoRenew = invoiceDataRequest.IsAutoRenew;
                currentStep.Parameter.Orders = invoiceDataRequest.Orders;

                if (Parameter.OrderId.HasValue)
                {
                    var invoiceReadModel = new Aruba.Interfaces.ReadModel.INVOICE_ReadModelInterface(UserContext);
                    var iod = invoiceReadModel.GetInvoicingDataByOrderId(Parameter.OrderId.Value);
                    currentStep.Parameter.BypassOperation = iod != null;
                }
            }
            else if (operation is OPPayCloudAutoRecharge)
            {
                var currentStep = operation as OPPayCloudAutoRecharge;
                var prepareOrderStepResult = GetStepOperation<OPPrepareCloudAutoRecharge>().Result;

                currentStep.Parameter.CloudComputingId = Parameter.CloudComputingId;
                currentStep.Parameter.CustomerId = prepareOrderStepResult.CustomerID;
                currentStep.Parameter.TotalAmount = prepareOrderStepResult.RechargeCredit.Value;
                currentStep.Parameter.Login = prepareOrderStepResult.Login;

                if (!Parameter.OrderId.HasValue)
                {
                    var orderStepResult = GetStepOperation<OPSaveOrderCloud>().Result;
                    currentStep.Parameter.OrderId = orderStepResult.OrderID;
                }
                else
                {
                    currentStep.Parameter.OrderId = Parameter.OrderId.Value;
                }
            }
        }

    }
}
