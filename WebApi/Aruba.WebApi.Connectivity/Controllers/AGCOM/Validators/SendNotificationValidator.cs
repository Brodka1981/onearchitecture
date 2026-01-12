using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.WebApi.Connectivity.Controllers.AGCOM.Validators
{
    public class SendNotificationValidator : ApiControllerValidatorBase<DTO.FiberServiceComplianceSendNotificationsRequest>
    {
        public SendNotificationValidator(ApiControllerBase controller) : base(controller) { }

        public override void Validate(DTO.FiberServiceComplianceSendNotificationsRequest request)
        {
            if (request == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_AGCOM_SENDNOTIFICATIONSPROCESSINGERRORVALIDATOR_INVALIDREQUEST);
            }

            if (request.Year <= 0)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_AGCOM_SENDNOTIFICATION_INVALIDYEAR);
            }

            var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(Controller.UserContext);
            var resultDB = deliveryReadModelInterface.GetFiberServiceComplianceCommunications();
            if (resultDB.Exists(fscc => fscc.Year == request.Year && fscc.CommunicationType == (ReadModel.Enums.FiberServiceComplianceCommunicationTypes)request.CommunicationType))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_AGCOM_SENDNOTIFICATION_YEAR_ALREADYEXIST);
            }
        }
    }
}