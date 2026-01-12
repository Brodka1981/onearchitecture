using Aruba.WebApi.Connectivity.Controllers.AGCOM.Validators;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using System.Web.Http;
using ReadModel = Aruba.Business.ReadModel;
using DTO = Aruba.Business.DTO;
using Aruba.MessageBrokerSystem.Entities;
using System;
using Aruba.Interfaces.ReadModel;
using System.Linq;
using System.Collections.Generic;
using Aruba.Business.ReadModel.Enums;

namespace Aruba.WebApi.Connectivity.Controllers.AGCOM
{
    public class AGCOMController : ApiControllerBase
    {
        [HttpGet]
        public ApiResponse<ReadModel.FiberServiceComplianceNotificationsInfo> GetNotificationsInfoByYear()
        {
            var response = new ApiResponse<ReadModel.FiberServiceComplianceNotificationsInfo>();

            try
            {
                var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);

                var resultDb = deliveryReadModelInterface.GetFiberServiceComplianceCommunications();

                var result = new List<ReadModel.FiberServiceComplianceNotificationYearInfo>();
                foreach (var currentResult in resultDb)
                {
                    result.Add(new ReadModel.FiberServiceComplianceNotificationYearInfo
                    {
                        Id = currentResult.FiberServiceComplianceCommunicationId,
                        Year = currentResult.Year,
                        Status = currentResult.FiberServiceComplianceCommunicationStatusId,
                        SentAtUtc = currentResult.StartExecutionDateUtc,
                        CommunicationType = currentResult.CommunicationType
                    });
                }

                foreach (FiberServiceComplianceCommunicationTypes communicationType in Enum.GetValues(typeof(FiberServiceComplianceCommunicationTypes)))
                {
                    if (!resultDb.Exists(fscc => fscc.Year == DateTime.Now.Year && fscc.CommunicationType == communicationType))
                    {
                        result.Add(new ReadModel.FiberServiceComplianceNotificationYearInfo
                        {
                            Status = ReadModel.Enums.ServiceNotificationsStatuses.NotSent,
                            Year = DateTime.Now.Year,
                            CommunicationType = communicationType
                        });
                    }
                }

                response.Body = new ReadModel.FiberServiceComplianceNotificationsInfo();
                response.Body.NotificationsInfoByYear = result.OrderByDescending(x => x.Year).ThenByDescending(Y => Y.Status).ToList();
                response.Success = true;
            }
            catch (WorkflowOperationException wex)
            {
                response.SetMessageCode(wex.MessageCode);
                response.ExceptionMessage = wex.SystemException.ToStringEx();
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesConnectivity.ERR_CONNECTIVITY_AGCOM_GETNOTIFICATIONSINFOBYYEAR);
                response.ExceptionMessage = ex.ToString();
            }
            return response;
        }

        [HttpGet]
        public ApiResponse<ReadModel.FiberServiceComplianceExportCommunicationsResponse> ExportComplianceCommunications([FromUri] DTO.FiberServiceComplianceExportCommunicationsParameters filterParameters)
        {
            return ExecuteWorkflow<DTO.FiberServiceComplianceExportCommunicationsParameters, ReadModel.FiberServiceComplianceExportCommunicationsResponse>(filterParameters, new ExportComplianceCommunicationsValidator(this));
        }

        [HttpPost]
        public ApiResponse<ReadModel.FiberServiceComplianceSendNotificationsResponse> SendNotifications(DTO.FiberServiceComplianceSendNotificationsRequest request)
        {
            return ExecuteWorkflow<DTO.FiberServiceComplianceSendNotificationsRequest, ReadModel.FiberServiceComplianceSendNotificationsResponse>(request, new SendNotificationValidator(this));
        }

        [HttpPost]
        public ApiResponse<ReadModel.FiberServiceComplianceSendNotificationsErrorResponse> SendNotificationsProcessingError(DTO.FiberServiceComplianceSendNotificationsErrorRequest request)
        {
            return ExecuteWorkflow<DTO.FiberServiceComplianceSendNotificationsErrorRequest, ReadModel.FiberServiceComplianceSendNotificationsErrorResponse>(request, new SendNotificationsProcessingErrorValidator(this));
        }

        [HttpPost]
        public ApiResponse<ReadModel.FiberServiceComplianceSendNotificationsErrorResponse> SendNotificationsSendingError(DTO.FiberServiceComplianceSendNotificationsErrorRequest request)
        {
            return ExecuteWorkflow<DTO.FiberServiceComplianceSendNotificationsErrorRequest, ReadModel.FiberServiceComplianceSendNotificationsErrorResponse>(request, new SendNotificationsSendingErrorValidator(this));
        }
    }
}