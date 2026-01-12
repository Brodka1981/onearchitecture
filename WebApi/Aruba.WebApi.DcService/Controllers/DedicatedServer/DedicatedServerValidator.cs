using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using DTO = Aruba.Business.DTO;

namespace Aruba.WebApi.DcService.Controllers.DedicatedServer
{   

    public class RestoreBackupAccountValidator : ApiControllerValidatorBase<DTO.RestoreBackupAccount>
    {
        public RestoreBackupAccountValidator(ApiControllerBase controller)
            : base(controller)
        { }

        public override void Validate(DTO.RestoreBackupAccount body)
        {
            if (body == null)
                throw new WorkflowOperationException(MessageCodesCloudBackup.VLD_CLOUDBACKUP_DATA_REQUIRED);
            if (body.ServerId < 1)
                throw new WorkflowOperationException(MessageCodesCloudBackup.VLD_CLOUDBACKUP_SERVICEID_REQUIRED);            
        }
    }
}