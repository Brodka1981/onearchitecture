using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommonConfig = Aruba.Workflow.WebApi.Common;
using DTO = Aruba.Business.DTO;
using NTF = Aruba.WebApi.Client.Notifications;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.WFCustomer
{
    public class OPSendMailForCreateLogin : OperationBase<DTO.SendMailForCreateLogin, bool, NullWorkflowOperationValidator<DTO.SendMailForCreateLogin>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public OPSendMailForCreateLogin(DTO.SendMailForCreateLogin parameter) : base(parameter)
        {
        }

        public override void Run()
        {            
            var customerReadModelInterface = new CUST_ReadModelInterface(UserContext);
            var customer = customerReadModelInterface.GetCustomer(Parameter.CompanyCode, Parameter.UserName, Parameter.CustomerCode);
            if (customer == null)
            {
                throw new WorkflowOperationException(MessageCodesCustomer.ERR_LOGIN_CREATE_FAILED)
                {
                    SystemException = new Exception("GetCustomer failed")
                };
            }

            string langIsoCode = null;
            try
            {
                langIsoCode = customerReadModelInterface.GetCustomerLanguage(Parameter.CustomerCode);

            }
            catch (Exception)
            {                
            }

            langIsoCode = string.IsNullOrEmpty(langIsoCode) ? "it" : langIsoCode;

            var recipients = new List<NTF.Recipient>()
            {
                new NTF.Recipient(customer.ContactData.Email, NTF.AddressTypes.Mail)
            };

            var parameters = new List<NTF.Parameter>() {
                new NTF.Parameter("LOGIN", Parameter.NewLogin)
            };

            NTF.NotificationsCaller.SendNotification(
                serviceType: NTF.ServiceTypes.ACCOUNT,
                notificationType: NTF.NotificationTypes.CreateLogin,
                recipients: recipients,
                parameters: parameters,
                languageIsoCode: langIsoCode);

            Result = true;
        }
                
        public override void Reverse()
        {
        }
    }
}
