using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Cloud.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using DTO = Aruba.Business.DTO;
using Aruba.WebApi.Client.Notifications;

namespace Aruba.Workflow.Cloud
{
    class OPSendEmailForCloudViesReport : OperationBase<DTO.SendCloudViesReportInput, DTO.SendCloudViesReportOutput, NullWorkflowOperationValidator<DTO.SendCloudViesReportInput>>
    {
        public OPSendEmailForCloudViesReport(DTO.SendCloudViesReportInput parameter) : base(parameter)
        {
        }

        public override bool CanReverse { get { return false; } }

        public override bool CanRetry { get { return true; } }

        public override void Run()
        {
            Result = new DTO.SendCloudViesReportOutput();

            // Take recipients from Parameters or web config?
            string recipientEmailAddress = "";
            if (string.IsNullOrEmpty(Parameter.RecipientEmailAddress))
            {
                var t = CloudConfig.ViesReportCustomerCare;
                if (t != null)
                    recipientEmailAddress = t;
            }
            else
            {
                recipientEmailAddress = Parameter.RecipientEmailAddress;
            }

            if (string.IsNullOrEmpty(recipientEmailAddress))
                throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_SEND_VIES_REPORT);

            object[] elementsToValidate;
            if (Parameter.ElementsToValidate == null)
            {
                elementsToValidate = Array.Empty<object>();
            }
            else
            {
                elementsToValidate = Parameter.ElementsToValidate
                    .Select(e => new 
                    {
                        LOGIN = e.Login,
                        VAT = e.VAT
                    })
                    .ToArray();
            }

            var recipients = recipientEmailAddress.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(a => new Recipient(a, AddressTypes.Mail))
                .ToList();

            var parameters = new List<Parameter>
            {
                new Parameter("DATE", DateTime.Today),
                new Parameter("ANYUSERS", elementsToValidate.Any().ToString().ToLower()),
                new Parameter("USERS", elementsToValidate)
            };

            NotificationsCaller.SendNotification(
                serviceType: ServiceTypes.CLOUD,
                notificationType: NotificationTypes.ViesDailyReport,
                languageIsoCode: "IT",
                recipients: recipients,
                parameters: parameters
            );

            Result.ProcessedItems = Parameter.ElementsToValidate;
        }

        public override void Reverse() { }
    }
}
