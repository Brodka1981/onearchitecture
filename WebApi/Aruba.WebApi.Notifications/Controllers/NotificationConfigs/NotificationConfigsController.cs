using System;
using System.Collections.Generic;
using RM = Aruba.Business.Notifications.Model.ReadModel;
using DTO = Aruba.Business.Notifications.Model.DTO;
using Aruba.WebApi.Notifications.Controllers.Common;
using Aruba.Workflow.WebApi.Entities;
using Aruba.Interfaces.Common;
using Aruba.Interfaces.Notifications.Model;
using Aruba.WebApi.Notifications.Controllers.NotificationConfigs.Validators;
using Aruba.WebApi.Notifications.Extensions;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Interfaces.Notifications.Model.MessageCodes;
using Aruba.Business.Notifications.Model.DeliveryProvider;

namespace Aruba.WebApi.Notifications.Controllers.NotificationConfigs
{
    public class NotificationConfigsController 
        : NotificationsControllerBase
    {
        /// <summary>
        /// Returns a list of all the delivery provider types.
        /// </summary>
        public ApiResponse<List<RM.DeliveryProviderType>> GetDeliveryProviderTypes()
        {
            return ExecuteAndCatch(() =>
            {
                var readModel = new NOTIFICATIONV2_ReadModelInterface(UserContext);
                var result = readModel.GetDeliveryProviderTypes();
                return new ApiResponse<List<RM.DeliveryProviderType>>
                {
                    Success = true,
                    Body = result
                };
            });            
        }

        /// <summary>
        /// Returns a list of basic informations about delivery providers.
        /// </summary>
        public ApiResponse<List<RM.DeliveryProviderBase>> GetDeliveryProvidersBase()
        {
            return ExecuteAndCatch(() =>
            {
                var readModel = new NOTIFICATIONV2_ReadModelInterface(UserContext);
                var result = readModel.GetDeliveryProvidersBase();
                return new ApiResponse<List<RM.DeliveryProviderBase>>
                {
                    Success = true,
                    Body = result
                };
            });
        }

        /// <summary>
        /// Performs a search among delivery providers.
        /// </summary>
        /// <param name="pageNum">Nr of the page.</param>
        /// <param name="pageSize">Nr of items per page.</param>
        /// <param name="contains">The keyword.</param>
        /// <param name="sortBy">
        /// Sort by:
        /// - ProviderID
        /// - ProviderTypeID
        /// - Name
        /// - Description
        /// - CreatedOnUtc
        /// - CreatedBy
        /// - ModifiedOnUtc
        /// - ModifiedBy
        /// </param>
        /// <param name="sortMode">Sort mode (asc or desc).</param>
        /// <returns>Paginated list of delivery providers.</returns>
        public ApiResponse<PaginatedResult<RM.DeliveryProvider>> GetDeliveryProviders(
            int pageNum, int pageSize, 
            string contains = null, 
            string sortBy = null, 
            string sortMode = null)
        {
            return ExecuteAndCatch(() =>
            {
                ValidatePaginationAndSortingParameters<RM.DeliveryProvider>(pageNum, pageSize, sortBy, sortMode);

                var readModel = new NOTIFICATIONV2_ReadModelInterface(UserContext);
                var result = readModel.GetDeliveryProviders(pageNum, pageSize, contains, sortBy, sortMode);
                return new ApiResponse<PaginatedResult<RM.DeliveryProvider>>
                {
                    Success = true,
                    Body = result
                };
            });
        }

        /// <summary>
        /// Returns the details of a specific delivery provider.
        /// </summary>
        /// <param name="providerId">The delivery provider id.</param>
        public ApiResponse<RM.DeliveryProviderDetails> GetDeliveryProviderDetails(int providerId)
        {
            var readModel = new NOTIFICATIONV2_ReadModelInterface(UserContext);
            var details = readModel.GetDeliveryProviderDetails(providerId);

            return new ApiResponse<RM.DeliveryProviderDetails>
            {
                Success = true,
                Body = details,
            };
        }

        /// <summary>
        /// Inserts a new delivery provider.
        /// </summary>
        /// <param name="postDeliveryProvider">
        /// A dto with the following fields:
        /// - ProviderTypeID
        /// - Name
        /// - Description
        /// - ProviderConfig
        /// </param>
        public ApiResponse PostDeliveryProvider(DTO.PostDeliveryProvider postDeliveryProvider)
        {
            return ExecuteAndCatch(() =>
            {
                var result = DeliveryProviderConfig.GetDeliveryProviderConfig(postDeliveryProvider.ProviderTypeID, postDeliveryProvider.ProviderConfig);                
                if (!result.IsSuccess) 
                {
                    MessageCode msg;
                    if (result.MissingPropertiesMessage != null)
                        msg = MessageCodes.VLD_NOTIFICATION_BAD_DELIVERY_PROVIDER_MISSING_PROPERTIES.AddPar(result.MissingPropertiesMessage);
                    else
                        msg = MessageCodes.VLD_NOTIFICATION_BAD_DELIVERY_PROVIDER_CONFIG;

                    throw new WorkflowOperationException(msg);
                }                
                postDeliveryProvider.ProviderConfig = result.Config.GetJson();

                ExecuteWorkflow<DTO.PostDeliveryProvider, RM.WFPostDeliveryProviderResult>(postDeliveryProvider,
                    new PostDeliveryProviderValidator(this))
                    .ThrowExceptionIfFailed();
            });
        }

        /// <summary>
        /// Updates an existing delivery provider.
        /// </summary>
        /// <param name="putDeliveryProvider">
        /// A dto with the following fields:
        /// - ProviderID
        /// - ProviderTypeID
        /// - Name
        /// - Description
        /// - ProviderConfig
        /// </param>
        public ApiResponse PutDeliveryProvider(DTO.PutDeliveryProvider putDeliveryProvider)
        {
            return ExecuteAndCatch(() =>
            {
                var result = DeliveryProviderConfig.GetDeliveryProviderConfig(putDeliveryProvider.ProviderTypeID, putDeliveryProvider.ProviderConfig);
                if (!result.IsSuccess)
                {
                    MessageCode msg;
                    if (result.MissingPropertiesMessage != null)
                        msg = MessageCodes.VLD_NOTIFICATION_BAD_DELIVERY_PROVIDER_MISSING_PROPERTIES.AddPar(result.MissingPropertiesMessage);
                    else
                        msg = MessageCodes.VLD_NOTIFICATION_BAD_DELIVERY_PROVIDER_CONFIG;

                    throw new WorkflowOperationException(msg);
                }
                putDeliveryProvider.ProviderConfig = result.Config.GetJson();

                ExecuteWorkflow<DTO.PutDeliveryProvider, RM.WFPutDeliveryProviderResult>(putDeliveryProvider,
                    new PutDeliveryProviderValidator(this))
                    .ThrowExceptionIfFailed();
            });
        }

        /// <summary>
        /// Deletes a specific delivery provider.
        /// </summary>
        /// <param name="providerId">The delivery provider id.</param>
        public ApiResponse DeleteDeliveryProvider(int providerId)
        {
            return ExecuteAndCatch(() =>
            {
                var dto = new DTO.DeleteDeliveryProviderInternal
                {
                    ProviderID = providerId
                };
                ExecuteWorkflow<DTO.DeleteDeliveryProviderInternal, RM.WFDeleteDeliveryProviderResult>(dto,
                    new DeleteDeliveryProviderInternalValidator(this))
                    .ThrowExceptionIfFailed();
            });
        }
    }
}