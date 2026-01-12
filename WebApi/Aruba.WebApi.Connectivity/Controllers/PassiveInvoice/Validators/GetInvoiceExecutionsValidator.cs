using Aruba.Business.DTO.Enums;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using System;
using DTO = Aruba.Business.DTO.CONNECTIVITY.PassiveInvoice;

namespace Aruba.WebApi.Connectivity.Controllers.PassiveInvoice.Validators
{
    public class GetInvoiceExecutionsValidator : ApiControllerValidatorBase<DTO.PassiveInvoiceGetInvoiceExecutionsParameters>
    {
        public GetInvoiceExecutionsValidator(ApiControllerBase controller) : base(controller) { }

        public override void Validate(DTO.PassiveInvoiceGetInvoiceExecutionsParameters request)
        {
            if (request == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_GENERIC_INVALIDREQUEST);
            }

            if (request.PageSize <= 0)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_PAGESIZENOTVALID);
            }

            if (request.CurrentPage < 0)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_CURRENTPAGENOTVALID);
            }
        }
    }
}