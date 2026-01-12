using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using DTO = Aruba.Business.DTO;

namespace Aruba.WebApi.Connectivity.Controllers.FiberService.Validators
{
    public class FiberServiceMiseVoucherInfoValidator : ApiControllerValidatorBase<DTO.SetFiberServiceMiseVoucherInfoRequest>
    {
        public FiberServiceMiseVoucherInfoValidator(ApiControllerBase controller) : base(controller) { }

        public override void Validate(DTO.SetFiberServiceMiseVoucherInfoRequest request)
        {
            request.Code = request.Code?.Trim();

            if (request == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_GENERIC_INVALIDREQUEST);
            }

            if (request.ServiceId < 1)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_GENERIC_SERVICENOTSPECIFIED);
            }

            if (request.RequestDate == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_SETMISEVOUCHER_REQUESTDATENOTSPECIFIED);
            }

            if (request.RequestDate.Date.Year < 1753)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_SETMISEVOUCHER_REQUESTDATENOTVALID);
            }

            if (request.RequestDate.Date.Year > 9999)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_SETMISEVOUCHER_REQUESTDATENOTVALID);
            }

            if (string.IsNullOrWhiteSpace(request.Code))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_SETMISEVOUCHER_BULCODENOTSPECIFIED);
            }

            if (request.Code.Length != 12)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_SETMISEVOUCHER_BULCODEINVALID);
            }

            if (request.Code.Substring(0, 3) != "BUL")
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_SETMISEVOUCHER_BULCODEINVALID);
            }

            int bulCodeNumbers;
            if (!int.TryParse(request.Code.Substring(3, 9), out bulCodeNumbers))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_SETMISEVOUCHER_BULCODEINVALID);
            }
            if (string.IsNullOrWhiteSpace(request.Note))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_SETMISEVOUCHER_NOTENOTSPECIFIED);
            }
        }
    }
}
