using Aruba.Interfaces.ReadModel;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using System;
using System.Collections.Generic;
using System.Web.Http;
using ReadModel = Aruba.Business.ReadModel;
using DTO = Aruba.Business.DTO;

namespace Aruba.WebApi.DcService.Controllers
{
    public class DedicatedServerBoxStorageController : ApiControllerBase
    {
        #region GET Actions

        [HttpGet]
        public ApiResponse<ReadModel.DedicatedServerBoxStorageDetailsInfo> GetBoxStorageDetail(int idBoxStorage)
        {
            var response = new ApiResponse<ReadModel.DedicatedServerBoxStorageDetailsInfo>
            {
                Success = false
            };

            var apiRequest = Helper.GetApiRequest();

            if (apiRequest == null)
                return response;

            try
            {
                var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);

                ReadModel.CheckMyDatacenterOwnerResult checkOwner = readModel.CheckMyDatacenterServicesOwner(idBoxStorage, ReadModel.Enums.MyDatacenterModuleType.BoxStorage, UserContext.IDLoginTechnorail.Value);

                if (!checkOwner.Success)
                {
                    return new ApiResponse<ReadModel.DedicatedServerBoxStorageDetailsInfo>(MessageCodesMyDatacenter.ERR_MYDC_SERVICE_INACTIVE.AddPar(checkOwner.ErrorModule.ModuleId, checkOwner.ErrorModule.ModuleType));
                }

                var boxStorageDetails = readModel.GetDedicatedServerBoxStorageDetails(idBoxStorage);
                boxStorageDetails.MonthlyUnitPrice = readModel.CalculateServicePrice(idBoxStorage, ReadModel.Enums.MyDatacenterModuleType.BoxStorage, 1);


                if (boxStorageDetails == null)
                {
                    return new ApiResponse<ReadModel.DedicatedServerBoxStorageDetailsInfo>(MessageCodesMyDatacenter.ERR_MYDC_SERVICE_INACTIVE.AddPar(idBoxStorage, ReadModel.Enums.MyDatacenterModuleType.BoxStorage));
                }

                response.Body = boxStorageDetails;
                response.Success = true;
            }
            catch (Exception ex)
            {
                return new ApiResponse<ReadModel.DedicatedServerBoxStorageDetailsInfo>(MessageCodesMyDatacenter.ERR_MYDC_BOXSTORAGE_DETAIL_FAILED)
                {
                    ExceptionMessage = ex.ToString()
                };
            }

            return response;
        }

        [HttpGet]
        public ApiResponse<ReadModel.DedicatedServerBoxStorageConfiguration> GetBoxStorageConfiguration(int idBoxStorage)
        {
            var response = new ApiResponse<ReadModel.DedicatedServerBoxStorageConfiguration>
            {
                Success = false
            };

            var apiRequest = Helper.GetApiRequest();

            if (apiRequest == null)
                return response;

            try
            {
                var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);

                ReadModel.CheckMyDatacenterOwnerResult checkOwner = readModel.CheckMyDatacenterServicesOwner(idBoxStorage, ReadModel.Enums.MyDatacenterModuleType.BoxStorage, UserContext.IDLoginTechnorail.Value);

                if (!checkOwner.Success)
                {
                    return new ApiResponse<ReadModel.DedicatedServerBoxStorageConfiguration>(MessageCodesMyDatacenter.ERR_MYDC_SERVICE_INACTIVE.AddPar(checkOwner.ErrorModule.ModuleId, checkOwner.ErrorModule.ModuleType));
                }

                var boxStorageServices = readModel.GetBoxStorageConfiguration(idBoxStorage);

                response.Body = boxStorageServices;
                response.Success = true;
            }
            catch (Exception ex)
            {
                return new ApiResponse<ReadModel.DedicatedServerBoxStorageConfiguration>(MessageCodesMyDatacenter.ERR_MYDC_BOXSTORAGE_GETCONFIGURATION_FAILED)
                {
                    ExceptionMessage = ex.ToString()
                };
            }


            return response;
        }

        [HttpGet]
        public ApiResponse<List<ReadModel.DedicatedServerBoxStorageService>> GetBoxStorageServicesConfiguration(int idBoxStorage)
        {
            var response = new ApiResponse<List<ReadModel.DedicatedServerBoxStorageService>>
            {
                Success = false
            };

            var apiRequest = Helper.GetApiRequest();

            if (apiRequest == null)
                return response;

            try
            {
                var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);

                ReadModel.CheckMyDatacenterOwnerResult checkOwner = readModel.CheckMyDatacenterServicesOwner(idBoxStorage, ReadModel.Enums.MyDatacenterModuleType.BoxStorage, UserContext.IDLoginTechnorail.Value);

                if (!checkOwner.Success)
                {
                    return new ApiResponse<List<ReadModel.DedicatedServerBoxStorageService>>(MessageCodesMyDatacenter.ERR_MYDC_SERVICE_INACTIVE.AddPar(checkOwner.ErrorModule.ModuleId, checkOwner.ErrorModule.ModuleType));
                }

                var boxStorageServices = readModel.GetBoxStorageServicesConfiguration(idBoxStorage);

                response.Body = boxStorageServices;
                response.Success = true;
            }
            catch (Exception ex)
            {
                return new ApiResponse<List<ReadModel.DedicatedServerBoxStorageService>>(MessageCodesMyDatacenter.ERR_MYDC_BOXSTORAGE_GETSERVICES_FAILED)
                {
                    ExceptionMessage = ex.ToString()
                };
            }


            return response;
        }

        [HttpGet]
        public ApiResponse<ReadModel.DedicatedServerBoxStorageDiskInfo> GetBoxStorageDiskInfo(int idBoxStorage)
        {
            var response = new ApiResponse<ReadModel.DedicatedServerBoxStorageDiskInfo>
            {
                Success = false
            };

            var apiRequest = Helper.GetApiRequest();

            if (apiRequest == null)
                return response;

            try
            {
                var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);

                ReadModel.CheckMyDatacenterOwnerResult checkOwner = readModel.CheckMyDatacenterServicesOwner(idBoxStorage, ReadModel.Enums.MyDatacenterModuleType.BoxStorage, UserContext.IDLoginTechnorail.Value);

                if (!checkOwner.Success)
                {
                    return new ApiResponse<ReadModel.DedicatedServerBoxStorageDiskInfo>(MessageCodesMyDatacenter.ERR_MYDC_SERVICE_INACTIVE.AddPar(checkOwner.ErrorModule.ModuleId, checkOwner.ErrorModule.ModuleType));
                }

                var diskInfo = readModel.GetBoxStorageDiskInfo(idBoxStorage);

                response.Body = diskInfo;
                response.Success = true;
            }
            catch (Exception ex)
            {
                return new ApiResponse<ReadModel.DedicatedServerBoxStorageDiskInfo>(MessageCodesMyDatacenter.ERR_MYDC_BOXSTORAGE_GETDISKINFO_FAILED)
                {
                    ExceptionMessage = ex.ToString()
                };
            }


            return response;
        }

        [HttpGet]
        public ApiResponse<List<ReadModel.DedicatedServerBoxStorageDataset>> GetBoxStorageDatasets(int idBoxStorage)
        {
            var response = new ApiResponse<List<ReadModel.DedicatedServerBoxStorageDataset>>
            {
                Success = false
            };

            var apiRequest = Helper.GetApiRequest();

            if (apiRequest == null)
                return response;

            try
            {
                var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);

                ReadModel.CheckMyDatacenterOwnerResult checkOwner = readModel.CheckMyDatacenterServicesOwner(idBoxStorage, ReadModel.Enums.MyDatacenterModuleType.BoxStorage, UserContext.IDLoginTechnorail.Value);

                if (!checkOwner.Success)
                {
                    return new ApiResponse<List<ReadModel.DedicatedServerBoxStorageDataset>>(MessageCodesMyDatacenter.ERR_MYDC_SERVICE_INACTIVE.AddPar(checkOwner.ErrorModule.ModuleId, checkOwner.ErrorModule.ModuleType));
                }

                var boxStorageServices = readModel.GetBoxStorageDatasets(idBoxStorage);

                response.Body = boxStorageServices;
                response.Success = true;
            }
            catch (Exception ex)
            {
                return new ApiResponse<List<ReadModel.DedicatedServerBoxStorageDataset>>(MessageCodesMyDatacenter.ERR_MYDC_BOXSTORAGE_GETDATASETS_FAILED)
                {
                    ExceptionMessage = ex.ToString()
                };
            }


            return response;
        }

        [HttpGet]
        public ApiResponse<List<ReadModel.DedicatedServerBoxStorageSnapshot>> GetBoxStorageSnapshots(int idBoxStorage)
        {
            var response = new ApiResponse<List<ReadModel.DedicatedServerBoxStorageSnapshot>>
            {
                Success = false
            };

            var apiRequest = Helper.GetApiRequest();

            if (apiRequest == null)
                return response;

            try
            {
                var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);

                ReadModel.CheckMyDatacenterOwnerResult checkOwner = readModel.CheckMyDatacenterServicesOwner(idBoxStorage, ReadModel.Enums.MyDatacenterModuleType.BoxStorage, UserContext.IDLoginTechnorail.Value);

                if (!checkOwner.Success)
                {
                    return new ApiResponse<List<ReadModel.DedicatedServerBoxStorageSnapshot>>(MessageCodesMyDatacenter.ERR_MYDC_SERVICE_INACTIVE.AddPar(checkOwner.ErrorModule.ModuleId, checkOwner.ErrorModule.ModuleType));
                }

                var boxStorageSnapshots = readModel.GetBoxStorageSnapshots(idBoxStorage);

                response.Body = boxStorageSnapshots;
                response.Success = true;
            }
            catch (Exception ex)
            {
                return new ApiResponse<List<ReadModel.DedicatedServerBoxStorageSnapshot>>(MessageCodesMyDatacenter.ERR_MYDC_BOXSTORAGE_GETSNAPSHOTS_FAILED)
                {
                    ExceptionMessage = ex.ToString()
                };
            }


            return response;
        }

        [HttpGet]
        public ApiResponse<List<ReadModel.DedicatedServerBoxStorageSnapshotTask>> GetBoxStorageSnapshotTasks(int idBoxStorage)
        {
            var response = new ApiResponse<List<ReadModel.DedicatedServerBoxStorageSnapshotTask>>
            {
                Success = false
            };

            var apiRequest = Helper.GetApiRequest();

            if (apiRequest == null)
                return response;

            try
            {
                var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);

                ReadModel.CheckMyDatacenterOwnerResult checkOwner = readModel.CheckMyDatacenterServicesOwner(idBoxStorage, ReadModel.Enums.MyDatacenterModuleType.BoxStorage, UserContext.IDLoginTechnorail.Value);

                if (!checkOwner.Success)
                {
                    return new ApiResponse<List<ReadModel.DedicatedServerBoxStorageSnapshotTask>>(MessageCodesMyDatacenter.ERR_MYDC_SERVICE_INACTIVE.AddPar(checkOwner.ErrorModule.ModuleId, checkOwner.ErrorModule.ModuleType));
                }

                var boxStorageSnapshotTasks = readModel.GetBoxStorageSnapshotTasks(idBoxStorage);

                response.Body = boxStorageSnapshotTasks;
                response.Success = true;
            }
            catch (Exception ex)
            {
                return new ApiResponse<List<ReadModel.DedicatedServerBoxStorageSnapshotTask>>(MessageCodesMyDatacenter.ERR_MYDC_BOXSTORAGE_GETSNAPSHOTTASKS_FAILED)
                {
                    ExceptionMessage = ex.ToString()
                };
            }


            return response;
        }

        [HttpGet]
        public ApiResponse<ReadModel.DedicatedServerBoxStorageSnapshotsInfo> GetBoxStorageSnapshotsInfo(int idBoxStorage)
        {
            var response = new ApiResponse<ReadModel.DedicatedServerBoxStorageSnapshotsInfo>
            {
                Success = false
            };

            var apiRequest = Helper.GetApiRequest();

            if (apiRequest == null)
                return response;

            try
            {
                var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);

                ReadModel.CheckMyDatacenterOwnerResult checkOwner = readModel.CheckMyDatacenterServicesOwner(idBoxStorage, ReadModel.Enums.MyDatacenterModuleType.BoxStorage, UserContext.IDLoginTechnorail.Value);

                if (!checkOwner.Success)
                {
                    return new ApiResponse<ReadModel.DedicatedServerBoxStorageSnapshotsInfo>(MessageCodesMyDatacenter.ERR_MYDC_SERVICE_INACTIVE.AddPar(checkOwner.ErrorModule.ModuleId, checkOwner.ErrorModule.ModuleType));
                }

                var boxStorageSnapshots = readModel.GetBoxStorageSnapshotsInfo(idBoxStorage);

                response.Body = boxStorageSnapshots;
                response.Success = true;
            }
            catch (Exception ex)
            {
                return new ApiResponse<ReadModel.DedicatedServerBoxStorageSnapshotsInfo>(MessageCodesMyDatacenter.ERR_MYDC_BOXSTORAGE_GETSNAPSHOTS_FAILED)
                {
                    ExceptionMessage = ex.ToString()
                };
            }


            return response;
        }

        [HttpGet]
        public ApiResponse<ReadModel.DedicatedServerBoxStorageStats> GetBoxStorageStats(int idBoxStorage)
        {
            var response = new ApiResponse<ReadModel.DedicatedServerBoxStorageStats>
            {
                Success = false
            };

            var apiRequest = Helper.GetApiRequest();

            if (apiRequest == null)
                return response;

            try
            {
                var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);

                ReadModel.CheckMyDatacenterOwnerResult checkOwner = readModel.CheckMyDatacenterServicesOwner(idBoxStorage, ReadModel.Enums.MyDatacenterModuleType.BoxStorage, UserContext.IDLoginTechnorail.Value);

                if (!checkOwner.Success)
                {
                    return new ApiResponse<ReadModel.DedicatedServerBoxStorageStats>(MessageCodesMyDatacenter.ERR_MYDC_SERVICE_INACTIVE.AddPar(checkOwner.ErrorModule.ModuleId, checkOwner.ErrorModule.ModuleType));
                }

                var boxStorageStats = readModel.GetBoxStorageStats(idBoxStorage);

                response.Body = boxStorageStats;
                response.Success = true;
            }
            catch (Exception ex)
            {
                return new ApiResponse<ReadModel.DedicatedServerBoxStorageStats>(MessageCodesMyDatacenter.ERR_MYDC_BOXSTORAGE_GETSTATS_FAILED)
                {
                    ExceptionMessage = ex.ToString()
                };
            }


            return response;
        }

        #endregion

        #region POST Actions

        [HttpPost]
        public ApiResponse<bool> SetBoxStoragePassword(DTO.MyDatacenterBoxStorageSetPasswordParameter request)
        {
            var response = new ApiResponse<bool>
            {
                Success = false
            };

            var apiRequest = Helper.GetApiRequest();

            if (apiRequest == null)
                return response;

            var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);

            ReadModel.CheckMyDatacenterOwnerResult checkOwner = readModel.CheckMyDatacenterServicesOwner(request.IdBoxStorage, ReadModel.Enums.MyDatacenterModuleType.BoxStorage, UserContext.IDLoginTechnorail.Value);

            if (!checkOwner.Success)
            {
                return new ApiResponse<bool>(MessageCodesMyDatacenter.ERR_MYDC_SERVICE_INACTIVE.AddPar(checkOwner.ErrorModule.ModuleId, checkOwner.ErrorModule.ModuleType));
            }

            return ExecuteWorkflowEx<DTO.MyDatacenterBoxStorageSetPasswordParameter, bool>(request, "Aruba.Workflow.ArubaWF.DcServices", "Aruba.Workflow.ArubaWF.DcServices.MyDatacenter.WFMyDatacenterBoxStorageSetPassword", false);
        }

        [HttpPost]
        public ApiResponse<bool> EnableBoxStorageService(DTO.MyDatacenterBoxStorageEnableServiceParameter request)
        {
            var response = new ApiResponse<bool>
            {
                Success = false
            };

            var apiRequest = Helper.GetApiRequest();

            if (apiRequest == null)
            {
                return response;
            }

            var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);

            ReadModel.CheckMyDatacenterOwnerResult checkOwner = readModel.CheckMyDatacenterServicesOwner(request.IdBoxStorage, ReadModel.Enums.MyDatacenterModuleType.BoxStorage, UserContext.IDLoginTechnorail.Value);

            if (!checkOwner.Success)
            {
                return new ApiResponse<bool>(MessageCodesMyDatacenter.ERR_MYDC_SERVICE_INACTIVE.AddPar(checkOwner.ErrorModule.ModuleId, checkOwner.ErrorModule.ModuleType));
            }

            return ExecuteWorkflowEx<DTO.MyDatacenterBoxStorageEnableServiceParameter, bool>(request, "Aruba.Workflow.ArubaWF.DcServices", "Aruba.Workflow.ArubaWF.DcServices.MyDatacenter.WFMyDatacenterBoxStorageEnableService", false);
        }

        [HttpPost]
        public ApiResponse<bool> CreateBoxStorageDataset(DTO.MyDatacenterBoxStorageCreateDatasetParameter request)
        {
            var response = new ApiResponse<bool>
            {
                Success = false
            };

            var apiRequest = Helper.GetApiRequest();

            if (apiRequest == null)
            {
                return response;
            }

            //try
            //{
            var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);

            ReadModel.CheckMyDatacenterOwnerResult checkOwner = readModel.CheckMyDatacenterServicesOwner(request.IdBoxStorage, ReadModel.Enums.MyDatacenterModuleType.BoxStorage, UserContext.IDLoginTechnorail.Value);

            if (!checkOwner.Success)
            {
                return new ApiResponse<bool>(MessageCodesMyDatacenter.ERR_MYDC_SERVICE_INACTIVE.AddPar(checkOwner.ErrorModule.ModuleId, checkOwner.ErrorModule.ModuleType));
            }

            return ExecuteWorkflowEx<DTO.MyDatacenterBoxStorageCreateDatasetParameter, bool>(request, "Aruba.Workflow.ArubaWF.DcServices", "Aruba.Workflow.ArubaWF.DcServices.MyDatacenter.WFMyDatacenterBoxStorageCreateDataset", false);

            //bool enableServiceResult = readModel.EnableBoxStorageService(request);

            //response.Body = enableServiceResult;
            //response.Success = true;
            //}
            //catch (Exception ex)
            //{
            //    return new ApiResponse<bool>(MessageCodesMyDatacenter.ERR_MYDC_BOXSTORAGE_CREATEDATASET_FAILED)
            //    {
            //        ExceptionMessage = ex.ToString()
            //    };
            //}
        }

        [HttpPost]
        public ApiResponse<bool> CreateBoxStorageSnapshot(DTO.MyDatacenterBoxStorageCreateSnapshotParameter request)
        {
            var response = new ApiResponse<bool>
            {
                Success = false
            };

            var apiRequest = Helper.GetApiRequest();

            if (apiRequest == null)
                return response;

            var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);

            ReadModel.CheckMyDatacenterOwnerResult checkOwner = readModel.CheckMyDatacenterServicesOwner(request.IdBoxStorage, ReadModel.Enums.MyDatacenterModuleType.BoxStorage, UserContext.IDLoginTechnorail.Value);

            if (!checkOwner.Success)
            {
                return new ApiResponse<bool>(MessageCodesMyDatacenter.ERR_MYDC_SERVICE_INACTIVE.AddPar(checkOwner.ErrorModule.ModuleId, checkOwner.ErrorModule.ModuleType));
            }

            return ExecuteWorkflowEx<DTO.MyDatacenterBoxStorageCreateSnapshotParameter, bool>(request, "Aruba.Workflow.ArubaWF.DcServices", "Aruba.Workflow.ArubaWF.DcServices.MyDatacenter.WFMyDatacenterBoxStorageCreateSnapshot", false);
        
        }

        [HttpPost]
        public ApiResponse<bool> CreateBoxStorageSnapshotTask(DTO.MyDatacenterBoxStorageCreateSnapshotTaskParameter request)
        {
            var response = new ApiResponse<bool>
            {
                Success = false
            };

            var apiRequest = Helper.GetApiRequest();

            if (apiRequest == null)
                return response;

            var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);

            ReadModel.CheckMyDatacenterOwnerResult checkOwner = readModel.CheckMyDatacenterServicesOwner(request.IdBoxStorage, ReadModel.Enums.MyDatacenterModuleType.BoxStorage, UserContext.IDLoginTechnorail.Value);

            if (!checkOwner.Success)
            {
                return new ApiResponse<bool>(MessageCodesMyDatacenter.ERR_MYDC_SERVICE_INACTIVE.AddPar(checkOwner.ErrorModule.ModuleId, checkOwner.ErrorModule.ModuleType));
            }

            return ExecuteWorkflowEx<DTO.MyDatacenterBoxStorageCreateSnapshotTaskParameter, bool>(request, "Aruba.Workflow.ArubaWF.DcServices", "Aruba.Workflow.ArubaWF.DcServices.MyDatacenter.WFMyDatacenterBoxStorageCreateSnapshotTask", false);
        }

        #endregion

        #region PUT Actions



        #endregion

        #region DELETE Actions

        [HttpPut]
        public ApiResponse<bool> DeleteBoxStorageDataset(DTO.MyDatacenterBoxStorageDeleteDatasetParameter request)
        {
            var response = new ApiResponse<bool>
            {
                Success = false
            };

            var apiRequest = Helper.GetApiRequest();

            if (apiRequest == null)
                return response;

            var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);

            ReadModel.CheckMyDatacenterOwnerResult checkOwner = readModel.CheckMyDatacenterServicesOwner(request.IdBoxStorage, ReadModel.Enums.MyDatacenterModuleType.BoxStorage, UserContext.IDLoginTechnorail.Value);

            if (!checkOwner.Success)
            {
                return new ApiResponse<bool>(MessageCodesMyDatacenter.ERR_MYDC_SERVICE_INACTIVE.AddPar(checkOwner.ErrorModule.ModuleId, checkOwner.ErrorModule.ModuleType));
            }

            return ExecuteWorkflowEx<DTO.MyDatacenterBoxStorageDeleteDatasetParameter, bool>(request, "Aruba.Workflow.ArubaWF.DcServices", "Aruba.Workflow.ArubaWF.DcServices.MyDatacenter.WFMyDatacenterBoxStorageDeleteDataset", false);
        }

        [HttpPut]
        public ApiResponse<bool> DeleteBoxStorageSnapshot(DTO.MyDatacenterBoxStorageDeleteSnapshotParameter request)
        {
            var response = new ApiResponse<bool>
            {
                Success = false
            };

            var apiRequest = Helper.GetApiRequest();

            if (apiRequest == null)
                return response;

            var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);

            ReadModel.CheckMyDatacenterOwnerResult checkOwner = readModel.CheckMyDatacenterServicesOwner(request.IdBoxStorage, ReadModel.Enums.MyDatacenterModuleType.BoxStorage, UserContext.IDLoginTechnorail.Value);

            if (!checkOwner.Success)
            {
                return new ApiResponse<bool>(MessageCodesMyDatacenter.ERR_MYDC_SERVICE_INACTIVE.AddPar(checkOwner.ErrorModule.ModuleId, checkOwner.ErrorModule.ModuleType));
            }

            return ExecuteWorkflowEx<DTO.MyDatacenterBoxStorageDeleteSnapshotParameter, bool>(request, "Aruba.Workflow.ArubaWF.DcServices", "Aruba.Workflow.ArubaWF.DcServices.MyDatacenter.WFMyDatacenterBoxStorageDeleteSnapshot", false);
        }

        [HttpPut]
        public ApiResponse<bool> DeleteBoxStorageSnapshotTask(DTO.MyDatacenterBoxStorageDeleteSnapshotTaskParameter request)
        {
            var response = new ApiResponse<bool>
            {
                Success = false
            };

            var apiRequest = Helper.GetApiRequest();

            if (apiRequest == null)
                return response;

            var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);

            ReadModel.CheckMyDatacenterOwnerResult checkOwner = readModel.CheckMyDatacenterServicesOwner(request.IdBoxStorage, ReadModel.Enums.MyDatacenterModuleType.BoxStorage, UserContext.IDLoginTechnorail.Value);

            if (!checkOwner.Success)
            {
                return new ApiResponse<bool>(MessageCodesMyDatacenter.ERR_MYDC_SERVICE_INACTIVE.AddPar(checkOwner.ErrorModule.ModuleId, checkOwner.ErrorModule.ModuleType));
            }

            return ExecuteWorkflowEx<DTO.MyDatacenterBoxStorageDeleteSnapshotTaskParameter, bool>(request, "Aruba.Workflow.ArubaWF.DcServices", "Aruba.Workflow.ArubaWF.DcServices.MyDatacenter.WFMyDatacenterBoxStorageDeleteSnapshotTask", false);
        }

        [HttpPut]
        public ApiResponse<bool> EnableBoxStorageSnapshotTask(DTO.MyDatacenterBoxStorageEnableSnapshotTaskParameter request)
        {
            var response = new ApiResponse<bool>
            {
                Success = false
            };

            var apiRequest = Helper.GetApiRequest();

            if (apiRequest == null)
                return response;

            var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);

            ReadModel.CheckMyDatacenterOwnerResult checkOwner = readModel.CheckMyDatacenterServicesOwner(request.IdBoxStorage, ReadModel.Enums.MyDatacenterModuleType.BoxStorage, UserContext.IDLoginTechnorail.Value);

            if (!checkOwner.Success)
            {
                return new ApiResponse<bool>(MessageCodesMyDatacenter.ERR_MYDC_SERVICE_INACTIVE.AddPar(checkOwner.ErrorModule.ModuleId, checkOwner.ErrorModule.ModuleType));
            }

            return ExecuteWorkflowEx<DTO.MyDatacenterBoxStorageEnableSnapshotTaskParameter, bool>(request, "Aruba.Workflow.ArubaWF.DcServices", "Aruba.Workflow.ArubaWF.DcServices.MyDatacenter.WFMyDatacenterBoxStorageEnableSnapshotTask", false);
        }

        [HttpPut]
        public ApiResponse<bool> RestoreBoxStorageSnapshot(DTO.MyDatacenterBoxStorageRestoreSnapshotParameter request)
        {
            var response = new ApiResponse<bool>
            {
                Success = false
            };

            var apiRequest = Helper.GetApiRequest();

            if (apiRequest == null)
                return response;

            var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);

            ReadModel.CheckMyDatacenterOwnerResult checkOwner = readModel.CheckMyDatacenterServicesOwner(request.IdBoxStorage, ReadModel.Enums.MyDatacenterModuleType.BoxStorage, UserContext.IDLoginTechnorail.Value);

            if (!checkOwner.Success)
            {
                return new ApiResponse<bool>(MessageCodesMyDatacenter.ERR_MYDC_SERVICE_INACTIVE.AddPar(checkOwner.ErrorModule.ModuleId, checkOwner.ErrorModule.ModuleType));
            }

            return ExecuteWorkflowEx<DTO.MyDatacenterBoxStorageRestoreSnapshotParameter, bool>(request, "Aruba.Workflow.ArubaWF.DcServices", "Aruba.Workflow.ArubaWF.DcServices.MyDatacenter.WFMyDatacenterBoxStorageRestoreSnapshot", false);

        }

        #endregion

        #region Admin calls

        [HttpGet]
        public ApiResponse<ReadModel.DedicatedServerBoxStorageConfiguration> GetBoxStorageConfigurationAdmin(int idBoxStorage)
        {
            var response = new ApiResponse<ReadModel.DedicatedServerBoxStorageConfiguration>
            {
                Success = false
            };

            var apiRequest = Helper.GetApiRequest();

            if (apiRequest == null)
                return response;

            try
            {
                var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);

                //ADMIN CALL: No check on calling user
                var boxStorageServices = readModel.GetBoxStorageConfiguration(idBoxStorage);

                response.Body = boxStorageServices;
                response.Success = true;
            }
            catch (Exception ex)
            {
                return new ApiResponse<ReadModel.DedicatedServerBoxStorageConfiguration>(MessageCodesMyDatacenter.ERR_MYDC_BOXSTORAGE_GETCONFIGURATION_FAILED)
                {
                    ExceptionMessage = ex.ToString()
                };
            }


            return response;
        }

        [HttpPost]
        public ApiResponse<bool> EnableBoxStorageServiceAdmin(DTO.MyDatacenterBoxStorageEnableServiceParameter request)
        {
            var response = new ApiResponse<bool>
            {
                Success = false
            };

            var apiRequest = Helper.GetApiRequest();

            if (apiRequest == null)
                return response;

            return ExecuteWorkflowEx<DTO.MyDatacenterBoxStorageEnableServiceParameter, bool>(request, "Aruba.Workflow.ArubaWF.DcServices", "Aruba.Workflow.ArubaWF.DcServices.MyDatacenter.WFMyDatacenterBoxStorageEnableService", false);

        }

        [HttpPost]
        public ApiResponse<bool> CreateBoxStorageDatasetAdmin(DTO.MyDatacenterBoxStorageCreateDatasetParameter request)
        {
            var response = new ApiResponse<bool>
            {
                Success = false
            };

            var apiRequest = Helper.GetApiRequest();

            if (apiRequest == null)
                return response;

            return ExecuteWorkflowEx<DTO.MyDatacenterBoxStorageCreateDatasetParameter, bool>(request, "Aruba.Workflow.ArubaWF.DcServices", "Aruba.Workflow.ArubaWF.DcServices.MyDatacenter.WFMyDatacenterBoxStorageCreateDataset", false);

        }

        [HttpPut]
        public ApiResponse<bool> DeleteBoxStorageSnapshotAdmin(DTO.MyDatacenterBoxStorageDeleteSnapshotParameter request)
        {
            var response = new ApiResponse<bool>
            {
                Success = false
            };

            var apiRequest = Helper.GetApiRequest();

            if (apiRequest == null)
                return response;

            return ExecuteWorkflowEx<DTO.MyDatacenterBoxStorageDeleteSnapshotParameter, bool>(request, "Aruba.Workflow.ArubaWF.DcServices", "Aruba.Workflow.ArubaWF.DcServices.MyDatacenter.WFMyDatacenterBoxStorageDeleteSnapshot", false);

        }

        [HttpPut]
        public ApiResponse<bool> DeleteBoxStorageSnapshotTaskAdmin(DTO.MyDatacenterBoxStorageDeleteSnapshotTaskParameter request)
        {
            var response = new ApiResponse<bool>
            {
                Success = false
            };

            var apiRequest = Helper.GetApiRequest();

            if (apiRequest == null)
                return response;

            return ExecuteWorkflowEx<DTO.MyDatacenterBoxStorageDeleteSnapshotTaskParameter, bool>(request, "Aruba.Workflow.ArubaWF.DcServices", "Aruba.Workflow.ArubaWF.DcServices.MyDatacenter.WFMyDatacenterBoxStorageDeleteSnapshotTask", false);
        }

        [HttpPut]
        public ApiResponse<bool> EnableBoxStorageSnapshotTaskAdmin(DTO.MyDatacenterBoxStorageEnableSnapshotTaskParameter request)
        {
            var response = new ApiResponse<bool>
            {
                Success = false
            };

            var apiRequest = Helper.GetApiRequest();

            if (apiRequest == null)
                return response;

            return ExecuteWorkflowEx<DTO.MyDatacenterBoxStorageEnableSnapshotTaskParameter, bool>(request, "Aruba.Workflow.ArubaWF.DcServices", "Aruba.Workflow.ArubaWF.DcServices.MyDatacenter.WFMyDatacenterBoxStorageEnableSnapshotTask", false);

        }

        [HttpPut]
        public ApiResponse<bool> RestoreBoxStorageSnapshotAdmin(DTO.MyDatacenterBoxStorageRestoreSnapshotParameter request)
        {
            var response = new ApiResponse<bool>
            {
                Success = false
            };

            var apiRequest = Helper.GetApiRequest();

            if (apiRequest == null)
                return response;

            return ExecuteWorkflowEx<DTO.MyDatacenterBoxStorageRestoreSnapshotParameter, bool>(request, "Aruba.Workflow.ArubaWF.DcServices", "Aruba.Workflow.ArubaWF.DcServices.MyDatacenter.WFMyDatacenterBoxStorageRestoreSnapshot", false);

        }

        [HttpPut]
        public ApiResponse<bool> SpianaBoxStorageServiceAdmin(DTO.MyDatacenterBoxStorageSetServiceDisposedParameter request)
        {
            var response = new ApiResponse<bool>
            {
                Success = false
            };

            var apiRequest = Helper.GetApiRequest();

            if (apiRequest == null)
            { 
                return response; 
            }

            return ExecuteWorkflowEx<DTO.MyDatacenterBoxStorageSetServiceDisposedParameter, bool>(request, "Aruba.Workflow.ArubaWF.DcServices", "Aruba.Workflow.ArubaWF.DcServices.MyDatacenter.WFMyDatacenterBoxStorageSpianaService", false);

        }
        
        #endregion
    }
}
