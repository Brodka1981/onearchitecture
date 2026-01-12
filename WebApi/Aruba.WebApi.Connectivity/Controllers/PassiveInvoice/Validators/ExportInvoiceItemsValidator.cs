using Aruba.Business.DTO.Enums;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using System;
using System.Linq;
using DTO = Aruba.Business.DTO.CONNECTIVITY.PassiveInvoice;

namespace Aruba.WebApi.Connectivity.Controllers.PassiveInvoice.Validators
{
    public class ExportInvoiceItemsValidator : ApiControllerValidatorBase<DTO.ExportInvoiceItemsParameters>
    {
        public ExportInvoiceItemsValidator(ApiControllerBase controller) : base(controller) { }

        public override void Validate(DTO.ExportInvoiceItemsParameters request)
        {
            if (request == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_GENERIC_INVALIDREQUEST);
            }
        }
    }
}