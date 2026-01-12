using Aruba.Business.DTO;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using System.Collections.Generic;

namespace Aruba.WebApi.Cloud.Controllers.Migration
{
    internal class CloudMigrationValidator : ApiControllerValidatorBase
    {
        private const string ServiceType_OpenStackPro = "CloudServer.OpenStackPro";
        private const string ServiceType_Backup = "CloudBackup";

        public CloudMigrationValidator(ApiControllerBase controller) : base(controller)
        {
        }

        internal void Validate(ChangeCloudOwnershipRequest request)
        {
            if (request == null)
            {
                throw new WorkflowOperationException(MessageCodesCloud.ERR_SD_MIGRATION_VALIDATION.AddPar("body cannot be null"));
            }
            if (request.IDLogin <= 0)
            {
                throw new WorkflowOperationException(MessageCodesCloud.ERR_SD_MIGRATION_VALIDATION.AddPar($"{nameof(request.IDLogin)} cannot be <= 0"));
            }
            if (request.NewIDLogin <= 0)
            {
                throw new WorkflowOperationException(MessageCodesCloud.ERR_SD_MIGRATION_VALIDATION.AddPar($"{nameof(request.NewIDLogin)} cannot be <= 0"));
            }
        }

        internal void Validate(AddCloudServicesRequest request)
        {
            if (request == null)
            {
                throw new WorkflowOperationException(MessageCodesCloud.ERR_SD_MIGRATION_VALIDATION.AddPar("body cannot be null"));
            }
            if (string.IsNullOrWhiteSpace(request.UserName))
            {
                throw new WorkflowOperationException(MessageCodesCloud.ERR_SD_MIGRATION_VALIDATION.AddPar($"{nameof(request.UserName)} cannot be empty"));
            }
            if (request.CloudServices == null)
            {
                throw new WorkflowOperationException(MessageCodesCloud.ERR_SD_MIGRATION_VALIDATION.AddPar($"{nameof(request.CloudServices)} cannot be null"));
            }

            ValidateCloudServices(request.CloudServices);
        }

        internal void Validate(AddCloudUserRequest request)
        {
            if (request == null)
            {
                throw new WorkflowOperationException(MessageCodesCloud.ERR_SD_MIGRATION_VALIDATION.AddPar("body cannot be null"));
            }
            if (request.IDLogin <= 0)
            {
                throw new WorkflowOperationException(MessageCodesCloud.ERR_SD_MIGRATION_VALIDATION.AddPar($"{nameof(request.IDLogin)} cannot be <= 0"));
            }
            if (request.CloudServices == null)
            {
                throw new WorkflowOperationException(MessageCodesCloud.ERR_SD_MIGRATION_VALIDATION.AddPar($"{nameof(request.CloudServices)} cannot be null"));
            }

            ValidateCloudServices(request.CloudServices);
        }

        private void ValidateCloudServices(ICollection<CloudService> services)
        {
            foreach (var s in services)
            {
                if (s.ServiceType != ServiceType_OpenStackPro && s.ServiceType != ServiceType_Backup)
                {
                    throw new WorkflowOperationException(MessageCodesCloud.ERR_SD_MIGRATION_VALIDATION.AddPar($"Invalid {nameof(s.ServiceType)}"));
                }
                if (string.IsNullOrWhiteSpace(s.ServiceID))
                {
                    throw new WorkflowOperationException(MessageCodesCloud.ERR_SD_MIGRATION_VALIDATION.AddPar($"Invalid {nameof(s.ServiceID)}"));
                }
                if (s.DataCenterID <= 0)
                {
                    throw new WorkflowOperationException(MessageCodesCloud.ERR_SD_MIGRATION_VALIDATION.AddPar($"Invalid  {nameof(s.DataCenterID)}"));
                }
            }
        }
    }
}