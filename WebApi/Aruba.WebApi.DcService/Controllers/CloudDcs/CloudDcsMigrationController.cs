using Aruba.Business.DTO;
using Aruba.Business.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using DTO = Aruba.Business.DTO;

namespace Aruba.WebApi.DcService.Controllers.CloudDcs
{
    public class CloudDcsMigrationController : ApiControllerBase
    {

        [HttpPost]
        //public ApiResponse<CloudDcsMigrationResult> MigrateAccounts([FromBody] DTO.CloudDcsMigrationParameter migrationParams)
        //{
        //    //set response
        //    var response = new ApiResponse<CloudDcsMigrationResult>
        //    {
        //        Success = false
        //    };

        //    //check if accounts to migrate are passed
        //    if (migrationParams.Logins.Count() == 0)
        //    {
        //        response.SetMessageCode(MessageCodesCloudDcs.ERR_CLOUDDCS_NOLOGIN_TOMIGRATE);
        //        //response.ExceptionMessage="NO ACCOUNTS TO MIGRATE";
        //        return new ApiResponse<CloudDcsMigrationResult>() { Success = false, Body = null };
        //    }

        //    //check params
        //    var workflowParam = migrationParams;
        //    //call workflow

        //    try
        //    {
        //        response = ExecuteWorkflowEx<DTO.CloudDcsMigrationParameter, CloudDcsMigrationResult>(workflowParam, "Aruba.Workflow.ArubaWF.DcServices", "Aruba.Workflow.ArubaWF.DcServices.CloudDcs.WFCloudDcsMigrationAccounts", migrationParams.IsAsync);
        //    }
        //    catch (WorkflowOperationException ex)
        //    {
        //        response.SetMessageCode(ex.MessageCode);
        //        response.ExceptionMessage = ex.ToString();
        //    }
        //    catch (Exception ex)
        //    {
        //        response.SetMessageCode(MessageCodesCloudDcs.ERR_CLOUDDCS_GENERIC);
        //        response.ExceptionMessage = ex.ToString();
        //    }
        //    //return if synch
        //    return new ApiResponse<CloudDcsMigrationResult>() {Success = true , Body = response.Body, IsAsync = migrationParams.IsAsync };

        //}

        public ApiResponse<List<CloudDcsMigrationStatus>> MigrateAccounts([FromBody] DTO.CloudDcsMigrationParameter migrationParams)
        {
            //set response
            var response = new ApiResponse<List<CloudDcsMigrationStatus>>
            {
                Success = false
            };

            //check if accounts to migrate are passed
            if (migrationParams.Logins != null &&  migrationParams.Logins.Count() == 0)
            {
                response.SetMessageCode(MessageCodesCloudDcs.ERR_CLOUDDCS_NOLOGIN_TOMIGRATE);
                //response.ExceptionMessage="NO ACCOUNTS TO MIGRATE";
                return new ApiResponse<List<CloudDcsMigrationStatus>>() { Success = false, Body = new List<CloudDcsMigrationStatus>() };
            }

            //check params
            var workflowParam = migrationParams.Logins;
            //call workflow

            try
            {
                response = ExecuteWorkflowEx<List<string>, List<CloudDcsMigrationStatus>>(workflowParam, "Aruba.Workflow.ArubaWF.DcServices", "Aruba.Workflow.ArubaWF.DcServices.CloudDcs.WFCloudDcsMigrationAccounts", migrationParams.IsAsync);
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

            //return if synch
            return new ApiResponse<List<CloudDcsMigrationStatus>>() { Success = true, Body = response.Body, IsAsync = migrationParams.IsAsync };

        }

    }
}
