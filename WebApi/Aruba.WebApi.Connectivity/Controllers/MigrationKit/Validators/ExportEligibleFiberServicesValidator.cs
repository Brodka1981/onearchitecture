using Aruba.Interfaces.Common;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using System.Linq;

namespace Aruba.WebApi.Connectivity.Controllers.MigrationKit.Validators
{
    public class ExportEligibleFiberServicesValidator : ApiControllerValidatorBase<DTO.MigrationKitEligibleFiberServicesParameters>
    {
        public ExportEligibleFiberServicesValidator(ApiControllerBase controller) : base(controller) { }


        public override void Validate(DTO.MigrationKitEligibleFiberServicesParameters request)
        {
            if (request == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_GENERIC_INVALIDREQUEST);
            }

            if (request.ProviderId <= 0)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_MIGRATIONKIT_PROVIDERIDNOTSPECIFIED);
            }

            var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(Controller.UserContext);
            var filterData = deliveryReadModelInterface.GetMigrationKitFilterData();
            if (!filterData.Providers.Select(p => p.Id).Contains(request.ProviderId))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_MIGRATIONKIT_PROVIDERIDNOTINFILTERDATA);
            }

            if (request.ServiceStatus.HasValue && !filterData.ServiceStatuses.Select(s => s.Id).Contains(request.ServiceStatus.Value))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_MIGRATIONKIT_SERVICESTATUSNOTINFILTERDATA);
            }

            if (request.RegionId.HasValue && !filterData.Regions.Select(r => r.Id).Contains(request.RegionId.Value))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_MIGRATIONKIT_REGIONIDNOTINFILTERDATA);
            }

            if (!string.IsNullOrEmpty(request.ProvinceCode) && request.RegionId.HasValue)
            {
                var region = filterData.Regions.First(r => r.Id == request.RegionId.Value);
                if (region != null && !region.Provinces.Select(p => p.Code).Contains(request.ProvinceCode))
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_MIGRATIONKIT_PROVINCECODENOTINFILTERDATA);
                }
            }

            if(request.PopFilterType != ReadModel.Enums.MigrationKitPopFilterTypes.Contains && request.PopFilterType != ReadModel.Enums.MigrationKitPopFilterTypes.StartsWith)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_MIGRATIONKIT_POPFILTERTYPENOTVALID);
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
        }
    }
}