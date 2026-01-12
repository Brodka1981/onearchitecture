using Aruba.Interfaces.Common.CloudDcs;
using Aruba.Workflow.WebApi.Entities;
using System;
using System.Collections.Generic;
using ReadModel = Aruba.Business.ReadModel;
using DTO = Aruba.Business.DTO;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System.Web.Http;
using System.Configuration;
using System.Linq;


namespace Aruba.WebApi.DcService.Controllers.CloudDcs
{
    public class CloudDcsSmartStoragesController : CloudDcsBaseController
    {

        #region GET Actions

        //route: CloudDcsSmartStorages/GetList
        [HttpGet]
        public ApiResponse<ReadModel.CloudDcsPaginatedList<ReadModel.CloudDcsSmartStorage>> GetList(string searchString = null, string sortBy = null, string sortMode = null, int? pageSize = null, int? offset = null)
        {

            var response = new ApiResponse<ReadModel.CloudDcsPaginatedList<ReadModel.CloudDcsSmartStorage>>
            {
                Success = false
            };

            try
            {
                var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);
                response.Body = readModel.GetCloudDcsSmartStorages(searchString, sortBy, sortMode, pageSize, offset);
                response.Success = true;
            }
            catch (CloudDcsException ex)
            {
                response.SetMessageCode(ex.MessageCode);
                response.ExceptionMessage = ex.ToString();
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesCloudDcs.ERR_CLOUDDCS_GENERIC);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        //route: CloudDcsSmartStorages/GetDetail
        [HttpGet]
        public ApiResponse<ReadModel.CloudDcsSmartStorageDetails> GetDetail(int id)
        {
            var response = new ApiResponse<ReadModel.CloudDcsSmartStorageDetails>
            {
                Success = false
            };

            try
            {
                var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);
                response.Body = readModel.GetCloudDcsSmartStorageDetails(id);
                response.Success = true;
            }
            catch (CloudDcsException ex)
            {
                response.SetMessageCode(ex.MessageCode);
                response.ExceptionMessage = ex.ToString();
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesCloudDcs.ERR_CLOUDDCS_GENERIC);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        //route: CloudDcsSmartStorages/GetServicesStatus
        [HttpGet]
        public ApiResponse<List<ReadModel.DedicatedServerBoxStorageService>> GetServicesStatus(int id)
        {
            var response = new ApiResponse<List<ReadModel.DedicatedServerBoxStorageService>>
            {
                Success = false
            };

            try
            {
                var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);
                readModel.EnsureServiceOwnership(id, Business.DTO.Enums.MyDatacenterModuleType.BoxStorage);

                response.Body = readModel.GetCloudDcsSmartStorageServicesStatus(id);
                response.Success = true;
            }
            catch (CloudDcsException ex)
            {
                response.SetMessageCode(ex.MessageCode);
                response.ExceptionMessage = ex.ToString();
            }
            catch (WorkflowOperationException wex)
            {
                response.SetMessageCode(wex.MessageCode);
                response.ResultCode = MapToCloudDcsMessageCode(response.ResultCode);
                response.ExceptionMessage = wex.Message;
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesCloudDcs.ERR_CLOUDDCS_GENERIC);
                response.ExceptionMessage = ex.ToString();
            }

            return response;

        }


        //route: CloudDcsSmartStorages/GetSmartFolders
        [HttpGet]
        public ApiResponse<ReadModel.CloudDcsSmartStorageSmartFoldersInfo> GetSmartFolders(int id)
        {
            var response = new ApiResponse<ReadModel.CloudDcsSmartStorageSmartFoldersInfo>
            {
                Success = false
            };

            try
            {
                var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);
                readModel.EnsureServiceOwnership(id, DTO.Enums.MyDatacenterModuleType.BoxStorage);

                response.Body = readModel.GetCloudDcsSmartStorageSmartFolders(id);
                response.Success = true;
            }
            catch (CloudDcsException ex)
            {
                response.SetMessageCode(ex.MessageCode);
                response.ExceptionMessage = ex.ToString();
            }
            catch (WorkflowOperationException wex)
            {
                response.SetMessageCode(wex.MessageCode);
                response.ResultCode = MapToCloudDcsMessageCode(response.ResultCode);
                response.ExceptionMessage = wex.Message;
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesCloudDcs.ERR_CLOUDDCS_GENERIC);
                response.ExceptionMessage = ex.ToString();
            }

            return response;

        }

        //route: CloudDcsSmartStorages/GetSnapshots
        [HttpGet]
        public ApiResponse<ReadModel.CloudDcsSmartStorageSnapshotsInfo> GetSnapshots(int id)
        {
            var response = new ApiResponse<ReadModel.CloudDcsSmartStorageSnapshotsInfo>
            {
                Success = false
            };

            try
            {
                var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);
                readModel.EnsureServiceOwnership(id, Business.DTO.Enums.MyDatacenterModuleType.BoxStorage);

                response.Body = readModel.GetCloudDcsSmartStorageSnapshots(id);
                response.Success = true;
            }
            catch (CloudDcsException ex)
            {
                response.SetMessageCode(ex.MessageCode);
                response.ExceptionMessage = ex.ToString();
            }
            catch (WorkflowOperationException wex)
            {
                response.SetMessageCode(wex.MessageCode);
                response.ResultCode = MapToCloudDcsMessageCode(response.ResultCode);
                response.ExceptionMessage = wex.Message;
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesCloudDcs.ERR_CLOUDDCS_GENERIC);
                response.ExceptionMessage = ex.ToString();
            }

            return response;

        }

        //route: CloudDcsSmartStorages/GetStatistics
        [HttpGet]
        public ApiResponse<ReadModel.CloudDcsSmartStorageStats> GetStatistics(int id)
        {
            var response = new ApiResponse<ReadModel.CloudDcsSmartStorageStats>
            {
                Success = false
            };

            try
            {
                var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);
                readModel.EnsureServiceOwnership(id, Business.DTO.Enums.MyDatacenterModuleType.BoxStorage);

                response.Body = readModel.GetCloudDcsSmartStorageStatistics(id);
                response.Success = true;
            }
            catch (CloudDcsException ex)
            {
                response.SetMessageCode(ex.MessageCode);
                response.ExceptionMessage = ex.ToString();
            }
            catch (WorkflowOperationException wex)
            {
                response.SetMessageCode(wex.MessageCode);
                response.ResultCode = MapToCloudDcsMessageCode(response.ResultCode);
                response.ExceptionMessage = wex.Message;
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesCloudDcs.ERR_CLOUDDCS_GENERIC);
                response.ExceptionMessage = ex.ToString();
            }

            return response;

        }

        public ApiResponse<List<ReadModel.CloudDcsCatalogCategory>> GetAvailableModels()
        {
            var response = new ApiResponse<List<ReadModel.CloudDcsCatalogCategory>>
            {
                Success = false
            };

            try
            {
                var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);
                var smstCategories = ConfigurationManager.AppSettings["CloudDcs_Models_SmartStorageCategories"]?.Split(',');

                response.Body = readModel.GetCloudDcsAvailableModels(smstCategories);
                response.Success = true;
            }
            catch (CloudDcsException ex)
            {
                response.SetMessageCode(ex.MessageCode);
                response.ExceptionMessage = ex.ToString();
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesCloudDcs.ERR_CLOUDDCS_GENERIC);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        #endregion

        #region POST Actions

        //route: CloudDcsSwitches/PostSetCustomName
        [HttpPost]
        public ApiResponse<bool> PostSetCustomName([FromBody] DTO.CloudDcsSetCustomName request)
        {
            ApiResponse<bool> response = new ApiResponse<bool>() { Body = false };

            try
            {
                var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);
                readModel.EnsureServiceOwnership(request.Id, DTO.Enums.MyDatacenterModuleType.BoxStorage);

                var workflowParam = new DTO.CloudDcsSetServiceCustomNameParameter(request, DTO.Enums.MyDatacenterModuleType.BoxStorage);
                response = ExecuteWorkflowEx<DTO.CloudDcsSetServiceCustomNameParameter, bool>(workflowParam, "Aruba.Workflow.ArubaWF.DcServices", "Aruba.Workflow.ArubaWF.DcServices.CloudDcs.WFCloudDcsSetServiceCustomName", false);
            }
            catch (CloudDcsException ex)
            {
                response.SetMessageCode(ex.MessageCode);
                response.ExceptionMessage = ex.ToString();
            }
            catch (WorkflowOperationException ex)
            {
                response.SetMessageCode(ex.MessageCode);
                response.ExceptionMessage = ex.ToString();
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesCloudDcs.ERR_CLOUDDCS_GENERIC);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        [HttpPost]
        //route: CloudDcsSmartStorages/PostSetPassword
        public ApiResponse<bool> PostSetPassword(DTO.CloudDcsSetSmartStoragePassword request)
        {
            var response = new ApiResponse<bool>
            {
                Success = false
            };

            var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);

            try
            {

                readModel.EnsureServiceOwnership(request.Id, DTO.Enums.MyDatacenterModuleType.BoxStorage);
                var wfRequest = request.ToMyDatacenterParameter();
                response = ExecuteWorkflowEx<DTO.MyDatacenterBoxStorageSetPasswordParameter, bool>(wfRequest, "Aruba.Workflow.ArubaWF.DcServices", "Aruba.Workflow.ArubaWF.DcServices.MyDatacenter.WFMyDatacenterBoxStorageSetPassword", false);
            }
            catch (CloudDcsException ex)
            {
                response.SetMessageCode(ex.MessageCode);
                response.ExceptionMessage = ex.ToString();
            }
            catch (WorkflowOperationException wex)
            {
                response.SetMessageCode(wex.MessageCode);
                response.ResultCode = MapToCloudDcsMessageCode(response.ResultCode);
                response.ExceptionMessage = wex.Message;
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesCloudDcs.ERR_CLOUDDCS_GENERIC);
                response.ExceptionMessage = ex.ToString();
            }

            response.ResultCode = MapToCloudDcsMessageCode(response.ResultCode);
            return response;
        }

        //route: CloudDcsSmartStorages/PostRestoreSnapshot
        public ApiResponse<bool> PostRestoreSnapshot(DTO.CloudDcsRestoreSmartStorageSnapshot request)
        {

            var response = new ApiResponse<bool>
            {
                Success = false
            };

            var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);

            try
            {

                readModel.EnsureServiceOwnership(request.Id, DTO.Enums.MyDatacenterModuleType.BoxStorage);

                //Checking if the ID is valid:
                var existingSnapshots = readModel.GetCloudDcsSmartStorageSnapshots(request.Id);
                if (!existingSnapshots.Snapshots.Any(x => x.SnapshotId.ToLower() == request.SnapshotId.ToLower()))
                {
                    throw new CloudDcsException(MessageCodesCloudDcs.ERR_CLOUDDCS_SMARTSTORAGE_NOTFOUND);
                }

                var wfRequest = request.ToMyDatacenterParameter();
                response = ExecuteWorkflowEx<DTO.MyDatacenterBoxStorageRestoreSnapshotParameter, bool>(wfRequest, "Aruba.Workflow.ArubaWF.DcServices", "Aruba.Workflow.ArubaWF.DcServices.MyDatacenter.WFMyDatacenterBoxStorageRestoreSnapshot", false);
            }
            catch (CloudDcsException ex)
            {
                response.SetMessageCode(ex.MessageCode);
                response.ExceptionMessage = ex.ToString();
            }
            catch (WorkflowOperationException wex)
            {
                response.SetMessageCode(wex.MessageCode);
                response.ResultCode = MapToCloudDcsMessageCode(response.ResultCode);
                response.ExceptionMessage = wex.Message;
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesCloudDcs.ERR_CLOUDDCS_GENERIC);
                response.ExceptionMessage = ex.ToString();
            }

            response.ResultCode = MapToCloudDcsMessageCode(response.ResultCode);
            return response;
        }

        [HttpPost]
        //route: CloudDcsSmartStorages/PostEnableService
        public ApiResponse<bool> PostEnableService(DTO.CloudDcsEnableSmartStorageService request)
        {

            var response = new ApiResponse<bool>
            {
                Success = false
            };

            var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);

            try
            {

                readModel.EnsureServiceOwnership(request.Id, DTO.Enums.MyDatacenterModuleType.BoxStorage);
                var wfRequest = request.ToMyDatacenterParameter();
                return ExecuteWorkflowEx<DTO.MyDatacenterBoxStorageEnableServiceParameter, bool>(wfRequest, "Aruba.Workflow.ArubaWF.DcServices", "Aruba.Workflow.ArubaWF.DcServices.MyDatacenter.WFMyDatacenterBoxStorageEnableService", false);
            }
            catch (CloudDcsException ex)
            {
                response.SetMessageCode(ex.MessageCode);
                response.ExceptionMessage = ex.ToString();
            }
            catch (WorkflowOperationException wex)
            {
                response.SetMessageCode(wex.MessageCode);
                response.ResultCode = MapToCloudDcsMessageCode(response.ResultCode);
                response.ExceptionMessage = wex.Message;
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesCloudDcs.ERR_CLOUDDCS_GENERIC);
                response.ExceptionMessage = ex.ToString();
            }

            response.ResultCode = MapToCloudDcsMessageCode(response.ResultCode);
            return response;
        }

        [HttpPost]
        //route: CloudDcsSmartStorages/PostEnableSnapshotTask
        public ApiResponse<bool> PostEnableSnapshotTask(DTO.CloudDcsEnableSmartStorageSnapshotTask request)
        {

            var response = new ApiResponse<bool>
            {
                Success = false
            };

            var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);

            try
            {

                readModel.EnsureServiceOwnership(request.Id, DTO.Enums.MyDatacenterModuleType.BoxStorage);

                //Checking if the ID is valid:
                var existingSnapshots = readModel.GetCloudDcsSmartStorageSnapshots(request.Id);
                if (!existingSnapshots.SnapshotTasks.Any(x => x.SnapshotTaskId == request.SnapshotTaskId))
                {
                    throw new CloudDcsException(MessageCodesCloudDcs.ERR_CLOUDDCS_SMARTSTORAGE_NOTFOUND);
                }

                var wfRequest = request.ToMyDatacenterParameter();
                return ExecuteWorkflowEx<DTO.MyDatacenterBoxStorageEnableSnapshotTaskParameter, bool>(wfRequest, "Aruba.Workflow.ArubaWF.DcServices", "Aruba.Workflow.ArubaWF.DcServices.MyDatacenter.WFMyDatacenterBoxStorageEnableSnapshotTask", false);
            }
            catch (CloudDcsException ex)
            {
                response.SetMessageCode(ex.MessageCode);
                response.ExceptionMessage = ex.ToString();
            }
            catch (WorkflowOperationException wex)
            {
                response.SetMessageCode(wex.MessageCode);
                response.ResultCode = MapToCloudDcsMessageCode(response.ResultCode);
                response.ExceptionMessage = wex.Message;
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesCloudDcs.ERR_CLOUDDCS_GENERIC);
                response.ExceptionMessage = ex.ToString();
            }

            response.ResultCode = MapToCloudDcsMessageCode(response.ResultCode);
            return response;
        }

        #region Create Actions

        [HttpPost]
        //route: CloudDcsSmartStorages/PostCreateSmartFolder
        public ApiResponse<bool> PostCreateSmartFolder(DTO.CloudDcsCreateSmartStorageFolder request)
        {

            var response = new ApiResponse<bool>
            {
                Success = false
            };

            var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);

            try
            {

                readModel.EnsureServiceOwnership(request.Id, DTO.Enums.MyDatacenterModuleType.BoxStorage);
                var wfRequest = request.ToMyDatacenterParameter();
                response = ExecuteWorkflowEx<DTO.MyDatacenterBoxStorageCreateDatasetParameter, bool>(wfRequest, "Aruba.Workflow.ArubaWF.DcServices", "Aruba.Workflow.ArubaWF.DcServices.MyDatacenter.WFMyDatacenterBoxStorageCreateDataset", false);
            }
            catch (CloudDcsException ex)
            {
                response.SetMessageCode(ex.MessageCode);
                response.ExceptionMessage = ex.ToString();
            }
            catch (WorkflowOperationException wex)
            {
                response.SetMessageCode(wex.MessageCode);
                response.ResultCode = MapToCloudDcsMessageCode(response.ResultCode);
                response.ExceptionMessage = wex.Message;
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesCloudDcs.ERR_CLOUDDCS_GENERIC);
                response.ExceptionMessage = ex.ToString();
            }

            response.ResultCode = MapToCloudDcsMessageCode(response.ResultCode);
            return response;
        }

        [HttpPost]
        //route: CloudDcsSmartStorages/PostCreateSnapshot
        public ApiResponse<bool> PostCreateSnapshot(DTO.CloudDcsCreateSmartStorageSnapshot request)
        {
            var response = new ApiResponse<bool>
            {
                Success = false
            };

            var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);

            try
            {
                readModel.EnsureServiceOwnership(request.Id, DTO.Enums.MyDatacenterModuleType.BoxStorage);
                var wfRequest = request.ToMyDatacenterParameter();
                response = ExecuteWorkflowEx<DTO.MyDatacenterBoxStorageCreateSnapshotParameter, bool>(wfRequest, "Aruba.Workflow.ArubaWF.DcServices", "Aruba.Workflow.ArubaWF.DcServices.MyDatacenter.WFMyDatacenterBoxStorageCreateSnapshot", false);
            }
            catch (CloudDcsException ex)
            {
                response.SetMessageCode(ex.MessageCode);
                response.ExceptionMessage = ex.ToString();
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesCloudDcs.ERR_CLOUDDCS_GENERIC);
                response.ExceptionMessage = ex.ToString();
            }
            response.ResultCode = MapToCloudDcsMessageCode(response.ResultCode);
            return response;
        }

        [HttpPost]
        //route: CloudDcsSmartStorages/PostCreateSnapshotTask
        public ApiResponse<bool> PostCreateSnapshotTask(DTO.CloudDcsCreateSmartStorageSnapshotTask request)
        {
            var response = new ApiResponse<bool>
            {
                Success = false
            };

            var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);

            try
            {
                readModel.EnsureServiceOwnership(request.Id, DTO.Enums.MyDatacenterModuleType.BoxStorage);
                var wfRequest = request.ToMyDatacenterParameter();
                response = ExecuteWorkflowEx<DTO.MyDatacenterBoxStorageCreateSnapshotTaskParameter, bool>(wfRequest, "Aruba.Workflow.ArubaWF.DcServices", "Aruba.Workflow.ArubaWF.DcServices.MyDatacenter.WFMyDatacenterBoxStorageCreateSnapshotTask", false);
            }
            catch (CloudDcsException ex)
            {
                response.SetMessageCode(ex.MessageCode);
                response.ExceptionMessage = ex.ToString();
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesCloudDcs.ERR_CLOUDDCS_GENERIC);
                response.ExceptionMessage = ex.ToString();
            }

            response.ResultCode = MapToCloudDcsMessageCode(response.ResultCode);
            return response;
        }

        [HttpPost]
        //route: CloudDcsSmartStorages/PostSetAutoRenew
        public ApiResponse<bool> PostSetAutoRenew([FromBody] DTO.CloudDcsSetAutoRenewParameter par)
        {
            ApiResponse<bool> response = new ApiResponse<bool>() { Success = false, Body = false };

            try
            {
                var validator = new CloudDcsSetAutoRenewValidator(this, DTO.Enums.MyDatacenterModuleType.BoxStorage);
                validator.Validate(par);

                response = CloudDcsSetAutoRenew(DTO.Enums.MyDatacenterAutoRenewModuleType.BoxStorage, par);
            }
            catch (CloudDcsException ex)
            {
                response.SetMessageCode(ex.MessageCode);
                response.ExceptionMessage = ex.ToString();
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesCloudDcs.ERR_CLOUDDCS_GENERIC);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        #endregion

        #region Delete Actions

        [HttpPost]
        //route: CloudDcsSmartStorages/PostDeleteSmartFolder
        public ApiResponse<bool> PostDeleteSmartFolder(DTO.CloudDcsDeleteSmartStorageSmartFolder request)
        {

            var response = new ApiResponse<bool>
            {
                Success = false
            };

            var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);

            try
            {
                readModel.EnsureServiceOwnership(request.Id, DTO.Enums.MyDatacenterModuleType.BoxStorage);
                var wfRequest = request.ToMyDatacenterParameter();

                //Checking if the ID is valid:
                var existingFolders = readModel.GetCloudDcsSmartStorageSmartFolders(request.Id);
                if(!existingFolders.SmartFolders.Any(x => x.SmartFolderID.ToLower() == request.SmartFolderId.ToLower()))
                {
                    throw new CloudDcsException(MessageCodesCloudDcs.ERR_CLOUDDCS_SMARTSTORAGE_NOTFOUND);
                }

                response = ExecuteWorkflowEx<DTO.MyDatacenterBoxStorageDeleteDatasetParameter, bool>(wfRequest, "Aruba.Workflow.ArubaWF.DcServices", "Aruba.Workflow.ArubaWF.DcServices.MyDatacenter.WFMyDatacenterBoxStorageDeleteDataset", false);
            }
            catch (CloudDcsException ex)
            {
                response.SetMessageCode(ex.MessageCode);
                response.ExceptionMessage = ex.ToString();
            }
            catch (WorkflowOperationException wex)
            {
                response.SetMessageCode(wex.MessageCode);
                response.ResultCode = MapToCloudDcsMessageCode(response.ResultCode);
                response.ExceptionMessage = wex.Message;
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesCloudDcs.ERR_CLOUDDCS_GENERIC);
                response.ExceptionMessage = ex.ToString();
            }

            response.ResultCode = MapToCloudDcsMessageCode(response.ResultCode);
            return response;
        }

        [HttpPost]
        //route: CloudDcsSmartStorages/PostDeleteSnapshot
        public ApiResponse<bool> PostDeleteSnapshot(DTO.CloudDcsDeleteSmartStorageSnapshot request)
        {

            var response = new ApiResponse<bool>
            {
                Success = false
            };

            var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);

            try
            {

                readModel.EnsureServiceOwnership(request.Id, DTO.Enums.MyDatacenterModuleType.BoxStorage);

                //Checking if the ID is valid:
                var existingSnapshots = readModel.GetCloudDcsSmartStorageSnapshots(request.Id);
                if (!existingSnapshots.Snapshots.Any(x => x.SnapshotId.ToLower() == request.SnapshotId.ToLower()))
                {
                    throw new CloudDcsException(MessageCodesCloudDcs.ERR_CLOUDDCS_SMARTSTORAGE_NOTFOUND);
                }

                var wfRequest = request.ToMyDatacenterParameter();
                response = ExecuteWorkflowEx<DTO.MyDatacenterBoxStorageDeleteSnapshotParameter, bool>(wfRequest, "Aruba.Workflow.ArubaWF.DcServices", "Aruba.Workflow.ArubaWF.DcServices.MyDatacenter.WFMyDatacenterBoxStorageDeleteSnapshot", false);
            }
            catch (CloudDcsException ex)
            {
                response.SetMessageCode(ex.MessageCode);
                response.ExceptionMessage = ex.ToString();
            }
            catch (WorkflowOperationException wex)
            {
                response.SetMessageCode(wex.MessageCode);
                response.ResultCode = MapToCloudDcsMessageCode(response.ResultCode);
                response.ExceptionMessage = wex.Message;
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesCloudDcs.ERR_CLOUDDCS_GENERIC);
                response.ExceptionMessage = ex.ToString();
            }

            response.ResultCode = MapToCloudDcsMessageCode(response.ResultCode);
            return response;
        }

        [HttpPost]
        //route: CloudDcsSmartStorages/PostDeleteSnapshotTask
        public ApiResponse<bool> PostDeleteSnapshotTask(DTO.CloudDcsDeleteSmartStorageSnapshotTask request)
        {

            var response = new ApiResponse<bool>
            {
                Success = false
            };

            var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);

            try
            {

                readModel.EnsureServiceOwnership(request.Id, DTO.Enums.MyDatacenterModuleType.BoxStorage);

                //Checking if the ID is valid:
                var existingSnapshots = readModel.GetCloudDcsSmartStorageSnapshots(request.Id);
                if (!existingSnapshots.SnapshotTasks.Any(x => x.SnapshotTaskId == request.SnapshotTaskId))
                {
                    throw new CloudDcsException(MessageCodesCloudDcs.ERR_CLOUDDCS_SMARTSTORAGE_NOTFOUND);
                }

                var wfRequest = request.ToMyDatacenterParameter();
                response = ExecuteWorkflowEx<DTO.MyDatacenterBoxStorageDeleteSnapshotTaskParameter, bool>(wfRequest, "Aruba.Workflow.ArubaWF.DcServices", "Aruba.Workflow.ArubaWF.DcServices.MyDatacenter.WFMyDatacenterBoxStorageDeleteSnapshotTask", false);
            }
            catch (CloudDcsException ex)
            {
                response.SetMessageCode(ex.MessageCode);
                response.ExceptionMessage = ex.ToString();
            }
            catch (WorkflowOperationException wex)
            {
                response.SetMessageCode(wex.MessageCode);
                response.ResultCode = MapToCloudDcsMessageCode(response.ResultCode);
                response.ExceptionMessage = wex.Message;
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesCloudDcs.ERR_CLOUDDCS_GENERIC);
                response.ExceptionMessage = ex.ToString();
            }

            response.ResultCode = MapToCloudDcsMessageCode(response.ResultCode);
            return response;
        }

        #endregion

        #endregion

        /*** This function remaps the old error code to new CloudDcs error codes, which are bounded to the new nomenclature used in front end by CMP
             When deprecating Customer Area, we can remove this function and replace the old error with the new ones in all the boxStorage code.
             We can also remove the catch WorkflowOperationException in this file. ***/
        private string MapToCloudDcsMessageCode(string messageCodeMyDC)
        {
            string result = messageCodeMyDC;
            
            if(messageCodeMyDC == MessageCodesMyDatacenter.ERR_MYDC_BOXSTORAGE_GETSERVICES_FAILED.Code)
            {
                result = MessageCodesCloudDcs.ERR_CLOUDDCS_SMARTSTORAGE_GETSERVICES_FAILED.Code;
            }
            else if (messageCodeMyDC == MessageCodesMyDatacenter.ERR_MYDC_BOXSTORAGE_GETCONFIGURATION_FAILED.Code)
            {
                result = MessageCodesCloudDcs.ERR_CLOUDDCS_SMARTSTORAGE_GETCONFIGURATION_FAILED.Code;
            }
            else if (messageCodeMyDC == MessageCodesMyDatacenter.ERR_MYDC_BOXSTORAGE_GETDISKINFO_FAILED.Code)
            {
                result = MessageCodesCloudDcs.ERR_CLOUDDCS_SMARTSTORAGE_GETDISKINFO_FAILED.Code;
            }
            else if (messageCodeMyDC == MessageCodesMyDatacenter.ERR_MYDC_BOXSTORAGE_GETDATASETS_FAILED.Code)
            {
                result = MessageCodesCloudDcs.ERR_CLOUDDCS_SMARTSTORAGE_GETSMARTFOLDERS_FAILED.Code;
            }
            else if (messageCodeMyDC == MessageCodesMyDatacenter.ERR_MYDC_BOXSTORAGE_GETSNAPSHOTSINFO_FAILED.Code)
            {
                result = MessageCodesCloudDcs.ERR_CLOUDDCS_SMARTSTORAGE_GETSNAPSHOTSINFO_FAILED.Code;
            }
            else if (messageCodeMyDC == MessageCodesMyDatacenter.ERR_MYDC_BOXSTORAGE_GETSNAPSHOTS_FAILED.Code)
            {
                result = MessageCodesCloudDcs.ERR_CLOUDDCS_SMARTSTORAGE_GETSNAPSHOTS_FAILED.Code;
            }
            else if (messageCodeMyDC == MessageCodesMyDatacenter.ERR_MYDC_BOXSTORAGE_GETSNAPSHOTTASKS_FAILED.Code)
            {
                result = MessageCodesCloudDcs.ERR_CLOUDDCS_SMARTSTORAGE_GETSNAPSHOTTASKS_FAILED.Code;
            }
            else if (messageCodeMyDC == MessageCodesMyDatacenter.ERR_MYDC_BOXSTORAGE_CREATEDATASET_FAILED.Code)
            {
                result = MessageCodesCloudDcs.ERR_CLOUDDCS_SMARTSTORAGE_CREATESMARTFOLDER_FAILED.Code;
            }
            else if (messageCodeMyDC == MessageCodesMyDatacenter.ERR_MYDC_BOXSTORAGE_DELETEDATASET_FAILED.Code)
            {
                result = MessageCodesCloudDcs.ERR_CLOUDDCS_SMARTSTORAGE_DELETESMARTFOLDER_FAILED.Code;
            }
            else if (messageCodeMyDC == MessageCodesMyDatacenter.ERR_MYDC_BOXSTORAGE_CREATESNAPSHOT_FAILED.Code)
            {
                result = MessageCodesCloudDcs.ERR_CLOUDDCS_SMARTSTORAGE_CREATESNAPSHOT_FAILED.Code;
            }
            else if (messageCodeMyDC == MessageCodesMyDatacenter.ERR_MYDC_BOXSTORAGE_RESTORESNAPSHOT_FAILED.Code)
            {
                result = MessageCodesCloudDcs.ERR_CLOUDDCS_SMARTSTORAGE_RESTORESNAPSHOT_FAILED.Code;
            }
            else if (messageCodeMyDC == MessageCodesMyDatacenter.ERR_MYDC_BOXSTORAGE_CREATESNAPSHOTTASK_FAILED.Code)
            {
                result = MessageCodesCloudDcs.ERR_CLOUDDCS_SMARTSTORAGE_CREATESNAPSHOTTASK_FAILED.Code;
            }
            else if (messageCodeMyDC == MessageCodesMyDatacenter.ERR_MYDC_BOXSTORAGE_DELETESNAPSHOT_FAILED.Code)
            {
                result = MessageCodesCloudDcs.ERR_CLOUDDCS_SMARTSTORAGE_DELETESNAPSHOT_FAILED.Code;
            }
            else if (messageCodeMyDC == MessageCodesMyDatacenter.ERR_MYDC_BOXSTORAGE_DELETESNAPSHOTTASK_FAILED.Code)
            {
                result = MessageCodesCloudDcs.ERR_CLOUDDCS_SMARTSTORAGE_DELETESNAPSHOTTASK_FAILED.Code;
            }
            else if (messageCodeMyDC == MessageCodesMyDatacenter.ERR_MYDC_BOXSTORAGE_ENABLESNAPSHOTTASK_FAILED.Code)
            {
                result = MessageCodesCloudDcs.ERR_CLOUDDCS_SMARTSTORAGE_ENABLESNAPSHOTTASK_FAILED.Code;
            }
            else if (messageCodeMyDC == MessageCodesMyDatacenter.ERR_MYDC_BOXSTORAGE_SETPASSWORD_INVALID.Code)
            {
                result = MessageCodesCloudDcs.ERR_CLOUDDCS_SMARTSTORAGE_SETPASSWORD_INVALID.Code;
            }
            else if (messageCodeMyDC == MessageCodesMyDatacenter.ERR_MYDC_BOXSTORAGE_SETPASSWORD_FAILED.Code)
            {
                result = MessageCodesCloudDcs.ERR_CLOUDDCS_SMARTSTORAGE_SETPASSWORD_FAILED.Code;
            }
            else if (messageCodeMyDC == MessageCodesMyDatacenter.ERR_MYDC_BOXSTORAGE_DETAIL_FAILED.Code)
            {
                result = MessageCodesCloudDcs.ERR_CLOUDDCS_SMARTSTORAGE_DETAIL_FAILED.Code;
            }
            else if (messageCodeMyDC == MessageCodesMyDatacenter.ERR_MYDC_BOXSTORAGE_GETSTATS_FAILED.Code)
            {
                result = MessageCodesCloudDcs.ERR_CLOUDDCS_SMARTSTORAGE_GETSTATS_FAILED.Code;
            }
            else if (messageCodeMyDC == MessageCodesMyDatacenter.ERR_MYDC_BOXSTORAGE_REVOKE_FAILED.Code)
            {
                result = MessageCodesCloudDcs.ERR_CLOUDDCS_SMARTSTORAGE_REVOKE_FAILED.Code;
            }
            else if (messageCodeMyDC == MessageCodesMyDatacenter.ERR_MYDC_BOXSTORAGE_ENABLESERVICE_FAILED.Code)
            {
                result = MessageCodesCloudDcs.ERR_CLOUDDCS_SMARTSTORAGE_ENABLESERVICE_FAILED.Code;
            }
            else if (messageCodeMyDC == MessageCodesMyDatacenter.ERR_MYDC_BOXSTORAGE_ENABLESERVICE_INPROGRESS.Code)
            {
                result = MessageCodesCloudDcs.ERR_CLOUDDCS_SMARTSTORAGE_ENABLESERVICE_INPROGRESS.Code;
            }
            else if (messageCodeMyDC == MessageCodesMyDatacenter.ERR_MYDC_BOXSTORAGE_DELETEDATASET_BUSY.Code)
            {
                result = MessageCodesCloudDcs.ERR_CLOUDDCS_SMARTSTORAGE_DELETESMARTFOLDER_BUSY.Code;
            }
            else if (messageCodeMyDC == MessageCodesMyDatacenter.ERR_MYDC_BOXSTORAGE_CREATEDATASET_OUTOFSPACE.Code)
            {
                result = MessageCodesCloudDcs.ERR_CLOUDDCS_SMARTSTORAGE_CREATESMARTFOLDER_OUTOFSPACE.Code;
            }
            else if (messageCodeMyDC == MessageCodesMyDatacenter.ERR_MYDC_BOXSTORAGE_CREATESNAPSHOT_OUTOFSPACE.Code)
            {
                result = MessageCodesCloudDcs.ERR_CLOUDDCS_SMARTSTORAGE_CREATESNAPSHOT_OUTOFSPACE.Code;
            }

            return result;
        }
    }
}
