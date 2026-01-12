using Aruba.Business.Notifications.Model.Enums;
using Aruba.Interfaces.Common;
using Aruba.Interfaces.Notifications.Model;
using Aruba.Interfaces.Notifications.Model.Extensions;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.WebApi.Notifications.Controllers.Common;
using Aruba.WebApi.Notifications.Controllers.Notifications.Validators;
using Aruba.WebApi.Notifications.Extensions;
using Aruba.Workflow.WebApi.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http;
using DTO = Aruba.Business.Notifications.Model.DTO;
using MC = Aruba.Interfaces.Notifications.Model.MessageCodes;
using RM = Aruba.Business.Notifications.Model.ReadModel;
using XML = Aruba.Interfaces.Notifications.Model.XMLParameters;

namespace Aruba.WebApi.Notifications.Controllers.Notifications
{
    public class NotificationsController
        : NotificationsControllerBase
    {
        /// <summary>
        /// Enqueues a notification to be sent.
        /// </summary>
        /// <param name="dto">
        /// SendNotification dto with the following values to be specified:
        /// - ServiceTypeCode: the service type code of the notification to be sent [required].
        /// - NotificationTypeCode: the notification type code of the notification to be sent [required].
        /// - LanguageIsoCode: the language iso code (IT, EN, ...) of the notification to be sent [required].
        /// - Addresses: the list of the notification's recepients [deprecated].
        /// - Recipients: a list of notification recepient objects [required]; 
        ///               The recipient object has the following properties:
        ///                * AddressType (Mail, Phone, PushTo-User, PushTo-Topic)
        ///                * Address. 
        /// - Parameters: the list of the parameters to replace in the notification's title and body [optional].
        /// - Attachments: the list of file ids of the uploaded attachments to be sent with the notification [optional].
        /// - AdditionalInfo: some additional fields such as CompanyID, CustomerID, OrderID, ServiceID, ContractCode, UniqueContextCode [optional].
        /// - CustomInfo: an object, serialized as JSON, stored as is with custom info [optional].
        /// </param>
        [HttpPost]
        public ApiResponse SendNotification(DTO.SendNotification dto)
        {
            var result = new ApiResponse()
            {
                Success = true
            };

            try
            {
                var sendNotificationBL = new SendNotificationBL(UserContext);
                var sendNotificationInternal = sendNotificationBL.BuildSendNotificationWorkflowDTO(dto);
                sendNotificationBL.Dispatch(sendNotificationInternal, (request) =>
                {
                    var response = ExecuteWorkflowEx<DTO.OPSendNotification, RM.WFSendNotificationResult>(request.Value,
                                    request.WorkflowClassAssembly,
                                    request.WorkflowClassName,
                                    isAsync: true,
                                    isVolatile: request.IsVolatile,
                                    queueName: request.QueueName);

                    return new SendNotificationBL.DispatchExecuteResponse
                    {
                        Success = response.Success,
                        MessageId = response.MessageId
                    };
                });
            }
            catch (Exception ex)
            {
                var wex = ex as WorkflowOperationException;
                if (wex != null)
                {
                    result.SetMessageCode(wex.MessageCode);
                    result.ExceptionMessage = wex.SystemException.ToStringEx();
                    result.Success = (wex.MessageCode == MC.MessageCodes.VLD_NOTIFICATION_NO_DELIVERY_ADDRESSES);                    
                }
                else
                {
                    result.SetMessageCode(DefaultGenericError);
                    result.ExceptionMessage = ex.ToStringEx();
                    result.Success = false;
                }                
            }

            return result;
        }

        /// <summary>
        /// Get notification types.
        /// </summary>
        /// <returns>Returns a list of NotificationTypeBase containing notification's type id and code.</returns>
        public ApiResponse<List<RM.NotificationTypeBase>> GetNotificationTypesBase()
        {
            return ExecuteAndCatch(() =>
            {
                var readModel = new NOTIFICATIONV2_ReadModelInterface(UserContext);
                var result = readModel.GetNotificationTypesBase();
                return new ApiResponse<List<RM.NotificationTypeBase>>
                {
                    Success = true,
                    Body = result
                };
            });
        }

        /// <summary>
        /// Performs a search among the notification types.
        /// </summary>
        /// <param name="pageNum">Nr of the page.</param>
        /// <param name="pageSize">Nr of items per page.</param>
        /// <param name="contains">The keyword.</param>
        /// <param name="sortBy">
        /// Sort by:
        /// - NotificationTypeID
        /// - NotificationTypeCode
        /// - Description
        /// - CreatedOnUtc
        /// - CreatedBy
        /// - ModifiedOnUtc
        /// - ModifiedBy
        /// </param>
        /// <param name="sortMode">Sort mode (asc or desc).</param>
        /// <returns>Paginated list of notification types.</returns>
        public ApiResponse<PaginatedResult<RM.NotificationType>> GetNotificationTypes(
            int pageNum, int pageSize,
            string contains = null,
            string sortBy = null,
            string sortMode = null)
        {
            return ExecuteAndCatch(() =>
            {
                ValidatePaginationAndSortingParameters<RM.NotificationType>(pageNum, pageSize, sortBy, sortMode);

                var readModel = new NOTIFICATIONV2_ReadModelInterface(UserContext);
                var result = readModel.GetNotificationTypes(pageNum, pageSize, contains, sortBy, sortMode);
                return new ApiResponse<PaginatedResult<RM.NotificationType>>
                {
                    Success = true,
                    Body = result
                };
            });
        }

        /// <summary>
        /// Returns a single notification type.
        /// </summary>
        /// <param name="notificationTypeID">The id of the notification type.</param>
        public ApiResponse<RM.NotificationType> GetNotificationType(int notificationTypeID)
        {
            return ExecuteAndCatch(() =>
            {
                var readModel = new NOTIFICATIONV2_ReadModelInterface(UserContext);
                var result = readModel.GetNotificationType(notificationTypeID);
                return new ApiResponse<RM.NotificationType>
                {
                    Success = true,
                    Body = result
                };
            });
        }

        /// <summary>
        /// Insert a new notification type.
        /// </summary>
        /// <param name="postNotificationType">
        /// A dto with the following fields:
        /// - NotificationTypeCode
        /// - Description
        /// </param>
        public ApiResponse PostNotificationType(DTO.PostNotificationType postNotificationType)
        {
            return ExecuteAndCatch(() =>
            {
                ExecuteWorkflow<DTO.PostNotificationType, RM.WFPostNotificationTypeResult>(postNotificationType,
                    new PostNotificationTypeValidator(this))
                    .ThrowExceptionIfFailed();
            });
        }

        /// <summary>
        /// Updates an existing notification type.
        /// </summary>
        /// <param name="putNotificationType">
        /// A dto with the following fields:
        /// - NotificationTypeID: the id of the existing notification type.
        /// - NotificationTypeCode: the code of the existing notification type.
        /// - Description: the description of the notification type.
        /// </param>
        public ApiResponse PutNotificationType(DTO.PutNotificationType putNotificationType)
        {
            return ExecuteAndCatch(() =>
            {
                ExecuteWorkflow<DTO.PutNotificationType, RM.WFPutNotificationTypeResult>(putNotificationType,
                    new PutNotificationTypeValidator(this))
                    .ThrowExceptionIfFailed();
            });
        }

        /// <summary>
        /// Deletes a notification type.
        /// </summary>
        /// <param name="notificationTypeID">The id of the notification type to delete.</param>
        public ApiResponse DeleteNotificationType(int notificationTypeID)
        {
            return ExecuteAndCatch(() =>
            {
                var dto = new DTO.DeleteNotificationTypeInternal
                {
                    NotificationTypeID = notificationTypeID
                };
                ExecuteWorkflow<DTO.DeleteNotificationTypeInternal, RM.WFDeleteNotificationTypeResult>(dto,
                    new DeleteNotificationTypeValidator(this))
                    .ThrowExceptionIfFailed();
            });
        }

        /// <summary>
        /// Performs a search among the notifications.
        /// </summary>
        /// <param name="pageNum">Nr of the page.</param>
        /// <param name="pageSize">Nr of items per page.</param>
        /// <param name="serviceTypeID">Service type id.</param>
        /// <param name="notificationTypeID">Notification type id.</param>
        /// <param name="contains">The keyword.</param>
        /// <param name="sortBy">
        /// Sort by:
        /// - NotificationID
        /// - ServiceTypeCode
        /// - NotificationTypeCode
        /// - Description
        /// - Priority
        /// - MaxRetries
        /// - CreatedOnUtc
        /// - CreatedBy
        /// - ModifiedOnUtc
        /// - ModifiedBy
        /// </param>
        /// <param name="sortMode">Sort mode (asc or desc).</param>
        /// <returns>Paginated list of notifications.</returns>
        public ApiResponse<PaginatedResult<RM.NotificationInfo>> GetNotifications(
            int pageNum, int pageSize,
            int? serviceTypeID = null,
            int? notificationTypeID = null,
            string contains = null,
            string sortBy = null,
            string sortMode = null)
        {
            return ExecuteAndCatch(() =>
            {
                ValidatePaginationAndSortingParameters<RM.NotificationInfo>(pageNum, pageSize, sortBy, sortMode);

                var readModel = new NOTIFICATIONV2_ReadModelInterface(UserContext);
                var items = readModel.GetNotifications(pageNum, pageSize, serviceTypeID, notificationTypeID, contains, sortBy, sortMode);
                return new ApiResponse<PaginatedResult<RM.NotificationInfo>>
                {
                    Success = true,
                    Body = items
                };
            });
        }


        /// <summary>
        /// Returns a single notification.
        /// </summary>
        /// <param name="notificationID">The notification id.</param>
        public ApiResponse<RM.Notification> GetNotification(int notificationID)
        {
            return ExecuteAndCatch(() =>
            {
                var readModel = new NOTIFICATIONV2_ReadModelInterface(UserContext);
                var item = readModel.GetNotification(notificationID);
              
                return new ApiResponse<RM.Notification>
                {
                    Success = true,
                    Body = item
                };
            });
        }

        /// <summary>
        /// Returns a single notification.
        /// </summary>
        /// <param name="serviceTypeCode">The notification's service type code.</param>
        /// <param name="notificationTypeCode">The notification's notification type code.</param>
        public ApiResponse<RM.Notification> GetNotificationByCode(string serviceTypeCode, string notificationTypeCode)
        {
            return ExecuteAndCatch(() =>
            {
                var readModel = new NOTIFICATIONV2_ReadModelInterface(UserContext);
                var item = readModel.GetNotificationByCode(serviceTypeCode, notificationTypeCode);
                return new ApiResponse<RM.Notification>
                {
                    Success = true,
                    Body = item
                };
            });
        }

        /// <summary>
        /// Returns the list of parameter types.
        /// </summary>
        public ApiResponse<List<RM.ParameterType>> GetParameterTypes()
        {
            return ExecuteAndCatch(() =>
            {
                var readModel = new NOTIFICATIONV2_ReadModelInterface(UserContext);
                var items = readModel.GetParameterTypes();
                return new ApiResponse<List<RM.ParameterType>>
                {
                    Success = true,
                    Body = items
                };
            });
        }

        /// <summary>
        /// Inserts new notification.
        /// </summary>
        /// <param name="postNotification">
        /// A dto with the following fields:
        /// - ServiceTypeID
        /// - NotificationTypeID
        /// - Description
        /// - Priority
        /// - MaxRetries
        /// - Senders
        /// - Parameters
        /// </param>
        public ApiResponse PostNotification(DTO.PostNotification postNotification)
        {
            return ExecuteAndCatch(() =>
            {
                var postNotificationInternal = new DTO.PostNotificationInternal
                {
                    Description = postNotification.Description,
                    IsScoped = false,
                    MaxRetries = postNotification.MaxRetries,
                    NotificationTypeID = postNotification.NotificationTypeID,
                    Parameters = postNotification.Parameters,
                    Priority = postNotification.Priority,
                    QueueID = postNotification.QueueID,
                    Senders = postNotification.Senders,
                    ServiceTypeID = postNotification.ServiceTypeID,
                    CertificationType = (CertificationTypes)postNotification.CertificationTypeID,

                };
                ExecuteWorkflow<DTO.PostNotificationInternal, RM.WFPostNotificationInternalResult>(postNotificationInternal,
                    new PostNotificationInternalValidator(this))
                    .ThrowExceptionIfFailed();
            });
        }

        /// <summary>
        /// Updates an existing notification.
        /// </summary>
        /// <param name="putNotification">
        /// A dto with the following fields:
        /// - NotificationID
        /// - ServiceTypeID
        /// - NotificationTypeID
        /// - Description
        /// - Priority
        /// - MaxRetries
        /// - Senders
        /// - Parameters
        /// </param>
        public ApiResponse PutNotification(DTO.PutNotification putNotification)
        {
            return ExecuteAndCatch(() =>
            {
                var putNotificationInternal = new DTO.PutNotificationInternal
                {
                    Description = putNotification.Description,
                    IsScoped = false,
                    MaxRetries = putNotification.MaxRetries,
                    NotificationID = putNotification.NotificationID,
                    NotificationTypeID = putNotification.NotificationTypeID,
                    Parameters = putNotification.Parameters,
                    Priority = putNotification.Priority,
                    QueueID = putNotification.QueueID,
                    Senders = putNotification.Senders,
                    ServiceTypeID = putNotification.ServiceTypeID,
                    CertificationType = (CertificationTypes)putNotification.CertificationTypeID
                };
                ExecuteWorkflow<DTO.PutNotificationInternal, RM.WFPutNotificationInternalResult>(putNotificationInternal,
                    new PutNotificationInternalValidator(this))
                    .ThrowExceptionIfFailed();
            });
        }

        /// <summary>
        /// Deletes an existing notification by id.
        /// </summary>
        /// <param name="notificationID">The id of the notification.</param>
        public ApiResponse DeleteNotification(int notificationID)
        {
            return ExecuteAndCatch(() =>
            {
                var deleteNotification = new DTO.DeleteNotificationInternal
                {
                    NotificationID = notificationID,
                    IsScoped = false
                };
                ExecuteWorkflow<DTO.DeleteNotificationInternal, RM.WFDeleteNotificationResult>(deleteNotification,
                    new DeleteNotificationValidator(this))
                    .ThrowExceptionIfFailed();
            });
        }

        /// <summary>
        /// Gets a single notification template.
        /// </summary>
        /// <param name="notificationID">The notification id.</param>
        /// <param name="languageID">The language id.</param>
        /// <param name="channelID">The channel id.</param>
        /// <returns>Returns a notification template.</returns>
        public ApiResponse<RM.NotificationTemplate> GetNotificationTemplate(int notificationID, int languageID, int channelID)
        {
            return ExecuteAndCatch(() =>
            {
                var readModel = new NOTIFICATIONV2_ReadModelInterface(UserContext);
                var item = readModel.GetNotificationTemplate(notificationID, languageID, channelID);
                return new ApiResponse<RM.NotificationTemplate>
                {
                    Success = true,
                    Body = item
                };
            });
        }

        /// <summary>
        /// Inserts a new notification template.
        /// </summary>
        /// <param name="postNotificationTemplate">
        /// A dto with the following fields:
        /// - NotificationID
        /// - LanguageID
        /// - ChannelID
        /// - FormatID
        /// - TemplateTitle
        /// - TemplateContent
        /// - Attachments
        /// </param>
        public ApiResponse PostNotificationTemplate(DTO.PostNotificationTemplate postNotificationTemplate)
        {
            return ExecuteAndCatch(() =>
            {
                var postNotificationTemplateInternal = new DTO.PostNotificationTemplateInternal
                {
                    Attachments = postNotificationTemplate.Attachments,
                    ChannelID = postNotificationTemplate.ChannelID,
                    FormatID = postNotificationTemplate.FormatID,
                    IsScoped = false,
                    LanguageID = postNotificationTemplate.LanguageID,
                    NotificationID = postNotificationTemplate.NotificationID,
                    TemplateContent = postNotificationTemplate.TemplateContent,
                    TemplateTitle = postNotificationTemplate.TemplateTitle,
                    Note = postNotificationTemplate.Note,
                    MasterTemplateID = postNotificationTemplate.MasterTemplateID
                };
                ExecuteWorkflow<DTO.PostNotificationTemplateInternal, RM.WFPostNotificationTemplateInternalResult>(postNotificationTemplateInternal,
                    new PostNotificationTemplateInternalValidator(this))
                    .ThrowExceptionIfFailed();
            });
        }

        /// <summary>
        /// Updates an existing notification template.
        /// </summary>
        /// <param name="putNotificationTemplate">
        /// A dto with the following fields:
        /// - NotificationID
        /// - LanguageID
        /// - ChannelID
        /// - FormatID
        /// - TemplateTitle
        /// - TemplateContent
        /// - Attachments
        /// </param>
        public ApiResponse PutNotificationTemplate(DTO.PutNotificationTemplate putNotificationTemplate)
        {
            return ExecuteAndCatch(() =>
            {
                var putNotificationTemplateInternal = new DTO.PutNotificationTemplateInternal
                {
                    Attachments = putNotificationTemplate.Attachments,
                    ChannelID = putNotificationTemplate.ChannelID,
                    FormatID = putNotificationTemplate.FormatID,
                    IsScoped = false,
                    LanguageID = putNotificationTemplate.LanguageID,
                    NotificationID = putNotificationTemplate.NotificationID,
                    TemplateContent = putNotificationTemplate.TemplateContent,
                    TemplateTitle = putNotificationTemplate.TemplateTitle,
                    Note = putNotificationTemplate.Note,
                    MasterTemplateID = putNotificationTemplate.MasterTemplateID
                };
                ExecuteWorkflow<DTO.PutNotificationTemplateInternal, RM.WFPutNotificationTemplateInternalResult>(putNotificationTemplateInternal,
                    new PutNotificationTemplateInternalValidator(this))
                    .ThrowExceptionIfFailed();
            });
        }


        /// <summary>
        /// Deletes a notification template by key.
        /// </summary>
        /// <param name="deleteNotificationTemplate">
        /// A dto with the following fields:
        ///  - NotificationID
        ///  - LanguageID
        ///  - ChannelID
        ///  - Note
        /// </param>
        [HttpPost]
        public ApiResponse DeleteNotificationTemplate(DTO.DeleteNotificationTemplate deleteNotificationTemplate)
        {
            return ExecuteAndCatch(() =>
            {
                var deleteNotificationTemplateInternal = new DTO.DeleteNotificationTemplateInternal
                {
                    NotificationID = deleteNotificationTemplate.NotificationID,
                    LanguageID = deleteNotificationTemplate.LanguageID,
                    ChannelID = deleteNotificationTemplate.ChannelID,
                    IsScoped = false,
                    Note = deleteNotificationTemplate.Note
                };
                ExecuteWorkflow<DTO.DeleteNotificationTemplateInternal, RM.WFDeleteNotificationTemplateResult>(deleteNotificationTemplateInternal,
                    new DeleteNotificationTemplateInternalValidator(this))
                    .ThrowExceptionIfFailed();
            });
        }

        /// <summary>
        /// Performs a search among the resources.
        /// </summary>
        /// <param name="pageNum">Nr of the page.</param>
        /// <param name="pageSize">Nr of items per page.</param>
        /// <param name="resourceName">The resource name.</param>
        /// <param name="resourceUrl">The resource url.</param>
        /// <param name="sortBy">
        /// Sort by:
        /// - ResourceID
        /// - ResourceName
        /// - ResourceUrl
        /// </param>
        /// <param name="sortMode">Sort mode (asc or desc).</param>
        /// <returns>Paginated list of resources.</returns>
        public ApiResponse<PaginatedResult<RM.Resource>> GetResources(
            int pageNum, int pageSize,
            string resourceName = null,
            string resourceUrl = null,
            string sortBy = null,
            string sortMode = null)
        {
            return ExecuteAndCatch(() =>
            {
                ValidatePaginationAndSortingParameters<RM.Resource>(pageNum, pageSize, sortBy, sortMode);

                var readModel = new NOTIFICATIONV2_ReadModelInterface(UserContext);
                var result = readModel.GetResources(pageNum, pageSize, resourceName, resourceUrl, sortBy, sortMode);
                return new ApiResponse<PaginatedResult<RM.Resource>>
                {
                    Success = true,
                    Body = result
                };
            });
        }

        /// <summary>
        /// Returns details for a specific resource.
        /// </summary>
        /// <param name="resourceId">The id of the resource.</param>
        /// <returns>All resource's data and a list of notification templates where the resource is used.</returns>
        public ApiResponse<RM.ResourceDetails> GetResourceDetails(int resourceId)
        {
            return ExecuteAndCatch(() =>
            {
                var readModel = new NOTIFICATIONV2_ReadModelInterface(UserContext);
                var result = readModel.GetResourceDetails(resourceId);
                return new ApiResponse<RM.ResourceDetails>
                {
                    Success = true,
                    Body = result
                };
            });
        }

        /// <summary>
        /// Returns resource references.
        /// </summary>
        /// <param name="pageNum">Nr of the page.</param>
        /// <param name="pageSize">Nr of items per page.</param>
        /// <param name="resourceID">The resource id.</param>
        /// <param name="contains">The keyword.</param>
        /// <param name="type">The reference type (0 - MasterTemplates, 1 - NotificationTemplates)</param>
        /// <param name="sortBy">
        /// Sort by:
        /// - Type
        /// - MasterTemplateID
        /// - NotificationID
        /// - LanguageID
        /// - ChannelID
        /// - MasterTemplateName
        /// - ServiceTypeCode
        /// - NotificationTypeCode
        /// - StatusID
        /// - Description
        /// </param>
        /// <param name="sortMode">Sort mode (asc or desc).</param>
        public ApiResponse<PaginatedResult<RM.ResourceReference>> GetResourceReferences(
            int pageNum, int pageSize, int resourceID, string contains = null, RM.ResourceReferenceType? type = null,            
            string sortBy = null,
            string sortMode = null)
        {
            return ExecuteAndCatch(() =>
            {
                ValidatePaginationAndSortingParameters<RM.ResourceReference>(pageNum, pageSize, sortBy, sortMode);

                var readModel = new NOTIFICATIONV2_ReadModelInterface(UserContext);
                var result = readModel.GetResourceReferences(pageNum, pageSize, resourceID, contains, type, sortBy, sortMode);
                return new ApiResponse<PaginatedResult<RM.ResourceReference>>
                {
                    Success = true,
                    Body = result
                };
            });
        }

        /// <summary>
        /// Return resources by specified names.
        /// </summary>
        /// <param name="postGetResourcesByName">
        /// A dto with the following fields:
        /// - ResourcesNames: The names of the resources
        /// </param>
        /// <returns>A list of resources (ResourceID, ResourceName, ResourceUrl).</returns>
        public ApiResponse<List<RM.Resource>> PostGetResourcesByName(DTO.PostGetResourcesByName postGetResourcesByName)
        {
            return ExecuteAndCatch(() =>
            {
                new PostGetResourcesByNameValidator(this).Validate(postGetResourcesByName);

                var readModel = new NOTIFICATIONV2_ReadModelInterface(UserContext);
                var result = readModel.GetResourcesByName(postGetResourcesByName.ResourcesNames);
                return new ApiResponse<List<RM.Resource>>
                {
                    Success = true,
                    Body = result
                };
            });
        }

        /// <summary>
        /// Inserts a new resource.
        /// </summary>
        /// <param name="postResource">
        /// A dto with the following fields:
        /// - ResourceName
        /// - ResourceUrl
        /// </param>
        public ApiResponse PostResource(DTO.PostResource postResource)
        {
            return ExecuteAndCatch(() =>
            {
                ExecuteWorkflow<DTO.PostResource, RM.WFPostResourceResult>(postResource,
                    new PostResourceValidator(this))
                    .ThrowExceptionIfFailed();
            });
        }

        /// <summary>
        /// Updates an existing resource.
        /// </summary>
        /// <param name="putResource">
        /// A dto with the following fields:
        /// - ResourceID
        /// - ResourceName
        /// - ResourceUrl
        /// </param>
        public ApiResponse PutResource(DTO.PutResource putResource)
        {
            return ExecuteAndCatch(() =>
            {
                ExecuteWorkflow<DTO.PutResource, RM.WFPutResourceResult>(putResource,
                    new PutResourceValidator(this))
                    .ThrowExceptionIfFailed();
            });
        }

        /// <summary>
        /// Returns all attachable files under the specified path.
        /// </summary>
        /// <param name="path">The path to look into. If null, root will be considered.</param>
        /// <returns>A list of AttachableFile objects (Name, IsFolder).</returns>
        public ApiResponse<List<RM.AttachableFile>> GetAttachableFiles(string path = null)
        {
            return ExecuteAndCatch(() =>
            {
                var result = AttachmentsHelper.GetAttachableFiles(path);

                return new ApiResponse<List<RM.AttachableFile>>
                {
                    Success = true,
                    Body = result
                };
            });
        }

        /// <summary>
        /// Returns all versions of a notification template.
        /// </summary>
        /// <param name="notificationId">The notification id.</param>
        /// <param name="languageId">The language id.</param>
        /// <param name="channelId">The channel id.</param>
        /// <returns>List of NotificationTemplateVersionBase objects.</returns>
        public ApiResponse<List<RM.NotificationTemplateVersionBase>> GetNotificationTemplateVersions(int notificationId, 
            int languageId, int channelId)
        {
            return ExecuteAndCatch(() =>
            {
                var readModel = new NOTIFICATIONV2_ReadModelInterface(UserContext);
                var items = readModel.GetNotificationTemplateVersions(notificationId, languageId, channelId);
                return new ApiResponse<List<RM.NotificationTemplateVersionBase>>
                {
                    Success = true,
                    Body = items
                };
            });
        }

        /// <summary>
        /// Returns the details for a specific notification template version.
        /// </summary>
        /// <param name="notificationTemplateHistoryId">The notification template history id.</param>
        /// <returns>A NotificationTemplateVersion object.</returns>
        public ApiResponse<RM.NotificationTemplateVersion> GetNotificationTemplateVersion(
            int notificationTemplateHistoryId)
        {
            return ExecuteAndCatch(() =>
            {
                var readModel = new NOTIFICATIONV2_ReadModelInterface(UserContext);
                var item = readModel.GetNotificationTemplateVersion(notificationTemplateHistoryId);
                return new ApiResponse<RM.NotificationTemplateVersion>
                {
                    Success = true,
                    Body = item
                };
            });
        }

        /// <summary>
        /// Inserts a notification template draft.
        /// </summary>
        /// <param name="dto">DTO of type PostNotificationTemplateDraft.</param>
        public ApiResponse PostNotificationTemplateDraft(DTO.PostNotificationTemplateDraft dto)
        {
            return ExecuteAndCatch(() =>
            {
                var internalDTO = new DTO.PostNotificationTemplateDraftInternal
                {
                    IsScoped = false,
                    Attachments = dto.Attachments,
                    ChannelID = dto.ChannelID,
                    FormatID = dto.FormatID,
                    LanguageID = dto.LanguageID,
                    Note = dto.Note,
                    NotificationID = dto.NotificationID,
                    StatusID = dto.StatusID,
                    TemplateContent = dto.TemplateContent,
                    TemplateTitle = dto.TemplateTitle,
                    MasterTemplateID = dto.MasterTemplateID
                };

                ExecuteWorkflow<DTO.PostNotificationTemplateDraftInternal, RM.WFPostNotificationTemplateDraftResult>(internalDTO,
                    new PostNotificationTemplateDraftInternalValidator(this))
                    .ThrowExceptionIfFailed();
            });
        }

        /// <summary>
        /// Updates a notification template draft.
        /// </summary>
        /// <param name="dto">DTO of type PutNotificationTemplateDraft.</param>
        public ApiResponse PutNotificationTemplateDraft(DTO.PutNotificationTemplateDraft dto)
        {
            return ExecuteAndCatch(() =>
            {
                var internalDTO = new DTO.PutNotificationTemplateDraftInternal
                {
                    IsScoped = false,
                    NotificationTemplateDraftID = dto.NotificationTemplateDraftID,
                    Attachments = dto.Attachments,
                    ChannelID = dto.ChannelID,
                    FormatID = dto.FormatID,
                    LanguageID = dto.LanguageID,
                    Note = dto.Note,
                    NotificationID = dto.NotificationID,
                    StatusID = dto.StatusID,
                    TemplateContent = dto.TemplateContent,
                    TemplateTitle = dto.TemplateTitle,
                    MasterTemplateID = dto.MasterTemplateID
                };

                ExecuteWorkflow<DTO.PutNotificationTemplateDraftInternal, RM.WFPutNotificationTemplateDraftResult>(internalDTO,
                    new PutNotificationTemplateDraftInternalValidator(this))
                    .ThrowExceptionIfFailed();
            });
        }

        /// <summary>
        /// Deletes a notification template draft.
        /// </summary>
        /// <param name="notificationTemplateDraftID">The id of the draft to delete.</param>
        public ApiResponse DeleteNotificationTemplateDraft(int notificationTemplateDraftID)
        {
            return ExecuteAndCatch(() =>
            {
                var dto = new DTO.DeleteNotificationTemplateDraftInternal
                {
                    IsScoped = false,
                    NotificationTemplateDraftId = notificationTemplateDraftID
                };

                ExecuteWorkflow<DTO.DeleteNotificationTemplateDraftInternal, RM.WFDeleteNotificationTemplateDraftResult>(dto,
                    new DeleteNotificationTemplateDraftInternalValidator(this))
                    .ThrowExceptionIfFailed();
            });
        }

        /// <summary>
        /// Returns a list of notification template drafts for a specific notification id.
        /// </summary>
        /// <param name="notificationId">The notification id.</param>
        /// <returns>List of NotificationTemplateDraft objects.</returns>
        public ApiResponse<List<RM.NotificationTemplateDraftBase>> GetNotificationTemplateDrafts(int notificationId)
        {
            return ExecuteAndCatch(() =>
            {
                var readModel = new NOTIFICATIONV2_ReadModelInterface(UserContext);
                var items = readModel.GetNotificationTemplateDrafts(notificationId);
                return new ApiResponse<List<RM.NotificationTemplateDraftBase>>
                {
                    Success = true,
                    Body = items
                };
            });
        }

        public ApiResponse<RM.NotificationTemplateDraft> GetNotificationTemplateDraft(int notificationTemplateDraftId)
        {
            return ExecuteAndCatch(() =>
            {
                var readModel = new NOTIFICATIONV2_ReadModelInterface(UserContext);
                var item = readModel.GetNotificationTemplateDraft(notificationTemplateDraftId);
                return new ApiResponse<RM.NotificationTemplateDraft>
                {
                    Success = true,
                    Body = item
                };
            });
        }

        /// <summary>
        /// Approves a notification template draft.
        /// </summary>
        /// <param name="dto">ApproveNotificationTemplateDraft dto with the following fields:
        /// - NotificationTemplateDraftId: the id of the draft (required).
        /// - PostponedToUtc: utc date for postponed approval (optional).
        /// - Note: text notes (required).
        /// </param>
        [HttpPost]
        public ApiResponse ApproveNotificationTemplateDraft(DTO.ApproveNotificationTemplateDraft dto)
        {
            return ExecuteAndCatch(() =>
            {
                var internalDto = new DTO.ApproveNotificationTemplateDraftInternal
                {
                    IsScoped = false,
                    Note = dto.Note,
                    NotificationTemplateDraftId = dto.NotificationTemplateDraftId,
                    PostponedToUtc = dto.PostponedToUtc
                };

                ExecuteWorkflow<DTO.ApproveNotificationTemplateDraftInternal, RM.WFApproveNotificationTemplateDraftResult>(internalDto,
                    new ApproveNotificationTemplateDraftInternalValidator(this))
                    .ThrowExceptionIfFailed();
            });
        }

        /// <summary>
        /// Rejects a notification template draft.
        /// </summary>
        /// <param name="dto">RejectNotificationTemplateDraft dto with the following fields:
        /// - NotificationTemplateDraftId: the id of the draft (required).
        /// - Note: text notes (required).
        /// </param>
        [HttpPost]
        public ApiResponse RejectNotificationTemplateDraft(DTO.RejectNotificationTemplateDraft dto)
        {
            return ExecuteAndCatch(() =>
            {
                var internalDto = new DTO.RejectNotificationTemplateDraftInternal
                {
                    IsScoped = false,
                    Note = dto.Note,
                    NotificationTemplateDraftId = dto.NotificationTemplateDraftId,
                };

                ExecuteWorkflow<DTO.RejectNotificationTemplateDraftInternal, RM.WFRejectNotificationTemplateDraftResult>(internalDto,
                    new RejectNotificationTemplateDraftInternalValidator(this))
                    .ThrowExceptionIfFailed();
            });
        }

        /// <summary>
        /// Sends a draft test email.
        /// </summary>
        /// <param name="dto">
        /// SendNotificationTemplateDraft dto with the following values to be specified:
        /// - NotificationTemplateDraftId: the id of the draft [required].
        /// - Address: the notification's recepient [required].
        /// - Parameters: the list of the parameters to replace in the notification's title and body [optional].
        /// </param>
        [HttpPost]
        public ApiResponse SendNotificationTemplateDraft(DTO.SendNotificationTemplateDraft dto)
        {
            return ExecuteAndCatch(() =>
            {
                if (string.IsNullOrEmpty(dto.Address))
                    throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_NO_ADDRESS_SPECIFIED);
                
                if (dto.Parameters != null)
                {
                    if (dto.Parameters.HasInvalidParametersNames())
                    {
                        throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_BAD_PARAMETER_NAME);
                    }
                    if (dto.Parameters.HasDuplicates())
                    {
                        throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_DUPLICATED_PARAMETER_NAME);
                    }
                }


                var readModel = new NOTIFICATIONV2_ReadModelInterface(UserContext);
                var draft = readModel.GetScopedNotificationTemplateDraft(dto.NotificationTemplateDraftId, UserContext.UserName);
                
                if (draft == null)
                    throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_NON_EXISTING_NOTIFICATION_TEMPLATE_DRAFT);


                //var address = new XML.DeliveryAddress(dto.Address);
                //if (draft.ChannelID != address.ChannelID)
                //    throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_SENDER_CHANNEL_MISMATCH);


                var notification = readModel.GetNotification(draft.NotificationID);
                var serviceType = readModel.GetServiceTypeDetails(notification.ServiceTypeID);


                //Validate Array Parameters
                new SendNotificationValidator(this).ValidateParameters(dto.Parameters, notification.Parameters);

                var parameters = new List<RM.NotificationParameter>();
                foreach (var notificationParam in notification.Parameters)
                {
                    string value = null;

                    if (!notificationParam.ParameterName.Contains("."))
                    {
                        var dtoParam = dto.Parameters.SingleOrDefault(p => p.ParameterName == notificationParam.ParameterName);

                        if (dtoParam == null && notificationParam.IsMandatory)
                            throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_REQUIRED_TEMPLATE_PARAMETERS_NOT_USED);

                        if (dtoParam != null)
                            value = dtoParam.ParameterValue;
                    }

                    parameters.Add(new RM.NotificationParameter
                    {
                        ParameterTypeID = notificationParam.ParameterTypeID,
                        ParameterName = notificationParam.ParameterName,
                        ParameterValue = value,
                        ToObfuscate = notificationParam.ToObfuscate
                    });
                }

                var providerInfo = readModel.GetSendingProviderInfo(serviceType.ServiceTypeID, draft.ChannelID, (CertificationTypes)notification.CertificationTypeID);
                var deliveryProvider = serviceType.DeliveryProviders.SingleOrDefault(dp => dp.ProviderID == providerInfo.ProviderID);

                if (deliveryProvider == null)
                    throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_NON_EXISTING_DELIVERY_PROVIDER);

                var overrideSender = notification.Senders.SingleOrDefault(s => s.ProviderTypeID == providerInfo.ProviderTypeID);
                var sender = overrideSender != null ? overrideSender.Sender : deliveryProvider.Sender;

                var attachments = new XML.SentAttachmentsCollection
                {
                    Items = draft.Attachments.Select(a => new XML.SentAttachment { SentAttachmentType = (int)SentAttachmentTypes.Stored, FilePath = a }).ToList()
                };

                var languageIsoCode =
                    readModel.GetLanguages()
                        .Where(l => l.IsoCode != "default" && l.LanguageID == draft.LanguageID)
                        .Select(l => l.IsoCode)
                        .FirstOrDefault();

                var internalDto = new DTO.OPSendNotificationTemplate
                {
                    TemplatedTitle = draft.TemplateTitle,
                    TemplatedContent = draft.TemplateContent,
                    Recipient = dto.Address,
                    Parameters = parameters,
                    Sender = sender,
                    Retries = 0,
                    MaxRetries = notification.MaxRetries,
                    MessageFormatId = draft.FormatID,
                    ServiceTypeID = serviceType.ServiceTypeID,
                    ChannelID = draft.ChannelID,
                    CertificationType = (CertificationTypes)notification.CertificationTypeID,
                    Attachments = attachments.ToXml(),
                    MasterTemplateID = draft.MasterTemplateID,
                    LanguageIsoCode = languageIsoCode,
                };

                ExecuteWorkflow<DTO.OPSendNotificationTemplate, RM.WFSendNotificationResult>(internalDto).ThrowExceptionIfFailed();
            });
        }

        /// <summary>
        /// Sends a template test email.
        /// </summary>
        /// <param name="dto">
        /// SendNotificationTemplate dto with the following values to be specified:
        /// - NotificationID: the id of notification [required].
        /// - LanguageID: the id of language [required].
        /// - ChannelID: the id of channel [required].
        /// - Address: the notification's recepient [required].
        /// - Parameters: the list of the parameters to replace in the notification's title and body [optional].
        /// </param>
        [HttpPost]
        public ApiResponse SendNotificationTemplate(DTO.SendNotificationTemplate dto)
        {
            return ExecuteAndCatch(() =>
            {
                if (string.IsNullOrEmpty(dto.Address))
                    throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_NO_ADDRESS_SPECIFIED);

                if (dto.Parameters != null)
                {
                    if (dto.Parameters.HasInvalidParametersNames())
                    {
                        throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_BAD_PARAMETER_NAME);
                    }
                    if (dto.Parameters.HasDuplicates())
                    {
                        throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_DUPLICATED_PARAMETER_NAME);
                    }
                }

                var readModel = new NOTIFICATIONV2_ReadModelInterface(UserContext);
                var template = readModel.GetScopedNotificationTemplate(dto.NotificationID, dto.LanguageID, dto.ChannelID, UserContext.UserName);

                if (template == null)
                    throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_NON_EXISTING_NOTIFICATION_TEMPLATE);

                //var address = new XML.DeliveryAddress(dto.Address);
                //if (template.ChannelID != address.ChannelID)
                //    throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_SENDER_CHANNEL_MISMATCH);

                var notification = readModel.GetNotification(template.NotificationID);
                var serviceType = readModel.GetServiceTypeDetails(notification.ServiceTypeID);

                //Validate Array Parameters
                new SendNotificationValidator(this).ValidateParameters(dto.Parameters, notification.Parameters);

                var parameters = new List<RM.NotificationParameter>();
                foreach (var notificationParam in notification.Parameters)
                {
                    string value = null;

                    if (!notificationParam.ParameterName.Contains("."))
                    {
                        var dtoParam = dto.Parameters.SingleOrDefault(p => p.ParameterName == notificationParam.ParameterName);

                        if (dtoParam == null && notificationParam.IsMandatory)
                            throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_REQUIRED_TEMPLATE_PARAMETERS_NOT_USED);

                        if (dtoParam != null)
                            value = dtoParam.ParameterValue;
                    }

                    parameters.Add(new RM.NotificationParameter
                    {
                        ParameterTypeID = notificationParam.ParameterTypeID,
                        ParameterName = notificationParam.ParameterName,
                        ParameterValue = value,
                        ToObfuscate = notificationParam.ToObfuscate
                    });
                }

                var providerInfo = readModel.GetSendingProviderInfo(serviceType.ServiceTypeID, template.ChannelID, (CertificationTypes)notification.CertificationTypeID);
                var deliveryProvider = serviceType.DeliveryProviders.SingleOrDefault(dp => dp.ProviderID == providerInfo.ProviderID);

                if (deliveryProvider == null)
                    throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_NON_EXISTING_DELIVERY_PROVIDER);

                // Get sender notification by LanguageID
                var overrideSender = notification.Senders.SingleOrDefault(s => s.ProviderTypeID == providerInfo.ProviderTypeID & s.LanguageID == dto.LanguageID);
                var sender = "";
                // Get sender notification by default LanguageID
                if (overrideSender == null || string.IsNullOrWhiteSpace(overrideSender.Sender))
                    overrideSender = notification.Senders.SingleOrDefault(s => s.ProviderTypeID == providerInfo.ProviderTypeID & s.LanguageID == 1);



                if (overrideSender == null || string.IsNullOrWhiteSpace(overrideSender.Sender))
                {
                    //Get sender serviceTypes by LanguageID
                    var serviceTypeProviderSender = deliveryProvider.ServiceTypeProviderSenders.SingleOrDefault(s => s.LanguageID == dto.LanguageID);
                    // Get default sender serviceTypes 
                    if (serviceTypeProviderSender == null || string.IsNullOrWhiteSpace(serviceTypeProviderSender.Sender))
                        sender = deliveryProvider.Sender;
                    else
                        sender = serviceTypeProviderSender.Sender;
                }
                else
                    sender = overrideSender.Sender;




                var attachments = new XML.SentAttachmentsCollection
                {
                    Items = template.Attachments.Select(a => new XML.SentAttachment { SentAttachmentType = (int)SentAttachmentTypes.Stored, FilePath = a }).ToList()
                };

                var languageIsoCode =
                    readModel.GetLanguages()                    
                        .Where(l => l.IsoCode != "default" && l.LanguageID == dto.LanguageID)
                        .Select(l => l.IsoCode)
                        .FirstOrDefault();

                var internalDto = new DTO.OPSendNotificationTemplate
                {
                    TemplatedTitle = template.TemplateTitle,
                    TemplatedContent = template.TemplateContent,
                    Recipient = dto.Address,
                    Parameters = parameters,
                    Sender = sender,
                    Retries = 0,
                    MaxRetries = notification.MaxRetries,
                    MessageFormatId = template.FormatID,
                    ServiceTypeID = serviceType.ServiceTypeID,
                    ChannelID = template.ChannelID,
                    CertificationType = (CertificationTypes)notification.CertificationTypeID,
                    Attachments = attachments.ToXml(),
                    MasterTemplateID = template.MasterTemplateID,
                    LanguageIsoCode = languageIsoCode,
                    NotificationID = dto.NotificationID
                };

                ExecuteWorkflow<DTO.OPSendNotificationTemplate, RM.WFSendNotificationResult>(internalDto).ThrowExceptionIfFailed();
            });
        }

        /// <summary>
        /// Deletes a resource by id.
        /// </summary>
        /// <param name="resourceId">The id of the resource to delete.</param>        
        public ApiResponse DeleteResource(int resourceId)
        {
            return ExecuteAndCatch(() =>
            {
                if (resourceId <= 0)
                    throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_BAD_RESOURCE_ID);

                var dto = new DTO.DeleteResourceInternal
                {
                    ResourceId = resourceId
                };
                ExecuteWorkflow<DTO.DeleteResourceInternal, RM.WFDeleteResourceResult>(dto).ThrowExceptionIfFailed();
            });
        }

        /// <summary>
        /// Checks if a notification has been sent by looking in SQL Server and MongoDB.
        /// </summary>
        /// <param name="serviceTypeCode">The notification's service type code [Required]</param>
        /// <param name="notificationTypeCode">The notification's notification type code [Required]</param>
        /// <param name="orderId">The notification's order Id [Optional]</param>
        /// <param name="serviceId">The notification's service Id [Optional]</param>
        /// <param name="contractCode">The notification's contract code [Optional]</param>
        /// <param name="uniqueContextCode">The notification's unique context code [Optional]</param>
        /// <returns>True if the notification has been sent.</returns>
        [HttpGet]
        public ApiResponse<bool> IsNotificationSent(string serviceTypeCode, string notificationTypeCode, 
            string orderId = null, int? serviceId = null, string contractCode = null, string uniqueContextCode = null)
        {
            return ExecuteAndCatch(() =>
            {
                if (string.IsNullOrWhiteSpace(serviceTypeCode) || serviceTypeCode.Length > 50)
                    throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_BAD_SERVICE_TYPE_CODE);
                if (string.IsNullOrWhiteSpace(notificationTypeCode) || notificationTypeCode.Length > 50)
                    throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_BAD_NOTIFICATION_TYPE_CODE);

                var readModel = new NOTIFICATIONV2_ReadModelInterface(UserContext);
                var isSent = readModel.IsNotificationSent(serviceTypeCode, notificationTypeCode, orderId, serviceId, contractCode, uniqueContextCode);
                return new ApiResponse<bool>
                {
                    Success = true,
                    Body = isSent
                };
            });
        }

        /// <summary>
        /// Upsert a batch of notification templates.
        /// </summary>
        /// <param name="dto">
        /// A dto with a property named 'Items' containing a list of objects with the following properties:        
        /// - NotificationID
        /// - LanguageID
        /// - ChannelID
        /// - FormatID
        /// - TemplateTitle
        /// - TemplateContent
        /// - Attachments
        /// - Note
        /// - MasterTemplateID
        /// - ToDelete
        /// </param>
        [HttpPost]
        public ApiResponse SaveNotificationTemplates(DTO.SaveNotificationTemplates dto)
        {
            return ExecuteAndCatch(() =>
            {
                List<DTO.SaveNotificationTemplateItemInternal> templatesInternal = null;

                if (dto != null && dto.Items != null)
                {
                    templatesInternal =
                        dto.Items.Select(t => new DTO.SaveNotificationTemplateItemInternal
                        {
                            IsScoped = false,
                            ToDelete = t.ToDelete,
                            Attachments = t.Attachments,
                            ChannelID = t.ChannelID,
                            FormatID = t.FormatID,
                            LanguageID = t.LanguageID,
                            NotificationID = t.NotificationID,
                            TemplateContent = t.TemplateContent,
                            TemplateTitle = t.TemplateTitle,
                            Note = t.Note,
                            MasterTemplateID = t.MasterTemplateID
                        })
                        .ToList();
                }

                ExecuteWorkflow<List<DTO.SaveNotificationTemplateItemInternal>, RM.WFSaveNotificationTemplatesResult>(templatesInternal,
                    new SaveNotificationTemplatesInternalValidator(this))
                    .ThrowExceptionIfFailed();
            });
        }

        // "scoped" api actions

        public ApiResponse DeleteScopedNotification(int notificationID)
        {
            return ExecuteAndCatch(() =>
            {
                var deleteNotification = new DTO.DeleteNotificationInternal
                {
                    NotificationID = notificationID,
                    IsScoped = true
                };
                ExecuteWorkflow<DTO.DeleteNotificationInternal, RM.WFDeleteNotificationResult>(deleteNotification,
                    new DeleteNotificationValidator(this))
                    .ThrowExceptionIfFailed();
            });
        }

        public ApiResponse<RM.Notification> GetScopedNotification(int notificationID)
        {
            return ExecuteAndCatch(() =>
            {
                var readModel = new NOTIFICATIONV2_ReadModelInterface(UserContext);
                var item = readModel.GetScopedNotification(notificationID, UserContext.UserName);
                return new ApiResponse<RM.Notification>
                {
                    Success = true,
                    Body = item
                };
            });
        }

        public ApiResponse<RM.Notification> GetScopedNotificationByCode(string serviceTypeCode, string notificationTypeCode)
        {
            return ExecuteAndCatch(() =>
            {
                var readModel = new NOTIFICATIONV2_ReadModelInterface(UserContext);
                var item = readModel.GetScopedNotificationByCode(serviceTypeCode, notificationTypeCode);
                return new ApiResponse<RM.Notification>
                {
                    Success = true,
                    Body = item
                };
            });
        }

        public ApiResponse<PaginatedResult<RM.NotificationInfo>> GetScopedNotifications(
            int pageNum, int pageSize,
            int? serviceTypeID = null,
            int? notificationTypeID = null,
            string contains = null,
            string sortBy = null,
            string sortMode = null)
        {
            return ExecuteAndCatch(() =>
            {
                ValidatePaginationAndSortingParameters<RM.NotificationInfo>(pageNum, pageSize, sortBy, sortMode);

                var readModel = new NOTIFICATIONV2_ReadModelInterface(UserContext);
                var items = readModel.GetScopedNotifications(pageNum, pageSize, UserContext.UserName, serviceTypeID, notificationTypeID, contains, sortBy, sortMode);
                return new ApiResponse<PaginatedResult<RM.NotificationInfo>>
                {
                    Success = true,
                    Body = items
                };
            });
        }

        public ApiResponse PostScopedNotification(DTO.PostNotification postNotification)
        {
            return ExecuteAndCatch(() =>
            {
                var postNotificationInternal = new DTO.PostNotificationInternal
                {
                    Description = postNotification.Description,
                    IsScoped = true,
                    MaxRetries = postNotification.MaxRetries,
                    NotificationTypeID = postNotification.NotificationTypeID,
                    Parameters = postNotification.Parameters,
                    QueueID = postNotification.QueueID,
                    Senders = postNotification.Senders,
                    ServiceTypeID = postNotification.ServiceTypeID
                };
                ExecuteWorkflow<DTO.PostNotificationInternal, RM.WFPostNotificationInternalResult>(postNotificationInternal,
                    new PostNotificationInternalValidator(this))
                    .ThrowExceptionIfFailed();
            });
        }

        public ApiResponse PutScopedNotification(DTO.PutNotification putNotification)
        {
            return ExecuteAndCatch(() =>
            {
                var putNotificationInternal = new DTO.PutNotificationInternal
                {
                    Description = putNotification.Description,
                    IsScoped = true,
                    MaxRetries = putNotification.MaxRetries,
                    NotificationID = putNotification.NotificationID,
                    NotificationTypeID = putNotification.NotificationTypeID,
                    Parameters = putNotification.Parameters,
                    QueueID = putNotification.QueueID,
                    Senders = putNotification.Senders,
                    ServiceTypeID = putNotification.ServiceTypeID
                };
                ExecuteWorkflow<DTO.PutNotificationInternal, RM.WFPutNotificationInternalResult>(putNotificationInternal,
                    new PutNotificationInternalValidator(this))
                    .ThrowExceptionIfFailed();
            });
        }

        public ApiResponse<RM.NotificationTemplate> GetScopedNotificationTemplate(
            int notificationID, int languageID, int channelID)
        {
            return ExecuteAndCatch(() =>
            {
                var readModel = new NOTIFICATIONV2_ReadModelInterface(UserContext);
                var item = readModel.GetScopedNotificationTemplate(notificationID, languageID, channelID, UserContext.UserName);
                return new ApiResponse<RM.NotificationTemplate>
                {
                    Success = true,
                    Body = item
                };
            });
        }

        public ApiResponse PostScopedNotificationTemplate(DTO.PostNotificationTemplate postNotificationTemplate)
        {
            return ExecuteAndCatch(() =>
            {
                var postNotificationTemplateInternal = new DTO.PostNotificationTemplateInternal
                {
                    Attachments = postNotificationTemplate.Attachments,
                    ChannelID = postNotificationTemplate.ChannelID,
                    FormatID = postNotificationTemplate.FormatID,
                    IsScoped = true,
                    LanguageID = postNotificationTemplate.LanguageID,
                    NotificationID = postNotificationTemplate.NotificationID,
                    TemplateContent = postNotificationTemplate.TemplateContent,
                    TemplateTitle = postNotificationTemplate.TemplateTitle,
                    Note = postNotificationTemplate.Note,
                    MasterTemplateID = postNotificationTemplate.MasterTemplateID
                };
                ExecuteWorkflow<DTO.PostNotificationTemplateInternal, RM.WFPostNotificationTemplateInternalResult>(postNotificationTemplateInternal,
                    new PostNotificationTemplateInternalValidator(this))
                    .ThrowExceptionIfFailed();
            });
        }

        public ApiResponse PutScopedNotificationTemplate(DTO.PutNotificationTemplate putNotificationTemplate)
        {
            return ExecuteAndCatch(() =>
            {
                var putNotificationTemplateInternal = new DTO.PutNotificationTemplateInternal
                {
                    Attachments = putNotificationTemplate.Attachments,
                    ChannelID = putNotificationTemplate.ChannelID,
                    FormatID = putNotificationTemplate.FormatID,
                    IsScoped = true,
                    LanguageID = putNotificationTemplate.LanguageID,
                    NotificationID = putNotificationTemplate.NotificationID,
                    TemplateContent = putNotificationTemplate.TemplateContent,
                    TemplateTitle = putNotificationTemplate.TemplateTitle,
                    Note = putNotificationTemplate.Note,
                    MasterTemplateID = putNotificationTemplate.MasterTemplateID
                };
                ExecuteWorkflow<DTO.PutNotificationTemplateInternal, RM.WFPutNotificationTemplateInternalResult>(putNotificationTemplateInternal,
                    new PutNotificationTemplateInternalValidator(this))
                    .ThrowExceptionIfFailed();
            });
        }

        [HttpPost]
        public ApiResponse DeleteScopedNotificationTemplate(DTO.DeleteNotificationTemplate deleteNotificationTemplate)
        {
            return ExecuteAndCatch(() =>
            {
                var deleteNotificationTemplateInternal = new DTO.DeleteNotificationTemplateInternal
                {
                    NotificationID = deleteNotificationTemplate.NotificationID,
                    LanguageID = deleteNotificationTemplate.LanguageID,
                    ChannelID = deleteNotificationTemplate.ChannelID,
                    IsScoped = true,
                    Note = deleteNotificationTemplate.Note
                };
                ExecuteWorkflow<DTO.DeleteNotificationTemplateInternal, RM.WFDeleteNotificationTemplateResult>(deleteNotificationTemplateInternal,
                    new DeleteNotificationTemplateInternalValidator(this))
                    .ThrowExceptionIfFailed();
            });
        }

        public ApiResponse<List<RM.NotificationTemplateVersionBase>> GetScopedNotificationTemplateVersions(int notificationId,
            int languageId, int channelId)
        {
            return ExecuteAndCatch(() =>
            {
                var readModel = new NOTIFICATIONV2_ReadModelInterface(UserContext);
                var items = readModel.GetScopedNotificationTemplateVersions(notificationId, languageId, channelId, UserContext.UserName);
                return new ApiResponse<List<RM.NotificationTemplateVersionBase>>
                {
                    Success = true,
                    Body = items
                };
            });
        }

        public ApiResponse<RM.NotificationTemplateVersion> GetScopedNotificationTemplateVersion(
            int notificationTemplateHistoryId)
        {
            return ExecuteAndCatch(() =>
            {
                var readModel = new NOTIFICATIONV2_ReadModelInterface(UserContext);
                var item = readModel.GetScopedNotificationTemplateVersion(notificationTemplateHistoryId, UserContext.UserName);
                return new ApiResponse<RM.NotificationTemplateVersion>
                {
                    Success = true,
                    Body = item
                };
            });
        }

        public ApiResponse PostScopedNotificationTemplateDraft(DTO.PostNotificationTemplateDraft dto)
        {
            return ExecuteAndCatch(() =>
            {
                var internalDTO = new DTO.PostNotificationTemplateDraftInternal
                {
                    IsScoped = true,
                    Attachments = dto.Attachments,
                    ChannelID = dto.ChannelID,
                    FormatID = dto.FormatID,
                    LanguageID = dto.LanguageID,
                    Note = dto.Note,
                    NotificationID = dto.NotificationID,
                    StatusID = dto.StatusID,
                    TemplateContent = dto.TemplateContent,
                    TemplateTitle = dto.TemplateTitle,
                    MasterTemplateID = dto.MasterTemplateID
                };

                ExecuteWorkflow<DTO.PostNotificationTemplateDraftInternal, RM.WFPostNotificationTemplateDraftResult>(internalDTO,
                    new PostNotificationTemplateDraftInternalValidator(this))
                    .ThrowExceptionIfFailed();
            });
        }

        public ApiResponse PutScopedNotificationTemplateDraft(DTO.PutNotificationTemplateDraft dto)
        {
            return ExecuteAndCatch(() =>
            {
                var internalDTO = new DTO.PutNotificationTemplateDraftInternal
                {
                    IsScoped = true,
                    NotificationTemplateDraftID = dto.NotificationTemplateDraftID,
                    Attachments = dto.Attachments,
                    ChannelID = dto.ChannelID,
                    FormatID = dto.FormatID,
                    LanguageID = dto.LanguageID,
                    Note = dto.Note,
                    NotificationID = dto.NotificationID,
                    StatusID = dto.StatusID,
                    TemplateContent = dto.TemplateContent,
                    TemplateTitle = dto.TemplateTitle,
                    MasterTemplateID = dto.MasterTemplateID
                };

                ExecuteWorkflow<DTO.PutNotificationTemplateDraftInternal, RM.WFPutNotificationTemplateDraftResult>(internalDTO,
                    new PutNotificationTemplateDraftInternalValidator(this))
                    .ThrowExceptionIfFailed();
            });
        }

        public ApiResponse DeleteScopedNotificationTemplateDraft(int notificationTemplateDraftID)
        {
            return ExecuteAndCatch(() =>
            {
                var dto = new DTO.DeleteNotificationTemplateDraftInternal
                {
                    IsScoped = true,
                    NotificationTemplateDraftId = notificationTemplateDraftID
                };

                ExecuteWorkflow<DTO.DeleteNotificationTemplateDraftInternal, RM.WFDeleteNotificationTemplateDraftResult>(dto,
                    new DeleteNotificationTemplateDraftInternalValidator(this))
                    .ThrowExceptionIfFailed();
            });
        }

        public ApiResponse<List<RM.NotificationTemplateDraftBase>> GetScopedNotificationTemplateDrafts(int notificationId)
        {
            return ExecuteAndCatch(() =>
            {
                var readModel = new NOTIFICATIONV2_ReadModelInterface(UserContext);
                var items = readModel.GetScopedNotificationTemplateDrafts(notificationId, UserContext.UserName);
                return new ApiResponse<List<RM.NotificationTemplateDraftBase>>
                {
                    Success = true,
                    Body = items
                };
            });
        }

        public ApiResponse<RM.NotificationTemplateDraft> GetScopedNotificationTemplateDraft(int notificationTemplateDraftId)
        {
            return ExecuteAndCatch(() =>
            {
                var readModel = new NOTIFICATIONV2_ReadModelInterface(UserContext);
                var item = readModel.GetScopedNotificationTemplateDraft(notificationTemplateDraftId, UserContext.UserName);
                return new ApiResponse<RM.NotificationTemplateDraft>
                {
                    Success = true,
                    Body = item
                };
            });
        }

        [HttpPost]
        public ApiResponse ApproveScopedNotificationTemplateDraft(DTO.ApproveNotificationTemplateDraft dto)
        {
            return ExecuteAndCatch(() =>
            {
                var internalDto = new DTO.ApproveNotificationTemplateDraftInternal
                {
                    IsScoped = true,
                    Note = dto.Note,
                    NotificationTemplateDraftId = dto.NotificationTemplateDraftId,
                    PostponedToUtc = dto.PostponedToUtc
                };

                ExecuteWorkflow<DTO.ApproveNotificationTemplateDraftInternal, RM.WFApproveNotificationTemplateDraftResult>(internalDto,
                    new ApproveNotificationTemplateDraftInternalValidator(this))
                    .ThrowExceptionIfFailed();
            });
        }

        [HttpPost]
        public ApiResponse RejectScopedNotificationTemplateDraft(DTO.RejectNotificationTemplateDraft dto)
        {
            return ExecuteAndCatch(() =>
            {
                var internalDto = new DTO.RejectNotificationTemplateDraftInternal
                {
                    IsScoped = true,
                    Note = dto.Note,
                    NotificationTemplateDraftId = dto.NotificationTemplateDraftId,
                };

                ExecuteWorkflow<DTO.RejectNotificationTemplateDraftInternal, RM.WFRejectNotificationTemplateDraftResult>(internalDto,
                    new RejectNotificationTemplateDraftInternalValidator(this))
                    .ThrowExceptionIfFailed();
            });
        }

        [HttpPost]
        public ApiResponse SaveScopedNotificationTemplates(DTO.SaveNotificationTemplates dto)
        {
            return ExecuteAndCatch(() =>
            {
                List<DTO.SaveNotificationTemplateItemInternal> templatesInternal = null;

                if (dto != null && dto.Items != null)
                {
                    templatesInternal =
                        dto.Items.Select(t => new DTO.SaveNotificationTemplateItemInternal
                        {
                            IsScoped = true,
                            ToDelete = t.ToDelete,
                            Attachments = t.Attachments,
                            ChannelID = t.ChannelID,
                            FormatID = t.FormatID,
                            LanguageID = t.LanguageID,
                            NotificationID = t.NotificationID,
                            TemplateContent = t.TemplateContent,
                            TemplateTitle = t.TemplateTitle,
                            Note = t.Note,
                            MasterTemplateID = t.MasterTemplateID
                        })
                        .ToList();
                }

                ExecuteWorkflow<List<DTO.SaveNotificationTemplateItemInternal>, RM.WFSaveNotificationTemplatesResult>(templatesInternal,
                    new SaveNotificationTemplatesInternalValidator(this))
                    .ThrowExceptionIfFailed();
            });
        }

        /* QUEUE */

        /// <summary>
        /// Updates QueueID of an existing notification.
        /// </summary>
        /// <param name="putNotificationQueue">
        /// A dto with the following fields:
        /// - NotificationID
        /// - QueueID
        /// </param>
        public ApiResponse PutNotificationQueue(DTO.PutNotificationQueue putNotificationQueue)
        {
            return ExecuteAndCatch(() =>
            {
                ExecuteWorkflow<DTO.PutNotificationQueue, RM.WFPutNotificationQueueResult>(putNotificationQueue,
                    new PutNotificationQueueInternalValidator(this))
                    .ThrowExceptionIfFailed();
            });
        }

    }
}