using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Services.AutoRenew;
using System;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Sms
{
    public class OPUpdateSmsAutomaticRenewal : OperationBase<DTO.SmsAutomaticRenewalInternal, ReadModel.SmsAutomaticRenewalResult, NullWorkflowOperationValidator<DTO.SmsAutomaticRenewalInternal>>
    {
        public override bool CanReverse
        { get { return true; } }
        public override bool CanRetry
        { get { return true; } }

        public OPUpdateSmsAutomaticRenewal(DTO.SmsAutomaticRenewalInternal parameter) : base(parameter)
        {
        }

        public override void Run()
        {
            Result = new ReadModel.SmsAutomaticRenewalResult();

            try
            {
                var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);
                //string hostTrendoo = System.Configuration.ConfigurationManager.AppSettings["Trendoo_Host"];
                //ReadModel.CustomerSmsProfileDetails detail = readModel.GetCustomerSmsProfileDetails(hostTrendooRest, Parameter.UserLogin, Parameter.ServiceId, Parameter.AddressIp);

                var trendooHost = System.Configuration.ConfigurationManager.AppSettings["Trendoo_Host"];
                var trendooAdminUserName = System.Configuration.ConfigurationManager.AppSettings["Trendoo_Username"];
                var trendooAdminPassword = System.Configuration.ConfigurationManager.AppSettings["Trendoo_Password"];

                bool isAutoRenewParameterChangeFlow = false;

                if (!Parameter.ForceDisableAutoRecharge)
                {
                    ReadModel.CustomerSmsProfileDetails detail = readModel.GetCustomerSmsProfileDetails(trendooHost, trendooAdminUserName, trendooAdminPassword, Parameter.UserLogin, Parameter.ServiceId, Parameter.AddressIp);
                    isAutoRenewParameterChangeFlow = detail.AutoRenewEnabled && Parameter.Enable;
                }

                using (var serviceHelper = new AutoRenewServiceHelper())
                {
                    if (!Parameter.Enable || isAutoRenewParameterChangeFlow)
                    {
                        var result = serviceHelper.DeleteServiceCardCba(Parameter.UserLogin,
                            (int)Parameter.Company,
                            (int)Parameter.UserType,
                            (int)Parameter.ServiceType,
                            Parameter.ServiceId,
                            Parameter.AddressIp,
                            Parameter.OperatorUser,
                            null,
                            true // avoid sending duplicated deactivation mails
                        );

                        ValidateAddebitiResult(result);

                        Result.IsDeactivationMade = true;
                    }

                    if (Parameter.Enable || isAutoRenewParameterChangeFlow)
                    {
                        var result = serviceHelper.SetServiceCardCba(Parameter.Company.Value,
                            (int)Parameter.ProductFamily,
                            (int)Parameter.ServiceType,
                            Parameter.ServiceId,
                            Parameter.Quantity,
                            Parameter.DeviceId.Value,
                            (int)Parameter.DeviceType,
                            true, // avoid sending duplicated activation mails
                            Parameter.AddressIp,
                            Parameter.OperatorUser,
                            Parameter.UserLogin
                        );

                        ValidateAddebitiResult(result);

                        Result.IsActivationMade = true;
                    }
                }

                var technoservInterface = new TECHNO_SERV_ModelInterface(UserContext);
                technoservInterface.SmsMobyt_UpdateAutoRenewDetail(Parameter.ServiceId, Parameter.Enable ? Parameter.IDVarianteArticolo : null, Parameter.AutoRenewLimit);

                Result.IsSuccess = true;
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesPayment.ERR_PAYMENT_PUTAUTOMATICRENEWAL_FAILED)
                {
                    SystemException = ex
                };
            }
        }

        private void ValidateAddebitiResult(ServiceReferences.AddebitiService.WebServiceResultOfBoolean result)
        {
            if (!result.Success)
            {
                switch (result.ResultCode)
                {
                    case -4:
                        throw new WorkflowOperationException(MessageCodesPayment.VLD_PAYMENT_PUTAUTOMATICRENEWAL_EXPIRE_DATE_OUT_OF_RANGE)
                        {
                            SystemException = new Exception(result.ResultMessage)
                        };
                    case -25:
                        throw new WorkflowOperationException(MessageCodesPayment.VLD_PAYMENT_PUTAUTOMATICRENEWAL_ALREADY_ENABLED)
                        {
                            SystemException = new Exception(result.ResultMessage)
                        };
                    default:
                        throw new WorkflowOperationException(MessageCodesPayment.ERR_PAYMENT_PUTAUTOMATICRENEWAL_FAILED)
                        {
                            SystemException = new Exception(string.Format(result.ResultMessage + " ResultCode: {0}", result.ResultMessage))
                        };
                }
            }
        }

        public override void Reverse()
        {
        }
    }
}