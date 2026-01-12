using Aruba.Business.Notifications.Model.Enums;
using Aruba.Interfaces.Common;
using Aruba.Interfaces.Notifications.Model.Extensions;
using Aruba.Interfaces.Notifications.Model.XMLParameters;
using Aruba.Notification.MongoDB.DAL;
using Aruba.Notifications.DAL;
using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Objects;
using System.Linq;
using EN = Aruba.Business.Notifications.Model.Enums;
using RM = Aruba.Business.Notifications.Model.ReadModel;

namespace Aruba.Interfaces.Notifications.Model
{
    public class NOTIFICATIONV2_ReadModelInterface : NotificationsModelInterfaceBase
    {
        ArubaNotificationsReadDAL dalNotifications = new ArubaNotificationsReadDAL();
        ArubaNotificationV2DAL mongoDAL = new ArubaNotificationV2DAL();

        protected ArubaNotificationV2DAL MongoDAL { get { return mongoDAL; } }

        public NOTIFICATIONV2_ReadModelInterface(UserContext userContext)
            : base(userContext)
        { }

        protected void SetDal(ArubaNotificationsReadDAL dal)
        {
            dalNotifications = dal;
        }

        public List<RM.Language> GetLanguages()
        {
            return RemapInfrastructureSqlException(() =>
            {
                return dalNotifications.Context.USP_Notifications_GetLanguages()
                    .Select(u => new RM.Language
                    {
                        IsoCode = u.IsoCode,
                        LanguageID = u.LanguageID,
                        Name = u.Name
                    }).ToList();
            });
        }

        public string GetLanguageIsoCode(int languageId)
        {
            return GetLanguages()
                .FirstOrDefault(l => l.LanguageID == languageId)
                ?.IsoCode;
        }

        public PaginatedResult<RM.Resource> GetResources(int pageNum, int pageSize, string resourceName = null, string resourceUrl = null, string sortBy = null, string sortMode = null)
        {
            return RemapInfrastructureSqlException(() =>
            {
                var totRec = new ObjectParameter("TotRec", typeof(int));

                var items = dalNotifications.Context.USP_Notifications_GetResources(resourceName, resourceUrl, sortBy, sortMode, pageNum, pageSize, totRec)
                                .Select(u => new RM.Resource
                                {
                                    ResourceID = u.ResourceID,
                                    ResourceName = u.ResourceName,
                                    ResourceUrl = u.ResourceUrl,
                                    ActiveReleases = XMLHelper.ParseXml<ActiveReleasesCollection>(u.ActiveReleases).ToListOfReadModelActiveReleases()
                                }).ToList();

                return new PaginatedResult<RM.Resource>
                {
                    Items = items,
                    PageNum = pageNum,
                    TotalItems = (int)totRec.Value
                };
            });
        }

        public RM.ResourceDetails GetResourceDetails(int resourceId)
        {
            return RemapInfrastructureSqlException(() =>
            {
                var items = dalNotifications.Context.USP_Notifications_GetResourceDetails(resourceId).ToList();
                var res = items.First();
                return new RM.ResourceDetails()
                {
                    ResourceID = res.ResourceID,
                    ResourceName = res.ResourceName,
                    ResourceUrl = res.ResourceUrl,
                    CreatedOnUtc = res.CreatedOnUtc,
                    CreatedBy = res.CreatedBy,
                    ModifiedOnUtc = res.ModifiedOnUtc,
                    ModifiedBy = res.ModifiedBy,
                    ActiveReleases = XMLHelper.ParseXml<ActiveReleasesCollection>(res.ActiveReleases).ToListOfReadModelActiveReleases()
                };
            });
        }

        public PaginatedResult<RM.ResourceReference> GetResourceReferences(
            int pageNum, int pageSize, int resourceID, string contains = null, RM.ResourceReferenceType? type = null,
            string sortBy = null, string sortMode = null)
        {
            return RemapInfrastructureSqlException(() =>
            {
                var totRec = new ObjectParameter("TotRec", typeof(int));
                var items = dalNotifications.Context.USP_Notifications_GetResourceReferences(resourceID, contains, (int?)type,
                    sortBy, sortMode, pageNum, pageSize, totRec)
                    .Select(u => new RM.ResourceReference
                    {
                        ChannelID = u.ChannelID,
                        Description = u.Description,
                        LanguageID = u.LanguageID,
                        MasterTemplateID = u.MasterTemplateID,
                        MasterTemplateName = u.MasterTemplateName,
                        NotificationID = u.NotificationID,
                        NotificationTypeCode = u.NotificationTypeCode,
                        ServiceTypeCode = u.ServiceTypeCode,
                        StatusID = u.StatusID,
                        Type = (RM.ResourceReferenceType)u.Type
                    })
                    .ToList();

                return new PaginatedResult<RM.ResourceReference>
                {
                    Items = items,
                    PageNum = pageNum,
                    TotalItems = (int)totRec.Value
                };
            });
        }

        public List<RM.Resource> GetResourcesByName(List<string> resourcesNames)
        {
            return RemapInfrastructureSqlException(() =>
            {
                string resources = string.Join("|", resourcesNames);

                return dalNotifications.Context.USP_Notifications_GetResourcesByName(resources)
                    .Select(u => new RM.Resource
                    {
                        ResourceID = u.ResourceID,
                        ResourceName = u.ResourceName,
                        ResourceUrl = u.ResourceUrl,
                        ActiveReleases = XMLHelper.ParseXml<ActiveReleasesCollection>(u.ActiveReleases).ToListOfReadModelActiveReleases()
                    }).ToList();
            });
        }

        public List<RM.NotificationTypeBase> GetNotificationTypesBase()
        {
            return RemapInfrastructureSqlException(() =>
            {
                return dalNotifications.Context.USP_Notifications_GetNotificationTypesBase()
                            .Select(u => new RM.NotificationTypeBase
                            {
                                NotificationTypeCode = u.NotificationTypeCode,
                                NotificationTypeID = u.NotificationTypeID
                            }).ToList();
            });
        }

        public PaginatedResult<RM.NotificationType> GetNotificationTypes(int pageNum, int pageSize, string contains = null, string sortBy = null, string sortMode = null)
        {
            return RemapInfrastructureSqlException(() =>
            {
                var totRec = new ObjectParameter("TotRec", typeof(int));

                var items = dalNotifications.Context.USP_Notifications_GetNotificationTypes(contains, sortBy, sortMode, pageNum, pageSize, totRec)
                                .Select(u => new RM.NotificationType
                                {
                                    NotificationTypeID = u.NotificationTypeID,
                                    NotificationTypeCode = u.NotificationTypeCode,
                                    Description = u.Description,
                                    CreatedOnUtc = u.CreatedOnUtc,
                                    CreatedBy = u.CreatedBy,
                                    ModifiedOnUtc = u.ModifiedOnUtc,
                                    ModifiedBy = u.ModifiedBy
                                }).ToList();
                return new PaginatedResult<RM.NotificationType>
                {
                    Items = items,
                    PageNum = pageNum,
                    TotalItems = (int)totRec.Value
                };
            });
        }

        public RM.NotificationType GetNotificationType(int notificationTypeID)
        {
            return RemapInfrastructureSqlException(() =>
            {
                return dalNotifications.Context.USP_Notifications_GetNotificationType(notificationTypeID)
                        .Select(u => new RM.NotificationType
                        {
                            NotificationTypeID = u.NotificationTypeID,
                            NotificationTypeCode = u.NotificationTypeCode,
                            Description = u.Description,
                            CreatedOnUtc = u.CreatedOnUtc,
                            CreatedBy = u.CreatedBy,
                            ModifiedOnUtc = u.ModifiedOnUtc,
                            ModifiedBy = u.ModifiedBy
                        }).SingleOrDefault();
            });
        }

        public List<RM.DeliveryProviderType> GetDeliveryProviderTypes()
        {
            return RemapInfrastructureSqlException(() =>
            {
                return dalNotifications.Context.USP_Notifications_GetDeliveryProviderTypes()
                    .Select(u => new RM.DeliveryProviderType
                    {
                        ChannelID = u.ChannelID,
                        ProviderName = u.ProviderName,
                        ProviderTypeID = u.ProviderTypeID,
                    }).ToList();
            });
        }

        public List<RM.DeliveryProviderBase> GetDeliveryProvidersBase()
        {
            return RemapInfrastructureSqlException(() =>
            {
                return dalNotifications.Context.USP_Notifications_GetDeliveryProvidersBase()
                    .Select(u => new RM.DeliveryProviderBase
                    {
                        Description = u.Description,
                        ProviderID = u.ProviderID,
                        ProviderTypeID = u.ProviderTypeID,
                        CertificationTypeID = u.CertificationTypeID,
                        Name = u.Name
                    }).ToList();
            });
        }

        public List<RM.ServiceTypeBase> GetServiceTypesBase()
        {
            return RemapInfrastructureSqlException(() =>
            {
                return dalNotifications.Context.USP_Notifications_GetServiceTypesBase(null, false)
                    .Select(u => new RM.ServiceTypeBase
                    {
                        ServiceTypeCode = u.ServiceTypeCode,
                        ServiceTypeID = u.ServiceTypeID
                    }).ToList();
            });
        }

        public List<RM.ServiceTypeBase> GetScopedServiceTypesBase(string userName)
        {
            return RemapInfrastructureSqlException(() =>
            {
                return dalNotifications.Context.USP_Notifications_GetServiceTypesBase(userName, true)
                    .Select(u => new RM.ServiceTypeBase
                    {
                        ServiceTypeCode = u.ServiceTypeCode,
                        ServiceTypeID = u.ServiceTypeID
                    }).ToList();
            });
        }

        public RM.DeliveryProviderDetails GetDeliveryProviderDetails(int providerId)
        {
            return RemapInfrastructureSqlException(() =>
            {
                return dalNotifications.Context.USP_Notifications_GetDeliveryProviderDetails(providerId)
                    .Select(u => new RM.DeliveryProviderDetails
                    {
                        CreatedBy = u.CreatedBy,
                        CreatedOnUtc = u.CreatedOnUtc,
                        Description = u.Description,
                        ModifiedBy = u.ModifiedBy,
                        ModifiedOnUtc = u.ModifiedOnUtc,
                        ProviderConfig = u.ProviderConfig,
                        ProviderID = u.ProviderID,
                        ProviderTypeID = u.ProviderTypeID,
                        CertificationTypeID = u.CertificationTypeID,
                        Name = u.Name
                    }).FirstOrDefault();
            });
        }

        public PaginatedResult<RM.DeliveryProvider> GetDeliveryProviders(int pageNum, int pageSize, string contains = null, string sortBy = null, string sortMode = null)
        {
            return RemapInfrastructureSqlException(() =>
            {
                var totRec = new ObjectParameter("TotRec", typeof(int));

                var items = dalNotifications.Context.USP_Notifications_GetDeliveryProviders(contains, sortBy, sortMode, pageNum, pageSize, totRec)
                                .Select(u => new RM.DeliveryProvider
                                {
                                    ProviderID = u.ProviderID,
                                    ProviderTypeID = u.ProviderTypeID,
                                    Description = u.Description,
                                    CreatedOnUtc = u.CreatedOnUtc,
                                    CreatedBy = u.CreatedBy,
                                    ModifiedOnUtc = u.ModifiedOnUtc,
                                    ModifiedBy = u.ModifiedBy,
                                    CertificationTypeID = u.CertificationTypeID,
                                    Name = u.Name
                                }).ToList();

                return new PaginatedResult<RM.DeliveryProvider>
                {
                    Items = items,
                    PageNum = pageNum,
                    TotalItems = (int)totRec.Value
                };
            });
        }


        public List<RM.Parameter> GetParameters(int notificationId)
        {
            return RemapInfrastructureSqlException(() =>
            {
                return dalNotifications.Context.USP_Notifications_GetParameters(notificationId)
                                        .Select(u => new RM.Parameter
                                        {
                                            CreatedBy = u.CreatedBy,
                                            CreatedOnUtc = u.CreatedOnUtc,
                                            IsMandatory = u.IsMandatory,
                                            ToObfuscate = u.ToObfuscate,
                                            ModifiedBy = u.ModifiedBy,
                                            ModifiedOnUtc = u.ModifiedOnUtc,
                                            ParameterName = u.ParameterName,
                                            ParameterTypeID = u.ParameterTypeID,
                                            Note = u.Note,
                                            Occurrences = u.Occurrences.GetValueOrDefault(0)
                                        }).ToList();
            });
        }

        public List<RM.ParameterType> GetParameterTypes()
        {
            return RemapInfrastructureSqlException(() =>
            {
                return dalNotifications.Context.USP_Notifications_GetParameterTypes()
                        .Select(u => new RM.ParameterType
                        {
                            ParameterTypeID = u.ParameterTypeID,
                            TypeName = u.TypeName
                        }).ToList();
            });
        }

        public RM.NotificationTemplate GetNotificationTemplate(int notificationID, int languageID, int channelID, bool checkScope, string userName)
        {
            return RemapInfrastructureSqlException(() =>
            {
                return dalNotifications.Context.USP_Notifications_GetNotificationTemplate(notificationID, languageID, channelID, checkScope, userName)
                           .Select(u => new RM.NotificationTemplate
                           {
                               ChannelID = u.ChannelID,
                               CreatedBy = u.CreatedBy,
                               CreatedOnUtc = u.CreatedOnUtc,
                               FormatID = u.FormatID,
                               LanguageID = u.LanguageID,
                               ModifiedBy = u.ModifiedBy,
                               ModifiedOnUtc = u.ModifiedOnUtc,
                               NotificationID = u.NotificationID,
                               TemplateContent = u.TemplateContent,
                               TemplateTitle = u.TemplateTitle,
                               WrongParameters = u.WrongParameters.GetValueOrDefault(),
                               WrongResources = u.WrongResources.GetValueOrDefault(),
                               Attachments = XMLHelper.ParseXml<AttachmentsCollection>(u.Attachments).Items.Select(a => a.Path).ToList(),
                               Note = u.Note,
                               StatusID = u.StatusID,
                               MasterTemplateID = u.MasterTemplateID,
                               WrongSnippets = u.WrongSnippets.GetValueOrDefault()
                           }).SingleOrDefault();
            });
        }

        public RM.NotificationTemplate GetNotificationTemplate(int notificationID, int languageID, int channelID)
        {
            return GetNotificationTemplate(notificationID, languageID, channelID, false, null);
        }

        public RM.NotificationTemplate GetScopedNotificationTemplate(int notificationID, int languageID, int channelID, string userName)
        {
            return GetNotificationTemplate(notificationID, languageID, channelID, true, userName);
        }

        private PaginatedResult<RM.ServiceType> GetServiceTypes(int pageNum, int pageSize, bool checkScope, string userName,
            string contains = null, string sortBy = null, string sortMode = null)
        {
            return RemapInfrastructureSqlException(() =>
            {
                var totRec = new ObjectParameter("TotRec", typeof(int));

                var items = dalNotifications.Context.USP_Notifications_GetServiceTypes(contains, userName, checkScope, sortBy, sortMode, pageNum, pageSize, totRec)
                                .Select(u => new RM.ServiceType
                                {
                                    ServiceTypeID = u.ServiceTypeID,
                                    ServiceTypeCode = u.ServiceTypeCode,
                                    Description = u.Description,
                                    CreatedOnUTC = u.CreatedOnUtc,
                                    CreatedBy = u.CreatedBy,
                                    ModifiedOnUTC = u.ModifiedOnUtc,
                                    ModifiedBy = u.ModifiedBy
                                }).ToList();

                return new PaginatedResult<RM.ServiceType>
                {
                    Items = items,
                    PageNum = pageNum,
                    TotalItems = (int)totRec.Value
                };
            });
        }

        public PaginatedResult<RM.ServiceType> GetServiceTypes(int pageNum, int pageSize, string contains = null, string sortBy = null, string sortMode = null)
        {
            return GetServiceTypes(pageNum, pageSize, false, null, contains, sortBy, sortMode);
        }

        public PaginatedResult<RM.ServiceType> GetScopedServiceTypes(int pageNum, int pageSize, string contains = null,
            string sortBy = null, string sortMode = null)
        {
            return GetServiceTypes(pageNum, pageSize, true, UserContext.UserName, contains, sortBy, sortMode);
        }

        private RM.ServiceTypeDetails GetServiceTypeDetails(bool checkScope, string userName, int? serviceTypeID = null, string serviceTypeCode = null)
        {
            return RemapInfrastructureSqlException(() =>
            {
                var item = dalNotifications.Context.USP_Notifications_GetServiceTypeDetails(serviceTypeID, serviceTypeCode, userName, checkScope)
                            .Select(u => new RM.ServiceTypeDetails
                            {
                                CreatedBy = u.CreatedBy,
                                CreatedOnUTC = u.CreatedOnUtc,
                                Description = u.Description,
                                ModifiedBy = u.ModifiedBy,
                                ModifiedOnUTC = u.ModifiedOnUtc,
                                ServiceTypeCode = u.ServiceTypeCode,
                                ServiceTypeID = u.ServiceTypeID
                            }).SingleOrDefault();
                if (item != null)
                {
                    item.DeliveryProviders = GetServiceTypeProviders(item.ServiceTypeID);
                }
                return item;
            });
        }

        public RM.ServiceTypeDetails GetServiceTypeDetails(int? serviceTypeID = null, string serviceTypeCode = null)
        {
            return GetServiceTypeDetails(false, null, serviceTypeID, serviceTypeCode);
        }

        public RM.ServiceTypeDetails GetScopedServiceTypeDetails(int? serviceTypeID = null, string serviceTypeCode = null)
        {
            return GetServiceTypeDetails(true, UserContext.UserName, serviceTypeID, serviceTypeCode);
        }

        public List<RM.ServiceTypeProvider> GetServiceTypeProviders(int serviceTypeID)
        {
            return RemapInfrastructureSqlException(() =>
            {
                var collection = dalNotifications.Context.USP_Notifications_GetServiceTypeProviders(serviceTypeID)
                            .Select(u => new RM.ServiceTypeProvider
                            {
                                CreatedBy = u.CreatedBy,
                                CreatedOnUTC = u.CreatedOnUtc,
                                ModifiedBy = u.ModifiedBy,
                                ModifiedOnUTC = u.ModifiedOnUtc,
                                ProviderID = u.ProviderID,
                                Sender = u.Sender,
                                ServiceTypeProviderID = u.ServiceTypeProviderID,
                                LanguageID = 1
                            }).ToList();

                collection.ForEach(a => a.ServiceTypeProviderSenders = GetServiceTypeProviderSenders(a.ServiceTypeProviderID));

                return collection;

            });
        }

        public List<RM.ServiceTypeProviderSenders> GetServiceTypeProviderSenders(int serviceTypeProviderID)
        {
            return RemapInfrastructureSqlException(() =>
            {
                var collection = dalNotifications.Context.USP_Notifications_GetServiceTypeProviderSenders(serviceTypeProviderID)
                    .Select(e => new RM.ServiceTypeProviderSenders
                    {
                        ServiceTypeProviderSenderID = e.ServiceTypeProviderSenderID,
                        ServiceTypeProviderID = e.ServiceTypeProviderID,
                        LanguageID = e.LanguageID,
                        Sender = e.Sender,
                        CreatedOnUTC = e.CreatedOnUtc,
                        CreatedBy = e.CreatedBy,
                        ModifiedOnUTC = e.ModifiedOnUtc,
                        ModifiedBy = e.ModifiedBy
                    }).ToList();

                return collection;
            });
        }

        public RM.ServiceTypeUser GetServiceTypeUser(int serviceTypeUserId)
        {
            return RemapInfrastructureSqlException(() =>
            {
                return dalNotifications.Context.USP_Notifications_GetServiceTypeUser(serviceTypeUserId)
                    .Select(u => new RM.ServiceTypeUser
                    {
                        CreatedBy = u.CreatedBy,
                        CreatedOnUTC = u.CreatedOnUtc,
                        ServiceTypeUserID = u.ServiceTypeUserID,
                        Username = u.Username,
                        ServiceTypeCode = u.ServiceTypeCode
                    })
                    .SingleOrDefault();
            });
        }

        private PaginatedResult<RM.ServiceTypeUser> GetServiceTypeUsers(int pageNum, int pageSize, bool checkScope, string userName, int? serviceTypeID,
            string contains, string sortBy, string sortMode)
        {
            return RemapInfrastructureSqlException(() =>
            {
                var totRec = new ObjectParameter("TotRec", typeof(int));
                var items = dalNotifications.Context.USP_Notifications_GetServiceTypeUsers(serviceTypeID, contains, userName, checkScope,
                    sortBy, sortMode, pageNum, pageSize, totRec)
                        .Select(u => new RM.ServiceTypeUser
                        {
                            CreatedBy = u.CreatedBy,
                            CreatedOnUTC = u.CreatedOnUtc,
                            ServiceTypeCode = u.ServiceTypeCode,
                            ServiceTypeUserID = u.ServiceTypeUserID,
                            Username = u.Username
                        }).ToList();
                return new PaginatedResult<RM.ServiceTypeUser>
                {
                    Items = items,
                    PageNum = pageNum,
                    TotalItems = (int)totRec.Value
                };
            });
        }

        public PaginatedResult<RM.ServiceTypeUser> GetServiceTypeUsers(int pageNum, int pageSize, int? serviceTypeID, string contains, string sortBy, string sortMode)
        {
            return GetServiceTypeUsers(pageNum, pageSize, false, null, serviceTypeID, contains, sortBy, sortMode);
        }

        public PaginatedResult<RM.ServiceTypeUser> GetScopedServiceTypeUsers(int pageNum, int pageSize, string userName, int? serviceTypeID, string contains, string sortBy, string sortMode)
        {
            return GetServiceTypeUsers(pageNum, pageSize, true, userName, serviceTypeID, contains, sortBy, sortMode);
        }

        private PaginatedResult<RM.NotificationInfo> GetNotifications(int pageNum, int pageSize, bool checkScope, string userName, int? serviceTypeID, int? notificationTypeID,
            string contains, string sortBy, string sortMode)
        {
            return RemapInfrastructureSqlException(() =>
            {
                var totRec = new ObjectParameter("TotRec", typeof(int));
                var items = dalNotifications.Context.USP_Notifications_GetNotifications(serviceTypeID, notificationTypeID, contains, userName, checkScope, sortBy, sortMode, pageNum, pageSize, totRec)
                                .Select(u => new RM.NotificationInfo
                                {
                                    NotificationID = u.NotificationID,
                                    ServiceTypeCode = u.ServiceTypeCode,
                                    Description = u.Description,
                                    MaxRetries = u.MaxRetries,
                                    NotificationTypeCode = u.NotificationTypeCode,
                                    CreatedBy = u.CreatedBy,
                                    CreatedOnUtc = u.CreatedOnUtc,
                                    ModifiedBy = u.ModifiedBy,
                                    ModifiedOnUtc = u.ModifiedOnUtc,
                                    QueueID = u.QueueID,
                                    CertificationTypeID = u.CertificationTypeID,
                                    ActiveReleases = XMLHelper.ParseXml<ActiveReleasesCollection>(u.ActiveReleases).ToListOfReadModelActiveReleases()
                                }).ToList();

                return new PaginatedResult<RM.NotificationInfo>
                {
                    Items = items,
                    PageNum = pageNum,
                    TotalItems = (int)totRec.Value
                };
            });
        }

        public PaginatedResult<RM.NotificationInfo> GetNotifications(int pageNum, int pageSize, int? serviceTypeID, int? notificationTypeID, string contains, string sortBy, string sortMode)
        {
            return GetNotifications(pageNum, pageSize, false, null, serviceTypeID, notificationTypeID, contains, sortBy, sortMode);
        }

        public PaginatedResult<RM.NotificationInfo> GetScopedNotifications(int pageNum, int pageSize, string username, int? serviceTypeID, int? notificationTypeID,
            string contains, string sortBy, string sortMode)
        {
            return GetNotifications(pageNum, pageSize, true, username, serviceTypeID, notificationTypeID, contains, sortBy, sortMode);
        }

        private RM.Notification GetNotification(int? notificationID, string serviceTypeCode, string notificationTypeCode,
            bool checkScope, string userName)
        {
            return RemapInfrastructureSqlException(() =>
            {
                var item = dalNotifications.Context
                    .USP_Notifications_GetNotification(notificationID, serviceTypeCode, notificationTypeCode,
                                                            userName, checkScope)
                    .Select(u => new RM.Notification
                    {
                        CreatedBy = u.CreatedBy,
                        CreatedOnUtc = u.CreatedOnUtc,
                        Description = u.Description,
                        MaxRetries = u.MaxRetries,
                        ModifiedBy = u.ModifiedBy,
                        ModifiedOnUtc = u.ModifiedOnUtc,
                        NotificationID = u.NotificationID,
                        NotificationTypeID = u.NotificationTypeID,
                        QueueID = u.QueueID,
                        QueueDescription = u.QueueDescription,
                        Allowed = u.Allowed.Value,
                        ServiceTypeID = u.ServiceTypeID,
                        ServiceTypeCode = u.ServiceTypeCode,
                        NotificationTypeCode = u.NotificationTypeCode,
                        CertificationTypeID = u.CertificationTypeID,
                        ActiveReleases = XMLHelper.ParseXml<ActiveReleasesCollection>(u.ActiveReleases).ToListOfReadModelActiveReleases()
                    }).SingleOrDefault();

                if (item != null)
                {
                    item.Senders = dalNotifications.Context.USP_Notifications_GetNotificationSenders(item.NotificationID)
                                        .Select(s => new RM.NotificationSender
                                        {
                                            NotificationSenderID = s.NotificationSenderID,
                                            NotificationID = s.NotificationID,
                                            ProviderTypeID = s.ProviderTypeID,
                                            Sender = s.Sender,
                                            LanguageID = s.LanguageID,
                                            CreatedOnUtc = s.CreatedOnUtc,
                                            CreatedBy = s.CreatedBy,
                                            ModifiedOnUtc = s.ModifiedOnUtc,
                                            ModifiedBy = s.ModifiedBy
                                        }).ToList();

                    item.Parameters = GetParameters(item.NotificationID);

                    item.NotificationTemplates = dalNotifications.Context.USP_Notifications_GetNotificationTemplates(item.NotificationID)
                                        .Select(u => new RM.NotificationTemplateBase
                                        {
                                            ChannelID = u.ChannelID,
                                            CreatedBy = u.CreatedBy,
                                            CreatedOnUtc = u.CreatedOnUtc,
                                            FormatID = u.FormatID,
                                            LanguageID = u.LanguageID,
                                            ModifiedBy = u.ModifiedBy,
                                            ModifiedOnUtc = u.ModifiedOnUtc,
                                            NotificationID = u.NotificationID,
                                            WrongParameters = u.WrongParameters.GetValueOrDefault(),
                                            WrongResources = u.WrongResources.GetValueOrDefault(),
                                            WrongSnippets = u.WrongSnippets.GetValueOrDefault(),
                                            Note = u.Note,
                                            StatusID = u.StatusID,
                                        }).ToList();
                }
                return item;
            });
        }

        public RM.Notification GetNotification(int notificationID)
        {
            return GetNotification(notificationID,
                serviceTypeCode: null,
                notificationTypeCode: null,
                checkScope: false,
                userName: UserContext?.UserName);
        }

        public RM.Notification GetNotificationByCode(string serviceTypeCode, string notificationTypeCode)
        {
            return GetNotification(notificationID: null,
                serviceTypeCode: serviceTypeCode,
                notificationTypeCode: notificationTypeCode,
                checkScope: false,
                userName: UserContext.UserName);
        }

        public RM.Notification GetScopedNotification(int notificationID, string userName)
        {
            return GetNotification(notificationID,
                serviceTypeCode: null,
                notificationTypeCode: null,
                checkScope: true,
                userName: userName);
        }

        public RM.Notification GetScopedNotificationByCode(string serviceTypeCode, string notificationTypeCode)
        {
            return GetNotification(notificationID: null,
                serviceTypeCode: serviceTypeCode,
                notificationTypeCode: notificationTypeCode,
                checkScope: true,
                userName: UserContext.UserName);
        }

        public List<RM.GetSendNotificationParameter> GetSendNotificationsParameters(string serviceTypeCode, string notificationTypeCode, List<int> channelIDs, string userName)
        {
            return RemapInfrastructureSqlException(() =>
            {
                var strChannelIDs = string.Join("|", channelIDs.Distinct());

                return dalNotifications.Context.USP_Notifications_GetSendNotificationParameters(serviceTypeCode, notificationTypeCode, strChannelIDs, userName)
                            .Select(u => new RM.GetSendNotificationParameter
                            {
                                IsMandatory = u.IsMandatory,
                                ParameterName = u.ParameterName,
                                ToObfuscate = u.ToObfuscate,
                                ParameterTypeID = u.ParameterTypeID,
                                ServiceTypeID = u.ServiceTypeID.Value,
                                NotificationID = u.NotificationID.Value,
                                ChannelID = u.ChannelID.Value
                            })
                            .ToList();
            });
        }

        public RM.SendingDeliveryData GetSendingDeliveryData(long deliveryDataID)
        {
            return RemapInfrastructureSqlException(() =>
            {
                return dalNotifications.Context.USP_Notifications_GetSendingDeliveryData(deliveryDataID)
                            .Select(u => new RM.SendingDeliveryData
                            {
                                Attachments = u.Attachments,
                                ChannelID = u.ChannelID,
                                DeliveryDataID = u.DeliveryDataID,
                                FormatID = u.FormatID,
                                LanguageID = u.LanguageID,
                                NotificationEventID = u.NotificationEventID,
                                ParentMessageID = u.ParentMessageID,
                                Recipient = u.Recipient,
                                Retries = u.Retries,
                                MaxRetries = u.MaxRetries,
                                Sender = u.Sender,
                                StatusID = u.StatusID,
                                NotRenderedTemplatedContent = u.NotRenderedTemplatedContent,
                                NotRenderedTemplatedTitle = u.NotRenderedTemplatedTitle,
                                CertificationType = (CertificationTypes)u.CertificationTypeID,
                                LanguageIsoCode = u.LanguageIsoCode,
                                Error = u.Error,
                                BaseTemplatedContent = u.BaseTemplatedContent,
                                ReplyTo = u.ReplyTo

                            })
                            .SingleOrDefault();
            });
        }

        public RM.SendingProviderInfo GetSendingProviderInfo(int serviceTypeID, int channelID, CertificationTypes certificationType)
        {
            return RemapInfrastructureSqlException(() =>
            {
                return dalNotifications.Context.USP_Notifications_GetSendingProviderInfo(serviceTypeID, channelID, (int)certificationType)
                        .Select(u => new RM.SendingProviderInfo
                        {
                            ProviderConfig = u.ProviderConfig,
                            ProviderID = u.ProviderID,
                            ProviderName = u.ProviderName,
                            ProviderTypeID = u.ProviderTypeID
                        })
                        .Single();
            });
        }

        /// <summary>
        /// Get Notification Event Parameters
        /// </summary>
        /// <param name="notificationEventID">Notification Event ID</param>
        /// <returns></returns>
        public List<RM.NotificationParameter> GetNotificationParameters(long notificationEventID)
        {
            return RemapInfrastructureSqlException(() =>
            {
                return dalNotifications.Context.USP_Notifications_GetNotificationParameters(notificationEventID)
                            .Select(u => new RM.NotificationParameter
                            {
                                ParameterName = u.ParameterName,
                                ParameterValue = u.ParameterValue,
                                ParameterTypeID = u.ParameterTypeID,
                                ToObfuscate = u.ToObfuscate
                            }).ToList();
            });
        }

        public List<RM.DeliveryDataDetails> PeekDeliveryDataFromSnapshot(int limit)
        {
            return RemapInfrastructureSqlException(() =>
            {
                return dalNotifications.Context.USP_Notifications_PeekDeliveryDataFromSnapshot(limit)
                                        .Select(d =>
                                        {

                                            RM.SentAttachment[] attachments;
                                            if (string.IsNullOrWhiteSpace(d.Attachments))
                                            {
                                                attachments = new RM.SentAttachment[0];
                                            }
                                            else
                                            {
                                                attachments = XMLHelper.ParseXml<SentAttachmentsCollection>(d.Attachments).Items.Select(a =>
                                                {
                                                    var result = new RM.SentAttachment();
                                                    result.SentAttachmentType = a.SentAttachmentType;

                                                    switch (a.SentAttachmentType)
                                                    {
                                                        case (int)EN.SentAttachmentTypes.Stored:
                                                            result.FilePath = a.FilePath;
                                                            break;

                                                        case (int)EN.SentAttachmentTypes.Temp:
                                                            result.FilePath = a.FileName;
                                                            break;

                                                        default:
                                                            throw new NotSupportedException("Unsupported SentAttachmentType");
                                                    }

                                                    return result;
                                                }).ToArray();
                                            }
                                            return new RM.DeliveryDataDetails
                                            {
                                                Attachments = attachments,
                                                ChannelID = d.ChannelID,
                                                CreatedOnUtc = d.CreatedOnUtc,
                                                CreatedBy = d.CreatedBy,
                                                DeliveryDataID = d.DeliveryDataID,
                                                FormatID = d.FormatID,
                                                LanguageID = d.LanguageID,
                                                ModifiedOnUtc = d.ModifiedOnUtc,
                                                ModifiedBy = d.ModifiedBy,
                                                NotificationEventID = d.NotificationEventID,
                                                ParentMessageID = d.ParentMessageID,
                                                Recipient = d.Recipient,
                                                Retries = d.Retries,
                                                Sender = d.Sender,
                                                StatusID = d.StatusID,
                                                TemplatedContent = d.TemplatedContent,
                                                TemplatedTitle = d.TemplatedTitle,
                                                CertificationTypeID = d.CertificationTypeID,
                                                Error = d.Error,
                                                ReplyTo = d.ReplyTo
                                            };
                                        }).ToList();

            });
        }

        public List<RM.PeekNotificationEventFromSnapshot> PeekNotificationEventsFromSnapshot(int limit)
        {
            return RemapInfrastructureSqlException(() =>
            {
                var decodeParamters = new Func<string, List<RM.NotificationEventParameter>>(xml =>
                {
                    return XMLHelper.ParseXml<NotificationEventParametersCollection>(xml)
                                        .Items
                                        .Select(p => new RM.NotificationEventParameter
                                        {
                                            CreatedBy = p.CreatedBy,
                                            CreatedOnUtc = p.CreatedOnUtc,
                                            NotificationEventID = p.NotificationEventID,
                                            ParameterName = p.ParameterName,
                                            ParameterValue = p.ParameterValue,
                                            ParameterTypeID = p.ParameterTypeID,
                                            ToObfuscate = p.ToObfuscate
                                        }).ToList();
                });

                return dalNotifications.Context.USP_Notifications_PeekNotificationEventsFromSnapshot(limit)
                        .Select(u => new RM.PeekNotificationEventFromSnapshot
                        {
                            CompanyID = u.CompanyID,
                            CreatedBy = u.CreatedBy,
                            CreatedOnUtc = u.CreatedOnUtc,
                            CustomerID = u.CustomerID,
                            CustomInfo = u.CustomInfo,
                            MaxRetries = u.MaxRetries,
                            NotificationEventID = u.NotificationEventID,
                            NotificationTypeCode = u.NotificationTypeCode,
                            OrderID = u.OrderID,
                            Priority = u.Priority,
                            QueueID = u.QueueID,
                            ServiceID = u.ServiceID,
                            ServiceTypeCode = u.ServiceTypeCode,
                            Parameters = decodeParamters(u.NotificationEventParameters),
                            ToDelete = u.ToDelete,
                            DeliveryDataCount = u.DeliveryDataCount,
                            ContractCode = u.ContractCode,
                            UniqueContextCode = u.UniqueContextCode,
                            LanguageIsoCode = u.LanguageIsoCode
                        }).ToList();
            });
        }

        private List<RM.NotificationTemplateVersionBase> GetNotificationTemplateVersions(int notificationId, int languageId, int channelId,
            bool checkScope, string userName)
        {
            return RemapInfrastructureSqlException(() =>
            {
                return dalNotifications.Context
                    .USP_Notifications_GetNotificationTemplateVersions(notificationId, languageId, channelId, userName, checkScope)
                    .Select(t => new RM.NotificationTemplateVersionBase
                    {
                        ChannelID = t.ChannelID,
                        CreatedBy = t.CreatedBy,
                        CreatedOnUtc = t.CreatedOnUtc,
                        FormatID = t.FormatID,
                        LanguageID = t.LanguageID,
                        ModifiedBy = t.ModifiedBy,
                        ModifiedOnUtc = t.ModifiedOnUtc,
                        Note = t.Note,
                        NotificationID = t.NotificationID,
                        NotificationTemplateHistoryID = t.NotificationTemplateHistoryID,
                        StatusID = t.StatusID
                    })
                    .ToList();
            });
        }

        public List<RM.NotificationTemplateVersionBase> GetNotificationTemplateVersions(int notificationId, int languageId, int channelId)
        {
            return GetNotificationTemplateVersions(notificationId, languageId, channelId, false, null);
        }

        public List<RM.NotificationTemplateVersionBase> GetScopedNotificationTemplateVersions(int notificationId, int languageId, int channelId, string userName)
        {
            return GetNotificationTemplateVersions(notificationId, languageId, channelId, true, userName);
        }

        private RM.NotificationTemplateVersion GetNotificationTemplateVersion(int notificationTemplateHistoryId,
            bool checkScope, string userName)
        {
            return RemapInfrastructureSqlException(() =>
            {
                var item = dalNotifications.Context.USP_Notifications_GetNotificationTemplateVersion(
                                notificationTemplateHistoryId, userName, checkScope)
                            .FirstOrDefault();
                if (item == null)
                    return null;

                return new RM.NotificationTemplateVersion
                {
                    ChannelID = item.ChannelID,
                    CreatedBy = item.CreatedBy,
                    CreatedOnUtc = item.CreatedOnUtc,
                    FormatID = item.FormatID,
                    LanguageID = item.LanguageID,
                    ModifiedBy = item.ModifiedBy,
                    ModifiedOnUtc = item.ModifiedOnUtc,
                    Note = item.Note,
                    NotificationID = item.NotificationID,
                    NotificationTemplateHistoryID = item.NotificationTemplateHistoryID,
                    StatusID = item.StatusID,
                    TemplateContent = item.TemplateContent,
                    TemplateTitle = item.TemplateTitle,
                    MasterTemplateID = item.MasterTemplateID,
                    Attachments = string.IsNullOrEmpty(item.Attachments) ? null : XMLHelper.ParseXml<AttachmentsCollection>(item.Attachments).Items.Select(a => a.Path).ToList()
                };
            });
        }

        public RM.NotificationTemplateVersion GetNotificationTemplateVersion(int notificationTemplateHistoryId)
        {
            return GetNotificationTemplateVersion(notificationTemplateHistoryId, false, null);
        }

        public RM.NotificationTemplateVersion GetScopedNotificationTemplateVersion(int notificationTemplateHistoryId,
            string userName)
        {
            return GetNotificationTemplateVersion(notificationTemplateHistoryId, true, userName);
        }

        private List<RM.NotificationTemplateDraftBase> GetNotificationTemplateDrafts(int notificationId, bool checkScope, string userName)
        {
            return RemapInfrastructureSqlException(() =>
            {
                return dalNotifications.Context
                    .USP_Notifications_GetNotificationTemplateDrafts(notificationId, userName, checkScope)
                    .Select(u => new RM.NotificationTemplateDraftBase
                    {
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
                        WrongParameters = u.WrongParameters.Value,
                        WrongResources = u.WrongResources.Value,
                        WrongSnippets = u.WrongSnippets.Value
                    })
                    .ToList();
            });
        }

        public List<RM.NotificationTemplateDraftBase> GetNotificationTemplateDrafts(int notificationId)
        {
            return GetNotificationTemplateDrafts(notificationId, false, null);
        }

        public List<RM.NotificationTemplateDraftBase> GetScopedNotificationTemplateDrafts(int notificationId, string userName)
        {
            return GetNotificationTemplateDrafts(notificationId, true, userName);
        }

        private RM.NotificationTemplateDraft GetNotificationTemplateDraft(int notificationTemplateDraftId, bool checkScope, string userName)
        {
            return RemapInfrastructureSqlException(() =>
            {
                return dalNotifications.Context.
                    USP_Notifications_GetNotificationTemplateDraft(notificationTemplateDraftId, userName, checkScope)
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
                        WrongParameters = u.WrongParameters.Value,
                        WrongResources = u.WrongResources.Value,
                        MasterTemplateID = u.MasterTemplateID,
                        WrongSnippets = u.WrongSnippets.Value
                    })
                    .FirstOrDefault();
            });
        }

        public RM.NotificationTemplateDraft GetNotificationTemplateDraft(int notificationTemplateDraftId)
        {
            return GetNotificationTemplateDraft(notificationTemplateDraftId, false, null);
        }

        public RM.NotificationTemplateDraft GetScopedNotificationTemplateDraft(int notificationTemplateDraftId, string userName)
        {
            return GetNotificationTemplateDraft(notificationTemplateDraftId, true, userName);
        }

        public PaginatedResult<RM.Release> GetReleases(int currentPage, int pageSize,
            string contains, string serviceTypeCode, string notificationTypeCode, int? statusId,
            DateTime? releasedFrom, string sortBy, string sortMode)
        {
            return RemapInfrastructureSqlException(() =>
            {
                var totRec = new ObjectParameter("TotRec", typeof(int));
                var items = dalNotifications.Context.USP_Notifications_GetReleases(contains, serviceTypeCode,
                    notificationTypeCode, statusId, releasedFrom, sortBy, sortMode,
                    currentPage, pageSize, totRec)
                    .Select(u => new RM.Release
                    {
                        CreatedBy = u.CreatedBy,
                        CreatedOnUtc = u.CreatedOnUtc,
                        Description = u.Description,
                        ExternalUrl = u.ExternalUrl,
                        ModifiedBy = u.ModifiedBy,
                        ModifiedOnUtc = u.ModifiedOnUtc,
                        ReleasedOnUtc = u.ReleasedOnUtc,
                        ReleaseId = u.ReleaseID,
                        ReleaseName = u.ReleaseName,
                        ReleaseCode = u.ReleaseCode,
                        StatusId = u.StatusID,
                        ScriptVersion = u.ScriptVersion
                    })
                    .ToList();

                return new PaginatedResult<RM.Release>
                {
                    Items = items,
                    PageNum = currentPage,
                    TotalItems = (int)totRec.Value
                };
            });
        }

        public RM.ReleaseNotificationDetails GetReleaseNotificationDetails(int releaseNotificationId)
        {
            return RemapInfrastructureSqlException(() =>
            {
                return dalNotifications.Context.USP_Notifications_GetReleaseNotificationDetails(releaseNotificationId)
                    .Select(u => new RM.ReleaseNotificationDetails
                    {
                        CreatedBy = u.CreatedBy,
                        CreatedOnUtc = u.CreatedOnUtc,
                        NotificationTypeCode = u.NotificationTypeCode,
                        ReleaseId = u.ReleaseID,
                        ReleaseName = u.ReleaseName,
                        ReleaseNotificationId = u.ReleaseNotificationID,
                        ServiceTypeCode = u.ServiceTypeCode
                    })
                    .SingleOrDefault();
            });
        }

        public RM.ReleaseDetails GetReleaseDetails(int? releaseId = null, string releaseName = null)
        {
            return RemapInfrastructureSqlException(() =>
            {
                var details = dalNotifications.Context.USP_Notifications_GetReleaseDetails(releaseId, releaseName)
                    .Select(u => new RM.ReleaseDetails
                    {
                        CreatedBy = u.CreatedBy,
                        CreatedOnUtc = u.CreatedOnUtc,
                        Description = u.Description,
                        ExternalUrl = u.ExternalUrl,
                        ModifiedBy = u.ModifiedBy,
                        ModifiedOnUtc = u.ModifiedOnUtc,
                        ReleasedOnUtc = u.ReleasedOnUtc,
                        ReleaseId = u.ReleaseID,
                        ReleaseName = u.ReleaseName,
                        ReleaseCode = u.ReleaseCode,
                        StatusId = u.StatusID,
                        ScriptVersion = u.ScriptVersion
                    })
                    .FirstOrDefault();

                if (details != null)
                {
                    details.Notifications = GetReleaseNotifications(details.ReleaseId);
                }

                return details;
            });
        }

        public List<RM.ReleaseNotification> GetReleaseNotifications(int releaseId)
        {
            return RemapInfrastructureSqlException(() =>
            {
                return dalNotifications.Context.USP_Notifications_GetReleaseNotifications(releaseId)
                        .Select(u => new RM.ReleaseNotification
                        {
                            CreatedBy = u.CreatedBy,
                            CreatedOnUtc = u.CreatedOnUtc,
                            NotificationTypeCode = u.NotificationTypeCode,
                            ReleaseId = u.ReleaseID,
                            ReleaseNotificationId = u.ReleaseNotificationID,
                            ServiceTypeCode = u.ServiceTypeCode
                        })
                        .ToList();
            });
        }

        public bool IsNotificationSent(string serviceTypeCode, string notificationTypeCode,
            string orderId, int? serviceId, string contractCode, string uniqueContextCode)
        {
            return RemapInfrastructureSqlException(() =>
            {
                var isSentAndStoredInSQLServer = dalNotifications.Context.USP_Notifications_IsNotificationSent(serviceTypeCode, notificationTypeCode,
                    orderId, serviceId, contractCode, uniqueContextCode)
                    .Single()
                    .GetValueOrDefault();

                return isSentAndStoredInSQLServer || mongoDAL.IsNotificationSent(serviceTypeCode, notificationTypeCode,
                    orderId, serviceId, contractCode, uniqueContextCode);
            });
        }

        public PaginatedResult<RM.MasterTemplate> GetMasterTemplates(string contains, int? statusID,
            bool? wrong, string sortBy, string sortMode, int currentPage, int pageSize)
        {
            return RemapInfrastructureSqlException(() =>
            {
                int? wrongInt = null;
                if (wrong.HasValue)
                    wrongInt = Convert.ToInt32(wrong.Value);

                var totRec = new ObjectParameter("TotRec", typeof(int));
                var items = dalNotifications.Context.USP_Notifications_GetMasterTemplates(contains, statusID, wrongInt,
                   sortBy, sortMode, currentPage, pageSize, totRec)
                   .Select(u => new RM.MasterTemplate
                   {
                       CreatedBy = u.CreatedBy,
                       CreatedOnUtc = u.CreatedOnUtc,
                       Description = u.Description,
                       MasterTemplateID = u.MasterTemplateID,
                       MasterTemplateName = u.MasterTemplateName,
                       ModifiedBy = u.ModifiedBy,
                       ModifiedOnUtc = u.ModifiedOnUtc,
                       StatusID = u.StatusID,
                       WrongResources = u.WrongResources,
                       WrongSnippets = u.WrongSnippets,
                       ActiveReleases = XMLHelper.ParseXml<ActiveReleasesCollection>(u.ActiveReleases).ToListOfReadModelActiveReleases()
                   })
                   .ToList();

                return new PaginatedResult<RM.MasterTemplate>
                {
                    Items = items,
                    PageNum = currentPage,
                    TotalItems = (int)totRec.Value
                };
            });
        }

        public RM.MasterTemplateDetails GetMasterTemplate(int? masterTemplateId = null, string masterTemplateName = null)
        {
            return RemapInfrastructureSqlException(() =>
            {
                var mt = dalNotifications.Context.USP_Notifications_GetMasterTemplate(masterTemplateId, masterTemplateName)
                            .FirstOrDefault();
                if (mt == null)
                    return null;

                return new RM.MasterTemplateDetails
                {
                    CreatedBy = mt.CreatedBy,
                    CreatedOnUtc = mt.CreatedOnUtc,
                    Description = mt.Description,
                    MasterTemplateID = mt.MasterTemplateID,
                    MasterTemplateName = mt.MasterTemplateName,
                    ModifiedBy = mt.ModifiedBy,
                    ModifiedOnUtc = mt.ModifiedOnUtc,
                    StatusID = mt.StatusID,
                    WrongResources = mt.WrongResources.Value,
                    WrongSnippets = mt.WrongSnippets.Value,
                    Note = mt.Note,
                    TemplateContent = mt.TemplateContent,
                    ActiveReleases = XMLHelper.ParseXml<ActiveReleasesCollection>(mt.ActiveReleases).ToListOfReadModelActiveReleases()
                };
            });
        }

        public PaginatedResult<RM.MasterTemplateReference> GetMasterTemplateReferences(int masterTemplateID, string contains, RM.MasterTemplateReferenceType? type,
            string sortBy, string sortMode, int currentPage, int pageSize)
        {
            return RemapInfrastructureSqlException(() =>
            {
                var totRec = new ObjectParameter("TotRec", typeof(int));
                var items = dalNotifications.Context.USP_Notifications_GetMasterTemplateReferences(masterTemplateID, contains, (int?)type, sortBy, sortMode,
                    currentPage, pageSize, totRec)
                    .Select(u => new RM.MasterTemplateReference
                    {
                        ChannelID = u.ChannelID,
                        Description = u.Description,
                        LanguageID = u.LanguageID,
                        NotificationID = u.NotificationID,
                        NotificationTemplateDraftID = u.NotificationTemplateDraftID,
                        NotificationTypeCode = u.NotificationTypeCode,
                        ServiceTypeCode = u.ServiceTypeCode,
                        StatusID = u.StatusID,
                        Type = (RM.MasterTemplateReferenceType)u.Type
                    })
                    .ToList();

                return new PaginatedResult<RM.MasterTemplateReference>
                {
                    Items = items,
                    PageNum = currentPage,
                    TotalItems = (int)totRec.Value
                };
            });
        }

        public PaginatedResult<RM.Snippet> GetSnippets(int currentPage, int pageSize,
            string contains, bool? deleted, string sortBy, string sortMode)
        {
            return RemapInfrastructureSqlException(() =>
            {
                var totRec = new ObjectParameter("TotRec", typeof(int));
                var items = dalNotifications.Context.USP_Notifications_GetSnippets(contains, deleted, sortBy, sortMode,
                    currentPage, pageSize, totRec)
                    .Select(u => new RM.Snippet
                    {
                        CreatedBy = u.CreatedBy,
                        CreatedOnUtc = u.CreatedOnUtc,
                        Deleted = u.Deleted,
                        Description = u.Description,
                        ModifiedBy = u.ModifiedBy,
                        ModifiedOnUtc = u.ModifiedOnUtc,
                        SnippetID = u.SnippetID,
                        SnippetName = u.SnippetName,
                        Parameters = u.Parameters,
                        ActiveReleases = XMLHelper.ParseXml<ActiveReleasesCollection>(u.ActiveReleases).ToListOfReadModelActiveReleases()
                    })
                    .ToList();

                return new PaginatedResult<RM.Snippet>
                {
                    Items = items,
                    PageNum = currentPage,
                    TotalItems = (int)totRec.Value
                };
            });
        }

        public RM.SnippetDetails GetSnippet(int snippetId)
        {
            return RemapInfrastructureSqlException(() =>
            {
                return dalNotifications.Context.USP_Notifications_GetSnippet(snippetId)
                    .Select(u => new RM.SnippetDetails
                    {
                        CreatedBy = u.CreatedBy,
                        CreatedOnUtc = u.CreatedOnUtc,
                        Deleted = u.Deleted,
                        Description = u.Description,
                        ModifiedBy = u.ModifiedBy,
                        ModifiedOnUtc = u.ModifiedOnUtc,
                        SnippetID = u.SnippetID,
                        SnippetName = u.SnippetName,
                        Snippet = u.Snippet,
                        Note = u.Note,
                        Parameters = u.Parameters,
                        ActiveReleases = XMLHelper.ParseXml<ActiveReleasesCollection>(u.ActiveReleases).ToListOfReadModelActiveReleases()
                    })
                    .SingleOrDefault();
            });
        }

        public List<RM.SnippetSummary> GetSnippetsByName(IEnumerable<string> snippetsNames)
        {
            return RemapInfrastructureSqlException(() =>
            {
                if (snippetsNames == null || !snippetsNames.Any())
                    return new List<RM.SnippetSummary>();

                var pipedNames = string.Join("|", snippetsNames);
                return dalNotifications.Context.USP_Notifications_GetSnippetsByName(pipedNames)
                    .Select(u => new RM.SnippetSummary
                    {
                        Snippet = u.Snippet,
                        SnippetID = u.SnippetID,
                        SnippetName = u.SnippetName,
                        Parameters = u.Parameters
                    })
                    .ToList();
            });
        }

        public PaginatedResult<RM.SnippetReference> GetSnippetReferences(int snippetID, string contains, RM.SnippetReferenceType? type,
            string sortBy, string sortMode, int currentPage, int pageSize)
        {
            return RemapInfrastructureSqlException(() =>
            {
                var totRec = new ObjectParameter("TotRec", typeof(int));
                var items = dalNotifications.Context.USP_Notifications_GetSnippetReferences(snippetID, contains, (int?)type,
                    sortBy, sortMode, currentPage, pageSize, totRec)
                    .Select(u => new RM.SnippetReference
                    {
                        ChannelID = u.ChannelID,
                        Description = u.Description,
                        LanguageID = u.LanguageID,
                        NotificationID = u.NotificationID,
                        NotificationTypeCode = u.NotificationTypeCode,
                        ServiceTypeCode = u.ServiceTypeCode,
                        StatusID = u.StatusID,
                        MasterTemplateID = u.MasterTemplateID,
                        MasterTemplateName = u.MasterTemplateName,
                        Type = (RM.SnippetReferenceType)u.Type
                    })
                    .ToList();

                return new PaginatedResult<RM.SnippetReference>
                {
                    Items = items,
                    PageNum = currentPage,
                    TotalItems = (int)totRec.Value
                };
            });
        }

        public PaginatedResult<RM.SnippetVersion> GetSnippetVersions(int snippetID, int currentPage, int pageSize)
        {
            return RemapInfrastructureSqlException(() =>
            {
                var totRec = new ObjectParameter("TotRec", typeof(int));
                var items = dalNotifications.Context.USP_Notifications_GetSnippetVersions(snippetID,
                    currentPage, pageSize, totRec)
                    .Select(u => new RM.SnippetVersion
                    {
                        CreatedBy = u.CreatedBy,
                        CreatedOnUtc = u.CreatedOnUtc,
                        Deleted = u.Deleted,
                        Description = u.Description,
                        ModifiedBy = u.ModifiedBy,
                        ModifiedOnUtc = u.ModifiedOnUtc,
                        Note = u.Note,
                        SnippetHistoryID = u.SnippetHistoryID,
                        SnippetID = u.SnippetID,
                        SnippetName = u.SnippetName
                    })
                    .ToList();

                return new PaginatedResult<RM.SnippetVersion>
                {
                    Items = items,
                    PageNum = currentPage,
                    TotalItems = (int)totRec.Value
                };
            });
        }

        public RM.SnippetVersionDetails GetSnippetVersion(int snippetHistoryID)
        {
            return RemapInfrastructureSqlException(() =>
            {
                return dalNotifications.Context.USP_Notifications_GetSnippetVersion(snippetHistoryID)
                    .Select(u => new RM.SnippetVersionDetails
                    {
                        CreatedBy = u.CreatedBy,
                        CreatedOnUtc = u.CreatedOnUtc,
                        Deleted = u.Deleted,
                        Description = u.Description,
                        ModifiedBy = u.ModifiedBy,
                        ModifiedOnUtc = u.ModifiedOnUtc,
                        Note = u.Note,
                        SnippetHistoryID = u.SnippetHistoryID,
                        SnippetID = u.SnippetID,
                        SnippetName = u.SnippetName,
                        Snippet = u.Snippet,
                        Parameters = u.Parameters
                    })
                    .SingleOrDefault();
            });
        }

        public PaginatedResult<RM.MasterTemplateVersion> GetMasterTemplateVersions(int masterTemplateID, int currentPage, int pageSize)
        {
            return RemapInfrastructureSqlException(() =>
            {
                var totRec = new ObjectParameter("TotRec", typeof(int));
                var items = dalNotifications.Context.USP_Notifications_GetMasterTemplateVersions(masterTemplateID,
                    currentPage, pageSize, totRec)
                    .Select(u => new RM.MasterTemplateVersion
                    {
                        CreatedBy = u.CreatedBy,
                        CreatedOnUtc = u.CreatedOnUtc,
                        Description = u.Description,
                        MasterTemplateHistoryID = u.MasterTemplateHistoryID,
                        MasterTemplateID = u.MasterTemplateID,
                        MasterTemplateName = u.MasterTemplateName,
                        ModifiedBy = u.ModifiedBy,
                        ModifiedOnUtc = u.ModifiedOnUtc,
                        Note = u.Note,
                        StatusID = u.StatusID
                    })
                    .ToList();

                return new PaginatedResult<RM.MasterTemplateVersion>
                {
                    Items = items,
                    PageNum = currentPage,
                    TotalItems = (int)totRec.Value
                };
            });
        }

        public RM.MasterTemplateVersionDetails GetMasterTemplateVersion(int masterTemplateHistoryID)
        {
            return RemapInfrastructureSqlException(() =>
            {
                return dalNotifications.Context.USP_Notifications_GetMasterTemplateVersion(masterTemplateHistoryID)
                    .Select(u => new RM.MasterTemplateVersionDetails
                    {
                        CreatedBy = u.CreatedBy,
                        CreatedOnUtc = u.CreatedOnUtc,
                        Description = u.Description,
                        MasterTemplateHistoryID = u.MasterTemplateHistoryID,
                        MasterTemplateID = u.MasterTemplateID,
                        MasterTemplateName = u.MasterTemplateName,
                        ModifiedBy = u.ModifiedBy,
                        ModifiedOnUtc = u.ModifiedOnUtc,
                        Note = u.Note,
                        StatusID = u.StatusID,
                        TemplateContent = u.TemplateContent
                    })
                    .SingleOrDefault();
            });
        }

        public List<RM.MasterTemplateBase> GetMasterTemplatesBase()
        {
            return RemapInfrastructureSqlException(() =>
            {
                return dalNotifications.Context.USP_Notifications_GetMasterTemplatesBase()
                    .Select(u => new RM.MasterTemplateBase
                    {
                        MasterTemplateID = u.MasterTemplateID,
                        MasterTemplateName = u.MasterTemplateName
                    })
                    .ToList();
            });
        }


        // Queue

        public List<RM.QueueBase> GetQueuesBase()
        {

            return RemapInfrastructureSqlException(() =>
            {
                return dalNotifications.Context.USP_Notifications_GetQueuesBase()
                    .Select(u => new RM.QueueBase
                    {
                        QueueID = u.QueueID,
                        Description = u.Description,
                        QueueName = u.QueueName

                    }).ToList();
            });
        }

        public PaginatedResult<RM.QueueInfo> GetQueues(string contains,
            string sortBy, string sortMode, int currentPage, int pageSize)
        {
            return RemapInfrastructureSqlException(() =>
            {
                var totRec = new ObjectParameter("TotRec", typeof(int));
                var items = dalNotifications.Context.USP_Notifications_GetQueues(contains,
                   sortBy, sortMode, currentPage, pageSize, totRec)
                   .Select(u => new RM.QueueInfo
                   {
                       QueueID = u.QueueID,
                       QueueName = u.QueueName,
                       Description = u.Description,
                       CreatedBy = u.CreatedBy,
                       CreatedOnUtc = u.CreatedOnUtc,
                       Connected = u.Connected,
                       ModifiedBy = u.ModifiedBy,
                       ModifiedOnUtc = u.ModifiedOnUtc
                   }).ToList();

                return new PaginatedResult<RM.QueueInfo>
                {
                    Items = items,
                    PageNum = currentPage,
                    TotalItems = (int)totRec.Value
                };
            });
        }


        public PaginatedResult<RM.QueueNotifications> GetQueueNotifications(int queueID, string contains,
            string sortBy, string sortMode, int currentPage, int pageSize)
        {

            return RemapInfrastructureSqlException(() =>
            {
                var totRec = new ObjectParameter("TotRec", typeof(int));
                var items = dalNotifications.Context.USP_Notifications_GetQueueNotifications(queueID, contains,
                   sortBy, sortMode, currentPage, pageSize, totRec)
                        .Select(u => new RM.QueueNotifications
                        {
                            NotificationID = u.NotificationID,
                            NotificationTypeCode = u.NotificationTypeCode,
                            ServiceTypeID = u.ServiceTypeID,
                            ServiceTypeCode = u.ServiceTypeCode
                        }).ToList();

                return new PaginatedResult<RM.QueueNotifications>
                {
                    Items = items,
                    PageNum = currentPage,
                    TotalItems = (int)totRec.Value
                };
            });
        }


        //private RM.Notification GetNotification(int? notificationID, string serviceTypeCode, string notificationTypeCode,
        //    bool checkScope, string userName)
        //{
        //    return RemapInfrastructureSqlException(() =>
        //    {
        //        var item = dalNotifications.Context
        //            .USP_Notifications_GetNotification(notificationID, serviceTypeCode, notificationTypeCode,
        //                                                    userName, checkScope)
        //            .Select(u => new RM.Notification
        //            {
        //                CreatedBy = u.CreatedBy,
        //                CreatedOnUtc = u.CreatedOnUtc,
        //                Description = u.Description,
        //                MaxRetries = u.MaxRetries,
        //                ModifiedBy = u.ModifiedBy,
        //                ModifiedOnUtc = u.ModifiedOnUtc,
        //                NotificationID = u.NotificationID,
        //                NotificationTypeID = u.NotificationTypeID,
        //                QueueID = u.QueueID,
        //                QueueDescription = u.QueueDescription,
        //                Allowed = u.Allowed.Value,
        //                ServiceTypeID = u.ServiceTypeID,
        //                ServiceTypeCode = u.ServiceTypeCode,
        //                NotificationTypeCode = u.NotificationTypeCode,
        //                CertificationTypeID = u.CertificationTypeID,
        //                ActiveReleases = XMLHelper.ParseXml<ActiveReleasesCollection>(u.ActiveReleases).ToListOfReadModelActiveReleases()
        //            }).SingleOrDefault();

        //        if (item != null)
        //        {
        //            item.Senders = dalNotifications.Context.USP_Notifications_GetNotificationSenders(item.NotificationID)
        //                                .Select(s => new RM.NotificationSender
        //                                {
        //                                    NotificationSenderID = s.NotificationSenderID,
        //                                    NotificationID = s.NotificationID,
        //                                    ProviderTypeID = s.ProviderTypeID,
        //                                    Sender = s.Sender,
        //                                    CreatedOnUtc = s.CreatedOnUtc,
        //                                    CreatedBy = s.CreatedBy,
        //                                    ModifiedOnUtc = s.ModifiedOnUtc,
        //                                    ModifiedBy = s.ModifiedBy
        //                                }).ToList();

        //            item.Parameters = GetParameters(item.NotificationID);

        //            item.NotificationTemplates = dalNotifications.Context.USP_Notifications_GetNotificationTemplates(item.NotificationID)
        //                                .Select(u => new RM.NotificationTemplateBase
        //                                {
        //                                    ChannelID = u.ChannelID,
        //                                    CreatedBy = u.CreatedBy,
        //                                    CreatedOnUtc = u.CreatedOnUtc,
        //                                    FormatID = u.FormatID,
        //                                    LanguageID = u.LanguageID,
        //                                    ModifiedBy = u.ModifiedBy,
        //                                    ModifiedOnUtc = u.ModifiedOnUtc,
        //                                    NotificationID = u.NotificationID,
        //                                    WrongParameters = u.WrongParameters.GetValueOrDefault(),
        //                                    WrongResources = u.WrongResources.GetValueOrDefault(),
        //                                    WrongSnippets = u.WrongSnippets.GetValueOrDefault(),
        //                                    Note = u.Note,
        //                                    StatusID = u.StatusID,
        //                                }).ToList();
        //        }
        //        return item;
        //    });
        //}


        #region MongoDB Methods

        public List<RM.DeliveryData> GetDeliveryDataByReferenceID(bool checkScope, string userName, int pageSize, string sortMode, long? referenceID = null, string recipient = null,
            string serviceTypeCode = null, string notificationTypeCode = null, int? customerId = null, int? companyId = null,
            int? channelId = null, int? statusId = null, int? languageId = null, string orderId = null, int? serviceId = null,
            string contractCode = null, string uniqueContextCode = null, DateTime? startDate = null, DateTime? endDate = null)
        {
            List<string> allowedServiceTypeCodes = null;
            if (checkScope)
            {
                allowedServiceTypeCodes = GetScopedServiceTypesBase(userName).Select(s => s.ServiceTypeCode).ToList();
                if (!allowedServiceTypeCodes.Any())
                {
                    return new List<RM.DeliveryData>();
                }
            }

            var result = MongoDAL.GetDeliveryDataByReferenceID(
                referenceID: referenceID,
                sortMode: sortMode,
                pageSize: pageSize,
                serviceTypeCodes: allowedServiceTypeCodes,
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

            return result.Select(d => d.Parse()).ToList();
        }

        private PaginatedResult<RM.DeliveryData> GetDeliveryData(int pageNum, int pageSize, bool checkScope, string userName, string recipient = null,
            string serviceTypeCode = null, string notificationTypeCode = null, int? customerId = null, int? companyId = null,
            int? channelId = null, int? statusId = null, int? languageId = null, string orderId = null, int? serviceId = null,
            string contractCode = null, string uniqueContextCode = null, DateTime? startDate = null, DateTime? endDate = null,
            string sortBy = null, string sortMode = null)
        {
            List<string> allowedServiceTypeCodes = null;
            if (checkScope)
            {
                allowedServiceTypeCodes = GetScopedServiceTypesBase(userName).Select(s => s.ServiceTypeCode).ToList();
                if (!allowedServiceTypeCodes.Any())
                {
                    return new PaginatedResult<RM.DeliveryData>
                    {
                        PageNum = pageNum,
                        TotalItems = 0,
                        Items = new List<RM.DeliveryData>()
                    };
                }
            }

            var result = MongoDAL.GetDeliveryData(
                pageNum: pageNum,
                pageSize: pageSize,
                serviceTypeCodes: allowedServiceTypeCodes,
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

            return result.Parse(result.Items.Select(d => d.Parse()).ToList());
        }

        public PaginatedResult<RM.DeliveryData> GetDeliveryData(int pageNum, int pageSize, string recipient = null,
            string serviceTypeCode = null, string notificationTypeCode = null, int? customerId = null, int? companyId = null,
            int? channelId = null, int? statusId = null, int? languageId = null, string orderId = null, int? serviceId = null,
            string contractCode = null, string uniqueContextCode = null, DateTime? startDate = null, DateTime? endDate = null,
            string sortBy = null, string sortMode = null)
        {
            return GetDeliveryData(
                pageNum: pageNum,
                pageSize: pageSize,
                checkScope: false,
                userName: null,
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
        }

        public PaginatedResult<RM.DeliveryData> GetScopedDeliveryData(int pageNum, int pageSize, string userName, string recipient = null,
            string serviceTypeCode = null, string notificationTypeCode = null, int? customerId = null, int? companyId = null,
            int? channelId = null, int? statusId = null, int? languageId = null, string orderId = null, int? serviceId = null,
            string contractCode = null, string uniqueContextCode = null, DateTime? startDate = null, DateTime? endDate = null,
            string sortBy = null, string sortMode = null)
        {
            return GetDeliveryData(
                pageNum: pageNum,
                pageSize: pageSize,
                checkScope: true,
                userName: userName,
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
                sortBy: sortBy,
                sortMode: sortMode);
        }

        public bool ExistsNotificationEventInMongoDB(long notificationEventID)
        {
            return mongoDAL.ExistsNotificationEvent(notificationEventID);
        }

        private RM.DeliveryDataDetails GetDeliveryDataDetails(long deliveryDataId, bool checkScope, string userName)
        {
            List<string> allowedServiceTypeCodes = null;
            if (checkScope)
            {
                allowedServiceTypeCodes = GetScopedServiceTypesBase(userName).Select(s => s.ServiceTypeCode).ToList();
                if (!allowedServiceTypeCodes.Any())
                    return null;
            }

            return mongoDAL.GetDeliveryDataDetails(deliveryDataId, allowedServiceTypeCodes).Parse();
        }

        public RM.DeliveryDataDetails GetDeliveryDataDetails(long deliveryDataId)
        {
            return GetDeliveryDataDetails(deliveryDataId, false, null);
        }

        public RM.DeliveryDataDetails GetScopedDeliveryDataDetails(long deliveryDataId, string userName)
        {
            return GetDeliveryDataDetails(deliveryDataId, true, userName);
        }

        public List<RM.DeliveryDataSummary> GetDeliveryDataSummary(DateTime startDate)
        {
            return mongoDAL.GetDeliveryDataSummary(startDate).Select(s => s.Parse()).ToList();
        }

        public RM.DataSyncOperation GetDataSyncOperation()
        {
            return mongoDAL.GetDataSyncOperation().Parse();
        }

        #endregion
    }
}
