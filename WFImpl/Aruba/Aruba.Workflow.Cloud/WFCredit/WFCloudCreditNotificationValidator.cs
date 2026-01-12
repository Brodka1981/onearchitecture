using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO = Aruba.Business.DTO;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.ReadModel;

namespace Aruba.Workflow.Cloud
{
    public class WFCloudCreditNotificationValidator : WorkflowOperationValidatorBase<DTO.CloudCreditNotificationRequest>
    {
        public override void Validate(DTO.CloudCreditNotificationRequest body)
        {
            if (body == null)
                throw new WorkflowOperationException(MessageCodesCloud.VLD_CLOUD_CREDITNOTIFICATION_NULL_REQUEST);

            TECHNO_CLOUD_ReadModelInterface technoCloudReadModelInterface = new TECHNO_CLOUD_ReadModelInterface(this.UserContext);
            CloudComputing cloudComputing = technoCloudReadModelInterface.GetClodComputingByUserName(body.Username);
            if (cloudComputing == null)
            {
                throw new WorkflowOperationException(MessageCodesCloud.VLD_CLOUD_CREDITNOTIFICATION_CLOUDNOTFOUND.AddPar(body.Username));
            }
        }
    }
}
