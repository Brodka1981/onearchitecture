using Aruba.Business.Infrastructure.Model.ReadModel.Notification;
using Aruba.Infrastructure.DAL;
using Aruba.Interfaces.Common;
using Aruba.Interfaces.Infrastructure.Model.Extensions;
using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Objects;
using System.Linq;

namespace Aruba.Interfaces.Infrastructure.Model
{
    public class NOTIFICATION_ReadModelInterface : InfrastructureModelInterfaceBase
    {
        private ArubaNotificationReadDAL dalNotification;
        protected Notification.MongoDB.DAL.ArubaNotificationDAL MongoDAL { get; private set; }

        public NOTIFICATION_ReadModelInterface(UserContext userContext)
            : base(userContext)
        {
            this.MongoDAL = new Notification.MongoDB.DAL.ArubaNotificationDAL();
            this.dalNotification = new ArubaNotificationReadDAL();
        }

        protected void SetDal(ArubaNotificationReadDAL dal)
        {
            dalNotification = dal;
        }

        public PaginatedResult<Template> GetTemplates(int pageNum, int pageSize, string contains = null, int? companyId = null, int? productId = null,
            int? languageId = null, int? channelId = null, string sortBy = null, string sortMode = null)
        {
            return RemapInfrastructureSqlException(() =>
            {
                var totRec = new ObjectParameter("TotRec", typeof(int));

                var items = dalNotification.Context.USP_Infrastructure_GetTemplates(contains, companyId, productId, languageId, channelId, sortBy, sortMode, pageNum, pageSize, totRec)
                                .Select(q => new Template
                                {
                                    NotificationID = q.NotificationID,
                                    Description = q.Description,
                                    CompanyID = q.CompanyID,
                                    NotificationTypeID = q.NotificationTypeID,
                                    ProductFamilyID = q.ProductFamilyID,
                                    ProductID = q.ProductID,
                                    CreatedOnUtc = q.CreatedOnUtc,
                                    CreatedBy = q.CreatedBy,
                                    ModifiedOnUtc = q.ModifiedOnUtc,
                                    ModifiedBy = q.ModifiedBy,
                                    ServiceTypeID = q.ServiceTypeID,
                                    ServiceTypeName = q.ServiceTypeName,
                                    BrandID = q.BrandID,
                                    DefaultSender = q.DefaultSender,
                                    LanguageID = q.LanguageID,
                                    ChannelID = q.ChannelID
                                }).ToList();

                return new PaginatedResult<Template>()
                {
                    Items = items,
                    PageNum = pageNum,
                    TotalItems = (int)totRec.Value
                };
            });
        }

        public NotificationTemplate GetTemplateDetails(int notificationId, int languageId, int channelId)
        {
            return RemapInfrastructureSqlException(() =>
            {
                var notificationTemplate = dalNotification.Context.USP_Infrastructure_GetTemplateDetails(notificationId, languageId, channelId)
                    .Select(q => new NotificationTemplate
                    {
                        NotificationID = q.NotificationID,
                        LanguageID = q.LanguageID,
                        ChannelID = q.ChannelID,
                        TemplateContent = q.TemplateContent,
                        TemplateTitle = q.TemplateTitle,
                        MailFormat = q.MailFormat,
                        CreatedOnUtc = q.CreatedOnUtc,
                        CreatedBy = q.CreatedBy,
                        ModifiedOnUtc = q.ModifiedOnUtc,
                        ModifiedBy = q.ModifiedBy
                    })
                    .SingleOrDefault();

                notificationTemplate.Parameters = dalNotification.Context.USP_Infrastructure_GetTemplateParameters(notificationId)
                    .Select(q => new NotificationParameter
                    {
                        ParameterName = q.ParameterName,
                        IsMandatory = q.IsMandatory,
                        ParameterTypeID = q.ParameterTypeID,
                        ParameterTypeDescription = q.Description
                    }).ToList();

                return notificationTemplate;
            });
        }

        public LookupValues GetLookupValues()
        {
            return RemapInfrastructureSqlException(() =>
            {
                var languages = dalNotification.Context.USP_Infrastructure_GetLookupValues_Languages()
                    .Select(q => new Language
                    {
                        LanguageID = q.LanguageID,
                        IsoCode = q.IsoCode,
                        Name = q.Name
                    }).ToList();

                var notificationTypes = dalNotification.Context.USP_Infrastructure_GetLookupValues_NotificationTypes()
                    .Select(q => new NotificationType
                    {
                        NotificationTypeID = q.NotificationTypeID,
                        NotificationTypeDescription = q.NotificationTypeDescription
                    }).ToList();

                return new LookupValues
                {
                    Languages = languages,
                    NotificationTypes = notificationTypes
                };
            });
        }

        public List<DeliveryDataDetails> GetDeliveryDataSnapshot(int currentPage, int pageSize)
        {
            return RemapInfrastructureSqlException(() =>
            {
                return dalNotification.Context.USP_Infrastructure_GetDeliveryDataSnapshot(currentPage, pageSize)
                    .Select(d => new DeliveryDataDetails
                    {
                        ID = d.ID,
                        NotificationEventID = d.NotificationEventID,
                        StatusID = d.StatusID,
                        ChannelID = d.ChannelID,
                        LanguageID = d.LanguageID,
                        Recipient = GetSplittedAddresses(d.Recipient),
                        Sender = GetSplittedAddresses(d.Sender),
                        CreatedOnUtc = d.CreatedOnUtc,
                        ModifiedOnUtc = d.ModifiedOnUtc,
                        IsCopy = d.IsCopy,
                        Title = d.Title,
                        Content = d.Content,
                        OrderID = d.OrderID,
                        ServiceID = d.ServiceID,
                        ServiceTypeID = d.ServiceTypeID
                    })
                    .ToList();
            });
        }

        #region MongoDB Methods

        public PaginatedResult<DeliveryData> GetDeliveryData(int pageNum, int pageSize, string contains = null,
            int? channelId = null, int? statusId = null, int? languageId = null, int? orderId = null, int? serviceId = null, int? serviceTypeId = null,
            DateTime? startDate = null, DateTime? endDate = null,
            string sortBy = null, string sortMode = null)
        {
            var result = MongoDAL.GetDeliveryData(pageNum: pageNum,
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

            return result.Parse(result.Items.Select(d => d.Parse()).ToList());
        }

        public DeliveryDataDetails GetDeliveryDataDetails(Guid deliveryDataId)
        {
            return MongoDAL.GetDeliveryDataDetails(deliveryDataId).Parse();
        }

        public List<DeliveryDataSummary> GetDeliveryDataSummary(DateTime startDate)
        {
            return MongoDAL.GetDeliveryDataSummary(startDate).Select(s => s.Parse()).ToList();
        }

        public DeliveryDataSyncOperation GetDeliveryDataSyncOperation()
        {
            return MongoDAL.GetDeliveryDataSyncOperation().Parse();
        }
        #endregion

        #region Private Methods

        private string[] GetSplittedAddresses(string value)
        {
            if (string.IsNullOrEmpty(value))
                return new string[] { };
            return value.Split(new char[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries);
        }

        #endregion
    }
}
