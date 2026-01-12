using Aruba.Interfaces.Notifications.Model;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using System.Collections.Generic;
using DTO = Aruba.Business.Notifications.Model.DTO;
using RM = Aruba.Business.Notifications.Model.ReadModel;


namespace Aruba.WebApi.Notifications.Controllers.Notifications.Validators
{
    public class SendNotificationValidator : ApiControllerValidatorBase<DTO.SendNotification>
    {
        public SendNotificationValidator(ApiControllerBase controller) : base(controller)
        {
        }

        public override void Validate(DTO.SendNotification body)
        {
            SendNotificationBL.ValidateDTO(body);
        }

        public void ValidateParameters(DTO.SendNotificationParametersCollection sendParameters, List<RM.Parameter> notificationParameters)
        {
            SendNotificationBL.ValidateParametersTypes(sendParameters, notificationParameters);
            SendNotificationBL.ValidateArrayParameters(sendParameters, notificationParameters);
        }
    }
}