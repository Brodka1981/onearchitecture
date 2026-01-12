using System;
using System.Web;
using Aruba.Business.DTO.ReverseDNS;
using Aruba.Business.ReadModel.Enums;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using DTO = Aruba.Business.DTO;

namespace Aruba.WebApi.Cloud.Controllers.CloudComputing
{
    public class CloudCreditExaustedNotificationValidator : ApiControllerValidatorBase<DTO.CloudCreditNotificationRequest>
    {
        public CloudCreditExaustedNotificationValidator(ApiControllerBase controller) : base(controller)
        {
        }

        public override void Validate(DTO.CloudCreditNotificationRequest body)
        {
            var technoCloudReadModelInterface = new TECHNO_CLOUD_ReadModelInterface(Controller.UserContext);

            if (body == null)
                throw new WorkflowOperationException(MessageCodesCloud.VLD_CLOUD_CREDITNOTIFICATION_NULL_REQUEST);

            if (string.IsNullOrEmpty(body.EventGuid))
                throw new WorkflowOperationException(MessageCodesCloud.VLD_CLOUD_CREDITNOTIFICATION_EVENTGUID_REQUIRED);

            if (!body.EventDateTime.HasValue)
                throw new WorkflowOperationException(MessageCodesCloud.VLD_CLOUD_CREDITNOTIFICATION_EVENTDATE_REQUIRED);

            if (string.IsNullOrEmpty(body.Username))
                throw new WorkflowOperationException(MessageCodesCloud.VLD_CLOUD_CREDITNOTIFICATION_USERNAME_REQUIRED);

            var cloudComputing = technoCloudReadModelInterface.GetClodComputingByUserName(body.Username);
            if (cloudComputing == null)
                throw new WorkflowOperationException(MessageCodesCloud.VLD_CLOUD_CREDITNOTIFICATION_CLOUDNOTFOUND.AddPar(body.Username));

            if (cloudComputing.ServiceState != CloudServiceState.Active)
                throw new WorkflowOperationException(MessageCodesCloud.VLD_CLOUD_CREDITNOTIFICATION_SERVICE_NOTACTIVE);

            var cloudOwner = technoCloudReadModelInterface.GetCloudOwner(cloudComputing.IDCloudComputing);
            if (!cloudOwner.IDAnagrafica.HasValue)
                throw new WorkflowOperationException(MessageCodesCloud.VLD_CLOUD_CREDITNOTIFICATION_ANAGRAFICA_NOTVALID);
        }
    }

    public class CloudCreditThresholdNotificationValidator : CloudCreditExaustedNotificationValidator
    {
        public CloudCreditThresholdNotificationValidator(ApiControllerBase controller) : base(controller)
        {
        }

        public override void Validate(DTO.CloudCreditNotificationRequest body)
        {
            base.Validate(body);
            if (!body.ThresholdCredit.HasValue)
                throw new WorkflowOperationException(MessageCodesCloud.VLD_CLOUD_CREDITNOTIFICATION_THRESHOLD_REQUIRED);
        }
    }
}