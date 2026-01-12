using Aruba.Interfaces.Connectivity;
using Aruba.Interfaces.Connectivity.Olo2olo;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.WebApi.Connectivity.Controllers.FiberMigration.Validators;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using System;
using System.Web.Http;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.WebApi.Connectivity.Controllers.FiberMigration
{
    public class FiberMigrationController : ApiControllerBase
    {
        public ApiResponse<ReadModel.FiberServiceMigrationResult> GetMigrations([FromUri] DTO.FiberServiceMigrationFilterParameters filterParameters)
        {
            var response = new ApiResponse<ReadModel.FiberServiceMigrationResult>();

            try
            {
                var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);

                response.Body = deliveryReadModelInterface.GetFiberServiceMigrations(
                    migrationType: filterParameters.MigrationType,
                    orderId: filterParameters.OrderId,
                    resourceId: filterParameters.ResourceId,
                    status: filterParameters.Status,
                    requestOrderCode: filterParameters.RequestOrderCode,
                    serviceId: null,
                    workOrderId: null,
                    requestedOnUtcFrom: filterParameters.RequestedOnUtcFrom,
                    requestedOnUtcTo: filterParameters.RequestedOnUtcTo,
                    connectivityServiceStatus: filterParameters.ConnectivityServiceStatus,
                    internalServiceStatus: filterParameters.InternalServiceStatus,
                    excludeCompleted: filterParameters.ExcludeCompleted ?? false,
                    orderCustomerType: filterParameters.OrderCustomerType,
                    sortBy: filterParameters.SortBy,
                    sortMode: filterParameters.SortMode,
                    currentPage: filterParameters.CurrentPage,
                    pageSize: filterParameters.PageSize
                );

                response.Success = true;
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesConnectivity.ERR_CONNECTIVITY_FIBERMIGRATION_GETMIGRATIONSEXCEPTION);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        public ApiResponse<ReadModel.FiberServiceMigrationCodeInfoResult> GetMigrationCodeInfo(string migrationCode)
        {
            var response = new ApiResponse<ReadModel.FiberServiceMigrationCodeInfoResult>();

            try
            {
                var infoUtility = new FiberMigrationCodeInfoUtility();

                response.Body = infoUtility.GetCodeInfo(migrationCode);
                response.Success = true;
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesConnectivity.ERR_CONNECTIVITY_FIBERMIGRATION_GETMIGRATIONINFOEXCEPTION);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        public ApiResponse<ReadModel.FiberServiceIncomingMigrationOlo2OloInfo> GetIncomingMigrationOlo2OloInfo(string olo2oloOrderCode)
        {
            var response = new ApiResponse<ReadModel.FiberServiceIncomingMigrationOlo2OloInfo>();

            try
            {
                var olo2oloApiClient = new ApiClient();
                ApiResult<string> migrationDetails = olo2oloApiClient.GetMigrationsSent(olo2oloOrderCode);

                response.Body = new ReadModel.FiberServiceIncomingMigrationOlo2OloInfo
                {
                    Data = migrationDetails.IsSuccess ? migrationDetails.ResultData : migrationDetails.ResponseContent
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
                response.SetMessageCode(MessageCodesConnectivity.ERR_CONNECTIVITY_FIBERMIGRATION_GETINCOMINGMIGRATIONOLO2OLOINFOEXCEPTION);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        public ApiResponse<ReadModel.FiberServiceOutgoingMigrationOlo2OloInfo> GetOutgoingMigrationOlo2OloInfo(string olo2oloOrderCode)
        {
            var response = new ApiResponse<ReadModel.FiberServiceOutgoingMigrationOlo2OloInfo>();

            try
            {
                var olo2oloApiClient = new ApiClient();
                ApiResult<string> migrationDetails = olo2oloApiClient.GetMigrationsReceived(olo2oloOrderCode);

                response.Body = new ReadModel.FiberServiceOutgoingMigrationOlo2OloInfo
                {
                    Data = migrationDetails.IsSuccess ? migrationDetails.ResultData : migrationDetails.ResponseContent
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
                response.SetMessageCode(MessageCodesConnectivity.ERR_CONNECTIVITY_FIBERMIGRATION_GETOUTGOINGMIGRATIONOLO2OLOINFOEXCEPTION);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        [HttpPost]
        public ApiResponse<ReadModel.FiberProvisioningOperationResult> StartIncomingMigration([FromBody] DTO.StartIncomingFiberMigrationRequest request)
        {
            return ExecuteWorkflow<DTO.StartIncomingFiberMigrationRequest, ReadModel.FiberProvisioningOperationResult>(request, new StartIncomingMigrationValidator(this));
        }

        [HttpPost]
        public ApiResponse<ReadModel.FiberProvisioningOperationResult> ResolveOutgoingMigrationSessionCodeCheck([FromBody] DTO.ResolveOutgoingFiberMigrationSessionCodeCheckRequest request)
        {
            return ExecuteWorkflow<DTO.ResolveOutgoingFiberMigrationSessionCodeCheckRequest, ReadModel.FiberProvisioningOperationResult>(request, new ResolveOutgoingMigrationSessionCodeCheckValidator(this));
        }

        [HttpPost]
        public ApiResponse<ReadModel.FiberProvisioningOperationResult> ResolveOutgoingMigrationManagementCheck([FromBody] DTO.ResolveOutgoingFiberMigrationManagementCheckRequest request)
        {
            return ExecuteWorkflow<DTO.ResolveOutgoingFiberMigrationManagementCheckRequest, ReadModel.FiberProvisioningOperationResult>(request, new ResolveOutgoingMigrationManagementCheckValidator(this));
        }

        [HttpPost]
        public ApiResponse<ReadModel.FiberProvisioningOperationResult> CancelIncomingMigration([FromBody] DTO.CancelIncomingFiberMigrationRequest request)
        {
            return ExecuteWorkflow<DTO.CancelIncomingFiberMigrationRequest, ReadModel.FiberProvisioningOperationResult>(request, new CancelIncomingMigrationValidator(this));
        }
    }
}