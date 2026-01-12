using Aruba.Interfaces.Common;
using Aruba.Interfaces.Notifications.Model;
using Aruba.WebApi.Notifications.Controllers.Common;
using Aruba.Workflow.WebApi.Entities;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using RM = Aruba.Business.Notifications.Model.ReadModel;


namespace Aruba.WebApi.Notifications.Controllers.DeliveryData
{
    public class DeliveryDataController : NotificationsControllerBase
    {
        /// <summary>
        /// Returns how many delivery data exist per status.
        /// <param name="startDate">The Start Date by which filter the results</param>
        /// </summary>
        public ApiResponse<List<RM.DeliveryDataSummary>> GetDeliveryDataSummary(DateTime startDate)
        {
            return ExecuteAndCatch(() =>
            {
                var readModel = new NOTIFICATIONV2_ReadModelInterface(UserContext);
                var items = readModel.GetDeliveryDataSummary(startDate);
                return new ApiResponse<List<RM.DeliveryDataSummary>>
                {
                    Success = true,
                    Body = items
                };
            });
        }

        /// <summary>
        /// Returns the SQL - MongoDB Sync status.
        /// </summary>
        public ApiResponse<RM.DataSyncOperation> GetDeliveryDataSyncOperation()
        {
            return ExecuteAndCatch(() =>
            {
                var readModel = new NOTIFICATIONV2_ReadModelInterface(UserContext);
                var item = readModel.GetDataSyncOperation();
                return new ApiResponse<RM.DataSyncOperation>
                {
                    Success = true,
                    Body = item
                };
            });
        }

        /// <summary>
        /// Performs a search among delivery data.
        /// All filters are optional except for pageSize.
        /// </summary>
        /// <param name="pageSize">Nr of items per page.</param>
        /// <param name="sortMode">Sort mode (asc or desc).</param>
        /// <param name="referenceID">Last search ID for query more results.</param>
        /// <param name="recipient">The recipient.</param>
        /// <param name="serviceTypeCode">The service type code.</param>
        /// <param name="notificationTypeCode">The notification type code.</param>
        /// <param name="customerId">The customer id.</param>
        /// <param name="companyId">The company id.</param>
        /// <param name="channelId">The channel id.</param>
        /// <param name="statusId">The status id.</param>
        /// <param name="languageId">The language id.</param>
        /// <param name="orderId">The order id.</param>
        /// <param name="serviceId">The service id.</param>
        /// <param name="contractCode">The contract code.</param>
        /// <param name="uniqueContextCode">The unique context code.</param>
        /// <param name="startDate">The Start Date by which filter the results (optional)</param>
        /// <param name="endDate">The End Date by which filter the results (optional)</param>
        /// <returns>Paginated list of delivery data.</returns>
        public ApiResponse<List<RM.DeliveryData>> GetDeliveryDataByReferenceID(int pageSize, string sortMode, long? referenceID = null, string recipient = null,
            string serviceTypeCode = null, string notificationTypeCode = null, int? customerId = null, int? companyId = null,
            int? channelId = null, int? statusId = null, int? languageId = null, string orderId = null, int? serviceId = null,
            string contractCode = null, string uniqueContextCode = null, DateTime? startDate = null, DateTime? endDate = null)
        {
            return ExecuteAndCatch(() =>
            {
                var readModel = new NOTIFICATIONV2_ReadModelInterface(UserContext);

                ValidateSortMode(sortMode);

                var result = readModel.GetDeliveryDataByReferenceID(
                    checkScope: false,
                    userName: null,
                    pageSize: pageSize,
                    sortMode: sortMode,
                    referenceID: referenceID,
                    recipient: recipient,
                    serviceTypeCode: serviceTypeCode,
                    notificationTypeCode: notificationTypeCode,
                    customerId: customerId,
                    companyId: companyId,
                    channelId: channelId,
                    statusId: statusId,
                    languageId: languageId,
                    orderId: orderId,
                    serviceId: serviceId,
                    contractCode: contractCode,
                    uniqueContextCode: uniqueContextCode,
                    startDate: startDate,
                    endDate: endDate);

                return new ApiResponse<List<RM.DeliveryData>>
                {
                    Success = true,
                    Body = result
                };
            });
        }

        /// <summary>
        /// Performs a search among delivery data (for NotificationAdmin Users).
        /// All filters are optional except for pageSize.
        /// </summary>
        /// <param name="pageSize">Nr of items per page.</param>
        /// <param name="sortMode">Sort mode (asc or desc).</param>
        /// <param name="referenceID">Last search ID for query more results.</param>
        /// <param name="recipient">The recipient.</param>
        /// <param name="serviceTypeCode">The service type code.</param>
        /// <param name="notificationTypeCode">The notification type code.</param>
        /// <param name="customerId">The customer id.</param>
        /// <param name="companyId">The company id.</param>
        /// <param name="channelId">The channel id.</param>
        /// <param name="statusId">The status id.</param>
        /// <param name="languageId">The language id.</param>
        /// <param name="orderId">The order id.</param>
        /// <param name="serviceId">The service id.</param>
        /// <param name="contractCode">The contract code.</param>
        /// <param name="uniqueContextCode">The unique context code.</param>
        /// <param name="startDate">The Start Date by which filter the results (optional)</param>
        /// <param name="endDate">The End Date by which filter the results (optional)</param>
        /// <returns>Paginated list of delivery data.</returns>
        public ApiResponse<List<RM.DeliveryData>> GetScopedDeliveryDataByReferenceID(int pageSize, string sortMode, long? referenceID = null, string recipient = null,
            string serviceTypeCode = null, string notificationTypeCode = null, int? customerId = null, int? companyId = null,
            int? channelId = null, int? statusId = null, int? languageId = null, string orderId = null, int? serviceId = null,
            string contractCode = null, string uniqueContextCode = null, DateTime? startDate = null, DateTime? endDate = null)
        {
            return ExecuteAndCatch(() =>
            {
                var readModel = new NOTIFICATIONV2_ReadModelInterface(UserContext);

                ValidateSortMode(sortMode);

                var result = readModel.GetDeliveryDataByReferenceID(
                    checkScope: true,
                    userName: UserContext.UserName,
                    pageSize: pageSize,
                    sortMode: sortMode,
                    referenceID: referenceID,
                    recipient: recipient,
                    serviceTypeCode: serviceTypeCode,
                    notificationTypeCode: notificationTypeCode,
                    customerId: customerId,
                    companyId: companyId,
                    channelId: channelId,
                    statusId: statusId,
                    languageId: languageId,
                    orderId: orderId,
                    serviceId: serviceId,
                    contractCode: contractCode,
                    uniqueContextCode: uniqueContextCode,
                    startDate: startDate,
                    endDate: endDate);

                return new ApiResponse<List<RM.DeliveryData>>
                {
                    Success = true,
                    Body = result
                };
            });
        }

        /// <summary>
        /// Performs a search among delivery data.
        /// All filters are optional except for pageNum and pageSize.
        /// </summary>
        /// <param name="pageNum">Nr of the page.</param>
        /// <param name="pageSize">Nr of items per page.</param>
        /// <param name="recipient">The recipient.</param>
        /// <param name="serviceTypeCode">The service type code.</param>
        /// <param name="notificationTypeCode">The notification type code.</param>
        /// <param name="customerId">The customer id.</param>
        /// <param name="companyId">The company id.</param>
        /// <param name="channelId">The channel id.</param>
        /// <param name="statusId">The status id.</param>
        /// <param name="languageId">The language id.</param>
        /// <param name="orderId">The order id.</param>
        /// <param name="serviceId">The service id.</param>
        /// <param name="contractCode">The contract code.</param>
        /// <param name="uniqueContextCode">The unique context code.</param>
        /// <param name="startDate">The Start Date by which filter the results (optional)</param>
        /// <param name="endDate">The End Date by which filter the results (optional)</param>
        /// <param name="sortBy">
        /// Sort by:
        /// - NotificationEventID
        /// - DeliveryDataID
        /// - ServiceTypeCode
        /// - NotificationTypeCode
        /// - Priority
        /// - StatusID
        /// - ChannelID
        /// - FormatID
        /// - LanguageID
        /// - LanguageIsoCode
        /// - CustomerID
        /// - CompanyID
        /// - OrderID
        /// - ServiceID
        /// - Sender
        /// - Recipient
        /// - MaxRetries
        /// - Retries
        /// - ParentMessageID
        /// - CreatedOnUtc
        /// - CreatedBy
        /// - ModifiedOnUtc
        /// - ModifiedBy
        /// - ContractCode
        /// - UniqueContextCode
        /// </param>
        /// <param name="sortMode">Sort mode (asc or desc).</param>
        /// <returns>Paginated list of delivery data.</returns>
        public ApiResponse<PaginatedResult<RM.DeliveryData>> GetDeliveryData(int pageNum, int pageSize, string recipient = null,
            string serviceTypeCode = null, string notificationTypeCode = null, int? customerId = null, int? companyId = null,
            int? channelId = null, int? statusId = null, int? languageId = null, string orderId = null, int? serviceId = null,
            string contractCode = null, string uniqueContextCode = null, DateTime? startDate = null, DateTime? endDate = null,
            string sortBy = null, string sortMode = null)
        {
            return ExecuteAndCatch(() =>
            {
                var readModel = new NOTIFICATIONV2_ReadModelInterface(UserContext);

                ValidatePaginationAndSortingParameters<RM.DeliveryData>(pageNum, pageSize, sortBy, sortMode,
                    excludedFields: new Expression<Func<RM.DeliveryData, object>>[] { dd => dd.TemplatedTitle, dd => dd.LanguageIsoCode });

                var result = readModel.GetDeliveryData(
                    pageNum: pageNum,
                    pageSize: pageSize,
                    recipient: recipient,
                    serviceTypeCode: serviceTypeCode,
                    notificationTypeCode: notificationTypeCode,
                    customerId: customerId,
                    companyId: companyId,
                    channelId: channelId,
                    statusId: statusId,
                    languageId: languageId,
                    orderId: orderId,
                    serviceId: serviceId,
                    contractCode: contractCode,
                    uniqueContextCode: uniqueContextCode,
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

        public ApiResponse<PaginatedResult<RM.DeliveryData>> GetScopedDeliveryData(int pageNum, int pageSize, string recipient = null,
            string serviceTypeCode = null, string notificationTypeCode = null, int? customerId = null, int? companyId = null,
            int? channelId = null, int? statusId = null, int? languageId = null, string orderId = null, int? serviceId = null,
            string contractCode = null, string uniqueContextCode = null, DateTime? startDate = null, DateTime? endDate = null,
            string sortBy = null, string sortMode = null)
        {
            return ExecuteAndCatch(() =>
            {
                var readModel = new NOTIFICATIONV2_ReadModelInterface(UserContext);

                ValidatePaginationAndSortingParameters<RM.DeliveryData>(pageNum, pageSize, sortBy, sortMode,
                    excludedFields: new Expression<Func<RM.DeliveryData, object>>[] { dd => dd.TemplatedTitle, dd => dd.LanguageIsoCode });

                var result = readModel.GetScopedDeliveryData(
                    pageNum: pageNum,
                    pageSize: pageSize,
                    userName: UserContext.UserName,
                    recipient: recipient,
                    serviceTypeCode: serviceTypeCode,
                    notificationTypeCode: notificationTypeCode,
                    customerId: customerId,
                    companyId: companyId,
                    channelId: channelId,
                    statusId: statusId,
                    languageId: languageId,
                    orderId: orderId,
                    serviceId: serviceId,
                    contractCode: contractCode,
                    uniqueContextCode: uniqueContextCode,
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
        /// Returns the details of a specific delivery data.
        /// </summary>
        /// <param name="deliveryDataID">The delivery data id.</param>
        public ApiResponse<RM.DeliveryDataDetails> GetDeliveryDataDetails(long deliveryDataID)
        {
            return ExecuteAndCatch(() =>
            {
                var readModel = new NOTIFICATIONV2_ReadModelInterface(UserContext);
                var item = readModel.GetDeliveryDataDetails(deliveryDataID);
                return new ApiResponse<RM.DeliveryDataDetails>
                {
                    Success = true,
                    Body = item
                };
            });
        }

        public ApiResponse<RM.DeliveryDataDetails> GetScopedDeliveryDataDetails(long deliveryDataID)
        {
            return ExecuteAndCatch(() =>
            {
                var readModel = new NOTIFICATIONV2_ReadModelInterface(UserContext);
                var item = readModel.GetScopedDeliveryDataDetails(deliveryDataID, UserContext.UserName);
                return new ApiResponse<RM.DeliveryDataDetails>
                {
                    Success = true,
                    Body = item
                };
            });
        }
    }
}