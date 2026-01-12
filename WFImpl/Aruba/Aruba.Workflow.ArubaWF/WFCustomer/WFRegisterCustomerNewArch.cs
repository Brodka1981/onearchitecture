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
using Aruba.Interfaces.Model;

namespace Aruba.Workflow.ArubaWF.WFCustomer
{
    public class WFRegisterCustomerNewArch : WorkflowBase<DTO.CustomerInternal, ReadModel.CustomerInfo, RegisterCustomerValidator>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public WFRegisterCustomerNewArch(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            var operationPar = Parameter;
            // Register User in ArubaRegistry
            var step1 = new OPCreateCustomerRegisterUser(operationPar);
            steps.Add(step1);
            // Register Customer in ArubaCommSys
            var step2 = new OPCreateCustomerNewArch(new CustomerWithUserData(operationPar));
            steps.Add(step2);
            // Register User in Cerbero
            var step3 = new OPCreateCustomerRegisterCerberoUser(new CustomerWithUserData(operationPar));
            steps.Add(step3);
            // Register User in CBA  
            var step4 = new OPCreateCbaAccount(new CustomerWithUserData(operationPar));
            steps.Add(step4);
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
                        var currentStep = operation as OPCreateCustomerNewArch;

                        var createCustomerRegisterUser_StepResult = GetStepOperation<OPCreateCustomerRegisterUser>().Result;
                        currentStep.Parameter.AutomaticRenew = createCustomerRegisterUser_StepResult.AutomaticRenew;
                        currentStep.Parameter.BrandCode = createCustomerRegisterUser_StepResult.BrandCode;
                        currentStep.Parameter.ContactData = createCustomerRegisterUser_StepResult.ContactData;
                        currentStep.Parameter.CustomerCode = createCustomerRegisterUser_StepResult.CustomerCode;
                        //currentStep.Parameter.CustomerTypeID = previousStepResult.CustomerTypeID;
                        currentStep.Parameter.FullFillmentAutomaticRenew = createCustomerRegisterUser_StepResult.FullFillmentAutomaticRenew;
                        currentStep.Parameter.LegaleRepresentative = createCustomerRegisterUser_StepResult.LegaleRepresentative;
                        currentStep.Parameter.PaymentTypeId = createCustomerRegisterUser_StepResult.PaymentTypeId;
                        currentStep.Parameter.UserId = createCustomerRegisterUser_StepResult.UserId;
                        currentStep.Parameter.UserName = createCustomerRegisterUser_StepResult.UserName;

                        break;
                    }
                case 3:
                    {
                        var currentStep = operation as OPCreateCustomerRegisterCerberoUser;

                        var createCustomerRegisterUser_StepResult = GetStepOperation<OPCreateCustomerRegisterUser>().Result;
                        currentStep.Parameter.AutomaticRenew = createCustomerRegisterUser_StepResult.AutomaticRenew;
                        currentStep.Parameter.BrandCode = createCustomerRegisterUser_StepResult.BrandCode;
                        currentStep.Parameter.ContactData = createCustomerRegisterUser_StepResult.ContactData;
                        //currentStep.Parameter.CustomerTypeID = previousStepResult.CustomerTypeID;
                        currentStep.Parameter.FullFillmentAutomaticRenew = createCustomerRegisterUser_StepResult.FullFillmentAutomaticRenew;
                        currentStep.Parameter.LegaleRepresentative = createCustomerRegisterUser_StepResult.LegaleRepresentative;
                        currentStep.Parameter.PaymentTypeId = createCustomerRegisterUser_StepResult.PaymentTypeId;
                        currentStep.Parameter.UserId = createCustomerRegisterUser_StepResult.UserId;
                        currentStep.Parameter.UserName = createCustomerRegisterUser_StepResult.UserName;

                        var createCustomerNewArch_StepResult = GetStepOperation<OPCreateCustomerNewArch>().Result;
                        currentStep.Parameter.CustomerCode = createCustomerNewArch_StepResult.CustomerCode;

                        break;
                    }
                case 4:
                    {
                        var currentStep = operation as OPCreateCbaAccount;

                        var createCustomerRegisterCerberoUser_StepResult = GetStepOperation<OPCreateCustomerRegisterCerberoUser>().Result;
                        //currentStep.Parameter.AutomaticRenew = createCustomerRegisterCerberoUser_StepResult.AutomaticRenew;
                        //currentStep.Parameter.BrandCode = createCustomerRegisterCerberoUser_StepResult.BrandCode;
                        //currentStep.Parameter.ContactData = createCustomerRegisterCerberoUser_StepResult.ContactData;                     
                        //currentStep.Parameter.CustomerTypeID = previousStepResult.CustomerTypeID;
                        //currentStep.Parameter.FullFillmentAutomaticRenew = createCustomerRegisterCerberoUser_StepResult.FullFillmentAutomaticRenew;
                        //currentStep.Parameter.LegaleRepresentative = createCustomerRegisterCerberoUser_StepResult.LegaleRepresentative;
                        //currentStep.Parameter.PaymentTypeId = createCustomerRegisterCerberoUser_StepResult.PaymentTypeId;
                        //currentStep.Parameter.SsoToken = createCustomerRegisterCerberoUser_StepResult.SsoToken;
                        currentStep.Parameter.CerberoToken = createCustomerRegisterCerberoUser_StepResult.CerberoToken;
                        //currentStep.Parameter.UserId = createCustomerRegisterCerberoUser_StepResult.UserId;
                        currentStep.Parameter.UserName = createCustomerRegisterCerberoUser_StepResult.UserName;
                        //currentStep.Parameter.ResetToken = createCustomerRegisterCerberoUser_StepResult.ResetToken;
                        //currentStep.Parameter.CustomerCode = createCustomerRegisterCerberoUser_StepResult.CustomerCode;

                        break;
                    }
                default:
                    break;
            }
        }

        public override ReadModel.CustomerInfo GetResult()
        {
            var createCustomerRegisterCerberoUser_StepResult = GetStepOperation<OPCreateCustomerRegisterCerberoUser>().Result;

            var createCustomerNewArch_StepResult = GetStepOperation<OPCreateCustomerNewArch>().Result;
            createCustomerNewArch_StepResult.SsoToken = createCustomerRegisterCerberoUser_StepResult.SsoToken;
            return createCustomerNewArch_StepResult;
        }

        public override void ExecuteNextWorkflowAsync()
        {
            Task.Factory.StartNew(() =>
            {
                // Send Customer registration email
                var notificationEvent = new DTO.PostNotificationEvent();
                notificationEvent.DeliveryData = new[] { new DTO.PostDeliveryData
                        {
                            ChannelID = 1,
                            Recipient = Parameter.ContactData.Email,
                            ID = Guid.NewGuid()
                        }};
                notificationEvent.CompanyCode = Result.CompanyCode;
                notificationEvent.BrandCode = Result.BrandCode;
                notificationEvent.NotificationTypeID = 10; // need to add appropriate record to DB

                string customerName;
                if (Parameter.ContactData.SubjectLegalTypeID == (int)SubjectLegalType.Company_Business || Parameter.ContactData.SubjectLegalTypeID == (int)SubjectLegalType.IndividualBusiness ||
                    Parameter.ContactData.SubjectLegalTypeID == (int)SubjectLegalType.Other)
                    customerName = Parameter.ContactData.BusinessName;
                else
                    customerName = Parameter.ContactData.FirstName + " " + Parameter.ContactData.LastName;

                var stepOPCreateCustomerRegisterCerberoUser = GetStepOperation<OPCreateCustomerRegisterCerberoUser>();

                notificationEvent.NotificationEventParameters = new List<DTO.PostNotificationEventParameter>()
                        {
                            new DTO.PostNotificationEventParameter() {Name = "CUSTOMERNAME", Value = customerName },
                            new DTO.PostNotificationEventParameter() {Name = "USERNAME", Value = stepOPCreateCustomerRegisterCerberoUser.Parameter.UserName},
                            new DTO.PostNotificationEventParameter() {Name = "PASSWORDRESETTOKEN", Value =  stepOPCreateCustomerRegisterCerberoUser.Result.ResetToken}
                        };

                notificationEvent.Username = UserContext.UserName;
                notificationEvent.LanguageID = new CUST_ReadModelInterface(UserContext).GetCustomerLanguageId(Result.CustomerCode);
                base.ExecuteWorkflowAsync("Aruba.Workflow.ArubaWF", "Aruba.Workflow.ArubaWF.WFNotification.WFSendNotificationEvent", notificationEvent);
            });

            Task.Factory.StartNew(() =>
            {
                if (Parameter.GdprParameters != null)
                {
                    CUST_ReadModelInterface custReadModel = new CUST_ReadModelInterface(UserContext);
                    string customerLanguage = custReadModel.GetCustomerLanguage(Result.CustomerCode);

                    var legl_ModelInterface = new LEGL_ModelInterface(UserContext);
                    var legalContractSignatures = legl_ModelInterface.MapGdprContractSignaturesToLegalContractSignatures(Parameter.GdprParameters);

                    var request = new InsertContractSignaturesRequest()
                    {
                        CustomerCode = Convert.ToInt32(Result.CustomerCode),
                    };

                    request.SetGDPRContractsConsensusRequest = new SetGDPRContractsConsensusRequest()
                    {
                        IPAddress = ClientIP,
                        ServiceCode = Parameter.GdprParameters.GdprContractsRequestParameters.ServiceCode,
                        Details = Parameter
                            .GdprParameters
                            .GdprContractSignatures
                            .Select(c => new GdprContractsConsensusDetail()
                            {
                                Consensus = c.IsSigned,
                                ContractId = c.ContractId,
                                ChannelType = c.ChannelType,
                            }).ToList(),
                        Operator = Result.Usernames == null || !Result.Usernames.Any() ? UserContext.UserName : Result.Usernames[0],
                        ReferenceId = Convert.ToInt32(Result.CustomerCode),
                        ReferenceType = GdprContractsConsensusReferenceType.CustomerId,
                    };

                    legalContractSignatures.ForEach(x => request
                        .LegalContractSignatures
                        .Add(
                            new LegalContractSignatureInternal
                            {
                                ContractCode = x.ContractCode,
                                CustomerCode = Result.CustomerCode,
                                IsSigned = x.IsSigned,
                                SignatureEmail = Result.ContactData.Email,
                                SignatureIPAddress = ClientIP,
                                SignatureName = Result.ContactData.SubjectLegalTypeID == (int)SubjectLegalType.Company_Business || Result.ContactData.SubjectLegalTypeID == (int)SubjectLegalType.IndividualBusiness ||
                                                Result.ContactData.SubjectLegalTypeID == (int)SubjectLegalType.Other ?
                                    Result.ContactData.BusinessName :
                                    string.Format("{0} {1}", Result.ContactData.FirstName, Result.ContactData.LastName),
                                SignedOnUTC = DateTime.UtcNow,
                                Language = customerLanguage,
                                Operations = new List<string> { "Customer.Post" },
                                CompanyCode = Result.CompanyCode
                            }
                        ));

                    base.ExecuteWorkflowAsync("Aruba.Workflow.ArubaWF", "Aruba.Workflow.ArubaWF.WFContract.WFInsertContractSignatures", request);
                }
            });
        }
    }
}
