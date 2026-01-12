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
using Aruba.ServiceReferences;
using Aruba.Interfaces.Model;

namespace Aruba.Workflow.ArubaWF.WFCustomer
{
    public class OPMailBoxResetPassword : OperationBase<MailBoxNewPasswordRequest, bool, NullWorkflowOperationValidator<MailBoxNewPasswordRequest>>
    {
        public OPMailBoxResetPassword(MailBoxNewPasswordRequest parameter)
            : base(parameter)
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

            var authReadModelInterface = new AUTH_ReadModelInterface(UserContext);
            var passcgiUrl = ConfigurationManager.AppSettings.Get("ResetMailboxPasswordScriptUrl");

            string decryptedPassword = Parameter.NewPassword.GetClearTextValue();
            string hashedPwd = authReadModelInterface.GetHashPwdFromCerbero(ClientIP, decryptedPassword);

            var mailBoxName = Parameter.MailBoxName;

            var passcgiData = string.Format("EmailName={0}&EmailPassword={1}&Sessione={2}",
                mailBoxName, hashedPwd, Parameter.SessionId);

            var cgireq = HttpWebRequest.Create(passcgiUrl);
            cgireq.Method = "POST";
            cgireq.ContentType = "application/x-www-form-urlencoded";
            cgireq.ContentLength = passcgiData.Length;
            using (Stream reqdata = cgireq.GetRequestStream())
            {
                using (var writer = new StreamWriter(reqdata))
                {
                    writer.Write(passcgiData);
                    writer.Flush();
                }
            }

            try
            {
                var cgires = cgireq.GetResponse();
                using (Stream resdata = cgires.GetResponseStream())
                {
                    using (var reader = new StreamReader(resdata))
                    {
                        string text = reader.ReadToEnd();
                        text = text.Replace("\n", "");

                        var args = UrlHelper.GetParametersFronQuerystring(text);
                        var action = args["Action"];
                        var emailName = args["EmailName"];
                        var emailPassword = args["EmailPassword"];
                        var sessione = args["Session"];

                        switch (action)
                        {
                            case "Changed":
                                try
                                {
                                    var _procedureInterne_ModelInterface = new ProcedureInterne_ModelInterface(UserContext);
                                    _procedureInterne_ModelInterface.UpdatePasswordResetTokenStatus(mailBoxName, Parameter.Token);
                                }
                                catch (Exception)
                                {
                                    throw new WorkflowOperationException(MessageCodesCustomer.ERR_UPDATE_PASSWORD_RESET_TOKEN_STATUS);
                                }
                                Result = true;
                                break;
                            case "Error":
                                throw new WorkflowOperationException(MessageCodesCustomer.ERR_FREEMAIL_RESETPSW_GENERIC);
                            case "InvalidInput":
                                throw new WorkflowOperationException(MessageCodesCustomer.ERR_FREEMAIL_RESETPSW_INVALID_PARAMETERS);
                            case "NoUser":
                                throw new WorkflowOperationException(MessageCodesCustomer.ERR_FREEMAIL_RESETPSW_USER_NOTEXIST);
                            default:
                                throw new WorkflowOperationException(MessageCodesCustomer.ERR_FREEMAIL_RESETPSW_ACTION_NOT_RECOGNIZED);
                        }
                    }
                }

            }
            catch (WorkflowOperationException wex)
            {
                throw wex;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesCustomer.ERR_FREEMAIL_RESETPSW_FAILED)
                {
                    SystemException = e
                };
            }

        }

        public override void Reverse()
        {
        }



    }
}