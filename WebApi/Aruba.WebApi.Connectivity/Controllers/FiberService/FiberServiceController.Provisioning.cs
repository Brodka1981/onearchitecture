using Aruba.WebApi.Connectivity.Controllers.FiberService.Validators;
using Aruba.Workflow.WebApi.Entities;
using System.Web.Http;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.WebApi.Connectivity.Controllers.FiberService
{
    public partial class FiberServiceController
    {
        [HttpPost]
        public ApiResponse<ReadModel.FiberProvisioningOperationResult> StartNewActivation([FromBody] DTO.StartFiberActivationRequest request)
        {
            return ExecuteWorkflow<DTO.StartFiberActivationRequest, ReadModel.FiberProvisioningOperationResult>(request, new StartNewActivationValidator(this));
        }

        [HttpPost]
        public ApiResponse<ReadModel.FiberProvisioningOperationResult> ResumeActivation([FromBody] DTO.ResumeFiberActivationRequest request)
        {
            return ExecuteWorkflow<DTO.ResumeFiberActivationRequest, ReadModel.FiberProvisioningOperationResult>(request, new ResumeActivationValidator(this));
        }

        [HttpPost]
        public ApiResponse<ReadModel.FiberProvisioningOperationResult> CancelActivation([FromBody] DTO.CancelFiberActivationRequest request)
        {
            return ExecuteWorkflow<DTO.CancelFiberActivationRequest, ReadModel.FiberProvisioningOperationResult>(request, new CancelActivationValidator(this));
        }

        [HttpPost]
        public ApiResponse<ReadModel.FiberProvisioningOperationResult> ChangeActivationAppointmentDate([FromBody] DTO.ChangeFiberActivationAppointmentDateRequest request)
        {
            return ExecuteWorkflow<DTO.ChangeFiberActivationAppointmentDateRequest, ReadModel.FiberProvisioningOperationResult>(request, new ChangeActivationAppointmentDateValidator(this));
        }

        [HttpPost]
        public ApiResponse<ReadModel.FiberProvisioningOperationResult> StartModification([FromBody] DTO.StartFiberModificationRequest request)
        {
            return ExecuteWorkflow<DTO.StartFiberModificationRequest, ReadModel.FiberProvisioningOperationResult>(request, new StartModificationValidator(this));
        }

        [HttpPost]
        public ApiResponse<ReadModel.FiberProvisioningOperationResult> StartDeactivation([FromBody] DTO.StartFiberDeactivationRequest request)
        {
            return ExecuteWorkflow<DTO.StartFiberDeactivationRequest, ReadModel.FiberProvisioningOperationResult>(request, new StartDeactivationValidator(this));
        }

        [HttpPost]
        public ApiResponse<ReadModel.FiberProvisioningOperationResult> StartSuspension([FromBody] DTO.SuspendFiberServiceRequest request)
        {
            return ExecuteWorkflow<DTO.SuspendFiberServiceRequest, ReadModel.FiberProvisioningOperationResult>(request, new StartSuspensionValidator(this));
        }

        [HttpPost]
        public ApiResponse<ReadModel.FiberProvisioningOperationResult> ResumeSuspension([FromBody] DTO.ResumeFiberServiceRequest request)
        {
            return ExecuteWorkflow<DTO.ResumeFiberServiceRequest, ReadModel.FiberProvisioningOperationResult>(request, new ResumeSuspensionValidator(this));
        }

        [HttpPost]
        public ApiResponse<ReadModel.FiberSendActivationEmailResult> SendActivationEmail([FromBody] DTO.SendFiberActivationEmailRequest request)
        {
            return ExecuteWorkflow<DTO.SendFiberActivationEmailRequest, ReadModel.FiberSendActivationEmailResult>(request, new SendActivationEmailValidator(this));
        }

        [HttpPost]
        public ApiResponse<ReadModel.SetFiberAutoDisablingRequestResult> SetAutoDisabling([FromBody] DTO.SetFiberAutoDisablingRequest request)
        {
            return ExecuteWorkflow<DTO.SetFiberAutoDisablingRequest, ReadModel.SetFiberAutoDisablingRequestResult>(request, new SetAutoDisablingValidator(this));
        }

        [HttpPost]
        public ApiResponse<ReadModel.SetFiberDeactivationReasonRequestResult> SetDeactivationReason([FromBody] DTO.SetFiberDeactivationReasonRequest request)
        {
            return ExecuteWorkflow<DTO.SetFiberDeactivationReasonRequest, ReadModel.SetFiberDeactivationReasonRequestResult>(request, new SetDeactivationReasonValidator(this));
        }
    }
}