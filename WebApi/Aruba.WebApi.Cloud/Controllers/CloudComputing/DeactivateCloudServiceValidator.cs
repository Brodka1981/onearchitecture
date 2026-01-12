using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Aruba.Business.DTO.ReverseDNS;
using Aruba.Business.ReadModel.Enums;
using DTO = Aruba.Business.DTO;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;

namespace Aruba.WebApi.Cloud.Controllers.CloudComputing
{
    public class DeactivateCloudServiceValidator : ApiControllerValidatorBase<DTO.DeactivateCloudServiceRequest>
    {
        public DeactivateCloudServiceValidator(ApiControllerBase controller) : base(controller)
        {
        }

        public override void Validate(DTO.DeactivateCloudServiceRequest request)
        {
            if(request == null)
                throw new WorkflowOperationException(MessageCodesCloud.VLD_CLOUD_DEACTIVATE_BODY_NULL);

            if(request.CloudComputingID <= 0)
                throw new WorkflowOperationException(MessageCodesCloud.VLD_CUSTOMER_CLOUD_DOES_NOT_EXIST);

            var readModelInterface = new TECHNO_CLOUD_ReadModelInterface(Controller.UserContext);
            var cloudComputingService = readModelInterface.GetCloudComputingByServiceID(request.CloudComputingID);

            if(cloudComputingService == null)
                throw new WorkflowOperationException(MessageCodesCloud.VLD_CUSTOMER_CLOUD_DOES_NOT_EXIST);

            if (!readModelInterface.CloudComputingCanBeDeativated(request.CloudComputingID))
                throw new WorkflowOperationException(MessageCodesCloud.VLD_CLOUD_DEACTIVATE_SERVICE_NOT_ACTIVE.AddPar(request.CloudComputingID));

            if (request.Note==null)
                throw new WorkflowOperationException(MessageCodesCloud.VLD_CLOUD_DEACTIVATE_NOTE_REQUIRED);
            if (string.IsNullOrWhiteSpace(request.Note.Text))
                throw new WorkflowOperationException(MessageCodesCloud.VLD_CLOUD_DEACTIVATE_NOTE_TEXT_REQUIRED);
            if (string.IsNullOrWhiteSpace(request.Note.Operator))
                throw new WorkflowOperationException(MessageCodesCloud.VLD_CLOUD_DEACTIVATE_NOTE_OPERATOR_REQUIRED);
        }
    }
}