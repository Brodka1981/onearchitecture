using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.Business.ReadModel;
using Aruba.Business.ReadModel.TECHNORAIL.CloudDcs.Bundle;
using Aruba.Interfaces.Common.CloudDcs;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Entities;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace Aruba.WebApi.DcService.Controllers.CloudDcs
{
    public class CloudDcsBundlesController : CloudDcsBaseController
    {
        [HttpGet]
        public ApiResponse<CloudDcsPaginatedList<CloudDcsBundleContent>> GetList(string bundleType = null, string searchString = null, string sortBy = null, string sortMode = null, int? pageSize = null, int? offset = null)
        {

            var response = new ApiResponse<CloudDcsPaginatedList<CloudDcsBundleContent>>
            {
                Success = false
            };

            try
            {
                var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);
                response.Body = readModel.GetCloudDcsBundles(bundleType, searchString, sortBy, sortMode, pageSize, offset);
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

        [HttpGet]
        public ApiResponse<List<CloudDcsBundleConfiguration>> GetAvailableModels(string bundleType)
        {

            var response = new ApiResponse<List<CloudDcsBundleConfiguration>>
            {
                Success = false
            };

            try
            {
                var commReadModel = new COMM_ReadModelInterface(UserContext);

                var priceListCode = "";
                //if the currently logged user is bound to a custom pricelist and this is not expired and it is possible to do purchases, then retrieve the custom pricelist code and use this pricelist to execute the check for the products
                var customPriceListInfo = commReadModel.GetCustomPriceListInfoByUser(UserContext.UserName, "DED-SRV");

                priceListCode = customPriceListInfo?.PriceListCode ?? commReadModel.GetPriceListValidInDate("ARUBA", "DED-SRV", DateTime.Now).PriceListCode;

                if (string.IsNullOrWhiteSpace(priceListCode))
                {
                    throw new CloudDcsException(MessageCodesCloudDcs.ERR_CLOUDDCS_PRICELIST_NOTFOUND);
                }

                var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);
                response.Body = readModel.GetCloudDcsBundleConfigurations(bundleType, priceListCode);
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

        [HttpGet]
        public ApiResponse<CloudDcsBundleDetails> GetDetail(int Id, string searchString = null, string sortBy = null, string sortMode = null, int? pageSize = null, int? offset = null, bool calculatePrices = false)
        {

            var response = new ApiResponse<CloudDcsBundleDetails>
            {
                Success = false
            };

            try
            {
                var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);
                response.Body = readModel.GetCloudDcsBundleDetails(Id, searchString, sortBy, sortMode, pageSize, offset, calculatePrice: calculatePrices);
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

        [HttpGet]
        public ApiResponse<CloudDcsBundleConfigurationContent> GetBundleConfiguration(string bundleConfigurationCode)
        {

            var response = new ApiResponse<CloudDcsBundleConfigurationContent>
            {
                Success = false
            };

            try
            {
                var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);
                response.Body = readModel.GetCloudDcsBundleConfigurationContent(bundleConfigurationCode);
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

        //route: CloudDcsBundles/SetAutoRenew
        [HttpPost]
        public ApiResponse<bool> PostSetAutoRenew([FromBody] CloudDcsSetAutoRenewParameter par)
        {
            ApiResponse<bool> response = new ApiResponse<bool>() { Success = false, Body = false };

            try
            {
                var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);
                var BundleDetails = readModel.GetCloudDcsBundleDetails(par.Id.Value, calculatePrice:false);

                List<CloudDcsSetAutoRenewParameterList> parameterList = new List<CloudDcsSetAutoRenewParameterList>();

                BundleDetails.BundleContent.ForEach(service => parameterList.Add(new CloudDcsSetAutoRenewParameterList()
                {
                    Id = service.ServiceID,
                    moduleType = (MyDatacenterAutoRenewModuleType)service.ServiceType,
                    DeviceId = par.DeviceId,
                    DeviceType = par.DeviceType,
                    EnableAutoRenew = par.EnableAutoRenew,
                    FrequencyDuration = par.FrequencyDuration
                }));

                foreach (var parameters in parameterList)
                {
                    var validator = new CloudDcsSetAutoRenewValidator(this, (MyDatacenterModuleType)parameters.moduleType);
                    validator.Validate(parameters);
                }

                response = CloudDcsSetAutoRenew(parameterList);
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

        [HttpPost]
        public ApiResponse<bool> PostSetCustomName([FromBody] CloudDcsSetCustomName request)
        {
            ApiResponse<bool> response = new ApiResponse<bool>() { Body = false };

            try
            {
                var tReadModel = new TECHNO_SERV_ReadModelInterface(UserContext);
                var BundleDetails = tReadModel.GetCloudDcsBundleDetails(request.Id, calculatePrice: false);

                BundleDetails.BundleContent.ForEach(service =>
                    tReadModel.EnsureServiceOwnership(service.ServiceID, (MyDatacenterModuleType)service.ServiceType)
                );

                var workflowParam = new CloudDcsSetServiceCustomNameParameter(request, MyDatacenterModuleType.Project);
                response = ExecuteWorkflowEx<CloudDcsSetServiceCustomNameParameter, bool>(
                        workflowParam, 
                        "Aruba.Workflow.ArubaWF.DcServices", 
                        "Aruba.Workflow.ArubaWF.DcServices.CloudDcs.WFCloudDcsSetServiceCustomName", 
                        false);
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
    }
}