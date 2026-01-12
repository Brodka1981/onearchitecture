using System.Collections.Generic;
using Aruba.WebApi.Notifications.Controllers.Common;
using RM = Aruba.Business.Notifications.Model.ReadModel;
using DTO = Aruba.Business.Notifications.Model.DTO;
using Aruba.Workflow.WebApi.Entities;
using Aruba.Interfaces.Notifications.Model;
using Aruba.Interfaces.Common;
using Aruba.WebApi.Notifications.Controllers.Snippets.Validators;
using Aruba.WebApi.Notifications.Extensions;
using System.Web.Http;

namespace Aruba.WebApi.Notifications.Controllers.Snippets
{
    public class SnippetsController : NotificationsControllerBase
    {
        /// <summary>
        /// Returns a list snippets.
        /// </summary>
        /// <param name="pageNum">Nr of the page.</param>
        /// <param name="pageSize">Nr of items per page.</param>
        /// <param name="contains">The keyword.</param>
        /// <param name="deleted">Include deleted snippets.</param>
        /// <param name="sortBy">
        /// Sort by:
        /// - SnippetID
        /// - SnippetName
        /// - Description
        /// - Deleted
        /// - CreatedOnUtc
        /// - CreatedBy
        /// - ModifiedOnUtc
        /// - ModifiedBy
        /// </param>
        /// <param name="sortMode">Sort mode (asc or desc).</param>
        public ApiResponse<PaginatedResult<RM.Snippet>> GetSnippets(int pageNum, int pageSize,
            string contains = null,
            bool? deleted = null,
            string sortBy = null,
            string sortMode = null)
        {
            return ExecuteAndCatch(() =>
            {
                ValidatePaginationAndSortingParameters<RM.Snippet>(pageNum, pageSize, sortBy, sortMode);

                var readModel = new NOTIFICATIONV2_ReadModelInterface(UserContext);
                var items = readModel.GetSnippets(pageNum, pageSize, contains, deleted, sortBy, sortMode);
                return new ApiResponse<PaginatedResult<RM.Snippet>>
                {
                    Success = true,
                    Body = items
                };
            });
        }

        /// <summary>
        /// Returns a specific snippet.
        /// </summary>
        /// <param name="snippetID">The snippet id.</param>
        public ApiResponse<RM.SnippetDetails> GetSnippet(int snippetID)
        {
            return ExecuteAndCatch(() =>
            {
                var readModel = new NOTIFICATIONV2_ReadModelInterface(UserContext);
                var masterTemplate = readModel.GetSnippet(snippetID);
                return new ApiResponse<RM.SnippetDetails>
                {
                    Success = true,
                    Body = masterTemplate
                };
            });
        }

        /// <summary>
        /// Returns the requested snippets. 
        /// </summary>
        /// <param name="snippetsNames">Snippets names.</param>
        public ApiResponse<List<RM.SnippetSummary>> GetSnippetsByName([FromUri]string[] snippetsNames)
        {
            return ExecuteAndCatch(() =>
            {
                var readModel = new NOTIFICATIONV2_ReadModelInterface(UserContext);
                var items = readModel.GetSnippetsByName(snippetsNames);
                return new ApiResponse<List<RM.SnippetSummary>>
                {
                    Success = true,
                    Body = items
                };
            });
        }

        /// <summary>
        /// Returns a list of notifications containing the specified snippet.
        /// </summary>
        /// <param name="pageNum">Nr of the page.</param>
        /// <param name="pageSize">Nr of items per page.</param>
        /// <param name="snippetID">The snippet to consider.</param>
        /// <param name="contains">The keyword.</param>
        /// <param name="type">The reference type (1 - NotificationTemplates, 2 - NotificationTemplatesDraft)</param>
        /// <param name="sortBy">
        /// Sort by:
        /// - NotificationID
        /// - LanguageID
        /// - ChannelID
        /// - ServiceTypeCode
        /// - NotificationTypeCode
        /// - StatusID
        /// - Description
        /// </param>
        /// <param name="sortMode">Sort mode (asc or desc).</param>
        public ApiResponse<PaginatedResult<RM.SnippetReference>> GetSnippetReferences(int pageNum, int pageSize,
            int snippetID,
            string contains = null,
            RM.SnippetReferenceType? type = null,
            string sortBy = null,
            string sortMode = null)
        {
            return ExecuteAndCatch(() =>
            {
                ValidatePaginationAndSortingParameters<RM.SnippetReference>(pageNum, pageSize, sortBy, sortMode);

                var readModel = new NOTIFICATIONV2_ReadModelInterface(UserContext);
                var items = readModel.GetSnippetReferences(snippetID, contains, type, sortBy, sortMode, pageNum, pageSize);
                return new ApiResponse<PaginatedResult<RM.SnippetReference>>
                {
                    Success = true,
                    Body = items
                };
            });
        }

        /// <summary>
        /// Returns a list of snippet versions.
        /// </summary>
        /// <param name="snippetID">The snippet id.</param>
        /// <param name="pageNum">Nr of the page.</param>
        /// <param name="pageSize">Nr of items per page.</param>
        public ApiResponse<PaginatedResult<RM.SnippetVersion>> GetSnippetVersions(int pageNum, int pageSize, int snippetID)
        {
            return ExecuteAndCatch(() =>
            {
                ValidatePaginationAndSortingParameters<RM.SnippetVersion>(pageNum, pageSize, sortBy: null, sortMode: null);

                var readModel = new NOTIFICATIONV2_ReadModelInterface(UserContext);
                var items = readModel.GetSnippetVersions(snippetID, pageNum, pageSize);
                return new ApiResponse<PaginatedResult<RM.SnippetVersion>>
                {
                    Success = true,
                    Body = items
                };
            });
        }

        /// <summary>
        /// Returns a specific version of a snippet.
        /// </summary>
        /// <param name="snippetHistoryID">The snippet history id.</param>
        public ApiResponse<RM.SnippetVersionDetails> GetSnippetVersion(int snippetHistoryID)
        {
            return ExecuteAndCatch(() =>
            {
                var readModel = new NOTIFICATIONV2_ReadModelInterface(UserContext);
                var snippetVersion = readModel.GetSnippetVersion(snippetHistoryID);
                return new ApiResponse<RM.SnippetVersionDetails>
                {
                    Success = true,
                    Body = snippetVersion
                };
            });
        }



        /// <summary>
        /// Creates a new snippet.
        /// </summary>
        /// <param name="dto">
        /// A DTO with the following fields:
        /// - SnippetName
        /// - Description
        /// - Snippet
        /// - Note
        /// </param>
        public ApiResponse PostSnippet(DTO.PostSnippet dto)
        {
            return ExecuteAndCatch(() =>
            {
                ExecuteWorkflow<DTO.PostSnippet, RM.WFPostSnippetResult>(dto,
                    new PostSnippetValidator(this))
                    .ThrowExceptionIfFailed();
            });
        }

        /// <summary>
        /// Updates an existing snippet.
        /// </summary>
        /// <param name="dto">
        /// A DTO with the following fields:
        /// - SnippetID
        /// - SnippetName
        /// - Description
        /// - Snippet
        /// - Note
        /// </param>
        public ApiResponse PutSnippet(DTO.PutSnippet dto)
        {
            return ExecuteAndCatch(() =>
            {
                ExecuteWorkflow<DTO.PutSnippet, RM.WFPutSnippetResult>(dto,
                    new PutSnippetValidator(this))
                    .ThrowExceptionIfFailed();
            });
        }

        /// <summary>
        /// Deletes an existing snippet.
        /// </summary>
        /// <param name="dto">
        /// A DTO with the following fields:
        /// - SnippetID
        /// - Note
        /// </param>
        [HttpPost]
        public ApiResponse DeleteSnippet(DTO.DeleteSnippet dto)
        {
            return ExecuteAndCatch(() =>
            {
                ExecuteWorkflow<DTO.DeleteSnippet, RM.WFDeleteSnippetResult>(dto,
                    new DeleteSnippetValidator(this))
                    .ThrowExceptionIfFailed();
            });
        }
    }
}