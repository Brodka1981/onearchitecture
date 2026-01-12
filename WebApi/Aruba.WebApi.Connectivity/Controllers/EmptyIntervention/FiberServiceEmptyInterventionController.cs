using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.WebApi.Connectivity.Controllers.EmptyIntervention.Validators;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using System;
using System.Linq;
using System.Web.Http;

namespace Aruba.WebApi.Connectivity.Controllers.EmptyIntervention
{
    public class FiberServiceEmptyInterventionController : ApiControllerBase
    {
        [HttpGet]
        public ApiResponse<ReadModel.FiberServiceEmptyInterventionGetPinsResponse> GetPins([FromUri] DTO.FiberServiceEmptyInterventionGetPinsParameters parameters)
        {
            var response = new ApiResponse<ReadModel.FiberServiceEmptyInterventionGetPinsResponse>();

            try
            {
                var validator = new GetPinsValidator(this);
                validator.Validate(parameters);

                var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
                var pins = deliveryReadModelInterface.FiberServiceEmptyInterventionGetPins(
                    creationDateFrom: parameters.CreationDateFrom,
                    creationDateTo: parameters.CreationDateTo,
                    pin: parameters.Pin,
                    serviceId: parameters.ServiceId,
                    orderCodeOLO: parameters.OrderCodeOlo,
                    fiberServiceEmptyInterventionStatusId: parameters.Status,
                    orderCustomerType: parameters.OrderCustomerType
                );

                response.Body = new ReadModel.FiberServiceEmptyInterventionGetPinsResponse()
                {
                    CurrentPage = parameters.CurrentPage,
                    TotalRows = pins.Count,

                    Rows = pins.Select(x => new ReadModel.FiberServiceEmptyInterventionGetPinResponse
                    {
                        Id = x.FiberServiceEmptyInterventionId,
                        Pin = x.Pin,
                        ServiceId = x.ServiceId,
                        CreationDateUtc = x.CreationDateUtc,
                        OrderCodeOlo = x.OrderCodeOLO,
                        NotificationOperationId = x.FiberServiceOperationId,
                        NotificationEventType = x.FiberServiceEventTypeId,
                        NotificationReasonCode = x.RequestReasonCode,
                        NotificationReasonMessage = x.RequestReasonMessage,
                        Status = x.FiberServiceEmptyInterventionStatusId,
                        OperatorReason = x.OperatorReason,
                        OperatorName = x.CreatedBy,
                        OrderId = x.OrderId,
                        OrderCreationDateUtc = x.OrderCreationDateUtc
                    }).Skip(parameters.CurrentPage * parameters.PageSize).Take(parameters.PageSize).ToList()
                };

                response.Success = true;
            }
            catch (WorkflowOperationException wex)
            {
                response.SetMessageCode(wex.MessageCode);
                response.ExceptionMessage = wex.SystemException.ToStringEx();
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesConnectivity.ERR_CONNECTIVITY_EMPTYINTERVENTION_GETPINS);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        [HttpGet]
        public ApiResponse<ReadModel.FiberServiceEmptyInterventionExportPinsResponse> ExportPins([FromUri] DTO.FiberServiceEmptyInterventionGetPinsParameters parameters)
        {
            return ExecuteWorkflow<DTO.FiberServiceEmptyInterventionGetPinsParameters, ReadModel.FiberServiceEmptyInterventionExportPinsResponse>(parameters, new ExportPinsValidator(this));
        }

        [HttpPost]
        public ApiResponse<ReadModel.FiberServiceEmptyInterventionCreatePinResponse> CreatePin([FromBody] DTO.FiberServiceEmptyInterventionCreatePinRequest request)
        {
            return ExecuteWorkflow<DTO.FiberServiceEmptyInterventionCreatePinRequest, ReadModel.FiberServiceEmptyInterventionCreatePinResponse>(request, new CreatePinValidator(this));
        }

        [HttpPost]
        public ApiResponse<ReadModel.FiberServiceEmptyInterventionUpdatePinResponse> UpdatePin([FromBody] DTO.FiberServiceEmptyInterventionUpdatePinRequest request)
        {
            return ExecuteWorkflow<DTO.FiberServiceEmptyInterventionUpdatePinRequest, ReadModel.FiberServiceEmptyInterventionUpdatePinResponse>(request, new UpdatePinValidator(this));
        }
    }
}