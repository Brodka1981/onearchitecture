using Aruba.Business.DTO;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using System;
using Aruba.Business.DTO.Enums;
using Aruba.Interfaces.ReadModel;

namespace Aruba.WebApi.Connectivity.Controllers.EmptyIntervention.Validators
{
    public class GetPinsValidator : ApiControllerValidatorBase<FiberServiceEmptyInterventionGetPinsParameters>
    {
        public GetPinsValidator(ApiControllerBase controller) : base(controller) { }

        public override void Validate(FiberServiceEmptyInterventionGetPinsParameters request)
        {
            if (request == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_EMPTYINTERVENTION_GENERIC_INVALIDREQUEST);
            }

            if (request.PageSize <= 0)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_EMPTYINTERVENTION_PAGESIZENOTVALID);
            }

            if (request.CurrentPage < 0)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_EMPTYINTERVENTION_CURRENTPAGENOTVALID);
            }

            if (request.CreationDateFrom != null && request.CreationDateTo != null && request.CreationDateFrom > request.CreationDateTo)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_EMPTYINTERVENTION_DATETO_LESS_DATEFROM);
            }

            if (request.Status != null && !Enum.IsDefined(typeof(FiberServiceEmptyInterventionPinStatuses), request.Status))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_EMPTYINTERVENTION_INVALIDPIN);
            }
        }
    }
}