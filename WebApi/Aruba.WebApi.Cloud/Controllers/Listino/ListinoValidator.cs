using System;
using System.Collections.Generic;
using System.Web;
using Aruba.Business.DTO.ReverseDNS;
using Aruba.Business.ReadModel.Enums;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using DTO = Aruba.Business.DTO;
using System.Text.RegularExpressions;
using System.Linq;
using System.Reflection;
using Aruba.Interfaces.Cloud;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.Common;
using Type = System.Type;

namespace Aruba.WebApi.Cloud.Controllers.Listino
{
    public class ListinoValidator : ApiControllerValidatorBase
    {
        public ListinoValidator(ApiControllerBase controller) : base(controller)
        {
        }

        public void Validate(DTO.NotificationCambioListino request)
        {
            if (request.Contracts.Count <= 0 || request.Contracts.Any(c => c.ContractCode == string.Empty) || request.Contracts.Any(c => c.Email == string.Empty))
            {
                throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_POST_NOTIFICATION_CAMBIO_LISTINO_MISSING_DATA);
            }
            if(request.Contracts.Any(c => !Utils.ValidationHelper.IsValidEmailAddress(c.Email)))
            {
                throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_POST_NOTIFICATION_CAMBIO_LISTINO_INVALID_EMAIL);
            }

        }
    }
}