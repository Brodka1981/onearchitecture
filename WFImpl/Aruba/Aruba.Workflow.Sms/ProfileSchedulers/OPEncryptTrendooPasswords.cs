using System;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;

namespace Aruba.Workflow.Sms
{
    public class OPEncryptTrendooPasswords : OperationBase<bool, ProfileSchedulerResult, NullWorkflowOperationValidator<bool>>
    {
        public override bool CanReverse { get { return true; } }

        public override bool CanRetry { get { return true; } }
        
        public OPEncryptTrendooPasswords(bool parameter) : base(parameter) { }
        
        public override void Run()
        {
            try
            {
                var readModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);
                var passwords = readModelInterface.GetTrendooUnencryptedPasswords();

                bool finalSuccess = true;
                string finalErrorMsg = null;

                var result = new ProfileSchedulerResult();

                foreach (var password in passwords)
                {
                    if (!string.IsNullOrWhiteSpace(password.Password))
                    {
                        bool notificationSmsSuccess = false;
                        string notificationSmsErrorMessage = "";

                        try
                        {
                            var modelInterface = new TECHNO_SERV_ModelInterface(UserContext);

                            SecureString encrypted = new SecureString(password.Password);
                            if (encrypted.IsCrypted)
                            {
                                modelInterface.EncryptTrendooPassword(password.SmsMobytId, encrypted.SecureData);
                                notificationSmsSuccess = true;
                            }
                            else
                            {
                                notificationSmsErrorMessage = "Unable to encrypt password.";
                                notificationSmsSuccess = false;
                            }
                        }
                        catch (WorkflowOperationException wex)
                        {
                            notificationSmsErrorMessage = wex.ToString();
                            notificationSmsSuccess = false;
                        }
                        catch (Exception e)
                        {
                            notificationSmsErrorMessage = e.ToString();
                            notificationSmsSuccess = false;
                        }

                        if (!notificationSmsSuccess)
                        {
                            if (!string.IsNullOrEmpty(finalErrorMsg))
                                finalErrorMsg += ", " + Environment.NewLine;
                            finalErrorMsg += string.Format("Profile Id: {0}, Error: {1}", password.SmsMobytId, notificationSmsErrorMessage);
                        }

                        finalSuccess = finalSuccess && notificationSmsSuccess;

                        result.ProcessedProfiles.Add(new ProfileSchedulerResult.ProfileInfo
                        {
                            ProfileName = string.Empty,
                            SmsMobytId = password.SmsMobytId,
                            Success = notificationSmsSuccess,
                            Error = notificationSmsErrorMessage
                        });
                    }
                }
                
                Result = result;

                if (!finalSuccess)
                {
                    throw new WorkflowOperationException(MessageCodesSms.ERR_SMS_ENCRYPT_TRENDOO_PASSWORDS_FAILED, finalErrorMsg);
                }
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesSms.ERR_SMS_ENCRYPT_TRENDOO_PASSWORDS_FAILED, e);
            }
        }

        public override void Reverse()
        {
            
        }
    }
}