using Aruba.Workflow.WebApi.Common.Controllers.Base;
using DTO = Aruba.Business.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Aruba.Business.DTO;
using Aruba.MessageBrokerSystem.Entities;

namespace Aruba.WebApi.DcService.Controllers.LicensePlesk
{
    public class LicensePleskValidator : ApiControllerValidatorBase<DTO.RequestCreateKey>
    {
        public LicensePleskValidator(ApiControllerBase controller)
            : base(controller)
        { }

        public override void Validate(RequestCreateKey body)
        {
            if (body == null)
            {
                throw new WorkflowOperationException(MessageCodesLicensePlesk.VLD_LICENSEPLESK_DATA_REQUIRED);
            }

            if (body.IdTypeLicense < 1)
            {
                throw new WorkflowOperationException(MessageCodesLicensePlesk.VLD_LICENSEPLESK_IDTYPELICENSE_REQUIRED);
            }

            if (string.IsNullOrEmpty(body.NameTabService))
            {
                throw new WorkflowOperationException(MessageCodesLicensePlesk.VLD_LICENSEPLESK_NAMETABSERVICE_REQUIRED);
            }
            else
            {
                if (body.NameTabService.Length > 100)
                {
                    throw new WorkflowOperationException(MessageCodesLicensePlesk.VLD_LICENSEPLESK_NAMETABSERVICE_MAXLENGTH);
                }
            }

            if (string.IsNullOrEmpty(body.OperatorAssignment))
            {
                throw new WorkflowOperationException(MessageCodesLicensePlesk.VLD_LICENSEPLESK_OPERATORASSIGNMENT_REQUIRED);
            }
            else
            {
                if (body.OperatorAssignment.Length > 100)
                {
                    throw new WorkflowOperationException(MessageCodesLicensePlesk.VLD_LICENSEPLESK_OPERATORASSIGNMENT_MAXLENGTH);
                }
            }

            if (string.IsNullOrEmpty(body.AssignedTo))
            {
                throw new WorkflowOperationException(MessageCodesLicensePlesk.VLD_LICENSEPLESK_ASSIGNEDTO_REQUIRED);
            }
            else
            {
                if (body.AssignedTo.Length > 20)
                {
                    throw new WorkflowOperationException(MessageCodesLicensePlesk.VLD_LICENSEPLESK_ASSIGNEDTO_MAXLENGTH);
                }
            }


        }
    }
}