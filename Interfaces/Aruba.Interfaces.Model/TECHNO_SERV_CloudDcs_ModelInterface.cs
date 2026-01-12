using Aruba.Business.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Interfaces.Model
{
    public partial class TECHNO_SERV_ModelInterface
    {
        public CloudDcsMigrationStatus GetOrCreateSDCloudMigration(int loginID)
        {
            CloudDcsMigrationStatus result = null;
            var dbResult = dal.ArubaTechnorailContext.USP_CloudDcs_GetOrCreateSDCloudMigration(loginID).FirstOrDefault();

            if (dbResult != null)
            {
                result = new CloudDcsMigrationStatus()
                {
                    IdLogin = dbResult.IDLogin,
                    UserType = (DTO.Enums.CloudDcsMigrationUserType?)dbResult.UserType,
                    CompanyId = dbResult.CompanyID,
                    NewIdLogin = dbResult.NewIDLogin,
                    ChangedCloudOwnership = dbResult.ChangedCloudOwnership,
                    CloudUsername = dbResult.CloudUsername,
                    AddedCloudResources = dbResult.AddedCloudResources,
                    DeactivatedSDServices = dbResult.DeactivatedSDServices,
                    UpdatedPayments = dbResult.UpdatedPayments,
                    DisabledAutorenew = dbResult.DisabledAutoRenew,
                    MigratedLogin = dbResult.MigratedLogin,
                    
                    LastError = null, //I don't need this value
                    CreatedOn = dbResult.CreatedOn,
                    UpdatedOn = dbResult.UpdatedOn
                };
            }

            return result;
        }

        public bool UpdateSDCloudMigrationStatus(CloudDcsMigrationStatus migrationStatus)
        {
            bool result = false;

            var dbResult = dal.ArubaTechnorailContext.USP_CloudDCS_UpdateSDCloudMigration(
                    migrationStatus.IdLogin,
                    migrationStatus.CompanyId,
                    (int?)migrationStatus.UserType,
                    migrationStatus.NewIdLogin,
                    migrationStatus.ChangedCloudOwnership,
                    migrationStatus.CloudUsername,
                    migrationStatus.AddedCloudResources,
                    migrationStatus.DeactivatedSDServices,
                    migrationStatus.UpdatedPayments,
                    migrationStatus.DisabledAutorenew,
                    migrationStatus.MigratedLogin,
                    migrationStatus.LastError
                );

            result = true;
            return result;
        }

        public bool DisableMigratedServices(int loginID, DTO.Enums.MyDatacenterModuleType serviceType)
        {
            bool result = false;
            dal.ArubaTechnorailContext.USP_MyDatacenter_DisableServicesAfterCloudMigration(loginID, (int)serviceType);
            result = true;
            return result;
        }

        public void UpdateAutoRechargeDevice(int idCloudComputing, int newDeviceId)
        {
            dal.ArubaTechnorailContext.USP_CloudDcs_UpdateAutoRechargeDevice(idCloudComputing, newDeviceId);

            return;
        }


    }
}
