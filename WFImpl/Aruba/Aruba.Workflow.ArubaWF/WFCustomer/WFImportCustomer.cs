using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using System.Configuration;
using Aruba.Interfaces.ReadModel;

namespace Aruba.Workflow.ArubaWF.WFCustomer
{
    public class WFImportCustomer : WorkflowBase<DTO.ImportedCustomerInternal, ReadModel.CustomerInfo, ImportCustomerValidator>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public WFImportCustomer(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            var operationPar = Parameter;

            // Register User in ArubaRegistry
            var step1 = new OPImportCustomerRegisterUser(operationPar);
            steps.Add(step1);

            var customer = new CustomerInternal();

            //Change ImportedCusomerInternal in CustomerInternal
            if (operationPar != null)
            {
                customer = new CustomerInternal()
                {
                    AutomaticRenew = operationPar.AutomaticRenew,
                    BrandCode = operationPar.BrandCode,
                    ContactData = operationPar.ContactData,
                    CustomerCode = operationPar.CustomerCode,
                    //CustomerTypeID = operationPar.CustomerTypeID,
                    FullFillmentAutomaticRenew = operationPar.FullFillmentAutomaticRenew,
                    LegaleRepresentative = operationPar.LegaleRepresentative,
                    PaymentTypeId = operationPar.PaymentTypeId
                };
            }


            // Register User in Cerbero
            var step2 = new OPCreateCustomerRegisterCerberoUser(new CustomerWithUserData(customer));
            steps.Add(step2);
            // Register Customer in ArubaCommSys
            var step3 = new OPCreateCustomerNewArch(new CustomerWithUserData(customer));
            steps.Add(step3);
            // Register Customer in ArubaCommSys
            var step4 = new OPCreateCbaAccount(new CustomerWithUserData(customer));
            steps.Add(step3);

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
                        var currentStep = operation as OPCreateCustomerRegisterCerberoUser;
                        var previousStepResult = (previousOperation as OPImportCustomerRegisterUser).Result;
                        currentStep.Parameter.AutomaticRenew = previousStepResult.AutomaticRenew;
                        currentStep.Parameter.BrandCode = previousStepResult.BrandCode;
                        currentStep.Parameter.ContactData = previousStepResult.ContactData;
                        currentStep.Parameter.CustomerCode = previousStepResult.CustomerCode;
                        //currentStep.Parameter.CustomerTypeID = previousStepResult.CustomerTypeID;
                        currentStep.Parameter.FullFillmentAutomaticRenew = previousStepResult.FullFillmentAutomaticRenew;
                        currentStep.Parameter.LegaleRepresentative = previousStepResult.LegaleRepresentative;
                        currentStep.Parameter.PaymentTypeId = previousStepResult.PaymentTypeId;
                        currentStep.Parameter.SsoToken = previousStepResult.SsoToken;
                        currentStep.Parameter.UserId = previousStepResult.UserId;
                        currentStep.Parameter.UserName = previousStepResult.UserName;
                        break;
                    }
                case 3:
                    {
                        var currentStep = operation as OPCreateCustomerNewArch;
                        var previousStepResult = (previousOperation as OPCreateCustomerRegisterCerberoUser).Result;
                        currentStep.Parameter.AutomaticRenew = previousStepResult.AutomaticRenew;
                        currentStep.Parameter.BrandCode = previousStepResult.BrandCode;
                        currentStep.Parameter.ContactData = previousStepResult.ContactData;
                        currentStep.Parameter.CustomerCode = previousStepResult.CustomerCode;
                        //currentStep.Parameter.CustomerTypeID = previousStepResult.CustomerTypeID;
                        currentStep.Parameter.FullFillmentAutomaticRenew = previousStepResult.FullFillmentAutomaticRenew;
                        currentStep.Parameter.LegaleRepresentative = previousStepResult.LegaleRepresentative;
                        currentStep.Parameter.PaymentTypeId = previousStepResult.PaymentTypeId;
                        currentStep.Parameter.SsoToken = previousStepResult.SsoToken;
                        currentStep.Parameter.UserId = previousStepResult.UserId;
                        currentStep.Parameter.UserName = previousStepResult.UserName;
                        break;
                    }
                default:
                    break;
            }
        }

        //public override void ExecuteNextWorkflowAsync()
        //{
        //    // Send Customer registration email

        //    var notificationEvent = new DTO.PostNotificationEvent();
        //    notificationEvent.DeliveryData = new[] { new DTO.PostDeliveryData
        //        {
        //            ChannelID = 1,
        //            Recipient = Parameter.ContactData.Email,
        //            ID = Guid.NewGuid()
        //        }};
        //    notificationEvent.CompanyID = Result.CompanyID;
        //    notificationEvent.BrandID = Result.BrandID;
        //    notificationEvent.NotificationTypeID = 10; // need to add appropriate record to DB

        //    string customerName;
        //    if (Parameter.CustomerTypeID == (int)CustomerType.Company_Business || Parameter.CustomerTypeID == (int)CustomerType.IndividualBusiness)
        //        customerName = Parameter.ContactData.BusinessName;
        //    else
        //        customerName = Parameter.ContactData.FirstName + " " + Parameter.ContactData.LastName;

        //    notificationEvent.NotificationEventParameters = new List<DTO.PostNotificationEventParameter>()
        //        {
        //            new DTO.PostNotificationEventParameter() {Name = "CUSTOMERNAME", Value = customerName },
        //            new DTO.PostNotificationEventParameter() {Name = "USERNAME", Value = Result.Login },
        //            new DTO.PostNotificationEventParameter() {Name = "PASSWORDRESETTOKEN", Value = Result.SsoToken }
        //        };
        //    notificationEvent.Username = Result.Login;
        //    notificationEvent.LanguageID = new CUST_ReadModelInterface(CompanyID.GetValueOrDefault()).GetCustomerLanguageId(Parameter.CustomerID);
        //    base.ExecuteNextWorkflowAsync("Aruba.Workflow.ArubaWF", "WFNotification.WFSendNotificationEvent", notificationEvent);            
        //}
    }
}
