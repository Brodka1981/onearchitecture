using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.Interfaces.ReadModel;
using Aruba.Business.DTO.Enums;
using System.Configuration;
using Aruba.Business.DTO;

namespace Aruba.Workflow.ArubaWF.WFOrder
{
    public class WFRegisterOrder : WorkflowBase<DTO.CustomerOrderInternal, string, NullWorkflowOperationValidator<DTO.CustomerOrderInternal>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public WFRegisterOrder(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            steps.Add(new OPCreateOrderAddresses(Parameter));
            //steps.Add(new OPCreateOrder(new DTO.OrderInternal()));
            //steps.Add(new OPAddContractSignatures(new List<DTO.LegalContractSignatureInternal>()));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
            switch (CurrentStepNumber)
            {
                case 1:
                    break;
                case 2:
                    {
                        //var currentOp = operation as OPCreateOrder;
                        //var previousResult = (previousOperation as OPCreateOrderAddresses).Result;
                        //var previousParameter = (previousOperation as OPCreateOrderAddresses).Parameter.Order;

                        ////currentOp.Parameter.BillingStatusID = previousParameter.BillingStatusID;
                        //currentOp.Parameter.BrandCode = previousParameter.BrandCode;
                        //currentOp.Parameter.CompanyCode = previousParameter.CompanyCode;
                        //currentOp.Parameter.CurrencyCode = previousParameter.CurrencyCode;
                        //currentOp.Parameter.CustomerCode = previousParameter.CustomerCode;
                        //currentOp.Parameter.OrderElements = previousParameter.OrderElements;
                        ////currentOp.Parameter.OrderStatusID = previousParameter.OrderStatusID;
                        ////currentOp.Parameter.PriceListCode = previousParameter.PriceListCode;
                        ////currentOp.Parameter.ProcessedOnUtc = previousParameter.ProcessedOnUtc;
                        //currentOp.Parameter.TotalPriceBeforeVat = previousParameter.TotalPriceBeforeVat;
                        //currentOp.Parameter.TotalPriceWithVat = previousParameter.TotalPriceWithVat;

                        //currentOp.Parameter.CustomerIdentityIDs = new List<int>(previousResult.ExistingAddressIds);
                        //currentOp.Parameter.CustomerIdentityIDs.AddRange(previousResult.NewAddressIds);

                        break;
                    }
                case 3:
                    {
                        //var currentOp = operation as OPAddContractSignatures;
                        //var previousParameter = (previousOperation as OPCreateOrder).Parameter;
                        //var previousResult = (previousOperation as OPCreateOrder).Result;
                        //if ((previousOperation as OPCreateOrder).Parameter.ContractSignatures != null)
                        //    currentOp.Parameter.AddRange((previousOperation as OPCreateOrder).Parameter.ContractSignatures);
                        //currentOp.Result = previousResult;
                        break;
                    }
                default:
                    break;
            }
        }


        public override void ExecuteNextWorkflowAsync()
        {

            Task.Factory.StartNew(() =>
            {
                if (Parameter.Order.ContractSignatures != null && Parameter.Order.ContractSignatures.Count > 0)
                {
                    var request = new InsertContractSignaturesRequest()
                    {
                        CustomerCode = Convert.ToInt32(Parameter.Order.CustomerCode),
                    };
                    CUST_ReadModelInterface custReadModel = new CUST_ReadModelInterface(UserContext);
                    string customerLanguage = custReadModel.GetCustomerLanguage(Parameter.Order.CustomerCode);
                    var customer = custReadModel.GetCustomer(UserContext.CompanyCode, null, Parameter.Order.CustomerCode);

                    // populate contract signature
                    request.LegalContractSignatures = Parameter.Order.ContractSignatures.Select(contract => new DTO.LegalContractSignatureInternal()
                    {
                        ContractCode = contract.ContractCode,
                        CustomerCode = Parameter.Order.CustomerCode,
                        IsSigned = contract.IsSigned,
                        Language = customerLanguage,
                        OrderCode = Result,
                        CompanyCode = UserContext.CompanyCode,
                        OrderProducts = Parameter.Order.OrderElements.Select(el => el.ProductCode).Distinct().ToList(),
                        SignatureEmail = customer.ContactData.Email,
                        SignatureName = customer.ContactData.SubjectLegalTypeID == (int)SubjectLegalType.Company_Business || customer.ContactData.SubjectLegalTypeID == (int)SubjectLegalType.IndividualBusiness ||
                                        customer.ContactData.SubjectLegalTypeID == (int)SubjectLegalType.Other ?
                            customer.ContactData.BusinessName :
                            string.Format("{0} {1}", customer.ContactData.FirstName, customer.ContactData.LastName),
                        SignatureIPAddress = ClientIP,
                        SignedOnUTC = DateTime.UtcNow
                    }).ToList();

                    //TODO nlucchi
                    base.ExecuteWorkflowAsync("Aruba.Workflow.ArubaWF", "Aruba.Workflow.ArubaWF.WFContract.WFInsertContractSignatures", request);
                };
            });

            Task.Factory.StartNew(() =>
            {

                // Prepare the notification event
                var notificationEvent = new DTO.PostNotificationEvent();
                CUST_ReadModelInterface custReadModel = new CUST_ReadModelInterface(UserContext);
                COMM_ReadModelInterface commReadModel = new COMM_ReadModelInterface(UserContext);
                var customer = custReadModel.GetCustomer(UserContext.CompanyCode, null, Parameter.Order.CustomerCode);
                var order = commReadModel.GetOrderDetail(Result);

                if (customer == null || order == null)
                    throw new WorkflowOperationException(MessageCodesOrder.ERR_SEND_ORDER_NOTIFICATION_CUSTORDER);

                notificationEvent.DeliveryData = new[] { new DTO.PostDeliveryData
                {
                    ChannelID = 1,
                    Recipient = customer.ContactData.Email,
                    ID = Guid.NewGuid()
                }};

                notificationEvent.CompanyCode = Parameter.Order.CompanyCode;
                notificationEvent.BrandCode = Parameter.Order.BrandCode;
                notificationEvent.NotificationTypeID = 13; // need to add appropriate record to DB

                string customerName;
                if (customer.ContactData.SubjectLegalTypeID == (int)SubjectLegalType.Company_Business || customer.ContactData.SubjectLegalTypeID == (int)SubjectLegalType.IndividualBusiness ||
                    customer.ContactData.SubjectLegalTypeID == (int)SubjectLegalType.Other)
                    customerName = customer.ContactData.BusinessName;
                else
                    customerName = customer.ContactData.FirstName + " " + customer.ContactData.LastName;

                notificationEvent.NotificationEventParameters = new List<DTO.PostNotificationEventParameter>()
                {
                    new DTO.PostNotificationEventParameter() {Name = "CUSTOMERNAME", Value = customerName },
                    new DTO.PostNotificationEventParameter() {Name = "ORDERID", Value =  Result.ToString()},
                    new DTO.PostNotificationEventParameter() {Name = "ORDERDATE", Value = order.InsertedOnUtc.ToString() },
                    new DTO.PostNotificationEventParameter() {Name = "ORDERAMOUNT", Value = Parameter.Order.TotalPriceWithVat.ToString() }
                };

                notificationEvent.Username = UserContext.UserName;
                notificationEvent.LanguageID = custReadModel.GetCustomerLanguageId(customer.CustomerCode);

                base.ExecuteWorkflowAsync("Aruba.Workflow.ArubaWF", "Aruba.Workflow.ArubaWF.WFNotification.WFSendNotificationEvent", notificationEvent);

            });

        }

    }
}
