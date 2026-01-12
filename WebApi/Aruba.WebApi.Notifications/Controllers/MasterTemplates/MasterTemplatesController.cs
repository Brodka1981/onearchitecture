using System.Collections.Generic;
using Aruba.WebApi.Notifications.Controllers.Common;
using RM = Aruba.Business.Notifications.Model.ReadModel;
using DTO = Aruba.Business.Notifications.Model.DTO;
using Aruba.Workflow.WebApi.Entities;
using Aruba.Interfaces.Notifications.Model;
using Aruba.Interfaces.Common;
using Aruba.WebApi.Notifications.Controllers.MasterTemplates.Validators;
using Aruba.WebApi.Notifications.Extensions;
using System.Web.Http;
using System;
using Aruba.Interfaces.ReadModel;

namespace Aruba.WebApi.Notifications.Controllers.MasterTemplates
{
    public class MasterTemplatesController : NotificationsControllerBase
    {
        /// <summary>
        /// Returns a list of master templates basic info (id and name).
        /// </summary>
        public ApiResponse<List<RM.MasterTemplateBase>> GetMasterTemplatesBase()
        {
            return ExecuteAndCatch(() =>
            {
                var readModel = new NOTIFICATIONV2_ReadModelInterface(UserContext);
                var items = readModel.GetMasterTemplatesBase();
                return new ApiResponse<List<RM.MasterTemplateBase>>
                {
                    Success = true,
                    Body = items
                };
            });
        }


        /// <summary>
        /// Returns a list of master templates.
        /// </summary>
        /// <param name="pageNum">Nr of the page.</param>
        /// <param name="pageSize">Nr of items per page.</param>
        /// <param name="contains">The keyword.</param>
        /// <param name="statusID">The status ID.</param>
        /// <param name="wrong">Include wrong resources or snippets.</param>
        /// <param name="sortBy">
        /// Sort by:
        /// - MasterTemplateID
        /// - MasterTemplateName
        /// - Description
        /// - StatusID
        /// - CreatedOnUtc
        /// - CreatedBy
        /// - ModifiedOnUtc
        /// - ModifiedBy
        /// - WrongResources
        /// - WrongSnippets
        /// </param>
        /// <param name="sortMode">Sort mode (asc or desc).</param>
        public ApiResponse<PaginatedResult<RM.MasterTemplate>> GetMasterTemplates(int pageNum, int pageSize,
            string contains = null,
            int? statusID = null,
            bool? wrong = null,
            string sortBy = null,
            string sortMode = null)
        {
            return ExecuteAndCatch(() =>
            {
                ValidatePaginationAndSortingParameters<RM.MasterTemplate>(pageNum, pageSize, sortBy, sortMode);

                var readModel = new NOTIFICATIONV2_ReadModelInterface(UserContext);
                var items = readModel.GetMasterTemplates(contains, statusID, wrong, sortBy, sortMode, pageNum, pageSize);
                return new ApiResponse<PaginatedResult<RM.MasterTemplate>>
                {
                    Success = true,
                    Body = items
                };
            });
        }

        /// <summary>
        /// Returns a specific master template. 
        /// Either masterTemplateID or masterTemplateName must have a value.
        /// </summary>
        /// <param name="masterTemplateID">The master template id.</param>
        /// <param name="masterTemplateName">The master template name.</param>
        public ApiResponse<RM.MasterTemplateDetails> GetMasterTemplate(int? masterTemplateID = null, string masterTemplateName = null)
        {
            return ExecuteAndCatch(() =>
            {
                var readModel = new NOTIFICATIONV2_ReadModelInterface(UserContext);
                var masterTemplate = readModel.GetMasterTemplate(masterTemplateID, masterTemplateName);
                return new ApiResponse<RM.MasterTemplateDetails>
                {
                    Success = true,
                    Body = masterTemplate
                };
            });
        }

        /// <summary>
        /// Returns a master template references.
        /// </summary>
        /// <param name="pageNum">Nr of the page.</param>
        /// <param name="pageSize">Nr of items per page.</param>
        /// <param name="masterTemplateID">The id of the master template [required].</param>
        /// <param name="contains">The keyword.</param>
        /// <param name="type">The reference type (1 - NotificationTemplates, 2 - NotificationTemplatesDraft)</param>
        /// <param name="sortBy">
        /// Sort by:
        /// - NotificationTemplateDraftID
        /// - NotificationID
        /// - Type
        /// - LanguageID
        /// - ChannelID
        /// - ServiceTypeCode
        /// - NotificationTypeCode
        /// - StatusID
        /// - Description
        /// </param>
        /// <param name="sortMode">Sort mode (asc or desc).</param>
        public ApiResponse<PaginatedResult<RM.MasterTemplateReference>> GetMasterTemplateReferences(int pageNum, int pageSize, int masterTemplateID, 
            string contains = null, RM.MasterTemplateReferenceType? type = null, string sortBy = null, string sortMode = null)
        {
            return ExecuteAndCatch(() =>
            {
                ValidatePaginationAndSortingParameters<RM.MasterTemplateReference>(pageNum, pageSize, sortBy, sortMode);

                var readModel = new NOTIFICATIONV2_ReadModelInterface(UserContext);
                var items = readModel.GetMasterTemplateReferences(masterTemplateID, contains, type, sortBy, sortMode, pageNum, pageSize);
                return new ApiResponse<PaginatedResult<RM.MasterTemplateReference>>
                {
                    Success = true,
                    Body = items
                };
            });
        }

        /// <summary>
        /// Returns a list of master template versions.
        /// </summary>
        /// <param name="masterTemplateID">The master template id.</param>
        /// <param name="pageNum">Nr of the page.</param>
        /// <param name="pageSize">Nr of items per page.</param>
        public ApiResponse<PaginatedResult<RM.MasterTemplateVersion>> GetMasterTemplateVersions(int masterTemplateID, int pageNum, int pageSize)
        {
            return ExecuteAndCatch(() =>
            {
                ValidatePaginationAndSortingParameters<RM.MasterTemplateVersion>(pageNum, pageSize, sortBy: null, sortMode: null);

                var readModel = new NOTIFICATIONV2_ReadModelInterface(UserContext);
                var items = readModel.GetMasterTemplateVersions(masterTemplateID, pageNum, pageSize);
                return new ApiResponse<PaginatedResult<RM.MasterTemplateVersion>>
                {
                    Success = true,
                    Body = items
                };
            });
        }

        /// <summary>
        /// Returns a specific version of a master template.
        /// </summary>
        /// <param name="masterTemplateHistoryID">The master template history id.</param>
        public ApiResponse<RM.MasterTemplateVersionDetails> GetMasterTemplateVersion(int masterTemplateHistoryID)
        {
            return ExecuteAndCatch(() =>
            {
                var readModel = new NOTIFICATIONV2_ReadModelInterface(UserContext);
                var masterTemplateVersion = readModel.GetMasterTemplateVersion(masterTemplateHistoryID);
                return new ApiResponse<RM.MasterTemplateVersionDetails>
                {
                    Success = true,
                    Body = masterTemplateVersion
                };
            });
        }

        /// <summary>
        /// Creates a new master template.
        /// </summary>
        /// <param name="dto">
        /// A DTO with the following fields:
        /// - MasterTemplateName
        /// - Description
        /// - TemplateContent
        /// - Note
        /// </param>
        public ApiResponse PostMasterTemplate(DTO.PostMasterTemplate dto)
        {
            return ExecuteAndCatch(() =>
            {
                ExecuteWorkflow<DTO.PostMasterTemplate, RM.WFPostMasterTemplateResult>(dto,
                    new PostMasterTemplateValidator(this))
                    .ThrowExceptionIfFailed();
            });
        }

        /// <summary>
        /// Updates an existing master template.
        /// </summary>
        /// <param name="dto">
        /// A DTO with the following fields:
        /// - MasterTemplateID
        /// - MasterTemplateName
        /// - Description
        /// - TemplateContent
        /// - Note
        /// </param>
        public ApiResponse PutMasterTemplate(DTO.PutMasterTemplate dto)
        {
            return ExecuteAndCatch(() =>
            {
                ExecuteWorkflow<DTO.PutMasterTemplate, RM.WFPutMasterTemplateResult>(dto,
                    new PutMasterTemplateValidator(this))
                    .ThrowExceptionIfFailed();
            });
        }

        /// <summary>
        /// Deletes an existing master template.
        /// </summary>
        /// <param name="dto">
        /// A DTO with the following fields:
        /// - MasterTemplateID
        /// - Note
        /// </param>
        [HttpPost]
        public ApiResponse DeleteMasterTemplate(DTO.DeleteMasterTemplate dto)
        {
            return ExecuteAndCatch(() =>
            {
                ExecuteWorkflow<DTO.DeleteMasterTemplate, RM.WFDeleteMasterTemplateResult>(dto,
                    new DeleteMasterTemplateValidator(this))
                    .ThrowExceptionIfFailed();
            });
        }
    }
}