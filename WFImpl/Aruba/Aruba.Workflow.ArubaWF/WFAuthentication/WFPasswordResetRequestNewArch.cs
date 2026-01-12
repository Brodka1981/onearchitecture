using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.Business.DTO.Enums;
using Aruba.Workflow.ArubaWF.WFNotification;
using System.Configuration;
using Aruba.Interfaces.ReadModel;

namespace Aruba.Workflow.ArubaWF.WFAuthentication
{
    public class WFPasswordResetRequestNewArch : WorkflowBase<DTO.PasswordResetRequestDetails, ReadModel.PasswordResetRequestInfo, NullWorkflowOperationValidator<DTO.PasswordResetRequestDetails>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public WFPasswordResetRequestNewArch(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            steps.Add(new OPPasswordResetRequestNewArch(Parameter));
            steps.Add(new OPSendNotificationEvent(new DTO.PostNotificationEvent()));
            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
            switch (CurrentStepNumber)
            {
                case 1:
                    break;
                case 2:
                    var currOperation = (OPSendNotificationEvent)operation;
                    var prevOperation = (OPPasswordResetRequestNewArch)previousOperation;

                    var customer = prevOperation.Result;
                    var requestToken = prevOperation.GetObjectState<string>();

                    var customerContactData = customer.ContactData;
                    var customerName = customer.ContactData.SubjectLegalTypeID == (int)SubjectLegalType.Company_Business || customer.ContactData.SubjectLegalTypeID == (int)SubjectLegalType.IndividualBusiness || customer.ContactData.SubjectLegalTypeID == (int)SubjectLegalType.Other
                        ? customerContactData.BusinessName
                        : String.Format("{0} {1}", customerContactData.FirstName, customerContactData.LastName);

                    currOperation.Parameter.DeliveryData = new[]
                    {
                        new DTO.PostDeliveryData
                        {
                            ChannelID = (int) DeliveryChannel.Mail,
                            Recipient = customerContactData.Email,
                            ID = Guid.NewGuid()
                        }
                    };
                    currOperation.Parameter.NotificationEventParameters = new[]
                    {
                        new DTO.PostNotificationEventParameter
                        {
                            Name = "CUSTOMERNAME",
                            Value = customerName
                        },
                        new DTO.PostNotificationEventParameter
                        {
                            Name = "USERNAME",
                            Value = Parameter.UserName
                        },
                        new DTO.PostNotificationEventParameter
                        {
                            Name = "PASSWORDRESETTOKEN",
                            Value = requestToken
                        }
                    };
                    currOperation.Parameter.CompanyCode = customer.CompanyCode;
                    currOperation.Parameter.BrandCode = customer.BrandCode;
                    currOperation.Parameter.NotificationTypeID = 11;
                    currOperation.Parameter.Username = Parameter.UserName;



                    int defultCommunicationLanguageID = 1;
                    var defaultCommunicationLanguageIDEntry = ConfigurationManager.AppSettings["DefaultCommunicationLanguageID"];
                    if (!String.IsNullOrWhiteSpace(defaultCommunicationLanguageIDEntry))
                    {
                        Int32.TryParse(defaultCommunicationLanguageIDEntry, out defultCommunicationLanguageID);
                    }
                    currOperation.Parameter.LanguageID = new CUST_ReadModelInterface(UserContext).GetCustomerLanguageId(customer.CustomerCode);

                    break;
                default:
                    break;
            }
        }

        public override ReadModel.PasswordResetRequestInfo GetResult()
        {
            var firstOperation = (OPPasswordResetRequestNewArch)Steps.First();

            return new ReadModel.PasswordResetRequestInfo
            {
                ObfuscatedEmail = Aruba.EmailHelper.ObfuscateEmail(firstOperation.Result.ContactData.Email),
                Token = firstOperation.GetObjectState<string>()
            };
        }

    }
}
