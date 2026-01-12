using System;
using System.Collections.Generic;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using NTF = Aruba.WebApi.Client.Notifications;

namespace Aruba.Workflow.ESecurity.Spid.SpidImport
{
    public class OPSendMailSpidImport : OperationBase<DTO.SendMailSpidImportRequest, bool, NullWorkflowOperationValidator<DTO.SendMailSpidImportRequest>>
    {

        public OPSendMailSpidImport(DTO.SendMailSpidImportRequest parameter) : base(parameter)
        {
                
        }
        public override void Run()
        {
            try
            {
                if (Parameter.NewCustomerCreated && Parameter.SendMailNewCustomerCredentials)
                    SendMail(Parameter);

                Result = true;
            }
            catch(Exception ex)
            {
                string msg = $"Send Mail Spid Import Failed for CustomerId {Parameter.CustomerId}: {ex.Message}";
                MessageCode codeEx = MessageCodesESecurity.ERR_SPID_IMPORTERROR.AddPar(msg);
                throw new WorkflowOperationException(codeEx, ex);
            }

        }
        public override bool CanRetry
        { get { return false; } }

        public override bool CanReverse
        { get { return false; } }

        public override void Reverse()
        { }

        private void SendMail(DTO.SendMailSpidImportRequest request)
        {
            var recipients = new List<NTF.Recipient>()
            {
                new NTF.Recipient(request.Email,NTF.AddressTypes.Mail)
            };

            var parameters = new List<NTF.Parameter>() {
                new NTF.Parameter("LOGIN",request.Username),
                new NTF.Parameter("ANNOCOPYRIGHT",DateTime.Now.Year.ToString()),
            };

            NTF.NotificationsCaller.SendNotification(
                serviceType: NTF.ServiceTypes.ACCOUNT,
                notificationType: NTF.NotificationTypes.CustomerRegistrationSpidImport,
                recipients: recipients,
                parameters: parameters,
                languageIsoCode: request.LanguageIsoCode,
                additionalInfo: new NTF.AdditionalInfo()
                {
                    CompanyID = UserContext.CompanyID,
                    CustomerID = request.CustomerId
                }
            );

         }
    }
}
