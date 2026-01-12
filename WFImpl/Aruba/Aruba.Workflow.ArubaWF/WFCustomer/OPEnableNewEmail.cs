using System.Diagnostics.Eventing.Reader;
using Aruba.Business.DTO;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;

namespace Aruba.Workflow.ArubaWF.WFCustomer
{
    public class OPEnableNewEmail : OperationBase<MailboxDataExtension, string, EnableNewEmailValidator>
    {
        public OPEnableNewEmail(MailboxDataExtension parameter) : base(parameter)
        {
        }

        public override bool CanRetry
        {
            get
            {
                return true;
            }
        }

        public override bool CanReverse
        {
            get
            {
                return true;
            }
        }

        public override void Run()
        {
            if (!Parameter.CreateMailbox)
            {
                return;
            }

            try
            {
                TECHNO_CUST_ReadModelInterface readModel = new TECHNO_CUST_ReadModelInterface(UserContext);
                var newEmail = Parameter.Email + "@aruba.it";
                var response = CreateMailbox(newEmail);
                CgiValidation(response);
                readModel.UpdateMailboxEmailAndPassword(Parameter.OrderId, Parameter.Email, newEmail, Parameter.CreateMode);
                Result = response;
            }
            catch (WorkflowOperationException wex)
            {
                throw wex;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesCustomer.ERR_EMAIL_UPDATE_FAILED)
                {
                    SystemException = e
                };
            }
        }

        public override void Reverse()
        {
        }

        private string CreateMailbox(string newEmail)
        {
            try
            {

                if (newEmail.IndexOf("@") > 0)
                    newEmail = newEmail.Split('@')[0];

                Uri address = new Uri(ConfigurationManager.AppSettings["CreateMailboxScriptUrl"]);
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(address);
                request.Method = "POST";

                request.ContentType = "application/x-www-form-urlencoded";
                var requestParameters = string.Format("EmailName={0}&EmailPassword={1}&Sessione={2}&orig_ip={3}&session_id={4}",
                    newEmail, GetEmailPassword(Parameter.Password), Parameter.OrderId, ClientIP, ParentWorkflow.Message.SessionID);

                byte[] postData = Encoding.UTF8.GetBytes(requestParameters.ToString());
                request.ContentLength = postData.Length;
                using (var dataStream = request.GetRequestStream())
                {
                    dataStream.Write(postData, 0, postData.Length);
                }

                request.KeepAlive = true;
                HttpWebResponse response = (HttpWebResponse)request.GetResponse();

                Stream receivedStream = response.GetResponseStream();

                string receivedData = "";
                using (var streamReader = new StreamReader(receivedStream, Encoding.UTF8))
                {
                    receivedData = streamReader.ReadToEnd();
                }

                return receivedData;
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_EMAIL_DATA_PARAMATERS_MISSING, ex);
            }
        }

        private string GetEmailPassword(SecureString secureString)
        {
            if (secureString != null && !string.IsNullOrWhiteSpace(secureString.GetClearTextValue()))
            {
                var authReadModelInterface = new AUTH_ReadModelInterface(UserContext);
                string hashedPwd = authReadModelInterface.GetHashPwdFromCerbero(ClientIP, secureString.GetClearTextValue());
                return hashedPwd;
            }
            else
            {
                return string.Empty;
            }

        }

        private void CgiValidation(string response)
        {
            var actionResponse = response.Split('&').Where(p => p.Contains("Action")).Single();
            string action = Regex.Replace(actionResponse.Split('=')[1], @"\r\n?|\n", "");

            switch (action)
            {
                case "NotAvail":
                    throw new WorkflowOperationException(MessageCodesCustomer.VLD_EMAIL_DATA_EMAIL_NOT_AVAILABLE);
                case "InvalidName":
                    throw new WorkflowOperationException(MessageCodesCustomer.VLD_EMAIL_DATA_EMAIL_INVALID_NAME);
                case "DomainDoesNotExist":
                    throw new WorkflowOperationException(MessageCodesCustomer.VLD_EMAIL_DATA_DOMAIN_DOES_NOT_EXISTS);
                case "MissingParameters":
                    throw new WorkflowOperationException(MessageCodesCustomer.VLD_EMAIL_DATA_PARAMATERS_MISSING);
                case "Created":
                    return;
                default:
                    throw new WorkflowOperationException(MessageCodesCustomer.VLD_EMAIL_DATA_REQUIRED);

            }
        }
    }
}