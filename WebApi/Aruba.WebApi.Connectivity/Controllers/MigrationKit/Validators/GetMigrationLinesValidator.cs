using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using System.Linq;
using DTO = Aruba.Business.DTO;

namespace Aruba.WebApi.Connectivity.Controllers.MigrationKit.Validators
{
    public class GetMigrationLinesValidator : ApiControllerValidatorBase<DTO.MigrationKitGetLinesParameters>
    {
        public GetMigrationLinesValidator(ApiControllerBase controller) : base(controller) { }

        public override void Validate(DTO.MigrationKitGetLinesParameters request)
        {
            if (request == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_GENERIC_INVALIDREQUEST);
            }

            if (request.PageSize <= 0)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_MIGRATIONKIT_PAGESIZENOTVALID);
            }

            if (request.CurrentPage < 0)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_MIGRATIONKIT_CURRENTPAGENOTVALID);
            }

            var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(Controller.UserContext);

            if (request.ListId < 1)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_MIGRATIONKIT_LISTIDNOTSPECIFIED);
            }

            var migrationList = deliveryReadModelInterface.GetMigrationKitListByListId(request.ListId);
            if (migrationList == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_MIGRATIONKIT_LISTIDNOTEXIST);
            }

            if (request.ServiceId.HasValue)
            {
                if (request.ServiceId < 1)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBEROPERATION_SERVICENOTSPECIFIED);
                }
                var fiberService = deliveryReadModelInterface.GetFiberService(request.ServiceId.Value);
                if (fiberService == null)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBEROPERATION_SERVICENOTEXIST);
                }
            }

            var filterData = deliveryReadModelInterface.GetMigrationKitFilterData();
            if (request.RegionId.HasValue && !filterData.Regions.Select(r => r.Id).Contains(request.RegionId.Value))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_MIGRATIONKIT_REGIONIDNOTINFILTERDATA);
            }

            if (!string.IsNullOrEmpty(request.ProviceCode) && request.RegionId > 0)
            {
                var region = filterData.Regions.First(r => r.Id == request.RegionId);
                if (region != null && !region.Provinces.Select(p => p.Code).Contains(request.ProviceCode))
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_MIGRATIONKIT_PROVINCECODENOTINFILTERDATA);
                }
            }
        }
    }
}