using Aruba.MessageBrokerSystem.Entities;
using Aruba.WebApi.Connectivity.Controllers.OpenFiber.Helpers;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using System.Configuration;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.WebApi.Connectivity.Controllers.OpenFiber
{
    public class OpenFiberDeliveryNoticeController : ApiControllerBase
    {
        private readonly NoticeProcessingHelper processingHelper = new NoticeProcessingHelper();

        public ApiResponse<ReadModel.OFNoticeProcessingResult> PostCompletionOrder(DTO.OFDeliveryCompletionOrderNotice notice)
            => processingHelper.ProcessNotice(this, notice?.NotificationId, notice, new PostDeliveryCompletionOrderValidator(this), new OpenFiberNoticeValidationResultFormatter());

        public ApiResponse<ReadModel.OFNoticeProcessingResult> PostReschedule(DTO.OFDeliveryRescheduleNotice notice)
            => processingHelper.ProcessNotice(this, notice?.NotificationId, notice, new PostDeliveryRescheduleValidator(this), new OpenFiberNoticeValidationResultFormatter());

        public ApiResponse<ReadModel.OFNoticeProcessingResult> PostStatusUpdate(DTO.OFDeliveryStatusUpdateNotice notice)
            => processingHelper.ProcessNotice(this, notice?.NotificationId, notice, new PostDeliveryStatusUpdateValidator(this), new OpenFiberNoticeValidationResultFormatter());

        public ApiResponse<bool> HealthCheck()
        {
            ApiRequest<string> apiRequest = Helper.GetApiRequest(string.Empty);

            MessageBrokerRequest messageBrokerRequest = Helper.CreateMessageBrokerRequest(apiRequest);
            messageBrokerRequest.WorkflowClassAssembly = "Aruba.Workflow.ArubaWF";
            messageBrokerRequest.WorkflowClassName = "Aruba.Workflow.ArubaWF.WFMonitor.WFPing";
            messageBrokerRequest.QueueConfigName = ConfigurationManager.AppSettings.Get("Fiber.Provisioning.NoticeProcessing.HealthCheckQueueConfigName") ?? "ConnectivityFast";

            MessageBrokerResponse response = Helper.CallWorkflow(messageBrokerRequest);
            return ApiControllerHelper.GetApiresponseFromMessageBrokerResponse<bool>(response);
        }
    }
}