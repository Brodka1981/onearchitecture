using System;
using System.Collections.Generic;
using System.Configuration;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences;
using Aruba.ServiceReferences.CerberoService;

namespace Aruba.Workflow.Sms
{
    public class OPImmigrationTrendooPasswordsCerbero : OperationBase<bool, ProfileSchedulerResult, NullWorkflowOperationValidator<bool>>
    {
        public override bool CanReverse { get { return true; } }

        public override bool CanRetry { get { return true; } }

        public OPImmigrationTrendooPasswordsCerbero(bool parameter) : base(parameter) { }

        public override void Run()
        {

            var readModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);
            var passwords = readModelInterface.GetSmsMobyt_IsNotPwdCerbero();

            bool finalSuccess = true;
            string finalErrorMsg = null;
            int _counter = 0;
            var result = new ProfileSchedulerResult();

            foreach (var password in passwords)
            {
                if (ConfigurationManager.AppSettings.Get("SmsCerberoMaxRoundToProcess") != null)
                {
                    if (_counter >= ConfigurationManager.AppSettings.Get("SmsCerberoMaxRoundToProcess").ToInt(-1))
                        break;
                    _counter++;
                }
                if (!string.IsNullOrWhiteSpace(password.Password))
                {
                    if (password.IsPasswordEncrypted)
                    {
                        SecureString securePassword = new SecureString { IsCrypted = true };
                        securePassword.SecureData = password.Password;
                        password.Password = securePassword.GetClearTextValue();
                    }
                    bool notificationSmsSuccess = false;
                    string notificationSmsErrorMessage = "";

                    try
                    {
                        bool esitoCerbero = CreateServicePasswordCerbero(password.SmsMobytId, password.Password);
                        if (esitoCerbero)
                        {
                            readModelInterface.UpdateSmsMobySmsMobytIsPwdCerbero(password.SmsMobytId);
                            notificationSmsSuccess = true;
                        }
                    }
                    //catch (WorkflowOperationException wex)
                    //{
                    //    notificationSmsErrorMessage = wex.Message.ToString();
                    //    notificationSmsSuccess = false;
                    //}
                    catch (Exception e)
                    {
                        notificationSmsErrorMessage = e.Message.ToString();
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

        public override void Reverse()
        {

        }


        #region Private Methods
        private bool CreateServicePasswordCerbero(int externalServiceID, string pwd)
        {
            var serviceManager = new ServiceManager();
            var cerberoService = serviceManager.GetCerberoService();
            CreateServiceRequest servicePar = new CreateServiceRequest();
            servicePar.IPRequest = ClientIP;
            servicePar.serviceTypeID = ConfigurationManager.AppSettings.Get("SmsCerberoServiceTypeID").ToInt();
            servicePar.externalServiceID = externalServiceID;
            ServicePassword[] servicePasswords = new ServicePassword[1];
            servicePasswords[0] = new ServicePassword();
            servicePasswords[0].passwordType = ConfigurationManager.AppSettings.Get("SmsCerberoPasswordTypeID").ToInt();
            servicePasswords[0].passwordValue = pwd;
            servicePar.passwords = servicePasswords;
            var userPasswordResult = cerberoService.CreateServiceArubaAsync(servicePar).Result;
            if (userPasswordResult.ResponseResult.Success)
            {
                return true;
            }
            else
            {
                throw new Exception(userPasswordResult.ResponseResult.Message);

            }
        }
        #endregion
    }
}