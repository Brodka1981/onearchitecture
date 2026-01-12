using Aruba.Business.Infrastructure.Model.ReadModel.ServiceExpiry;
using Aruba.Interfaces.Common;
using Aruba.Interfaces.Infrastructure.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.WebApi.Infrastructure.Controllers.Common;
using Aruba.WebApi.Infrastructure.Controllers.ServiceExpiry.Validators;
using Aruba.WebApi.Infrastructure.Extensions;
using Aruba.Workflow.WebApi.Entities;
using System;
using System.Web.Http;
using DTO = Aruba.Business.Infrastructure.Model.DTO.ServiceExpiry;
using RM = Aruba.Business.Infrastructure.Model.ReadModel.ServiceExpiry;

namespace Aruba.WebApi.Infrastructure.Controllers.ServiceExpiry
{
    public class ServiceExpiryController : InfrastructureControllerBase
    {
        #region Configurations

        /// <summary>
        /// Performs a search among service expiry configurations
        /// </summary>
        /// <param name="pageNum">Nr of the page.</param>
        /// <param name="pageSize">Nr of items per page.</param>
        /// <param name="contains">The keyword.</param>
        /// <param name="sortBy">
        /// Sort by:
        /// - ProductCode
        /// - ProductName
        /// - ProductType
        /// - UserDataSourceType
        /// - UserDataSourceIdentifier
        /// - ServiceDataSourceType
        /// - ServiceDataSourceIdentifier
        /// - DefaultLanguageCode
        /// </param>
        /// <param name="sortMode">Sort mode (asc or desc).</param>
        /// <returns>Paginated list of configurations.</returns>
        public ApiResponse<PaginatedResult<ServiceExpiryConfiguration>> GetConfigurations(
            int pageNum, int pageSize,
            string contains = null,
            string sortBy = null,
            string sortMode = null)
        {
            return ExecuteAndCatch(() => {
                ValidatePaginationAndSortingParameters<ServiceExpiryConfiguration>(pageNum, pageSize, sortBy, sortMode);

                var readModel = new SERVICEEXPIRY_ReadModelInterface(UserContext);

                var result = readModel.GetConfigurations(pageNum, pageSize, contains, sortBy, sortMode);

                return new ApiResponse<PaginatedResult<ServiceExpiryConfiguration>>
                {
                    Success = true,
                    Body = result
                };
            });
        }

        /// <summary>
        /// Returns the details of a specific configuration.
        /// </summary>
        /// <param name="productCode">The product code</param>
        public ApiResponse<ServiceExpiryConfiguration> GetConfigurationDetails(string productCode)
        {
            var readModel = new SERVICEEXPIRY_ReadModelInterface(UserContext);
            var details = readModel.GetConfigurationDetails(productCode);

            return new ApiResponse<ServiceExpiryConfiguration>
            {
                Success = true,
                Body = details,
            };
        }

        /// <summary>
        /// Inserts a new configuration.
        /// </summary>
        /// <param name="postConfiguration">
        /// A dto with the following fields:
        /// - ProductCode
        /// - ProductName
        /// - ProductType
        /// - UserDataSourceType
        /// - UserDataSourceIdentifier
        /// - ServiceDataSourceType
        /// - ServiceDataSourceIdentifier
        /// - DefaultLanguageCode
        /// </param>
        public ApiResponse PostConfiguration([FromBody] DTO.PostConfiguration postConfiguration)
        {
            return ExecuteAndCatch(() => {
                DTO.PostConfigurationInternal postPermissionInternal = new DTO.PostConfigurationInternal(postConfiguration);

                ExecuteWorkflow<DTO.PostConfigurationInternal, RM.WFPostConfigurationResult>(postPermissionInternal,
                    new PostConfigurationValidator(this)).ThrowExceptionIfFailed();
            });
        }


        /// <summary>
        /// Posts the PutConfiguration request to modify a configuration.
        /// </summary>
        /// <param name="value">
        /// The PutConfiguration value to modify.
        /// ProductCode is the product code of the configuration to modify.
        /// </param>
        /// <returns>
        /// A boolean indicating if the operation is completed with success or not.
        /// </returns>
        public ApiResponse PutConfiguration([FromBody] DTO.PutConfiguration value)
        {
            return ExecuteAndCatch(() => {
                DTO.PutConfigurationInternal putPermissionInternal = new DTO.PutConfigurationInternal(value);

                ExecuteWorkflow<DTO.PutConfigurationInternal, bool>(putPermissionInternal, new PutConfigurationValidator(this))
                    .ThrowExceptionIfFailed();
            });
        }


        /// <summary>
        /// Deletes a specific configuration.
        /// </summary>
        /// <param name="productCode">The configuration product code.</param>
        [HttpDelete]
        public ApiResponse DeleteConfiguration(string productCode)
        {
            return ExecuteAndCatch(() => {
                var dto = new DTO.DeleteConfigurationInternal
                {
                    ProductCode = productCode
                };
                ExecuteWorkflow<DTO.DeleteConfigurationInternal, RM.WFDeleteConfigurationResult>(dto,
                    new DeleteConfigurationInternalValidator(this))
                    .ThrowExceptionIfFailed();
            });
        }

        #endregion

        #region Channels

        /// <summary>
        /// Performs a search among service expiry channels
        /// </summary>
        /// <param name="pageNum">Nr of the page.</param>
        /// <param name="pageSize">Nr of items per page.</param>
        /// <param name="contains">The keyword.</param>
        /// <param name="sortBy">
        /// Sort by:
        /// - ChannelType
        /// - ProductCode
        /// - AN2CompanyId
        /// - AN2ServiceType
        /// - AN2NotificationTypeSingle
        /// - AN2NotificationTypeMultiple
        /// - SendOnWeekDays
        /// - SendBetweenHours
        /// - IsEnabled
        /// </param>
        /// <param name="sortMode">Sort mode (asc or desc).</param>
        /// <returns>Paginated list of channels.</returns>
        public ApiResponse<PaginatedResult<ServiceExpiryChannel>> GetChannels(
            int pageNum, int pageSize,
            string contains = null,
            string sortBy = null,
            string sortMode = null)
        {
            return ExecuteAndCatch(() => {
                ValidatePaginationAndSortingParameters<ServiceExpiryChannel>(pageNum, pageSize, sortBy, sortMode);

                var readModel = new SERVICEEXPIRY_ReadModelInterface(UserContext);

                var result = readModel.GetChannels(pageNum, pageSize, contains, sortBy, sortMode);

                return new ApiResponse<PaginatedResult<ServiceExpiryChannel>>
                {
                    Success = true,
                    Body = result
                };
            });
        }

        /// <summary>
        /// Returns the details of a specific channel.
        /// </summary>
        /// <param name="channelType">The channel type</param>
        /// <param name="productCode">The product code</param>
        public ApiResponse<ServiceExpiryChannel> GetChannelDetails(string channelType, string productCode)
        {
            var readModel = new SERVICEEXPIRY_ReadModelInterface(UserContext);
            var details = readModel.GetChannelDetails(channelType, productCode);

            return new ApiResponse<ServiceExpiryChannel>
            {
                Success = true,
                Body = details,
            };
        }

        /// <summary>
        /// Inserts a new channel.
        /// </summary>
        /// <param name="postChannel">
        /// A dto with the following fields:
        /// - ChannelType
        /// - ProductCode
        /// - AN2CompanyId
        /// - AN2ServiceType
        /// - AN2NotificationTypeSingle
        /// - AN2NotificationTypeMultiple
        /// - SendOnWeekDays
        /// - SendBetweenHours
        /// - IsEnabled
        /// </param>
        public ApiResponse PostChannel([FromBody] DTO.PostChannel postChannel)
        {
            return ExecuteAndCatch(() => {
                ExecuteWorkflow<DTO.PostChannel, RM.WFPostChannelResult>(postChannel,
                    new PostChannelValidator(this)).ThrowExceptionIfFailed();
            });
        }


        /// <summary>
        /// Posts the PutChannel request to modify a channel.
        /// </summary>
        /// <param name="value">
        /// The PutChannel value to modify.
        /// </param>
        /// <returns>
        /// A boolean indicating if the operation is completed with success or not.
        /// </returns>
        public ApiResponse PutChannel([FromBody] DTO.PutChannel value)
        {
            return ExecuteAndCatch(() => {
                ExecuteWorkflow<DTO.PutChannel, bool>(value, new PutChannelValidator(this))
                    .ThrowExceptionIfFailed();
            });
        }


        /// <summary>
        /// Deletes a specific channel.
        /// </summary>
        /// <param name="channelType">The channel type.</param>
        /// <param name="productCode">The channel product code.</param>
        [HttpDelete]
        public ApiResponse DeleteChannel(string channelType, string productCode)
        {
            return ExecuteAndCatch(() => {
                var dto = new DTO.DeleteChannelInternal
                {
                    ChannelType = channelType,
                    ProductCode = productCode
                };
                ExecuteWorkflow<DTO.DeleteChannelInternal, RM.WFDeleteChannelResult>(dto,
                    new DeleteChannelInternalValidator(this))
                    .ThrowExceptionIfFailed();
            });
        }

        #endregion

        #region ChannelRecipients

        /// <summary>
        /// Performs a search among service expiry channel recipients
        /// </summary>
        /// <param name="pageNum">Nr of the page.</param>
        /// <param name="pageSize">Nr of items per page.</param>
        /// <param name="contains">The keyword.</param>
        /// <param name="productCode">The product code</param>
        /// <param name="sortBy">
        /// Sort by:
        /// - ChannelType
        /// - ProductCode
        /// - RecipientCode
        /// - Index
        /// </param>
        /// <param name="sortMode">Sort mode (asc or desc).</param>
        /// <returns>Paginated list of channel recipients.</returns>
        public ApiResponse<PaginatedResult<ServiceExpiryChannelRecipient>> GetChannelRecipients(
            int pageNum, int pageSize,
            string contains = null,
            string productCode = null,
            string sortBy = null,
            string sortMode = null)
        {
            return ExecuteAndCatch(() => {
                ValidatePaginationAndSortingParameters<ServiceExpiryChannelRecipient>(pageNum, pageSize, sortBy, sortMode);

                var readModel = new SERVICEEXPIRY_ReadModelInterface(UserContext);

                var result = readModel.GetChannelRecipients(pageNum, pageSize, contains, productCode, sortBy, sortMode);

                return new ApiResponse<PaginatedResult<ServiceExpiryChannelRecipient>>
                {
                    Success = true,
                    Body = result
                };
            });
        }

        /// <summary>
        /// Returns the details of a specific channel recipient.
        /// </summary>
        /// <param name="channelType">The channel type</param>
        /// <param name="productCode">The product code</param>
        /// <param name="recipientCode">The recipient code</param>
        public ApiResponse<ServiceExpiryChannelRecipient> GetChannelRecipientDetails(string channelType, string productCode, string recipientCode)
        {
            var readModel = new SERVICEEXPIRY_ReadModelInterface(UserContext);
            var details = readModel.GetChannelRecipientDetails(channelType, productCode, recipientCode);

            return new ApiResponse<ServiceExpiryChannelRecipient>
            {
                Success = true,
                Body = details,
            };
        }

        /// <summary>
        /// Inserts a new channel recipient.
        /// </summary>
        /// <param name="postChannelRecipient">
        /// A dto with the following fields:
        /// - ChannelRecipientType
        /// - ProductCode
        /// - RecipientCode
        /// - Index
        /// </param>
        public ApiResponse PostChannelRecipient([FromBody] DTO.PostChannelRecipient postChannelRecipient)
        {
            return ExecuteAndCatch(() => {
                ExecuteWorkflow<DTO.PostChannelRecipient, RM.WFPostChannelRecipientResult>(postChannelRecipient,
                    new PostChannelRecipientValidator(this)).ThrowExceptionIfFailed();
            });
        }


        /// <summary>
        /// Posts the PutChannelRecipient request to modify a channel recipient.
        /// </summary>
        /// <param name="value">
        /// The PutChannelRecipient value to modify.
        /// </param>
        /// <returns>
        /// A boolean indicating if the operation is completed with success or not.
        /// </returns>
        public ApiResponse PutChannelRecipient([FromBody] DTO.PutChannelRecipient value)
        {
            return ExecuteAndCatch(() => {
                ExecuteWorkflow<DTO.PutChannelRecipient, bool>(value, new PutChannelRecipientValidator(this))
                    .ThrowExceptionIfFailed();
            });
        }


        /// <summary>
        /// Deletes a specific channel.
        /// </summary>
        /// <param name="channelType">The channel type.</param>
        /// <param name="productCode">The channel product code.</param>
        /// <param name="recipientCode">The channel recipient code.</param>
        [HttpDelete]
        public ApiResponse DeleteChannelRecipient(string channelType, string productCode, string recipientCode)
        {
            return ExecuteAndCatch(() => {
                var dto = new DTO.DeleteChannelRecipientInternal
                {
                    ChannelType = channelType,
                    ProductCode = productCode,
                    RecipientCode = recipientCode
                };
                ExecuteWorkflow<DTO.DeleteChannelRecipientInternal, RM.WFDeleteChannelRecipientResult>(dto,
                    new DeleteChannelRecipientInternalValidator(this))
                    .ThrowExceptionIfFailed();
            });
        }

        #endregion

        #region Windows

        /// <summary>
        /// Performs a search among windows
        /// </summary>
        /// <param name="pageNum">Nr of the page.</param>
        /// <param name="pageSize">Nr of items per page.</param>
        /// <param name="contains">The keyword.</param>
        /// <param name="productCode">The product code</param>
        /// <param name="sortBy">
        /// Sort by:
        /// - ChannelType
        /// - ProductCode
        /// - WindowId
        /// - Threshold
        /// - Duration
        /// </param>
        /// <param name="sortMode">Sort mode (asc or desc).</param>
        /// <returns>Paginated list of windows.</returns>
        public ApiResponse<PaginatedResult<ServiceExpiryWindow>> GetWindows(
            int pageNum, int pageSize,
            string contains = null,
            string productCode = null,
            string sortBy = null,
            string sortMode = null)
        {
            return ExecuteAndCatch(() => {
                ValidatePaginationAndSortingParameters<ServiceExpiryWindow>(pageNum, pageSize, sortBy, sortMode);

                var readModel = new SERVICEEXPIRY_ReadModelInterface(UserContext);

                var result = readModel.GetWindows(pageNum, pageSize, contains, productCode, sortBy, sortMode);

                return new ApiResponse<PaginatedResult<ServiceExpiryWindow>>
                {
                    Success = true,
                    Body = result
                };
            });
        }

        /// <summary>
        /// Returns the details of a specific channel.
        /// </summary>
        /// <param name="channelType">The channel type</param>
        /// <param name="productCode">The product code</param>
        /// <param name="windowID">The window ID</param>
        public ApiResponse<ServiceExpiryWindow> GetWindowDetails(string channelType, string productCode, System.Guid windowID)
        {
            var readModel = new SERVICEEXPIRY_ReadModelInterface(UserContext);
            var details = readModel.GetWindowDetails(channelType, productCode, windowID);

            return new ApiResponse<ServiceExpiryWindow>
            {
                Success = true,
                Body = details,
            };
        }

        /// <summary>
        /// Inserts a new window.
        /// </summary>
        /// <param name="postWindow">
        /// A dto with the following fields:
        /// - ChannelType
        /// - ProductCode
        /// - WindowId
        /// - Threshold
        /// - Duration
        /// </param>
        public ApiResponse PostWindow([FromBody] DTO.PostWindow postWindow)
        {
            return ExecuteAndCatch(() => {
                ExecuteWorkflow<DTO.PostWindow, RM.WFPostWindowResult>(postWindow,
                    new PostWindowValidator(this)).ThrowExceptionIfFailed();
            });
        }


        /// <summary>
        /// Posts the PutWindow request to modify a window.
        /// </summary>
        /// <param name="value">
        /// The PutWindow value to modify.
        /// </param>
        /// <returns>
        /// A boolean indicating if the operation is completed with success or not.
        /// </returns>
        public ApiResponse PutWindow([FromBody] DTO.PutWindow value)
        {
            return ExecuteAndCatch(() => {
                ExecuteWorkflow<DTO.PutWindow, bool>(value, new PutWindowValidator(this))
                    .ThrowExceptionIfFailed();
            });
        }


        /// <summary>
        /// Deletes a specific window.
        /// </summary>
        /// <param name="channelType">The window channel type.</param>
        /// <param name="productCode">The window product code.</param>
        /// <param name="windowID">The window id.</param>
        [HttpDelete]
        public ApiResponse DeleteWindow(string channelType, string productCode, System.Guid windowID)
        {
            return ExecuteAndCatch(() => {
                var dto = new DTO.DeleteWindowInternal
                {
                    ChannelType = channelType,
                    ProductCode = productCode,
                    WindowID = windowID
                };
                ExecuteWorkflow<DTO.DeleteWindowInternal, RM.WFDeleteWindowResult>(dto,
                    new DeleteWindowInternalValidator(this))
                    .ThrowExceptionIfFailed();
            });
        }

        #endregion

        #region AvailableLanguages

        /// <summary>
        /// Performs a search among service expiry available languages
        /// </summary>
        /// <param name="pageNum">Nr of the page.</param>
        /// <param name="pageSize">Nr of items per page.</param>
        /// <param name="contains">The keyword.</param>
        /// <param name="sortBy">
        /// Sort by:
        /// - LanguageCode
        /// - LanguageName
        /// </param>
        /// <param name="sortMode">Sort mode (asc or desc).</param>
        /// <returns>Paginated list of available languages.</returns>
        public ApiResponse<PaginatedResult<AvailableLanguage>> GetAvailableLanguages(
            int pageNum, int pageSize,
            string contains = null,
            string sortBy = null,
            string sortMode = null)
        {
            return ExecuteAndCatch(() => {
                ValidatePaginationAndSortingParameters<AvailableLanguage>(pageNum, pageSize, sortBy, sortMode);

                var readModel = new SERVICEEXPIRY_ReadModelInterface(UserContext);

                var result = readModel.GetAvailableLanguages(pageNum, pageSize, contains, sortBy, sortMode);

                return new ApiResponse<PaginatedResult<AvailableLanguage>>
                {
                    Success = true,
                    Body = result
                };
            });
        }

        /// <summary>
        /// Returns the details of a specific available language.
        /// </summary>
        /// <param name="languageCode">The language code</param>
        public ApiResponse<AvailableLanguage> GetAvailableLanguageDetails(string languageCode)
        {
            var readModel = new SERVICEEXPIRY_ReadModelInterface(UserContext);
            var details = readModel.GetAvailableLanguageDetails(languageCode);

            return new ApiResponse<AvailableLanguage>
            {
                Success = true,
                Body = details,
            };
        }

        /// <summary>
        /// Inserts a new language.
        /// </summary>
        /// <param name="postAvailableLanguage">
        /// A dto with the following fields:
        /// - LanguageCode
        /// - LanguageName
        /// </param>
        public ApiResponse PostAvailableLanguage([FromBody] DTO.PostAvailableLanguage postAvailableLanguage)
        {
            return ExecuteAndCatch(() => {
                ExecuteWorkflow<DTO.PostAvailableLanguage, RM.WFPostAvailableLanguageResult>(postAvailableLanguage,
                    new PostAvailableLanguageValidator(this)).ThrowExceptionIfFailed();
            });
        }


        /// <summary>
        /// Posts the PutAvailableLanguage request to modify a language.
        /// </summary>
        /// <param name="value">
        /// The PutAvailableLanguage value to modify.
        /// LanguageCode is the code of the language to modify.
        /// LanguageName is a string description of the language. 
        /// </param>
        /// <returns>
        /// A boolean indicating if the operation is completed with success or not.
        /// </returns>
        public ApiResponse PutAvailableLanguage([FromBody] DTO.PutAvailableLanguage value)
        {
            return ExecuteAndCatch(() => {
                ExecuteWorkflow<DTO.PutAvailableLanguage, bool>(value, new PutAvailableLanguageValidator(this))
                    .ThrowExceptionIfFailed();
            });
        }


        /// <summary>
        /// Deletes a specific language.
        /// </summary>
        /// <param name="languageCode">The language code.</param>
        [HttpDelete]
        public ApiResponse DeleteAvailableLanguage(string languageCode)
        {
            return ExecuteAndCatch(() => {
                var dto = new DTO.DeleteAvailableLanguageInternal
                {
                    LanguageCode = languageCode
                };
                ExecuteWorkflow<DTO.DeleteAvailableLanguageInternal, RM.WFDeleteAvailableLanguageResult>(dto,
                    new DeleteAvailableLanguageInternalValidator(this))
                    .ThrowExceptionIfFailed();
            });
        }

        #endregion

        #region NotificationsSent

        /// <summary>
        /// Performs a search among service expiry notifications sent
        /// </summary>
        /// <param name="pageNum">Nr of the page.</param>
        /// <param name="pageSize">Nr of items per page.</param>
        /// <param name="serviceId">The service id.</param>
        /// <param name="serviceTypeName">The service type name</param>
        /// <param name="startDateExpire">Start Date to search for Expiration Date</param>
        /// <param name="endDateExpire">End Date to search for Expiration Date</param>
        /// <param name="startDateSent">Start Date to search for Sent Date</param>
        /// <param name="endDateSent">End Date to search for Sent Date</param>
        /// <param name="sortBy">
        /// Sort by:
        /// - 
        /// </param>
        /// <param name="sortMode">Sort mode (asc or desc).</param>
        /// <returns>Paginated list of notifications sent.</returns>
        public ApiResponse<PaginatedResult<ServiceExpiryNotificationSent>> GetNotificationsSent(
            int pageNum, int pageSize, int? serviceId = null, string serviceTypeName = null, DateTime? startDateExpire = null, DateTime? endDateExpire = null,
            DateTime? startDateSent = null, DateTime? endDateSent = null, string sortBy = null, string sortMode = null)
        {
            return ExecuteAndCatch(() => {
                ValidatePaginationAndSortingParameters<ServiceExpiryNotificationSent>(pageNum, pageSize, sortBy, sortMode);

                var readModel = new SERVICEEXPIRY_ReadModelInterface(UserContext);

                var result = readModel.GetNotificationsSent(pageNum, pageSize, serviceId, serviceTypeName, startDateExpire, endDateExpire, startDateSent, endDateSent, sortBy, sortMode);

                return new ApiResponse<PaginatedResult<ServiceExpiryNotificationSent>>
                {
                    Success = true,
                    Body = result
                };
            });
        }

        #endregion
    }
}