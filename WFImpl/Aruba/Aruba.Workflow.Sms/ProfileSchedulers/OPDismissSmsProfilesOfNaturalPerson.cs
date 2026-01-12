using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Sms
{
    public class OPDismissSmsProfilesOfNaturalPerson : OperationBase<DTO.DismissSmsProfilesOfNaturalPerson, ReadModel.DismissSmsProfilesOfNaturalPersonResult, NullWorkflowOperationValidator<DTO.DismissSmsProfilesOfNaturalPerson>>
    {
        public override bool CanReverse { get { return false; } }

        public override bool CanRetry { get { return false; } }

        public OPDismissSmsProfilesOfNaturalPerson(DTO.DismissSmsProfilesOfNaturalPerson parameter) : base(parameter)
        {
        }

        public override void Run()
        {
            Result = new ReadModel.DismissSmsProfilesOfNaturalPersonResult
            {
                IsSuccess = true
            };

            try
            {
                var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);
                List<ReadModel.SmsProfileOfNaturalPerson> profiles = readModel.GetSmsProfilesOfPhisicalPerson();
                Result.Enqueued = profiles.Count;

                foreach (var smsProfile in profiles)
                {
                    DismissService(smsProfile);
                }
            }
            catch (Exception ex)
            {
                Result.IsSuccess = false;
                throw new WorkflowOperationException(MessageCodesSms.ERR_SMSMIGRATION_DISMISSNATURALPERSON_FAILED, ex);
            }

            if (!Result.IsSuccess)
            {
                throw new WorkflowOperationException(MessageCodesSms.ERR_SMSMIGRATION_DISMISSNATURALPERSON_PROCESSINGINCOMPLETE);
            }
        }

        private void DismissService(ReadModel.SmsProfileOfNaturalPerson smsProfile)
        {
            MessageBrokerResponse enqueueResult;
            try
            {
                enqueueResult = ExecuteWorkflowAsync("Aruba.Workflow.Sms", "Aruba.Workflow.Sms.WFSmsClearProfileCredit", new DTO.SmsClearProfileCreditInternal
                {
                    IdSmsMobyt = smsProfile.IdSmsMobyt,
                    IdSubAccount = smsProfile.IdSubAccount,
                    IsTrendoo = smsProfile.IsTrendoo,
                    LastClearCreditDate = smsProfile.LastClearCreditDate,
                    MobytIdentifier = smsProfile.MobytIdentifier,
                    ProfileName = smsProfile.ProfileName
                });

                if (enqueueResult.Success)
                {
                    Result.ProceededIds.Add(smsProfile.IdSmsMobyt);
                }
                else
                {
                    Result.IsSuccess = false;
                }
            }
            catch (Exception)
            {
                Result.IsSuccess = false;
            }
        }

        public override void Reverse()
        {
        }
    }
}