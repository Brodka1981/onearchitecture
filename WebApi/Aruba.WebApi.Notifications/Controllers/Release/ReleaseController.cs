using RM = Aruba.Business.Notifications.Model.ReadModel;
using DTO = Aruba.Business.Notifications.Model.DTO;
using Aruba.WebApi.Notifications.Controllers.Common;
using Aruba.Workflow.WebApi.Entities;
using Aruba.Interfaces.Common;
using Aruba.Interfaces.Notifications.Model;
using Aruba.WebApi.Notifications.Controllers.Release.Validators;
using Aruba.WebApi.Notifications.Extensions;
using System.Web.Http;
using System;
using Aruba.Interfaces.Notifications.ScriptGenerator;
using System.Threading;
using System.Net.Http;
using System.Net;
using System.Net.Http.Headers;
using System.IO;
using System.Text;
using System.Net.Http.Formatting;

namespace Aruba.WebApi.Notifications.Controllers.Release
{
    public class ReleaseController : NotificationsControllerBase
    {
        /// <summary>
        /// Exports release SQL script.
        /// </summary>
        /// <param name="releaseName">The name of the release.</param>
        /// <returns>
        /// If status code is 200 (OK) the return is a stream with the content of the sql script.
        /// Otherwise the return content is a ApiResponse object containing the exception message.
        /// </returns>
        [HttpGet]
        public HttpResponseMessage ExportSql(string releaseName)
        {
            try
            {
                var scriptGenerator = new ScriptGenerator(releaseName);
                var createScriptResult = scriptGenerator.CreateScripts();

                var response = Request.CreateResponse();
                if (createScriptResult.Success)
                {                    
                    response.StatusCode = HttpStatusCode.OK;
                    var ms = new MemoryStream(Encoding.UTF8.GetBytes(createScriptResult.GeneratedScript));
                    response.Content = new StreamContent(ms);
                    response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/octect-stream");
                    response.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment");
                    response.Content.Headers.ContentDisposition.FileName = $"export_{releaseName}.sql";
                }
                else
                {
                    response.StatusCode = HttpStatusCode.InternalServerError;
                    var errorMsg = "Errors: \r\n" +
                        string.Join("\r\n", createScriptResult.Errors);
                    var apiResponse = new ApiResponse()
                    {
                        Success = false,
                        ExceptionMessage = errorMsg
                    };
                    response.Content = new ObjectContent<ApiResponse>(apiResponse, 
                        new JsonMediaTypeFormatter(), 
                        "application/json");
                }
                return response;
            }
            catch (Exception e)
            {
                var apiResponse = new ApiResponse()
                {
                    Success = false,
                    ExceptionMessage = e.Message
                };
                return Request.CreateResponse(HttpStatusCode.InternalServerError, apiResponse);
            }
        }

        /// <summary>
        /// Returns a paginated list of all releases.
        /// </summary>
        public ApiResponse<PaginatedResult<RM.Release>> GetReleases(int pageNum, int pageSize,
            string contains = null, 
            string serviceTypeCode = null,
            string notificationTypeCode = null,
            int? statusId = null,
            DateTime? releaseFrom = null,
            string sortBy = null,
            string sortMode = null)
        {
            return ExecuteAndCatch(() =>
            {
                ValidatePaginationAndSortingParameters<RM.Release>(pageNum, pageSize, sortBy, sortMode);

                var readModel = new NOTIFICATIONV2_ReadModelInterface(UserContext);
                var result = readModel.GetReleases(pageNum, pageSize, contains,
                    serviceTypeCode, notificationTypeCode, statusId, releaseFrom, sortBy, sortMode);
                return new ApiResponse<PaginatedResult<RM.Release>>
                {
                    Success = true,
                    Body = result
                };
            });
        }

        /// <summary>
        /// Returns all data of a specific release.
        /// </summary>
        public ApiResponse<RM.ReleaseDetails> GetReleaseDetails(string releaseName)
        {
            return ExecuteAndCatch(() =>
            {
                var readModel = new NOTIFICATIONV2_ReadModelInterface(UserContext);
                var result = readModel.GetReleaseDetails(releaseName: releaseName);
                return new ApiResponse<RM.ReleaseDetails>
                {
                    Success = true,
                    Body = result
                };
            });
        }

        /// <summary>
        /// Creates a new release.
        /// </summary>
        /// <param name="dto">a PostReleaseDTO object.</param>
        /// <returns>The id of the newly created release.</returns>
        public ApiResponse<int> PostRelease(DTO.PostRelease dto)
        {
            return ExecuteAndCatch(() =>
            {
                var wfResult = ExecuteWorkflow<DTO.PostRelease, RM.WFPostReleaseResult>(dto,
                    new PostReleaseValidator(this))
                    .ThrowExceptionIfFailed();

                return new ApiResponse<int>
                {
                    Success = true,
                    Body = wfResult.ReleaseId
                };
            });
        }

        /// <summary>
        /// Updates an existing release.
        /// </summary>
        /// <param name="dto">a PutReleaseDTO object.</param>
        public ApiResponse PutRelease(DTO.PutRelease dto)
        {
            return ExecuteAndCatch(() =>
            {
                ExecuteWorkflow<DTO.PutRelease, RM.WFPutReleaseResult>(dto,
                    new PutReleaseValidator(this))
                    .ThrowExceptionIfFailed();
            });
        }

        /// <summary>
        /// Deletes a release.
        /// </summary>
        /// <param name="releaseId">The release to delete.</param>
        [HttpDelete]
        public ApiResponse DeleteRelease(int releaseId)
        {
            return ExecuteAndCatch(() =>
            {
                var dto = new DTO.DeleteRelease
                {
                    ReleaseId = releaseId
                };                
                ExecuteWorkflow<DTO.DeleteRelease, RM.WFDeleteReleaseResult>(dto,
                    new DeleteReleaseValidator(this))
                    .ThrowExceptionIfFailed();
            });
        }

        /// <summary>
        /// Creates a new release notification.
        /// </summary>
        /// <param name="dto">a PostReleaseNotificationDTO object.</param>
        /// <returns>The id of the newly created release notification.</returns>
        public ApiResponse<int> PostReleaseNotification(DTO.PostReleaseNotification dto)
        {
            return ExecuteAndCatch(() =>
            {
                var wfResult = 
                ExecuteWorkflow<DTO.PostReleaseNotification, RM.WFPostReleaseNotificationResult>(dto, 
                    new PostReleaseNotificationValidator(this))
                        .ThrowExceptionIfFailed();

                return new ApiResponse<int>
                {
                    Success = true,
                    Body = wfResult.ReleaseNotificationId
                };
            });
        }

        /// <summary>
        /// Deletes a release notification.
        /// </summary>
        /// <param name="releaseNotificationId">The release notification to delete.</param>
        [HttpDelete]
        public ApiResponse DeleteReleaseNotification(int releaseNotificationId)
        {
            return ExecuteAndCatch(() =>
            {
                var dto = new DTO.DeleteReleaseNotification
                {
                    ReleaseNotificationId = releaseNotificationId
                };
                ExecuteWorkflow<DTO.DeleteReleaseNotification, RM.WFDeleteReleaseNotificationResult>(dto,
                    new DeleteReleaseNotificationValidator(this))
                    .ThrowExceptionIfFailed();
            });
        }
    }
}