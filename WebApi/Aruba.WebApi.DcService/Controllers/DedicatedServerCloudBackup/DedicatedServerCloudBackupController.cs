using Aruba.Interfaces.ReadModel;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using System;
using System.Collections.Generic;
using System.Web.Http;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.WebApi.DcService.Controllers
{
    public class DedicatedServerCloudBackupController : ApiControllerBase
    {
        [HttpGet]
        public ApiResponse<ReadModel.DedicatedServerCloudBackupDetailsInfo> GetCloudBackupDetail(int idCloudBackup)
        {
            var response = new ApiResponse<ReadModel.DedicatedServerCloudBackupDetailsInfo>
            {
                Success = false
            };

            var apiRequest = Helper.GetApiRequest();

            if (apiRequest == null)
                return response;

            try
            {
                var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);

                ReadModel.CheckMyDatacenterOwnerResult checkOwner = readModel.CheckMyDatacenterServicesOwner(idCloudBackup, ReadModel.Enums.MyDatacenterModuleType.CloudBackup, UserContext.IDLoginTechnorail.Value);

                if (!checkOwner.Success)
                {
                    return new ApiResponse<ReadModel.DedicatedServerCloudBackupDetailsInfo>(MessageCodesMyDatacenter.ERR_MYDC_SERVICE_INACTIVE.AddPar(checkOwner.ErrorModule.ModuleId, checkOwner.ErrorModule.ModuleType));
                }

                var cloudBackupDetails = readModel.GetDedicatedServerCloudBackupDetails(idCloudBackup);
                cloudBackupDetails.MonthlyUnitPrice = readModel.CalculateServicePrice(idCloudBackup, ReadModel.Enums.MyDatacenterModuleType.CloudBackup, 1);

                if (cloudBackupDetails == null)
                {
                    return new ApiResponse<ReadModel.DedicatedServerCloudBackupDetailsInfo>(MessageCodesMyDatacenter.ERR_MYDC_SERVICE_INACTIVE.AddPar(cloudBackupDetails, ReadModel.Enums.MyDatacenterModuleType.CloudBackup));
                }

                response.Body = cloudBackupDetails;
                response.Success = true;
            }
            catch (Exception ex)
            {
                return new ApiResponse<ReadModel.DedicatedServerCloudBackupDetailsInfo>(MessageCodesDedicatedServer.ERR_DEDICATEDSERVER_GETSERVERDETAIL_FAILED)
                {
                    ExceptionMessage = ex.ToString()
                };
            }

            return response;
        }

        [HttpGet]
        public ApiResponse<ReadModel.BackupAccount> GetCloudBackupAccountById(int serviceID)
        {
            var response = new ApiResponse<ReadModel.BackupAccount>
            {
                Success = false
            };

            var apiRequest = Helper.GetApiRequest();

            if (apiRequest == null)
                return response;

            try
            {
                var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);

                ReadModel.CheckMyDatacenterOwnerResult checkOwner = readModel.CheckMyDatacenterServicesOwner(serviceID, ReadModel.Enums.MyDatacenterModuleType.CloudBackup, UserContext.IDLoginTechnorail.Value);

                if (!checkOwner.Success)
                {
                    return new ApiResponse<ReadModel.BackupAccount>(MessageCodesMyDatacenter.ERR_MYDC_SERVICE_INACTIVE.AddPar(checkOwner.ErrorModule.ModuleId, checkOwner.ErrorModule.ModuleType));
                }

                response.Body = readModel.GetBackupAccountById(serviceID);
                response.Success = true;
            }
            catch (Exception ex)
            {
                return new ApiResponse<ReadModel.BackupAccount>(MessageCodesCloudBackup.ERR_CLOUDBACKUP_GET_BACKUP_ACCOUNT)
                {
                    ExceptionMessage = ex.ToString()
                };
            }

            return response;
        }

        [HttpGet]
        public ApiResponse<IEnumerable<ReadModel.UsedSpaceData>> GetStatistics(int backupId, DateTime startDate, DateTime? endDate = null)
        {
            var response = new ApiResponse<IEnumerable<ReadModel.UsedSpaceData>>
            {
                Success = false
            };

            try
            {
                var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);

                ReadModel.CheckMyDatacenterOwnerResult checkOwner = readModel.CheckMyDatacenterServicesOwner(backupId, ReadModel.Enums.MyDatacenterModuleType.CloudBackup, UserContext.IDLoginTechnorail.Value);

                if (!checkOwner.Success)
                {
                    return new ApiResponse<IEnumerable<ReadModel.UsedSpaceData>>(MessageCodesMyDatacenter.ERR_MYDC_SERVICE_INACTIVE.AddPar(checkOwner.ErrorModule.ModuleId, checkOwner.ErrorModule.ModuleType));
                }


                response.Body = readModel.GetStatisticsForBackupModule(backupId, startDate, endDate);
                response.Success = true;
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesCloudBackup.ERR_CLOUDBACKUP_GET_STATISTICS_FAILED);
                response.ExceptionMessage = ex.ToStringEx();
            }

            return response;
        }
    }
}