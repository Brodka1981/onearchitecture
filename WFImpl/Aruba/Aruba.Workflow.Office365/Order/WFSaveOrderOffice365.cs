using Aruba.MessageBrokerSystem.Entities;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using System.Configuration;
using Aruba.Interfaces.Model;


namespace Aruba.Workflow.Office365.Order
{
    public class WFSaveOrderOffice365 : WorkflowBase<DTO.Office365OrderInternal, ReadModel.OrderResult, WFSaveOrderOffice365Validator>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public WFSaveOrderOffice365(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            var operationPar = Parameter;
            steps.Add(new OPPrepareOrder(operationPar));
            steps.Add(new OPSaveOrder(new DTO.Office365Order()));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
            switch (CurrentStepNumber)
            {
                case 2:
                    {
                        var currentStep = operation as OPSaveOrder;
                        var prepareOrderStepResult = GetStepOperation<OPPrepareOrder>().Result;
                        currentStep.Parameter.Articles = prepareOrderStepResult.Articles;
                        currentStep.Parameter.CustomerId = prepareOrderStepResult.CustomerId;
                        currentStep.Parameter.Office365Id = prepareOrderStepResult.Office365Id;
                        currentStep.Parameter.OrderProductID = prepareOrderStepResult.OrderProductID;
                        currentStep.Parameter.OrderVatRate = prepareOrderStepResult.OrderVatRate;
                        currentStep.Parameter.VoucherCode = prepareOrderStepResult.VoucherCode;
                        currentStep.Parameter.TotalAmount = prepareOrderStepResult.TotalAmount;
                        break;
                    }
            }
        }
        
        public override void ExecuteNextWorkflowAsync()
        {
            var prepareOrderStepParameter = GetStepOperation<OPSaveOrder>().Parameter;
            var prepareOrderStepResult = GetStepOperation<OPSaveOrder>().Result;

            if (!Parameter.SendMail.HasValue || Parameter.SendMail == true)
            {                            
                var par = new DTO.SendMailForOrderInfo();
                par.IDOrder = Result.OrderID;
                par.CustomerID = prepareOrderStepParameter.CustomerId.Value;
                par.ServiceID = prepareOrderStepResult.ServiceID;
                par.OrderVatValue = prepareOrderStepParameter.OrderVatRate;                
                par.ListOfProducts = new List<DTO.ProductInfo>()
                {
                    new DTO.ProductInfo(){
                        Articles = new DTO.ArticlesInfo(){
                            ListOfArticles = prepareOrderStepParameter.Articles.Where(a=>a.Duration>0 && a.Quantity>0).ToList()
                        }
                    }
                };
                par.IsRenewal = (prepareOrderStepParameter.Office365Id > 0);

                if(prepareOrderStepResult.VoucherDetails != null)
                {
                    par.VoucherDetails = new DTO.VoucherUsedDetails()
                    {
                        VoucherCode = prepareOrderStepResult.VoucherDetails.VoucherCode,
                        TotalDiscountAmount = prepareOrderStepResult.VoucherDetails.TotalDiscountAmount,
                    };
                }

                base.ExecuteWorkflowAsync("Aruba.Workflow.Office365", "Aruba.Workflow.Office365.Schedulers.WFSendMailForOrder", par);
            }


            //Save Invoice Data               
            DTO.Enums.InvoiceServiceType serviceType = Business.DTO.Enums.InvoiceServiceType.Office365;            
            string serviceDescription = "Office365";

            //Get Licence type
            if(prepareOrderStepParameter!=null && prepareOrderStepParameter.Articles != null)
            {
                var serviceOrder = prepareOrderStepParameter.Articles.Where(a => a.Duration > 0 && a.Quantity > 0).FirstOrDefault();
                if (serviceOrder != null)
                {
                    serviceDescription = serviceOrder.Description;
                }
            }            

            var serviceId = prepareOrderStepResult.ServiceID;
            var orderId = prepareOrderStepResult.OrderID;
            var login = prepareOrderStepResult.Login;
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

            //Save Contracts only for MSO365-MSCUST
            var contractCodeMsCust = ConfigurationManager.AppSettings["OfficeMSCUST_ContractCode"];
            var contractCodeMsCustSigned = Parameter.Order.ContractSignatures.FirstOrDefault(cs => cs.ContractCode == contractCodeMsCust);
            if (contractCodeMsCustSigned != null)
            {
                var leglModelInterface = new LEGL_ModelInterface(UserContext);

                var contractSignatureToInsert = new DTO.LegalContractSignatureInternal()
                {
                    CompanyCode = UserContext.CompanyCode,
                    ContractCode = contractCodeMsCust,
                    IdAnagraficaTechnorail = prepareOrderStepParameter.CustomerId.Value,
                    IdLoginTechnorail = prepareOrderStepResult.IdLogin,
                    OrderCode = prepareOrderStepResult.OrderID.ToString(),
                    IsSigned = contractCodeMsCustSigned.IsSigned,
                    Language = contractCodeMsCustSigned.Language,
                    Version = contractCodeMsCustSigned.Version,
                    SignatureEmail = Result.Email,
                    SignatureName = Result.CompleteName,
                    SignatureIPAddress = ClientIP
                };

                leglModelInterface.AddLegalContractSignature(contractSignatureToInsert);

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