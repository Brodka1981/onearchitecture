using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ArubaWF.WFInvoice;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using NTF = Aruba.WebApi.Client.Notifications;
using Aruba.Business.DTO.Enums;
using System;
using System.Linq;
using Aruba.Business.ReadModel;

namespace Aruba.Workflow.Cloud
{
    public class WFSaveOrderCloud : WorkflowBase<DTO.CloudOrder, ReadModel.CloudOrderResult, NullWorkflowOperationValidator<DTO.CloudOrder>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public WFSaveOrderCloud(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            var operationPar = Parameter;
            steps.Add(new OPSaveOrderCloud(operationPar));            
            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
            switch (CurrentStepNumber)
            {
                case 1:
                    break;               
            }
        }

        public override void ExecuteNextWorkflowAsync()
        {
            if (Result.SendMail && Result.ServiceID.HasValue)
            {
                var par = new DTO.SendMailForCloudOrderInfo();
                par.CustomerID = Parameter.CustomerID;
                par.CloudComputingID = Result.ServiceID.Value;
                par.CustomerID = Parameter.CustomerID;
                par.OrderDate = Result.OrderDate;
                par.OrderID = Result.OrderID;
                par.TotalDiscount = Result.TotalDiscount;
                par.TotalRecharge = Result.TotalRecharge;
                par.IsFirstOrder = Result.IsFirstOrder;
                par.CouponUsed = Result.CouponUsed;
                par.VatRate = Result.VatRate;


                sendMail(par);
            }



            //Save Invoice Data   
            
            var saveOrder_StepResult = GetStepOperation<OPSaveOrderCloud>().Result;
            
            var serviceType = Business.ReadModel.enums.InvoiceServiceType.CloudComputing;
            var serviceId = saveOrder_StepResult.ServiceID;
            var orderId = saveOrder_StepResult.OrderID;
            var login = Parameter.Login;
            if (serviceId.HasValue && orderId > 0)
            {
                var services = new System.Collections.Generic.List<DTO.InvoiceDataService>() {
                    new DTO.InvoiceDataService()
                    {
                        IdService = serviceId.Value,
                        ServiceType = (DTO.Enums.InvoiceServiceType)serviceType,
                        ServiceDescription = "Cloud"
                    }
                };

                var orders = new List<int>() { orderId };

                SetInvoiceData(login, serviceId.Value, serviceType, services, orders);
            }

        }

        private void sendMail(DTO.SendMailForCloudOrderInfo par)
        {
            var companySettings = GetCompanySettings(par.CloudComputingID);
            var anagrafica = GetAnagrafica(par.CustomerID);

            var recipients = new List<NTF.Recipient>()
            {
                new NTF.Recipient(anagrafica.Anagrafica.Email,NTF.AddressTypes.Mail)
            };
            string arubaCloudStart = "0";
            if(par.TotalRecharge == decimal.Parse("5"))
            {
                arubaCloudStart = "50";
            }
            else if(par.TotalRecharge == decimal.Parse("10"))
            {
                arubaCloudStart = "250";
            }
            var parameters = new List<NTF.Parameter>()
            {
                new NTF.Parameter("NOME",anagrafica.Anagrafica.Nome),
                new NTF.Parameter("COGNOMEORAGIONESOCIALE", anagrafica.Anagrafica.CognomeRs),
               // new NTF.Parameter("LOGIN", Parameter.Login),
               // new NTF.Parameter("P:LOGIN", Parameter.Login),
                new NTF.Parameter("ORDERID",par.OrderID.ToString()),
                new NTF.Parameter("TOTAL", par.TotalRecharge),
                new NTF.Parameter("TOTALWITHVAT", VatValuePrice(par.TotalRecharge - par.TotalDiscount,par)),
                new NTF.Parameter("ORDERDATE",par.OrderDate),
                new NTF.Parameter("COMPANY_MAIN_WEBSITE", companySettings.CompanyMainWebSite),
              //  new NTF.Parameter("P:COMPANY_MAIN_WEBSITE", companySettings.CompanyMainWebSite),
                new NTF.Parameter("USER_LANG",anagrafica.DatiAggiuntivi.CommLanguage),
                new NTF.Parameter("ACCOUNT_GRATUITO",Parameter.IsRedeemCouponOrder.ToString().ToUpper()),
                new NTF.Parameter("FREECREDIT",arubaCloudStart),
            };

            NTF.NotificationsCaller.SendNotification(
                serviceType: NTF.ServiceTypes.CLOUD,
                notificationType: NTF.NotificationTypes.ConfOrdineRicarica,
                recipients: recipients,
                parameters: parameters,
                languageIsoCode: anagrafica.DatiAggiuntivi != null ? anagrafica.DatiAggiuntivi.CommLanguage : string.Empty,
                additionalInfo: new NTF.AdditionalInfo()
                {
                    CompanyID = UserContext.CompanyID,
                    CustomerID = par.CustomerID
                }
            );

        }

        private void SetInvoiceData(string login, int serviceId, Business.ReadModel.enums.InvoiceServiceType serviceType, List<DTO.InvoiceDataService> services, List<int> orders)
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


        private decimal VatValuePrice(decimal price, DTO.SendMailForCloudOrderInfo Parameter)
        {
            decimal vatValuePrice = price;

            if (string.IsNullOrWhiteSpace(Parameter.CouponUsed))
            {
                decimal vatValue = Parameter.VatRate;
                vatValuePrice *= (1 + vatValue / 100);
            }

            return Math.Round(vatValuePrice, 2, MidpointRounding.AwayFromZero);
        }

        private CloudCompanySettings GetCompanySettings(int CloudComputingID)
        {
            var cloudReadModelInterface = new TECHNO_CLOUD_ReadModelInterface(UserContext);
            var cloudComputingService = cloudReadModelInterface.GetCloudComputingByServiceID(CloudComputingID);
            var companyID = cloudComputingService.ParentCompanyId ?? cloudComputingService.CompanyID.Value;
            return cloudReadModelInterface.GetCloudCompanySettings(companyID);

        }

        private AnagraficaExtended GetAnagrafica(int CustomerID)
        {
            var custReadModelInterface = new CUST_ReadModelInterface(UserContext);
            var anagraphicData = custReadModelInterface.GetAnagraficaExtendedByIDAnagrafica(CustomerID);
            if (anagraphicData == null || anagraphicData.Anagrafica == null)
            {
                throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_CUSTOMERID_NOT_FOUND.AddPar(Parameter.CustomerID));
            }

            return anagraphicData;
        }
    }
}
