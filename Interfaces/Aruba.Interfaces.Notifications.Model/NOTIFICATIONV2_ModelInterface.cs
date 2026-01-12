using Aruba.Business.Notifications.Model.DeliveryProvider;
using Aruba.Business.Notifications.Model.Enums;
using Aruba.Interfaces.Common;
using Aruba.Interfaces.Notifications.Model.Extensions;
using Aruba.Interfaces.Notifications.Model.XMLParameters;
using Aruba.Notifications.DAL;
using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Objects;
using System.Linq;
using DTO = Aruba.Business.Notifications.Model.DTO;
using RM = Aruba.Business.Notifications.Model.ReadModel;

namespace Aruba.Interfaces.Notifications.Model
{
    public class NOTIFICATIONV2_ModelInterface : NOTIFICATIONV2_ReadModelInterface
    {
        ArubaNotificationsFullDAL dalNotifications = new ArubaNotificationsFullDAL();

        public NOTIFICATIONV2_ModelInterface(UserContext userContext)
            : base(userContext)
        {
            base.SetDal(dalNotifications);
        }

        public int PostServiceType(string serviceTypeCode, string description, List<DTO.ServiceTypeProvider> deliveryProviders, string createdBy)
        {
            return RemapInfrastructureSqlException(() =>
            {
                var xmlParameters = deliveryProviders.ToXMLParameter();
                var newID = new ObjectParameter("ID", typeof(int));
                dalNotifications.Context.USP_Notifications_PostServiceType(serviceTypeCode, description, xmlParameters.ToXml(), createdBy, newID);
                return (int)newID.Value;
            });
        }

        public void DeleteServiceTypeUser(int serviceTypeUserID)
        {
            RemapInfrastructureSqlException(() =>
            {
                dalNotifications.Context.USP_Notifications_DeleteServiceTypeUser(serviceTypeUserID);
            });
        }

        public int PostServiceTypeUser(int serviceTypeID, string userName, string createdBy)
        {
            return RemapInfrastructureSqlException(() =>
            {
                var newID = new ObjectParameter("ID", typeof(int));
                dalNotifications.Context.USP_Notifications_PostServiceTypeUser(serviceTypeID, userName, createdBy, newID);
                return (int)newID.Value;
            });
        }

        public void PutServiceType(int serviceTypeID, string serviceTypeCode, string description, List<DTO.ServiceTypeProvider> deliveryProviders,
            string modifiedBy)
        {
            RemapInfrastructureSqlException(() =>
            {
                var xmlParameters = deliveryProviders.ToXMLParameter();
                var xmlroot = xmlParameters.ToXml();
                dalNotifications.Context.USP_Notifications_PutServiceType(serviceTypeID, serviceTypeCode, description, xmlParameters.ToXml(), modifiedBy);


            });
        }

        public void PutScopedServiceType(int serviceTypeID, string description, List<DTO.ServiceTypeProvider> deliveryProviders,
            string modifiedBy)
        {
            RemapInfrastructureSqlException(() =>
            {
                var xmlParameters = deliveryProviders.ToXMLParameter();
                dalNotifications.Context.USP_Notifications_PutScopedServiceType(serviceTypeID, description, xmlParameters.ToXml(), modifiedBy);
            });
        }

        public RM.PostNotificationResult PostNotification(int serviceTypeID, int notificationTypeID, string description, int priority, int queueID,
            int maxRetries, CertificationTypes certificationType, List<DTO.NotificationSender> senders, List<DTO.Parameter> parameters,
            string createdBy, bool isScoped)
        {
            return RemapInfrastructureSqlException(() =>
            {
                var xmlSenders = senders.ToXMLParameter();
                var xmlParameters = parameters.ToXMLParameter();

                if (queueID == 0)
                {
                    queueID = -1;
                }
                var newID = new ObjectParameter("ID", typeof(int));
                var updatedReleases = new ObjectParameter("UpdatedReleases", typeof(string));
                dalNotifications.Context.USP_Notifications_PostNotification(serviceTypeID, notificationTypeID, description, priority, queueID,
                    maxRetries, (int)certificationType, xmlSenders.ToXml(), xmlParameters.ToXml(), createdBy, isScoped, newID, updatedReleases);

                return new RM.PostNotificationResult
                {
                    InsertedId = (int)newID.Value,
                    UpdatedReleases = updatedReleases.ToListOfUpdatedReleases()
                };
            });
        }

        public List<RM.UpdatedRelease> PutNotification(int notificationID, int serviceTypeID, int notificationTypeID, string description, int priority, int queueID,
            int maxRetries, CertificationTypes certificationType, List<DTO.NotificationSender> senders, List<DTO.Parameter> parameters,
            string createdBy, bool isScoped)
        {
            return RemapInfrastructureSqlException(() =>
            {
                var xmlSenders = senders.ToXMLParameter();
                var xmlParameters = parameters.ToXMLParameter();
                if (queueID == 0)
                {
                    queueID = -1;
                }
                var updatedReleases = new ObjectParameter("UpdatedReleases", typeof(string));
                dalNotifications.Context.USP_Notifications_PutNotification(notificationID, serviceTypeID, notificationTypeID, description, priority,
                    maxRetries, (int)certificationType, xmlSenders.ToXml(), xmlParameters.ToXml(), createdBy, isScoped, updatedReleases, queueID);

                return updatedReleases.ToListOfUpdatedReleases();
            });
        }

        public void DeleteNotification(int notificationID, string userName = null, bool? isScoped = null)
        {
            RemapInfrastructureSqlException(() =>
            {
                dalNotifications.Context.USP_Notifications_DeleteNotification(notificationID, userName, isScoped);
            });
        }

        public void PutNotificationType(int notificationTypeID, string notificationTypeCode, string description, string userName)
        {
            RemapInfrastructureSqlException(() =>
            {
                dalNotifications.Context.USP_Notifications_PutNotificationType(notificationTypeID, notificationTypeCode, description, userName);
            });
        }

        public int PostNotificationType(string notificationTypeCode, string description, string userName)
        {
            return RemapInfrastructureSqlException(() =>
            {
                var newID = new ObjectParameter("ID", typeof(int));
                dalNotifications.Context.USP_Notifications_PostNotificationType(notificationTypeCode, description, userName, newID);
                return (int)newID.Value;
            });
        }

        public void DeleteNotificationType(int notificationTypeID)
        {
            RemapInfrastructureSqlException(() =>
            {
                dalNotifications.Context.USP_Notifications_DeleteNotificationType(notificationTypeID);
            });
        }

        public void DeleteServiceType(int serviceTypeID)
        {
            RemapInfrastructureSqlException(() =>
            {
                dalNotifications.Context.USP_Notifications_DeleteServiceType(serviceTypeID);
            });
        }

        public List<RM.UpdatedRelease> PostNotificationTemplate(
            int notificationID,
            int languageID,
            int channelID,
            int formatID,
            string templateTitle,
            string templateContent,
            List<DTO.UsedParameter> usedParameters,
            string usedResources,
            int? masterTemplateID,
            List<string> attachments,
            string note,
            string createdBy,
            bool isScoped)
        {
            return RemapInfrastructureSqlException(() =>
            {
                var updatedReleases = new ObjectParameter("UpdatedReleases", typeof(string));
                var usedSnippets = SnippetsParser.GetUsedSnippetsSummary(templateContent);
                dalNotifications.Context.USP_Notifications_PostNotificationTemplate(
                    notificationID,
                    languageID,
                    channelID,
                    formatID,
                    templateTitle,
                    templateContent,
                    usedParameters.ToXMLParameter().ToXml(),
                    usedResources,
                    usedSnippets.ToXml(),
                    masterTemplateID,
                    attachments.ToXMLParameter().ToXml(),
                    note,
                    createdBy,
                    isScoped,
                    updatedReleases);

                return updatedReleases.ToListOfUpdatedReleases();
            });
        }

        public List<RM.UpdatedRelease> PutNotificationTemplate(
            int notificationID,
            int languageID,
            int channelID,
            int formatID,
            string templateTitle,
            string templateContent,
            List<DTO.UsedParameter> usedParameters,
            string usedResources,
            int? masterTemplateID,
            List<string> attachments,
            string note,
            string createdBy,
            bool isScoped)
        {
            return RemapInfrastructureSqlException(() =>
            {
                var updatedReleases = new ObjectParameter("UpdatedReleases", typeof(string));
                var usedSnippets = SnippetsParser.GetUsedSnippetsSummary(templateContent);
                dalNotifications.Context.USP_Notifications_PutNotificationTemplate(
                    notificationID,
                    languageID,
                    channelID,
                    formatID,
                    templateTitle,
                    templateContent,
                    usedParameters.ToXMLParameter().ToXml(),
                    usedResources,
                    usedSnippets.ToXml(),
                    masterTemplateID,
                    attachments.ToXMLParameter().ToXml(),
                    note,
                    createdBy,
                    isScoped,
                    updatedReleases);

                return updatedReleases.ToListOfUpdatedReleases();
            });
        }

        public List<RM.UpdatedRelease> DeleteNotificationTemplate(int notificationID, int languageID, int channelID,
            string note, string userName = null, bool? isScoped = null)
        {
            return RemapInfrastructureSqlException(() =>
            {
                var updatedReleases = new ObjectParameter("UpdatedReleases", typeof(string));
                dalNotifications.Context.USP_Notifications_DeleteNotificationTemplate(
                    notificationID,
                    languageID,
                    channelID,
                    note,
                    userName,
                    isScoped,
                    updatedReleases);

                return updatedReleases.ToListOfUpdatedReleases();
            });
        }

        public RM.PostResourceResult PostResource(string resourceName, string resourceUrl)
        {
            return RemapInfrastructureSqlException(() =>
            {
                var newID = new ObjectParameter("ID", typeof(int));
                var updatedReleases = new ObjectParameter("UpdatedReleases", typeof(string));
                dalNotifications.Context.USP_Notifications_PostResource(resourceName, resourceUrl, UserContext.UserName, newID, updatedReleases);
                return new RM.PostResourceResult
                {
                    InsertedId = (int)newID.Value,
                    UpdatedReleases = updatedReleases.ToListOfUpdatedReleases()
                };
            });
        }

        public List<RM.UpdatedRelease> PutResource(int resourceId, string resourceName, string resourceUrl)
        {
            return RemapInfrastructureSqlException(() =>
            {
                var updatedReleases = new ObjectParameter("UpdatedReleases", typeof(string));
                dalNotifications.Context.USP_Notifications_PutResource(resourceId, resourceName, resourceUrl, UserContext.UserName, updatedReleases);
                return updatedReleases.ToListOfUpdatedReleases();
            });
        }

        public int PostDeliveryProvider(int providerTypeID, string name, string description,
            string providerConfig, CertificationTypes certificationType, string createdBy)
        {
            return RemapInfrastructureSqlException(() =>
            {
                var newID = new ObjectParameter("ID", typeof(int));
                dalNotifications.Context.USP_Notifications_PostDeliveryProvider(providerTypeID, name, description,
                    providerConfig, (int)certificationType, createdBy, newID);
                return (int)newID.Value;
            });
        }

        public void PutDeliveryProvider(int providerID, int providerTypeID, string name, string description,
            string providerConfig, CertificationTypes certificationType, string modifiedBy)
        {
            RemapInfrastructureSqlException(() =>
            {
                dalNotifications.Context.USP_Notifications_PutDeliveryProvider(providerID, providerTypeID, name, description,
                    providerConfig, (int)certificationType, modifiedBy);
            });
        }

        public void DeleteDeliveryProvider(int providerID)
        {
            RemapInfrastructureSqlException(() =>
            {
                dalNotifications.Context.USP_Notifications_DeleteDeliveryProvider(providerID);
            });
        }

        public DTO.SendNotificationInternal SendNotification(string serviceTypeCode, string notificationTypeCode, string languageIsoCode,
            DeliveryAddressesCollection addresses, List<DTO.SendNotificationParameter> parameters, List<Guid> attachments, int maxMailSize, int tempFilesExpireMinutes, string sentBy, DTO.AdditionalInfo additionInfo = null, object customInfo = null, string replyTo = null, string senderCustom = null)
        {
            return RemapInfrastructureSqlException(() =>
            {
                int? companyID = null, customerID = null, serviceID = null;
                string orderID = null, contractCode = null, uniqueContextCode = null;
                if (additionInfo != null)
                {
                    companyID = additionInfo.CompanyID;
                    customerID = additionInfo.CustomerID;
                    orderID = additionInfo.OrderID;
                    serviceID = additionInfo.ServiceID;
                    contractCode = additionInfo.ContractCode;
                    uniqueContextCode = additionInfo.UniqueContextCode;
                }

                var notificationEventID = new ObjectParameter("NotificationEventID", typeof(long));
                var queueID = new ObjectParameter("QueueID", typeof(int));
                var priority = new ObjectParameter("Priority", typeof(int));
                var serviceTypeID = new ObjectParameter("ServiceTypeID", typeof(int));
                var customInfoJson = customInfo != null ? JsonSerializer.ObjectToString(customInfo) : null;
                var deliveryDataInternals =
                    dalNotifications.Context.USP_Notifications_SendNotification(
                                               serviceTypeCode: serviceTypeCode,
                                               notificationTypeCode: notificationTypeCode,
                                               languageIsoCode: languageIsoCode,
                                               addresses: addresses.ToXml(),
                                               parameters: parameters.ToXMLParameter().ToXml(),
                                               attachments: attachments.ToXMLParameter().ToXml(),
                                               maxMailSize: maxMailSize,
                                               tempFilesExpireMinutes: tempFilesExpireMinutes,
                                               companyID: companyID,
                                               customerID: customerID,
                                               orderID: orderID,
                                               serviceID: serviceID,
                                               contractCode: contractCode,
                                               uniqueContextCode: uniqueContextCode,
                                               customInfo: customInfoJson,
                                               userName: sentBy,
                                               serviceTypeID: serviceTypeID,
                                               notificationEventID: notificationEventID,
                                               queueID: queueID,
                                               priority: priority,
                                               replyTo: replyTo,
                                               senderCustom: senderCustom

                                        ).Select(u => new DTO.SendingNotificationDeliveryDataInternal
                                        {
                                            ChannelID = u.ChannelID,
                                            DeliveryDataID = u.DeliveryDataID,
                                            CertificationType = (CertificationTypes)u.CertificationTypeID
                                        }).ToList();

                return new DTO.SendNotificationInternal
                {
                    NotificationEventID = (long)notificationEventID.Value,
                    ServiceTypeID = (int)serviceTypeID.Value,
                    DeliveryDataInternals = deliveryDataInternals,
                    QueueID = (int?)queueID.Value ?? 2, // Valore di default della colonna QueueID nella tabella Notification,
                    Priority = (int)priority.Value,
                };
            });
        }

        public void UpdateSendingDeliveryData(string userName, long? deliveryDataID = null, DeliveryStatuses? status = null, int? retries = null,
            int? parentMessageID = null, string error = null)
        {
            RemapInfrastructureSqlException(() =>
            {
                dalNotifications.Context.USP_Notifications_UpdateSendingDeliveryData(deliveryDataID, (int)status,
                    userName, retries, parentMessageID, error,null, null);
            });
        }

        public void UpdateContentDeliveryData(string userName, long deliveryDataID, string content = null,
            string title = null)
        {
            RemapInfrastructureSqlException(() =>
            {
                dalNotifications.Context.USP_Notifications_UpdateContentDeliveryData(deliveryDataID, userName, content, title);
            });
        }

        public RM.NotificationEventsSnapshotResult TakeNotificationEventsSnapshot()
        {
            return RemapInfrastructureSqlException(() =>
            {
                var totNotifications = new ObjectParameter("TotNotifications", typeof(int));
                var totDeliveryData = new ObjectParameter("TotDeliveryData", typeof(int));
                dalNotifications.Context.USP_Notifications_TakeNotificationEventsSnapshot(totNotifications, totDeliveryData);
                return new RM.NotificationEventsSnapshotResult
                {
                    TotalDeliveryDataInSnapshot = totDeliveryData.Value.ToInt(),
                    TotalNotificationEventsInSnapshot = totNotifications.Value.ToInt()
                };
            });
        }

        public void RemoveDataFromSnapshot(int limit)
        {
            RemapInfrastructureSqlException(() =>
            {
                dalNotifications.Context.USP_Notifications_RemoveDataFromSnapshot(limit);
            });
        }

        public int PostNotificationTemplateDraft(int notificationID, int languageID, int channelID, int formatID,
            string templateTitle, string templateContent, int statusID, List<DTO.UsedParameter> usedParameters,
            string usedResources, int? masterTemplateID, List<string> attachments, string note,
            string userName, bool checkScope)
        {
            return RemapInfrastructureSqlException(() =>
            {
                var usedSnippets = SnippetsParser.GetUsedSnippetsSummary(templateContent);
                var idParam = new ObjectParameter("ID", typeof(int));
                dalNotifications.Context
                    .USP_Notifications_PostNotificationTemplateDraft(notificationID,
                        languageID,
                        channelID,
                        formatID,
                        templateTitle,
                        templateContent,
                        statusID,
                        usedParameters.ToXMLParameter().ToXml(),
                        usedResources,
                        usedSnippets.ToXml(),
                        masterTemplateID,
                        attachments.ToXMLParameter().ToXml(),
                        note,
                        userName,
                        checkScope,
                        idParam);

                return (int)idParam.Value;
            });
        }

        public void PutNotificationTemplateDraft(int notificationTemplateDraftID,
            int notificationID, int languageID, int channelID, int formatID, string templateTitle, string templateContent,
            int statusID, List<DTO.UsedParameter> usedParameters, string usedResources, int? masterTemplateID,
            List<string> attachments, string note, string userName, bool checkScope)
        {
            RemapInfrastructureSqlException(() =>
            {
                var usedSnippets = SnippetsParser.GetUsedSnippetsSummary(templateContent);
                dalNotifications.Context
                    .USP_Notifications_PutNotificationTemplateDraft(notificationTemplateDraftID,
                    notificationID,
                    languageID,
                    channelID,
                    formatID,
                    templateTitle,
                    templateContent,
                    statusID,
                    usedParameters.ToXMLParameter().ToXml(),
                    usedResources,
                    usedSnippets.ToXml(),
                    masterTemplateID,
                    attachments.ToXMLParameter().ToXml(),
                    note,
                    userName,
                    checkScope);
            });
        }

        public void DeleteNotificationTemplateDraft(int notificationTemplateDraftID, string userName, bool checkScope)
        {
            RemapInfrastructureSqlException(() =>
            {
                dalNotifications.Context
                    .USP_Notifications_DeleteNotificationTemplateDraft(notificationTemplateDraftID, userName, checkScope);
            });
        }

        public RM.NotificationTemplateDraft ApprovingNotificationTemplateDraft(int notificationTemplateDraftID, string userName, bool checkScope)
        {
            return RemapInfrastructureSqlException(() =>
            {
                return dalNotifications.Context
                    .USP_Notifications_ApprovingNotificationTemplateDraft(notificationTemplateDraftID, userName, checkScope)
                    .Select(u => new RM.NotificationTemplateDraft
                    {
                        Attachments = XMLHelper.ParseXml<AttachmentsCollection>(u.Attachments).Items.Select(a => a.Path).ToList(),
                        ChannelID = u.ChannelID,
                        CreatedBy = u.CreatedBy,
                        CreatedOnUtc = u.CreatedOnUtc,
                        FormatID = u.FormatID,
                        LanguageID = u.LanguageID,
                        ModifiedBy = u.ModifiedBy,
                        ModifiedOnUtc = u.ModifiedOnUtc,
                        Note = u.Note,
                        NotificationID = u.NotificationID,
                        NotificationTemplateDraftID = u.NotificationTemplateDraftID,
                        PostponedToUtc = u.PostponedToUtc,
                        StatusID = u.StatusID,
                        TemplateContent = u.TemplateContent,
                        TemplateTitle = u.TemplateTitle,
                    })
                    .FirstOrDefault();

            });
        }

        public List<RM.UpdatedRelease> ApproveNotificationTemplateDraft(int notificationTemplateDraftID, string note, bool postponedApproved, DateTime? postponedToUtc)
        {
            return RemapInfrastructureSqlException(() =>
            {
                var updatedReleases = new ObjectParameter("UpdatedReleases", typeof(string));
                dalNotifications.Context
                    .USP_Notifications_ApproveNotificationTemplateDraft(notificationTemplateDraftID, note, postponedApproved, postponedToUtc, updatedReleases);
                return updatedReleases.ToListOfUpdatedReleases();
            });
        }

        public void RejectNotificationTemplateDraft(int notificationTemplateDraftID, string note, string userName, bool checkScope)
        {
            RemapInfrastructureSqlException(() =>
            {
                dalNotifications.Context
                    .USP_Notifications_RejectNotificationTemplateDraft(notificationTemplateDraftID, note, userName, checkScope);
            });
        }

        public RM.NotificationTemplateDraft ApprovingNextNotificationTemplateDraft()
        {
            return RemapInfrastructureSqlException(() =>
            {
                return dalNotifications.Context
                    .USP_Notifications_ApprovingNextNotificationTemplateDraft()
                    .Select(u => new RM.NotificationTemplateDraft
                    {
                        Attachments = XMLHelper.ParseXml<AttachmentsCollection>(u.Attachments).Items.Select(a => a.Path).ToList(),
                        ChannelID = u.ChannelID,
                        CreatedBy = u.CreatedBy,
                        CreatedOnUtc = u.CreatedOnUtc,
                        FormatID = u.FormatID,
                        LanguageID = u.LanguageID,
                        ModifiedBy = u.ModifiedBy,
                        ModifiedOnUtc = u.ModifiedOnUtc,
                        Note = u.Note,
                        NotificationID = u.NotificationID,
                        NotificationTemplateDraftID = u.NotificationTemplateDraftID,
                        PostponedToUtc = u.PostponedToUtc,
                        StatusID = u.StatusID,
                        TemplateContent = u.TemplateContent,
                        TemplateTitle = u.TemplateTitle,
                    })
                    .FirstOrDefault();
            });
        }

        public List<RM.UpdatedRelease> DeleteResource(int resourceId, string userName)
        {
            return RemapInfrastructureSqlException(() =>
            {
                var updatedReleases = new ObjectParameter("UpdatedReleases", typeof(string));
                dalNotifications.Context.USP_Notifications_DeleteResource(resourceId, userName, updatedReleases);
                return updatedReleases.ToListOfUpdatedReleases();
            });
        }

        public void UploadTempAttachment(Guid fileID, string filePath, string fileName, int fileSize, string userName)
        {
            RemapInfrastructureSqlException(() =>
            {
                dalNotifications.Context.USP_Notifications_UploadTempAttachment(fileID, filePath, fileName, fileSize, userName);
            });
        }

        public List<RM.TempAttachment> CleanTempAttachments(int limit, int? tempFilesExpireMinutes)
        {
            return RemapInfrastructureSqlException(() =>
            {
                return dalNotifications.Context
                    .USP_Notifications_CleanTempAttachments(limit, tempFilesExpireMinutes)
                    .Select(u => new RM.TempAttachment
                    {
                        FileID = u.FileID,
                        FileName = u.FileName,
                        FilePath = u.FilePath,
                        NotificationEventID = u.NotificationEventID,
                        TempAttachmentID = u.TempAttachmentID
                    })
                    .ToList();
            });
        }

        /// <summary>
        /// Checks if a list of paths should be deleted from the file system.
        /// </summary>
        /// <param name="filesPath">files path.</param>
        /// <returns>Dictionary with file's relative path as key and boolean as value to determine if the file
        /// should be deleted.</returns>
        public Dictionary<string, bool> ExistsTempAttachments(List<string> filesPath)
        {
            return RemapInfrastructureSqlException(() =>
            {
                var filesPathXML = filesPath.ToXMLParameter().ToXml();

                return dalNotifications.Context
                    .USP_Notifications_ExistsTempAttachments(filesPathXML)
                    .ToDictionary(u => u.FilePath, u => u.ToDelete.Value);
            });
        }

        //public void UpdateUsedParameters(int notificationID, int languageID, int channelID, List<string> usedParameters)
        //{
        //    RemapInfrastructureSqlException(() =>
        //    {                
        //        var usedParams = usedParameters == null ? null : string.Join("|", usedParameters);
        //        dalNotifications.Context.USP_Notifications_UpdateUsedParameters(notificationID, languageID, channelID, usedParams);
        //    });
        //}

        //public void DeleteUsedParameters(int notificationID, int languageID, int channelID)
        //{
        //    UpdateUsedParameters(notificationID, languageID, channelID, null);
        //}

        //public void UpdateUsedResources(int notificationID, int languageID, int channelID, List<string> usedResources)
        //{
        //    RemapInfrastructureSqlException(() =>
        //    {
        //        var usedRes = usedResources == null ? null : string.Join("|", usedResources);
        //        dalNotifications.Context.USP_Notifications_UpdateUsedResources(notificationID, languageID, channelID, usedRes);
        //    });
        //}

        //public void DeleteUsedResources(int notificationID, int languageID, int channelID)
        //{
        //    UpdateUsedResources(notificationID, languageID, channelID, null);
        //}

        public int PostRelease(string releaseName, int? statusId, string releaseCode,
            string description, string externalUrl)
        {
            return RemapInfrastructureSqlException(() =>
            {
                var idParam = new ObjectParameter("id", typeof(int));
                dalNotifications.Context.USP_Notifications_PostRelease(releaseName, statusId, description,
                    releaseCode, externalUrl, UserContext.UserName, idParam);
                return (int)idParam.Value;
            });
        }

        public void PutRelease(int releaseId, string releaseName, int? statusId, string releaseCode,
            string description, string externalUrl)
        {
            RemapInfrastructureSqlException(() =>
            {
                dalNotifications.Context.USP_Notifications_PutRelease(releaseId, releaseName, statusId,
                    description, releaseCode, externalUrl, UserContext.UserName);
            });
        }

        public void DeleteRelease(int releaseId)
        {
            RemapInfrastructureSqlException(() =>
            {
                dalNotifications.Context.USP_Notifications_DeleteRelease(releaseId);
            });
        }

        public int PostReleaseNotification(int releaseId, string serviceTypeCode, string notificationTypeCode)
        {
            return RemapInfrastructureSqlException(() =>
            {
                var idParam = new ObjectParameter("ID", typeof(int));
                dalNotifications.Context.USP_Notifications_PostReleaseNotification(releaseId,
                    serviceTypeCode, notificationTypeCode, UserContext.UserName, idParam);
                return (int)idParam.Value;
            });
        }

        public void DeleteReleaseNotification(int releaseNotificationId)
        {
            RemapInfrastructureSqlException(() =>
            {
                dalNotifications.Context.USP_Notifications_DeleteReleaseNotification(releaseNotificationId);
            });
        }

        public void UpdateDeliveryDataQueueInfo(long deliveryDataId, int parentMessageId)
        {
            RemapInfrastructureSqlException(() =>
            {
                dalNotifications.Context
                    .USP_Notifications_UpdateDeliveryDataQueueInfo(deliveryDataId, parentMessageId);
            });
        }

        public RM.DeliveryDataToBeQueued PeekDeliveryDataToBeQueued()
        {
            return RemapInfrastructureSqlException(() =>
            {
                return dalNotifications.Context
                    .USP_Notifications_PeekDeliveryDataToBeQueued()
                    .Select(u => new RM.DeliveryDataToBeQueued
                    {
                        ChannelID = u.ChannelID,
                        DeliveryDataID = u.DeliveryDataID,
                        NotificationEventID = u.NotificationEventID,
                        QueueID = u.QueueID ?? 2, // Valore di default della colonna QueueID nella tabella Notification
                        Priority = u.Priority,
                        ServiceTypeID = u.ServiceTypeID,
                        CertificationType = (CertificationTypes)u.CertificationTypeID
                    })
                    .FirstOrDefault();
            });
        }

        public List<RM.UpdatedRelease> PostMasterTemplate(string masterTemplateName, string description, string templateContent, string note,
            string usedResources, string userName)
        {
            return RemapInfrastructureSqlException(() =>
            {
                var usedSnippets = SnippetsParser.GetUsedSnippetsSummary(templateContent);
                var updatedReleases = new ObjectParameter("UpdatedReleases", typeof(string));
                dalNotifications.Context.USP_Notifications_PostMasterTemplate(masterTemplateName, description,
                            templateContent, note, usedResources, usedSnippets.ToXml(), userName, updatedReleases);
                return updatedReleases.ToListOfUpdatedReleases();
            });
        }

        public List<RM.UpdatedRelease> PutMasterTemplate(int masterTemplateID, string masterTemplateName, string description, string templateContent,
            string note, string usedResources, string userName)
        {
            return RemapInfrastructureSqlException(() =>
            {
                var usedSnippets = SnippetsParser.GetUsedSnippetsSummary(templateContent);
                var updatedReleases = new ObjectParameter("UpdatedReleases", typeof(string));
                dalNotifications.Context.USP_Notifications_PutMasterTemplate(masterTemplateID, masterTemplateName, description, templateContent, note,
                    usedResources, usedSnippets.ToXml(), userName, updatedReleases);
                return updatedReleases.ToListOfUpdatedReleases();
            });
        }

        public List<RM.UpdatedRelease> DeleteMasterTemplate(int masterTemplateID, string note, string userName)
        {
            return RemapInfrastructureSqlException(() =>
            {
                var updatedReleases = new ObjectParameter("UpdatedReleases", typeof(string));
                dalNotifications.Context.USP_Notifications_DeleteMasterTemplate(masterTemplateID, note, userName, updatedReleases);
                return updatedReleases.ToListOfUpdatedReleases();
            });
        }

        public List<RM.UpdatedRelease> PostSnippet(string snippetName, string description, string snippet, string note, string userName)
        {
            return RemapInfrastructureSqlException(() =>
            {
                var countOfSnippetParameters = SnippetsParser.GetCountOfParametersUsedInSnippetText(snippet);
                var updatedReleases = new ObjectParameter("UpdatedReleases", typeof(string));
                dalNotifications.Context.USP_Notifications_PostSnippet(snippetName, description, snippet,
                    countOfSnippetParameters, note, userName, updatedReleases);
                return updatedReleases.ToListOfUpdatedReleases();
            });
        }

        public List<RM.UpdatedRelease> PutSnippet(int snippetID, string snippetName, string description,
            string snippet, string note, string userName)
        {
            return RemapInfrastructureSqlException(() =>
            {
                var updatedReleases = new ObjectParameter("UpdatedReleases", typeof(string));
                var countOfSnippetParameters = SnippetsParser.GetCountOfParametersUsedInSnippetText(snippet);
                dalNotifications.Context.USP_Notifications_PutSnippet(snippetID, snippetName, description,
                    snippet, countOfSnippetParameters, note, userName, updatedReleases);
                return updatedReleases.ToListOfUpdatedReleases();
            });
        }

        public List<RM.UpdatedRelease> DeleteSnippet(int snippetID, string note, string userName)
        {
            return RemapInfrastructureSqlException(() =>
            {
                var updatedReleases = new ObjectParameter("UpdatedReleases", typeof(string));
                dalNotifications.Context.USP_Notifications_DeleteSnippet(snippetID, note, userName, updatedReleases);
                return updatedReleases.ToListOfUpdatedReleases();
            });
        }

        public void SaveUserDevice(string serviceTypeCode, string user, string deviceID, string externalReference, string osType, string osVersion, string languageIsoCode, string appVersion, string userAgent, string providerName)
        {
            RemapInfrastructureSqlException(() =>
            {
                dalNotifications.Context.USP_Notifications_SaveUserDevice(
                    serviceTypeCode,
                    user,
                    deviceID,
                    externalReference,
                    osType,
                    osVersion,
                    languageIsoCode,
                    appVersion,
                    userAgent,
                    UserContext.UserName,
                    providerName);
            });
        }

        public void RenewDeviceID(string serviceTypeCode, string oldDeviceID, string newDeviceID, string providerName)
        {
            RemapInfrastructureSqlException(() =>
            {
                dalNotifications.Context.USP_Notifications_RenewDeviceID(
                    serviceTypeCode,
                    oldDeviceID,
                    newDeviceID,
                    UserContext.UserName,
                    providerName);
            });
        }

        public int DisconnectDevice(bool checkScope, int? serviceTypeID = null, string serviceTypeCode = null, string user = null, string deviceID = null, string providerName = null)
        {
            return RemapInfrastructureSqlException(() =>
            {
                var devicesParam = new ObjectParameter("ConnectedUserDevices", typeof(int));
                dalNotifications.Context.USP_Notifications_DisconnectDevice(
                    serviceTypeID,
                    serviceTypeCode,
                    user,
                    deviceID,
                    UserContext?.UserName,
                    checkScope,
                    providerName,
                    devicesParam
                    );
                return (int)devicesParam.Value;
            });
        }

        public List<RM.UpdatedRelease> SaveNotificationTemplates(IEnumerable<DTO.SaveNotificationTemplateItemInternal> templates)
        {
            return RemapInfrastructureSqlException(() =>
            {
                var listOfUniqueUpdatedReleases = new HashSet<RM.UpdatedRelease>();
                using (var transaction = dalNotifications.Context.Database.BeginTransaction())
                {
                    foreach (var template in templates)
                    {
                        var updatedReleases = new ObjectParameter("UpdatedReleases", typeof(string));

                        if (template.ToDelete)
                        {
                            dalNotifications.Context.USP_Notifications_DeleteNotificationTemplate(
                                template.NotificationID,
                                template.LanguageID,
                                template.ChannelID,
                                template.Note,
                                UserContext.UserName,
                                template.IsScoped,
                                updatedReleases);
                        }
                        else
                        {
                            var usedSnippets = SnippetsParser.GetUsedSnippetsSummary(template.TemplateContent);
                            dalNotifications.Context.USP_Notifications_SaveNotificationTemplate(
                                template.NotificationID,
                                template.LanguageID,
                                template.ChannelID,
                                template.FormatID,
                                template.TemplateTitle,
                                template.TemplateContent,
                                template.GetTemplateParameters().ToXMLParameter().ToXml(),
                                template.GetTemplateResourcesAsPipedString(),
                                usedSnippets.ToXml(),
                                template.MasterTemplateID,
                                template.Attachments.ToXMLParameter().ToXml(),
                                template.Note,
                                UserContext.UserName,
                                template.IsScoped,
                                updatedReleases);
                        }

                        var updRels = updatedReleases.ToListOfUpdatedReleases();
                        updRels.ForEach(r => { listOfUniqueUpdatedReleases.Add(r); });

                    }
                    transaction.Commit();
                    return listOfUniqueUpdatedReleases.ToList();
                }
            });
        }

        public void UpdateUserDeviceLastAccess(int serviceTypeID, string deviceID)
        {
            RemapInfrastructureSqlException(() =>
            {
                dalNotifications.Context.USP_Notifications_UpdateUserDeviceLastAccess(serviceTypeID, deviceID, UserContext.UserName);
            });
        }

        /*
         *  QUEUE   
         */

        public void PutNotificationQueue(int notificationID, int queueID)
        {
            RemapInfrastructureSqlException(() =>
            {
                dalNotifications.Context.USP_Notifications_PutNotificationQueue(notificationID, queueID, UserContext.UserName);
            });
        }

        #region MongoDB Methods

        public RM.DataSyncOperation StartNewDataSync(RM.DeliveryDataSyncStatuses status = RM.DeliveryDataSyncStatuses.TakeSnapshot)
        {
            return MongoDAL.StartNewDataSync(status.ToMongoEntity()).Parse();
        }

        public void UpdateDataSyncOperation(RM.DeliveryDataSyncStatuses status,
            int? currentNotificationEvent = null, int? currentDeliveryData = null,
            int? totalNotificationEvents = null, int? totalDeliveryData = null)
        {
            MongoDAL.UpdateDataSyncOperation(status.ToMongoEntity(), currentNotificationEvent, currentDeliveryData,
                                                totalNotificationEvents, totalDeliveryData);
        }

        public void EndDataSync(Exception error = null)
        {
            MongoDAL.EndDataSync(error);
        }

        public void UpdateManyDeliveryDataInMongoDB(List<RM.DeliveryDataDetails> deliveryDataList,
            List<RM.PeekNotificationEventFromSnapshot> notificationEvents)
        {
            var deliveryDataV2List = deliveryDataList
                .Select(dd => dd.ToMongoEntity(notificationEvents.First(ne => ne.NotificationEventID == dd.NotificationEventID))).ToList();
            MongoDAL.UpdateManyDeliveryData(deliveryDataV2List);
        }

        public void UpdateManyNotificationEventsInMongoDB(List<RM.PeekNotificationEventFromSnapshot> notificationEvents)
        {
            var mongoNE = notificationEvents.Select(ne => ne.ToMongoEntity()).ToList();
            MongoDAL.UpdateManyNotificationEvents(mongoNE);
        }

        #endregion
    }
}
