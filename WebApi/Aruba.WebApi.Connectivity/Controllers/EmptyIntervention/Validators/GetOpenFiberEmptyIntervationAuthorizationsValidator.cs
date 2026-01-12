using Aruba.Business.DTO.Enums;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using System;
using DTO = Aruba.Business.DTO.CONNECTIVITY.PassiveInvoice;

namespace Aruba.WebApi.Connectivity.Controllers.EmptyIntervention.Validators
{
    public class GetOpenFiberEmptyInterventionAuthorizationsValidator : ApiControllerValidatorBase<dynamic>
    {
        public GetOpenFiberEmptyInterventionAuthorizationsValidator(ApiControllerBase controller) : base(controller) { }

        public override void Validate(dynamic request)
        {
            if (request == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_GENERIC_INVALIDREQUEST);
            }

          
        }
    }
}