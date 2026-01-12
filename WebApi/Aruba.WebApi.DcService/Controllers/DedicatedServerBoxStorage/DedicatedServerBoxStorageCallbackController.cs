using Aruba.Business.DTO;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using System.Web.Http;

namespace Aruba.WebApi.DcService.Controllers.DedicatedServerBoxStorage
{
    public class DedicatedServerBoxStorageClassidraCallbacksController : ApiControllerBase
    {
        [HttpPost]
        public ApiResponse<bool> FirstOrderFulfillment([FromBody] BoxStorageCBCallbackFirstOrderFulfillment reqDto) 
        {
            return ExecuteCallbackEnqueuerWorkflow(Business.DTO.Enums.DedicatedServerBoxStorageProvisioningType.FirstOrderFulfillment, reqDto);
        }

        [HttpPost]
        public ApiResponse<bool> RenewOrderFulfillment([FromBody] BoxStorageClassidraCBRenewOrderFulfillment reqDto)
        {
            return ExecuteCallbackEnqueuerWorkflow(Business.DTO.Enums.DedicatedServerBoxStorageProvisioningType.RenewOrderFulfillment, reqDto);
        }

        [HttpPost]
        public ApiResponse<bool> UpgradeOrderFulfillment([FromBody] BoxStorageClassidraCBUpgradeOrderFulfillment reqDto)
        {
            return ExecuteCallbackEnqueuerWorkflow(Business.DTO.Enums.DedicatedServerBoxStorageProvisioningType.UpgradeOrderFulfillment, reqDto);
        }

        [HttpPost]
        public ApiResponse<bool> RenewUpgradeOrderFulfillment([FromBody] BoxStorageClassidraCBRenewUpgradeOrderFulfillment reqDto)
        {
            return ExecuteCallbackEnqueuerWorkflow(Business.DTO.Enums.DedicatedServerBoxStorageProvisioningType.RenewUpgradeOrderFulfillment, reqDto);
        }

        [HttpPost]
        public ApiResponse<bool> ExpiredServiceSuspended([FromBody] BoxStorageClassidraCBExpiredServiceSuspended reqDto)
        {
            return ExecuteCallbackEnqueuerWorkflow(Business.DTO.Enums.DedicatedServerBoxStorageProvisioningType.ExpiredServiceSuspended, reqDto);
        }

        [HttpPost]
        public ApiResponse<bool> ExpiredServiceDeleted([FromBody] BoxStorageClassidraCBExpiredServiceDeleted reqDto)
        {
            return ExecuteCallbackEnqueuerWorkflow(Business.DTO.Enums.DedicatedServerBoxStorageProvisioningType.ExpiredServiceDeleted, reqDto);
        }


        [HttpPost]
        public ApiResponse<bool> StartExpiredServiceDeletion(MyDatacenterBoxStorageStartExpiredServiceDeletionParameter request)
        {
            return ExecuteWorkflowEx<MyDatacenterBoxStorageStartExpiredServiceDeletionParameter, bool>(request, "Aruba.Workflow.ArubaWF.DcServices", "Aruba.Workflow.ArubaWF.DcServices.MyDatacenter.WFMyDatacenterBoxStorageStartExpiredServiceDeletion", false);
        }


        private ApiResponse<bool> ExecuteCallbackEnqueuerWorkflow(Business.DTO.Enums.DedicatedServerBoxStorageProvisioningType provisioningType, BoxStorageClassidraCBBase reqDto)
        {
            var wfParam = new MyDatacenterBoxStorageProvisioningCallbackEnqueuerParameter {
                CallbackRequestDto = reqDto,
                ProvisioningType = provisioningType
            };
            return ExecuteWorkflowEx<MyDatacenterBoxStorageProvisioningCallbackEnqueuerParameter, bool>(wfParam, "Aruba.Workflow.ArubaWF.DcServices", "Aruba.Workflow.ArubaWF.DcServices.MyDatacenter.WFMyDatacenterBoxStorageProvisioningCallbackEnqueuer", false);
        }

    }
}