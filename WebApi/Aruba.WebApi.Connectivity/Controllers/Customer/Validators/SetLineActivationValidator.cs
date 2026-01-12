using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.WebApi.Connectivity.Controllers.Customer.Validators
{
    public class SetLineActivationValidator : ApiControllerValidatorBase<DTO.ChangeFiberActivationAppointmentDateRequest>
    {
        public SetLineActivationValidator(ApiControllerBase controller) : base(controller) { }

        public override void Validate(DTO.ChangeFiberActivationAppointmentDateRequest request)
        {
            var connectivityReadModelInterface = new CONNECTIVITY_ReadModelInterface(Controller.UserContext);
            ReadModel.CustomerConnectivityServiceDetails fiberService = connectivityReadModelInterface.GetFiberService(Controller.UserContext.UserName, request.ServiceId, Controller.Helper.GetApiRequest().ClientIP);

            if (fiberService == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBEROPERATION_SERVICENOTEXIST);
            }
        }
    }
}