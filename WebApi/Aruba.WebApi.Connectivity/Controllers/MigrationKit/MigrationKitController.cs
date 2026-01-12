using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.WebApi.Connectivity.Controllers.MigrationKit.Validators;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using System;
using System.Linq;
using System.Web.Http;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.WebApi.Connectivity.Controllers.MigrationKit
{
    public class MigrationKitController : ApiControllerBase
    {
        [HttpGet]
        public ApiResponse<ReadModel.MigrationKitGetFilterDataResponse> GetFilterData()
        {
            var response = new ApiResponse<ReadModel.MigrationKitGetFilterDataResponse>();

            try
            {
                var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
                response.Body = deliveryReadModelInterface.GetMigrationKitFilterData();
                response.Success = true;
            }
            catch (WorkflowOperationException wex)
            {
                response.SetMessageCode(wex.MessageCode);
                response.ExceptionMessage = wex.SystemException.ToStringEx();
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesConnectivity.ERR_CONNECTIVITY_MIGRATIONKIT_SERVICES_GETFILTERDATA);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        [HttpGet]
        public ApiResponse<ReadModel.MigrationKitGetEligibleFiberServicesResponse> GetEligibleFiberServices([FromUri] DTO.MigrationKitEligibleFiberServicesParameters filterParameters)
        {
            var response = new ApiResponse<ReadModel.MigrationKitGetEligibleFiberServicesResponse>();

            try
            {
                var validator = new ExportEligibleFiberServicesValidator(this);
                validator.Validate(filterParameters);

                if (filterParameters.PageSize <= 0)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_MIGRATIONKIT_PAGESIZENOTVALID);
                }
                if (filterParameters.CurrentPage < 0)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_MIGRATIONKIT_CURRENTPAGENOTVALID);
                }

                var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
                response.Body = deliveryReadModelInterface.GetMigrationKitEligibleFiberServicesPaginated(filterParameters.CurrentPage, filterParameters.PageSize, filterParameters.ProviderId,
                                                                                                filterParameters.ServiceId, filterParameters.ServiceStatus, filterParameters.RegionId,
                                                                                                filterParameters.ProvinceCode, filterParameters.PopFilterType.GetHashCode(), filterParameters.PopFilter,
                                                                                                filterParameters.Kit, filterParameters.Svlan, filterParameters.Cvlan);
                response.Success = true;
            }
            catch (WorkflowOperationException wex)
            {
                response.SetMessageCode(wex.MessageCode);
                response.ExceptionMessage = wex.SystemException.ToStringEx();
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesConnectivity.ERR_CONNECTIVITY_MIGRATIONKIT_SERVICES_GETELIGIBLEFIBERSERVICES);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        [HttpGet]
        public ApiResponse<ReadModel.MigrationKitExportCsvResponse> ExportEligibleFiberServices([FromUri] DTO.MigrationKitEligibleFiberServicesParameters filterParameters) => ExecuteWorkflow<DTO.MigrationKitEligibleFiberServicesParameters, ReadModel.MigrationKitExportCsvResponse>(filterParameters, new ExportEligibleFiberServicesValidator(this));

        [HttpGet]
        public ApiResponse<ReadModel.MigrationKitGetListsResponse> GetMigrationLists([FromUri] DTO.MigrationKitGetListsParameters filterParameters)
        {
            var response = new ApiResponse<ReadModel.MigrationKitGetListsResponse>();

            try
            {
                var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
                response.Body = deliveryReadModelInterface.GetMigrationKitListsPaginated(filterParameters.CurrentPage, filterParameters.PageSize, filterParameters.Name,
                                                                                        filterParameters.ProviderId, filterParameters.CreationDate, filterParameters.LineServiceID,
                                                                                        filterParameters.LineMigrationStatus, filterParameters.LineRegionId, filterParameters.LineProviceCode,
                                                                                        filterParameters.LinePop, filterParameters.LineSourceKit, filterParameters.LineSourceSvlan,
                                                                                        filterParameters.LineSourceCvlan, filterParameters.LineTargetKit, filterParameters.LineTargetSvlan, filterParameters.LineTargetCvlan);
                response.Success = true;
            }
            catch (WorkflowOperationException wex)
            {
                response.SetMessageCode(wex.MessageCode);
                response.ExceptionMessage = wex.SystemException.ToStringEx();
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesConnectivity.ERR_CONNECTIVITY_FIBERSERVICE_SERVICES_GETBILLINGDATAEXCEPTION);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        [HttpGet]
        public ApiResponse<ReadModel.MigrationKitGetListResponse> GetMigrationList(int listId)
        {
            var response = new ApiResponse<ReadModel.MigrationKitGetListResponse>();

            try
            {
                if (listId < 1)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_MIGRATIONKIT_LISTIDNOTSPECIFIED);
                }

                var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
                response.Body = deliveryReadModelInterface.GetMigrationKitList(listId);
                response.Success = true;
            }
            catch (WorkflowOperationException wex)
            {
                response.SetMessageCode(wex.MessageCode);
                response.ExceptionMessage = wex.SystemException.ToStringEx();
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesConnectivity.ERR_CONNECTIVITY_FIBERSERVICE_SERVICES_GETBILLINGDATAEXCEPTION);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        [HttpGet]
        public ApiResponse<ReadModel.MigrationKitGetLinesResponse> GetMigrationLines([FromUri] DTO.MigrationKitGetLinesParameters filterParameters)
        {
            var response = new ApiResponse<ReadModel.MigrationKitGetLinesResponse>();

            try
            {
                var validator = new GetMigrationLinesValidator(this);
                validator.Validate(filterParameters);

                var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
                response.Body = deliveryReadModelInterface.GetMigrationKitLinesPaginated(filterParameters.CurrentPage, filterParameters.PageSize, filterParameters.ListId,
                                                                                      filterParameters.ServiceId, (int?)filterParameters.ServiceStatus, filterParameters.MigrationStatus,
                                                                                      filterParameters.RegionId, filterParameters.ProviceCode, filterParameters.Pop,
                                                                                      filterParameters.SourceKit, filterParameters.SourceSvlan, filterParameters.SourceCvlan,
                                                                                      filterParameters.TargetKit, filterParameters.TargetSvlan, filterParameters.TargetCvlan);
                response.Success = true;
            }
            catch (WorkflowOperationException wex)
            {
                response.SetMessageCode(wex.MessageCode);
                response.ExceptionMessage = wex.SystemException.ToStringEx();
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesConnectivity.ERR_CONNECTIVITY_FIBERSERVICE_SERVICES_GETBILLINGDATAEXCEPTION);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        [HttpGet]
        public ApiResponse<ReadModel.MigrationKitGetFiberServiceMigrationsResponse> GetFiberServiceMigrations([FromUri] int serviceId)
        {
            var response = new ApiResponse<ReadModel.MigrationKitGetFiberServiceMigrationsResponse>();

            try
            {
                var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
                var migrations = deliveryReadModelInterface.GetMigrationKitLinesByServiceId(serviceId);

                response.Body = new ReadModel.MigrationKitGetFiberServiceMigrationsResponse
                {
                    Lines = migrations.Select(l => new ReadModel.MigrationKitGetFiberServiceMigrationLine
                    {
                        ListId = l.MigrationKitListId,
                        LineId = l.MigrationKitLineId,
                        ServiceId = l.FiberServiceId,
                        WorkOrderId = l.WorkOrderId,
                        WorkOrderStatusId = l.FiberServiceWorkOrderStatusId
                    }).ToList()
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
                response.SetMessageCode(MessageCodesConnectivity.ERR_CONNECTIVITY_FIBERSERVICE_SERVICES_GETBILLINGDATAEXCEPTION);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        [HttpPost]
        public ApiResponse<ReadModel.MigrationKitValidateImportCsvResponse> ValidateImportCsv([FromBody] DTO.MigrationKitValidateImportCsvRequest request) => ExecuteWorkflow<DTO.MigrationKitValidateImportCsvRequest, ReadModel.MigrationKitValidateImportCsvResponse>(request);

        [HttpPost]
        public ApiResponse<ReadModel.MigrationKitCreateListResponse> CreateMigrationList([FromBody] DTO.MigrationKitCreateListRequest request) => ExecuteWorkflow<DTO.MigrationKitCreateListRequest, ReadModel.MigrationKitCreateListResponse>(request, new CreateMigrationListValidator(this));

        [HttpPost]
        public ApiResponse<ReadModel.MigrationKitStartMigrationResponse> StartMigration([FromBody] DTO.MigrationKitStartMigrationRequest request) => ExecuteWorkflow<DTO.MigrationKitStartMigrationRequest, ReadModel.MigrationKitStartMigrationResponse>(request, new StartMigrationValidator(this));

        [HttpPost]
        public ApiResponse<ReadModel.MigrationKitDeleteListResponse> DeleteMigrationList([FromBody] DTO.MigrationKitDeleteListRequest request) => ExecuteWorkflow<DTO.MigrationKitDeleteListRequest, ReadModel.MigrationKitDeleteListResponse>(request, new DeleteMigrationListValidator(this));

        [HttpGet]
        public ApiResponse<ReadModel.MigrationKitExportCsvResponse> ExportMigrationListStatus(int listId)
        {
            var request = new DTO.OnlyMigrationKitListId()
            {
                ListId = listId
            };
            return ExecuteWorkflow<DTO.OnlyMigrationKitListId, ReadModel.MigrationKitExportCsvResponse>(request, new ExportMigrationListStatusValidator(this));
        }
    }
}