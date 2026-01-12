using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Aruba.Business.ReadModel.Enums;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using DTO = Aruba.Business.DTO;
using System.Configuration;

namespace Aruba.WebApi.DcService.Controllers.AutoRenew
{
    public class SetDcServiceAutoRenewValidator : ApiControllerValidatorBase<DTO.SetDcServiceAutoRenewParameter>
    {
        public SetDcServiceAutoRenewValidator(ApiControllerBase controller) : base(controller)
        { }

        public override void Validate(DTO.SetDcServiceAutoRenewParameter body)
        {
            
        }
    }

    
}