using Aruba.Interfaces.ReadModel;
using System.Collections.Generic;
using System.Configuration;
using DTO = Aruba.Business.DTO;
using Aruba.WebApi.Client.Notifications;

namespace Aruba.Workflow.Cloud.SetFlexibleContractOperations
{
    public class OP05_InsertUpdate_SendMailToDeliveryManager : InsertUpdate_StepBase
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }
        protected override bool DoErrorCallback { get { return false; } }

        public OP05_InsertUpdate_SendMailToDeliveryManager(DTO.SetFlexibleContract_InsertUpdateContext parameter)
            : base(parameter)
        { }

        protected override void RunStep()
        {
            if (Context.Request.IsUpdate())
            {
                return;
            }

            var uniqueContextCode = string.Format("OneArch_SetFlexibleContract_{0}", Context.FlexibleContractId);
            var alreadySent = NotificationsCaller.IsNotificationSent(ServiceTypes.CLOUD, NotificationTypes.UserActivation, uniqueContextCode: uniqueContextCode);
            if (alreadySent)
            {
                return;
            }

            var technoCloudRM = new TECHNO_CLOUD_ReadModelInterface(UserContext);

            var companySettings = technoCloudRM.GetCloudCompanySettings(Context.CloudUser.CompanyId);
            var cloudOwner = technoCloudRM.GetCloudOwner(Context.CloudComputingId.Value);

            var deliveryManagerAddress = ConfigurationManager.AppSettings["FlexibleContracts.DeliveryManagerAddress"];
            
            var parameters = new List<Parameter>()
            {
                new Parameter("COMPANY_MAIN_WEBSITE", companySettings.CompanyMainWebSite),
                new Parameter("P:COMPANY_MAIN_WEBSITE", companySettings.CompanyMainWebSite),
                new Parameter("LOGIN", Context.Login.Login),
                new Parameter("P:LOGIN", Context.Login.Login),
                new Parameter("USERNAME", Context.CloudUser.Username),
                new Parameter("CLOUDPASSWORD", Context.CloudUser.Password),
                new Parameter("COGNOMEORAGIONESOCIALE", Context.Anagrafica?.LastNameOrBusinessName),
                new Parameter("NOME", Context.Anagrafica?.FirstName),
                new Parameter("CLOUDPASSWORDSMS", 0),
                new Parameter("ORDERID", Context.OrderId.HasValue ? Context.OrderId.ToString() : "-")
            };

            var langIsoCode = "IT";

            NotificationsCaller.SendNotification(
                serviceType: ServiceTypes.CLOUD,
                notificationType: NotificationTypes.UserActivation,
                languageIsoCode: langIsoCode,
                recipients: new List<Recipient> { new Recipient(deliveryManagerAddress, AddressTypes.Mail) },
                parameters: parameters,
                additionalInfo: new AdditionalInfo
                {
                    UniqueContextCode = uniqueContextCode,
                    CompanyID = UserContext.CompanyID
                },
                customInfo: new
                {
                    CompanyCode = UserContext.CompanyCode
                }
            );
        }

        public override void Reverse()
        { }
    }
}
