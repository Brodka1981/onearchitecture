using DTO = Aruba.Business.Notifications.Model.DTO;
using EN = Aruba.Business.Notifications.Model.Enums;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using MC = Aruba.Interfaces.Notifications.Model.MessageCodes;
using Aruba.MessageBrokerSystem.Entities;
using System.Text.RegularExpressions;
using System.Linq;
using System;
using Aruba.Business.Notifications.Model.Enums;

namespace Aruba.WebApi.Notifications.Controllers.Notifications.Validators
{
    public class PostNotificationInternalValidator : ApiControllerValidatorBase<DTO.PostNotificationInternal>
    {
        public PostNotificationInternalValidator(ApiControllerBase controller) : base(controller)
        {
        }

        public override void Validate(DTO.PostNotificationInternal body)
        {
            if (body == null)
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_INVALID_REQUEST);
                       
            if (body.ServiceTypeID < 0)
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_BAD_SERVICE_TYPE_ID);

            if (body.NotificationTypeID <= 0)
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_BAD_NOTIFICATION_TYPE_ID);

            if (string.IsNullOrEmpty(body.Description) || body.Description.Length > 255)
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_NOTIFICATION_BAD_DESCRIPTION);

            if (!Enum.IsDefined(typeof(CertificationTypes), body.CertificationType))
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_NON_EXISTING_CERTIFICATION_TYPE);

            foreach (var sender in body.Senders)
            {
                if (string.IsNullOrWhiteSpace(sender.Sender) || sender.Sender.Length > 255)
                    throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_NOTIFICATION_BAD_SENDER);
            }

            if (body.MaxRetries <= 0 || body.MaxRetries > 1000)
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_NOTIFICATION_BAD_MAX_RETRIES);

            if (body.Parameters != null)
            {
                //Get Array Parameters
                var arrayPars = body.Parameters.Where(p => p.ParameterTypeID == (int)EN.ParameterTypes.Array).ToList();

                foreach (var param in arrayPars)
                {
                    //Array parameters must have one or more child array parameters
                    if (!body.Parameters.Any(p => p.ParameterName.StartsWith(param.ParameterName + ".")))
                        throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_ARRAY_PARAMETER_NO_CHILD);
                }

                foreach (var param in body.Parameters)
                {
                    var validNameRegex = @"^[\w\.]+$";

                    if (string.IsNullOrEmpty(param.ParameterName) || param.ParameterName.Length > 50 || !Regex.IsMatch(param.ParameterName, validNameRegex))
                        throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_BAD_PARAMETER_NAME);

                    if (param.ParameterTypeID <= 0)
                        throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_BAD_PARAMETER_ID);



                    var splitPar = param.ParameterName.Split('.');

                    //Manage only one depth level for array parameters
                    if (splitPar.Length > 2)
                        throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_UNMANAGED_PARAMETER_DEPTH_LEVEL);

                    if (splitPar.Length == 2)
                    {
                        if (!arrayPars.Any(p => p.ParameterName == splitPar[0]))
                            throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_MISSING_PARENT_PARAMETER.AddPar(param.ParameterName));

                        //Manage only String, Int or DateTime for child parameters
                        if (param.ParameterTypeID != (int)EN.ParameterTypes.String
                                && param.ParameterTypeID != (int)EN.ParameterTypes.Int
                                && param.ParameterTypeID != (int)EN.ParameterTypes.DateTime
                                && param.ParameterTypeID != (int)EN.ParameterTypes.Decimal)
                        {
                            throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_UNMANAGED_CHILD_PARAMETER_TYPE);
                        }
                    }
                }
            }
        }
    }
}