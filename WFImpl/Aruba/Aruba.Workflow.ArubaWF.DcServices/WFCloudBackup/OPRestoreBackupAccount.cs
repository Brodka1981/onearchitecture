using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences;
using System;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.ArubaWF.DcServices
{
    internal class OPRestoreBackupAccount : OperationBase<DTO.RestoreBackupAccountParameter, bool, NullWorkflowOperationValidator<DTO.RestoreBackupAccountParameter>>
    {
        public override bool CanReverse { get { return true; } }

        public override bool CanRetry { get { return true; } }

        public OPRestoreBackupAccount(DTO.RestoreBackupAccountParameter parameter) : base(parameter) { }

        public override void Reverse()
        {
        }

        public override void Run()
        {
            try
            {
                using (var backupService = ServiceManager.GetWsBackupService())
                {
                    var result = backupService.SetBackupAccountStatusAsActive(Parameter.BackupAccountId);

                    Result = result.Success;
                }
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesCloudBackup.ERR_CLOUDBACKUP_RESTORE_ACCOUNT_FAILED)
                {
                    SystemException = e
                };
            }
        }
    }
}
