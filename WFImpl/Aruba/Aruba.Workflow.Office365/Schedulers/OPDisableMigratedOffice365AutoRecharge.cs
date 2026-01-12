using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Office365.Schedulers
{
    public class OPDisableMigratedOffice365AutoRecharge : OperationBase<DTO.DisableMigratedOffice365AutoRecharge, ReadModel.DisableMigratedOffice365AutoRechargeResult, NullWorkflowOperationValidator<DTO.DisableMigratedOffice365AutoRecharge>>
    {
        public override bool CanReverse
        { get { return false; } }

        public override bool CanRetry
        { get { return false; } }

        public OPDisableMigratedOffice365AutoRecharge(DTO.DisableMigratedOffice365AutoRecharge parameter) : base(parameter)
        {
        }

        public override void Run()
        {
            Result = new ReadModel.DisableMigratedOffice365AutoRechargeResult
            {
                IsSuccess = true
            };

            try
            {
                var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);
                List<ReadModel.Office365WithEnableAutoRecharge> office365List = readModel.GetOffice365WithEnableAutoRecharge();
                Result.Enqueued = office365List.Count;

                foreach (var office365 in office365List)
                {
                    DisableOffice365AutoRecharge(office365);
                }
            }
            catch (Exception ex)
            {
                Result.IsSuccess = false;
                throw new WorkflowOperationException(MessageCodesOffice365.ERR_OFFICE365MIGRATION_DISABLEAUTORECHARGE_FAILED, ex);
            }

            if (!Result.IsSuccess)
            {
                throw new WorkflowOperationException(MessageCodesOffice365.ERR_OFFICE365MIGRATION_DISABLEAUTORECHARGE_PROCESSINGINCOMPLETE);
            }
        }

        private void DisableOffice365AutoRecharge(ReadModel.Office365WithEnableAutoRecharge office365)
        {
            MessageBrokerResponse enqueueResult;
            try
            {
                enqueueResult = ExecuteWorkflowAsync("Aruba.Workflow.ArubaWF", "Aruba.Workflow.ArubaWF.WFPayment.WFPutAutomaticRenewal", new DTO.AutomaticRenewal
                {
                    Enable = false,
                    AddressIp = this.ClientIP,
                    UserLogin = office365.Login,
                    Company = 1,
                    ServiceId = office365.IdOffice365,
                    ServiceType = DTO.Enums.ServiceType.Office365,
                    SkipNotifyMail = true,

                });

                if (enqueueResult.Success)
                {
                    Result.ProceededIds.Add(office365.IdOffice365);
                }
                else
                {
                    Result.IsSuccess = false;
                    Result.ErrorsIds.Add(office365.IdOffice365);
                }
            }
            catch (Exception ex)
            {
                Result.IsSuccess = false;
                Result.ErrorsIds.Add(office365.IdOffice365);
            }
        }

        public override void Reverse()
        {
        }
    }
}