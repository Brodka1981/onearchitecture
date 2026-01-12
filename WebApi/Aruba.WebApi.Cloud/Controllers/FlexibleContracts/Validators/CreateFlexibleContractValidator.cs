using Aruba.Business.DTO.Enums;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using System.Linq;
using DTO = Aruba.Business.DTO;

namespace Aruba.WebApi.Cloud.Controllers.FlexibleContracts.Validators
{
    public class CreateFlexibleContractValidator : ApiControllerValidatorBase<DTO.CreateFlexibleContractRequest>
    {
        static readonly ArubaPaymentTypes[] ValidPaymentTypes =
            new ArubaPaymentTypes[] {
                ArubaPaymentTypes.PagamentoPosticipato30ggFineMese,
                ArubaPaymentTypes.PagamentoPosticipato60ggFineMese,
                ArubaPaymentTypes.PagamentoPosticipato90ggFineMese,
                ArubaPaymentTypes.PagamentoPosticipato120ggFineMese,
                ArubaPaymentTypes.PagamentoPosticipato180ggFineMese,
                ArubaPaymentTypes.Omaggio
            };

        public CreateFlexibleContractValidator(ApiControllerBase controller) : base(controller)
        { }

        public override void Validate(DTO.CreateFlexibleContractRequest body)
        {
            if (body == null)
                throw new WorkflowOperationException(MessageCodesCloud.VLD_FLEXIBLECONTRACT_BODY_NULL);

            if (string.IsNullOrWhiteSpace(body.Login))
                throw new WorkflowOperationException(MessageCodesCloud.VLD_FLEXIBLECONTRACT_LOGIN_NULL);

            if (!ValidPaymentTypes.Contains((ArubaPaymentTypes)body.PaymentTypeID))
                throw new WorkflowOperationException(MessageCodesCloud.VLD_FLEXIBLECONTRACT_INVALID_PAYMENT_TYPE);


        }
    }
}