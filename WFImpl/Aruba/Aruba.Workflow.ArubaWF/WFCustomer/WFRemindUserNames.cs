using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.Workflow.ArubaWF.WFNotification;
using System.Configuration;
using Aruba.Interfaces.ReadModel;

namespace Aruba.Workflow.ArubaWF.WFCustomer
{
    public class WFRemindUsernames : WorkflowBase<DTO.UsernameRemindRequest, bool, NullWorkflowOperationValidator<DTO.UsernameRemindRequest>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public WFRemindUsernames(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            steps.Add(new OPRemindUsernames(Parameter));
            steps.Add(new OPSendNotificationEvent(new DTO.PostNotificationEvent()));
            //steps.Add(new OPRemindUsernamesNotification(new DTO.UsernameRequestNotification()));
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
                    var prevOperation = (OPRemindUsernames)previousOperation;

                    currOperation.Parameter.DeliveryData = new[] { new DTO.PostDeliveryData
                    {
                        ChannelID = 1,
                        Recipient = prevOperation.Result.Email,
                        ID = Guid.NewGuid()
                    }};
                    currOperation.Parameter.CompanyCode = UserContext.CompanyCode;
                    currOperation.Parameter.BrandCode = prevOperation.Parameter.BrandCode;
                    currOperation.Parameter.NotificationTypeID = 12; // need to add appropriate record to DB                    

                    currOperation.Parameter.NotificationEventParameters = new List<DTO.PostNotificationEventParameter>()
                    {
                        new DTO.PostNotificationEventParameter() {Name = "CUSTOMERNAME", Value = "Utente" },
                        new DTO.PostNotificationEventParameter() {Name = "USERNAMELIST", Value = string.Join(Environment.NewLine, prevOperation.Result.Usernames) },                       
                    };

                    currOperation.Parameter.LanguageID = new CUST_ReadModelInterface(UserContext).GetBrandDefaultLanguageId(currOperation.Parameter.BrandCode);
                    break;
                default:
                    break;
            }
        }

        public override bool GetResult()
        {
            return (Steps.Last() as OPSendNotificationEvent).IsSuccess;
        }
    }
}