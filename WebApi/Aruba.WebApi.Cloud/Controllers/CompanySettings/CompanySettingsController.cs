using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;
using Aruba.Business.DTO.Enums;
using Aruba.Interfaces.ReadModel;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using DTO = Aruba.Business.DTO;

namespace Aruba.WebApi.Cloud.Controllers.CompanySettings
{
    public class CompanySettingsController : ApiControllerBase
    {
        public ApiResponse<ReadModel.CloudCompanySettings> GetCloudCompanySettings(int companyID)
        {
            var response = new ApiResponse<ReadModel.CloudCompanySettings>
            {
                Success = false
            };

            var apiRequest = Helper.GetApiRequest();

            if (apiRequest == null)
                return response;

            try
            {
                var readModel = new TECHNO_CLOUD_ReadModelInterface(UserContext);

                response.Body = readModel.GetCloudCompanySettings(companyID);
                response.Success = true;
            }
            catch (Exception ex)
            {
                return
                    new ApiResponse<ReadModel.CloudCompanySettings>(
                        MessageCodesCloud.ERR_CLOUD_GET_COMPANY_SETTINGS)
                    {
                        ExceptionMessage = ex.ToString()
                    };
            }

            return response;
        }

        /// <summary>
        /// Return the list of all settings for every root company 
        /// </summary>
        /// <returns>A list of CompanySetting</returns>
        [HttpGet]
        public ApiResponse<List<ReadModel.CloudCompanySettings>> GetCloudCompanySettings()
        {
            var response = new ApiResponse<List<ReadModel.CloudCompanySettings>>
            {
                Success = false
            };

            var apiRequest = Helper.GetApiRequest();

            if (apiRequest == null)
                return response;

            try
            {
                var readModel = new TECHNO_CLOUD_ReadModelInterface(UserContext);

                response.Body = readModel.GetCloudCompaniesSettings();
                response.Success = true;
            }
            catch (Exception ex)
            {
                return
                    new ApiResponse<List<ReadModel.CloudCompanySettings>>(
                        MessageCodesCloud.ERR_CLOUD_GET_COMPANY_SETTINGS)
                    {
                        ExceptionMessage = ex.ToString()
                    };
            }

            return response;
        }

        [HttpPost]
        public ApiResponse PostCloudCompanySettings([FromBody] List<DTO.CloudCompanySetting> cloudCompanySettings)
        {
            ApiResponse response;

            try
            {
                response = ExecuteWorkflow<List<DTO.CloudCompanySetting>, bool>(cloudCompanySettings);
            }
            catch (Exception ex)
            {
                return
                    new ApiResponse<ReadModel.CloudCompanySettings>(
                        MessageCodesCloud.ERR_CLOUD_POST_COMPANY_SETTINGS)
                    {
                        ExceptionMessage = ex.ToString()
                    };
            }

            return response;
        }

        [HttpPut]
        public ApiResponse PutCloudCompanySettings(List<DTO.CloudCompanySetting> cloudCompanySettings)
        {
            ApiResponse response;

            try
            {
                response = ExecuteWorkflow<List<DTO.CloudCompanySetting>, bool>(cloudCompanySettings);
            }
            catch (Exception ex)
            {
                return
                    new ApiResponse<ReadModel.CloudCompanySettings>(
                        MessageCodesCloud.ERR_CLOUD_PUT_COMPANY_SETTINGS)
                    {
                        ExceptionMessage = ex.ToString()
                    };
            }

            return response;
        }
    }
}