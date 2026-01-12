using Aruba.Workflow.WebApi.Common.Controllers.Base;
using DTO = Aruba.Business.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using Aruba.Business.DTO;
using Aruba.MessageBrokerSystem.Entities;

namespace Aruba.WebApi.DcService.Controllers.LicensePlesk
{
    public class LicensePleskTerminationValidator : ApiControllerValidatorBase<DTO.RequestTerminateKey>
    {
        public LicensePleskTerminationValidator(ApiControllerBase controller)
            : base(controller)
        { }

        public override void Validate(RequestTerminateKey body)
        {
            if (body == null)
            {
                throw new WorkflowOperationException(MessageCodesLicensePlesk.VLD_LICENSEPLESK_DATA_REQUIRED);
            }

            if (body.IsCustomerRequest && !body.ServiceID.HasValue)
            {
                throw new WorkflowOperationException(MessageCodesLicensePlesk.VLD_LICENSEPLESK_TERMINATE_SERVICEID_REQUIRED);
            }

            if (string.IsNullOrWhiteSpace(body.LicenseCode))
            {
                throw new WorkflowOperationException(MessageCodesLicensePlesk.VLD_LICENSEPLES_LICENSECODE_REQUIRED);
            }
        }
    }
}