using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Sms
{
    public class OPDisableMigratedSmsAutoRecharge : OperationBase<DTO.DisableMigratedSmsAutoRecharge, ReadModel.DisableMigratedSmsAutoRechargeResult, NullWorkflowOperationValidator<DTO.DisableMigratedSmsAutoRecharge>>
    {
        public override bool CanReverse
        { get { return false; } }

        public override bool CanRetry
        { get { return false; } }

        public OPDisableMigratedSmsAutoRecharge(DTO.DisableMigratedSmsAutoRecharge parameter) : base(parameter)
        {
        }

        public override void Run()
        {
            Result = new ReadModel.DisableMigratedSmsAutoRechargeResult
            {
                IsSuccess = true
            };

            try
            {
                var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);
                List<ReadModel.SmsProfileWithEnableAutoRecharge> profiles = readModel.GetSmsProfilesWithEnableAutoRecharge();
                Result.Enqueued = profiles.Count;

                foreach (var smsProfile in profiles)
                {
                    DisableSmsAutoRecharge(smsProfile);
                }
            }
            catch (Exception ex)
            {
                Result.IsSuccess = false;
                throw new WorkflowOperationException(MessageCodesSms.ERR_SMSMIGRATION_DISABLEAUTORECHARGE_FAILED, ex);
            }

            if (!Result.IsSuccess)
            {
                throw new WorkflowOperationException(MessageCodesSms.ERR_SMSMIGRATION_DISABLEAUTORECHARGE_PROCESSINGINCOMPLETE);
            }
        }

        private void DisableSmsAutoRecharge(ReadModel.SmsProfileWithEnableAutoRecharge smsProfile)
        {
            MessageBrokerResponse enqueueResult;
            try
            {
                enqueueResult = ExecuteWorkflowAsync("Aruba.Workflow.Sms", "Aruba.Workflow.Sms.WFPutSmsAutomaticRenewal", new DTO.SmsAutomaticRenewalInternal
                {
                    Enable = false,
                    AddressIp = this.ClientIP,
                    UserLogin = smsProfile.Login,
                    Company = 1,
                    ServiceId = smsProfile.IdSmsProfile,
                    ServiceType = DTO.Enums.ServiceType.SmsTrendoo,
                    SkipNotification = true,
                    ForceDisableAutoRecharge = true
                });

                if (enqueueResult.Success)
                {
                    Result.ProceededIds.Add(smsProfile.IdSmsProfile);
                }
                else
                {
                    Result.IsSuccess = false;
                    Result.ErrorsIds.Add(smsProfile.IdSmsProfile);
                }
            }
            catch (Exception)
            {
                Result.IsSuccess = false;
                Result.ErrorsIds.Add(smsProfile.IdSmsProfile);
            }
        }

        public override void Reverse()
        {
        }
    }
}