using System;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using Aruba.Interfaces.ReadModel;
using Aruba.Interfaces.Model;
using ReadModel = Aruba.Business.ReadModel;
using System.Collections.Generic;
using System.Linq;
using System.Configuration;

namespace Aruba.Workflow.ArubaWF.WFCustomer
{
    public class OPRemindUsernames : OperationBase<DTO.UsernameRemindRequest, ReadModel.UsernameRequestNotification, NullWorkflowOperationValidator<DTO.UsernameRemindRequest>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPRemindUsernames(DTO.UsernameRemindRequest parameter) : base(parameter) { }

        public override void Run()
        {
            try
            {
                Result = new ReadModel.UsernameRequestNotification()
                {
                    Token = Parameter.Token,
                };
                CUST_ReadModelInterface readInterface = new CUST_ReadModelInterface(UserContext);
                var requestParameter = readInterface.GetUsernameRequestParameter(Parameter.Token);

                // 1. Get the email corresponding to the hash
                List<string> emails = new List<string>();
                if (requestParameter.Type.Contains("CF"))
                    emails.AddRange(readInterface.SearchCustomers(null, requestParameter.Value, null));
                else if (requestParameter.Type.Contains("EMAIL"))
                    emails.AddRange(readInterface.SearchCustomers(requestParameter.Value, null, null));
                else if (requestParameter.Type.Contains("VAT"))
                    emails.AddRange(readInterface.SearchCustomers(null, null, requestParameter.Value));

                if (emails.Count == 0)
                    throw new WorkflowOperationException();

                emails = emails.Distinct().ToList();
                var haskKey = ConfigurationManager.AppSettings["HashKey"];

                List<string> hashedEmails = emails.Select(e => DESCryptoExtensions.Encrypt(e, haskKey)).ToList();
                Result.Email = emails[hashedEmails.FindIndex(p => p == Parameter.HashedEmail)];

                // 2. Get the list of the usernames
                var customers = readInterface.GetCustomers(false, null, null, null, null, email: Result.Email);
                if (customers != null && customers.Customers != null && customers.Customers.Count > 0)
                {
                    Result.Usernames = customers.Customers.Select(c => c.UserName).ToList();
                }
            }
            catch (WorkflowOperationException wex)
            {
                throw wex;
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesAuthentication.ERR_AUTHENTICATION_RESET_PASSWORD_FAILED)
                {
                    SystemException = ex
                };
            }
        }

        public override void Reverse()
        {
        }
    }
}