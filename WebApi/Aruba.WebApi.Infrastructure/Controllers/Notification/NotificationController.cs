using System;
using System.Linq.Expressions;
using System.Web.Http;
using Aruba.Business.Infrastructure.Model.Common;
using Aruba.Interfaces.Infrastructure.Model;
using Aruba.WebApi.Infrastructure.Controllers.Common;
using Aruba.Workflow.WebApi.Entities;
using RM = Aruba.Business.Infrastructure.Model.ReadModel.Notification;
using DTO = Aruba.Business.Infrastructure.Model.DTO;
using Aruba.WebApi.Infrastructure.Controllers.Notification.Validators;
using Aruba.WebApi.Infrastructure.Extensions;
using System.Collections.Generic;
using Aruba.Interfaces.Common;

namespace Aruba.WebApi.Infrastructure.Controllers.Notification
{
    public class NotificationController : InfrastructureControllerBase
    {
        #region Operations

        /// <summary>
        /// Get notifications templates
        /// </summary>
        /// <param name="pageNum">The page number to retrieve (the first page is 1).</param>
        /// <param name="pageSize">The maximum page size.</param>
        /// <param name="contains">A text used to search into Description, CreatedBy, ModifiedBy or ServiceTypeName fields (optional).</param>
        /// <param name="companyId">The company ID by which filter the results (optional).</param>
        /// <param name="productId">The product ID by which filter the results (optional).</param>
        /// <param name="languageId">The language ID by which filter the results (optional).</param>
        /// <param name="channelId">The channel ID by which filter the results (optional).</param>
        /// <param name="sortBy">The field on which order the result. 
        /// This parameter can assume only the following values, case invariants: 
        /// NotificationID, 
        /// Description,
        /// CompanyID, 
        /// NotificationTypeID,
        /// ProductFamilyID,
        /// ProductID,
        /// CreatedOnUtc,
        /// CreatedBy,
        /// ModifiedOnUtc,
        /// ModifiedBy,
        /// ServiceTypeID,
        /// ServiceTypeName,
        /// BrandID,
        /// DefaultSender,
        /// LanguageID,
        /// ChannelID.
        /// Any other values are invalid.
        /// </param>
        /// <param name="sortMode">
        /// The sort mode. 
        /// Specify "ASC" for ascending order or "DESC" for descending order (case invariants). 
        /// Any other values are invalid.
        /// </param>
        /// <returns>Paginated list of notifications templates</returns>
        public ApiResponse<PaginatedResult<RM.Template>> GetTemplates(int pageNum, int pageSize, string contains = null, int? companyId = null, int? productId = null,
            int? languageId = null, int? channelId = null, string sortBy = null, string sortMode = null)
        {
            return ExecuteAndCatch(() =>
            {
                var readModel = new NOTIFICATION_ReadModelInterface(UserContext);

                ValidatePaginationAndSortingParameters<RM.Template>(pageNum, pageSize, sortBy, sortMode);

                var result = readModel.GetTemplates(pageNum, pageSize, contains, companyId, productId, languageId, channelId, sortBy, sortMode);

                return new ApiResponse<PaginatedResult<RM.Template>>
                {
                    Success = true,
                    Body = result
                };

            });
        }

        /// <summary>
        /// Gets a single notification's template.
        /// </summary>
        /// <param name="notificationId">The id of the notification (required).</param>
        /// <param name="languageId">The id of the language (required).</param>
        /// <param name="channelId">The id of the channel (required).</param>
        /// <returns>Returns a specific notification's template.</returns>
        public ApiResponse<RM.NotificationTemplate> GetTemplateDetails(int notificationId, int languageId, int channelId)
        {
            return ExecuteAndCatch(() =>
            {
                var readModel = new NOTIFICATION_ReadModelInterface(UserContext);
                var notificationTemplate = readModel.GetTemplateDetails(notificationId, languageId, channelId);

                return new ApiResponse<RM.NotificationTemplate>
                {
                    Success = true,
                    Body = notificationTemplate
                };
            });
        }

        /// <summary>
        /// Gets notifications delivery data.
        /// </summary>
        /// <param name="pageNum">The page number to retrieve (the first page is 1).</param>
        /// <param name="pageSize">The maximum page size.</param>
        /// <param name="contains">A text used to search into Recipient, Sender or Title fields (optional).</param>
        /// <param name="channelId">The channel ID by which filter the results (optional).</param>
        /// <param name="statusId">The status ID by which filter the results (optional).</param>
        /// <param name="languageId">The language ID by which filter the results (optional).</param>
        /// <param name="orderId">The order ID by which filter the results (optional).</param>
        /// <param name="serviceId">The service ID by which filter the results (optional).</param>
        /// <param name="serviceTypeId">The Service Type by which filter the results (optional)</param>
        /// <param name="startDate">The Start Date by which filter the results (optional)</param>
        /// <param name="endDate">The End Date by which filter the results (optional)</param>
        /// <param name="sortBy">The field on which order the result. 
        /// This parameter can assume only the following values, case invariants: 
        /// ID,					
        /// NotificationEventID,
        /// StatusID,	
        /// ChannelID,				
        /// Recipient,				
        /// Sender,
        /// CreatedOnUtc,			
        /// ModifiedOnUtc,			
        /// IsCopy,	
        /// LanguageID.
        /// Any other values are invalid.
        /// </param>
        /// <param name="sortMode">
        /// The sort mode. 
        /// Specify "ASC" for ascending order or "DESC" for descending order (case invariants). 
        /// Any other values are invalid.
        /// </param>
        /// <returns></returns>
        public ApiResponse<PaginatedResult<RM.DeliveryData>> GetDeliveryData(int pageNum, int pageSize, string contains = null,
            int? channelId = null, int? statusId = null, int? languageId = null, int? orderId = null, 
            int? serviceId = null, int? serviceTypeId = null, DateTime? startDate = null, DateTime? endDate = null, string sortBy = null, string sortMode = null)
        {
            return ExecuteAndCatch(() =>
            {
                var readModel = new NOTIFICATION_ReadModelInterface(UserContext);

                ValidatePaginationAndSortingParameters<RM.DeliveryData>(pageNum, pageSize, sortBy, sortMode,
                    excludedFields: new Expression<Func<RM.DeliveryData, object>>[] { dd => dd.Title },
                    includeFields: new Expression<Func<RM.DeliveryData, object>>[] { dd => dd.Sender, dd => dd.Recipient });

                var result = readModel.GetDeliveryData(
                    pageNum: pageNum,
                    pageSize: pageSize,
                    contains: contains,
                    channelId: channelId,
                    statusId: statusId,
                    languageId: languageId,
                    orderId: orderId,
                    serviceId: serviceId,
                    serviceTypeId: serviceTypeId,
                    startDate: startDate,
                    endDate: endDate,
                    sortBy: sortBy,
                    sortMode: sortMode);

                return new ApiResponse<PaginatedResult<RM.DeliveryData>>
                {
                    Success = true,
                    Body = result
                };
            });
        }

        /// <summary>
        /// Gets delivery data details.
        /// </summary>
        /// <param name="deliveryDataId">The id of the delivery data (required)</param>
        /// <returns>Title and Content of the delivery data</returns>
        public ApiResponse<RM.DeliveryDataDetails> GetDeliveryDataDetails(Guid deliveryDataId)
        {
            return ExecuteAndCatch(() =>
            {
                var readModel = new NOTIFICATION_ReadModelInterface(UserContext);
                var result = readModel.GetDeliveryDataDetails(deliveryDataId);
                return new ApiResponse<RM.DeliveryDataDetails>
                {
                    Success = true,
                    Body = result
                };
            });
        }

        /// <summary>
        /// Gets the values for the lookups.
        /// </summary>
        /// <returns>Returns all the values for the lookups.</returns>
        public ApiResponse<RM.LookupValues> GetLookupValues()
        {
            return ExecuteAndCatch(() =>
            {
                var readModel = new NOTIFICATION_ReadModelInterface(UserContext);
                var lookupValues = readModel.GetLookupValues();
                return new ApiResponse<RM.LookupValues>
                {
                    Success = true,
                    Body = lookupValues
                };
            });
        }

        /// <summary>
        /// Update a notification's template.
        /// </summary>
        /// <param name="value">
        /// A PutTemplate object containing:
        /// NotificationId: is the id of the notification to be updated.
        /// LanguageId: is the id of the notification's language.
        /// ChannelId: is the id of the notification's channel.
        /// TemplateTile: the new notification's title.
        /// TemplateContent: the new notification's content.
        /// </param>
        public ApiResponse PutTemplate([FromBody] DTO.Notification.PutTemplate value)
        {
            return ExecuteAndCatch(() =>
            {
                var putTemplateInternal = new DTO.Notification.PutTemplateInternal(value);
                ExecuteWorkflow<DTO.Notification.PutTemplateInternal, bool>(putTemplateInternal, new PutTemplateValidator(this))
                    .ThrowExceptionIfFailed();
            });
        }

        /// <summary>
        /// Returns the amount of delivery data per status.
        /// </summary>
        /// <param name="startDate">The Start Date by which filter the results</param>
        /// <returns>A list of DeliveryDataSummary objects.</returns>
        public ApiResponse<List<RM.DeliveryDataSummary>> GetDeliveryDataSummary(DateTime startDate)
        {
            return ExecuteAndCatch(() =>
            {
                var readModel = new NOTIFICATION_ReadModelInterface(UserContext);
                var summary = readModel.GetDeliveryDataSummary(startDate);
                return new ApiResponse<List<RM.DeliveryDataSummary>>
                {
                    Success = true,
                    Body = summary
                };
            });
        }

        /// <summary>
        /// Returns progress status of DeliveryData Sync Operation
        /// </summary>
        /// <returns>DeliveryDataSyncOperation object</returns>
        public ApiResponse<RM.DeliveryDataSyncOperation> GetDeliveryDataSyncOperation()
        {
            return ExecuteAndCatch(() =>
            {
                var readModel = new NOTIFICATION_ReadModelInterface(UserContext);
                var result = readModel.GetDeliveryDataSyncOperation();
                return new ApiResponse<RM.DeliveryDataSyncOperation>
                {
                    Success = true,
                    Body = result
                };
            });
        }

        #endregion
    }
}