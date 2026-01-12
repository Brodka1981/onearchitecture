using System.Collections.Generic;
using RM = Aruba.Business.Notifications.Model.ReadModel;
using MongoEN = Aruba.Notification.MongoDB.DAL.Entities;
using System.Linq;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using Newtonsoft.Json.Linq;
using Aruba.Business.Notifications.Model.DeliveryProvider;
using Aruba.Business.Notifications.Model.Enums;

namespace Aruba.Interfaces.Notifications.Model.Extensions
{
    public static class MongoDBExtensions
    {        
        public static RM.DataSyncOperationBase Parse(this MongoEN.DataSyncOperationBaseV2 value)
        {
            if (value == null)
                return null;

            return new RM.DataSyncOperationBase
            {
                IsRunning = value.IsRunning,
                IsFailed = value.IsFailed,
                StartOnUtc = value.StartOnUtc,
                EndOnUtc = value.EndOnUtc,
                UpdateOnUtc = value.UpdateOnUtc,                
                Status = (int)value.Status,
                Error = value.Error,
                CurrentDeliveryData = value.CurrentDeliveryData,
                CurrentNotificationEvent = value.CurrentNotificationEvent,
                TotalDeliveryData = value.TotalDeliveryData,
                TotalNotificationEvents = value.TotalNotificationEvents
            };
        }

        public static RM.DataSyncOperation Parse(this MongoEN.DataSyncOperationV2 value)
        {
            if (value == null)
                return null;

            return new RM.DataSyncOperation
            {
                IsRunning = value.IsRunning,
                IsFailed = value.IsFailed,
                StartOnUtc = value.StartOnUtc,
                EndOnUtc = value.EndOnUtc,
                UpdateOnUtc = value.UpdateOnUtc,
                CurrentDeliveryData = value.CurrentDeliveryData,
                CurrentNotificationEvent = value.CurrentNotificationEvent,
                TotalDeliveryData = value.TotalDeliveryData,
                TotalNotificationEvents = value.TotalNotificationEvents,
                Status = (int)value.Status,
                Error = value.Error,
                LastExecution = value.LastExecution.Parse()
            };
        }

        public static RM.DeliveryDataSummary Parse(this MongoEN.DeliveryDataSummary value)
        {
            if (value == null)
                return null;

            return new RM.DeliveryDataSummary
            {
                StatusID = value.StatusID,
                Total = value.Total
            };
        }

        public static RM.SentAttachment Parse(this MongoEN.SentAttachmentV2 value)
        {
            if (value == null)
                return null;

            return new RM.SentAttachment
            {
                SentAttachmentType = value.SentAttachmentType,
                FilePath = value.FilePath
            };
        }

        public static RM.SentAttachment[] Parse(this MongoEN.SentAttachmentV2[] values)
        {
            if (values == null)
                return null;

            return values.Select(a => a.Parse()).ToArray();
        }

        public static RM.DeliveryData Parse(this MongoEN.DeliveryDataV2Base value)
        {
            if (value == null)
                return null;

            return new RM.DeliveryData
            {
                Attachments = value.Attachments.Parse(),
                ChannelID = value.ChannelID,
                CreatedOnUtc = value.CreatedOnUtc,
                DeliveryDataID = value.DeliveryDataID,
                FormatID = value.FormatID,
                LanguageID = value.LanguageID,
                ModifiedOnUtc = value.ModifiedOnUtc,
                NotificationEventID = value.NotificationEventID,
                ParentMessageID = value.ParentMessageID,
                Recipient = value.Recipient,
                Retries = value.Retries,
                Sender = value.Sender,
                StatusID = value.StatusID,
                CompanyID = value.CompanyID,
                CreatedBy = value.CreatedBy,
                CustomerID = value.CustomerID,
                MaxRetries = value.MaxRetries,
                ModifiedBy = value.ModifiedBy,
                NotificationTypeCode = value.NotificationTypeCode,
                OrderID = value.OrderID,
                Priority = value.Priority,
                QueueID = value.QueueID,
                ServiceID = value.ServiceID,
                ServiceTypeCode = value.ServiceTypeCode,
                TemplatedTitle = value.TemplatedTitle,
                ContractCode = value.ContractCode,
                UniqueContextCode = value.UniqueContextCode,
                CertificationTypeID = value.CertificationTypeID,
                LanguageIsoCode = value.LanguageIsoCode,
                ReplyTo = value.ReplyTo
            };
        }

        public static RM.DeliveryDataDetails Parse(this MongoEN.DeliveryDataV2 value)
        {
            if (value == null)
                return null;

            return new RM.DeliveryDataDetails()
            {
                Attachments = value.Attachments.Parse(),
                ChannelID = value.ChannelID,
                CreatedOnUtc = value.CreatedOnUtc,
                DeliveryDataID = value.DeliveryDataID,
                FormatID = value.FormatID,
                LanguageID = value.LanguageID,
                ModifiedOnUtc = value.ModifiedOnUtc,
                NotificationEventID = value.NotificationEventID,
                ParentMessageID = value.ParentMessageID,
                Recipient = value.Recipient,
                Retries = value.Retries,
                Sender = value.Sender,
                StatusID = value.StatusID,
                TemplatedContent = value.TemplatedContent,
                TemplatedTitle = value.TemplatedTitle,
                CustomerID = value.CustomerID,
                ServiceID = value.ServiceID,
                CompanyID = value.CompanyID,
                CreatedBy = value.CreatedBy,
                MaxRetries = value.MaxRetries,
                ModifiedBy = value.ModifiedBy,
                NotificationTypeCode = value.NotificationTypeCode,
                OrderID = value.OrderID,
                Priority = value.Priority,
                QueueID = value.QueueID,
                ServiceTypeCode = value.ServiceTypeCode,
                CustomInfo = value.CustomInfo.ToObject(),
                ContractCode = value.ContractCode,
                UniqueContextCode = value.UniqueContextCode,
                CertificationTypeID = value.CertificationTypeID,
                LanguageIsoCode = value.LanguageIsoCode,
                Error = value.Error,
                ReplyTo = value.ReplyTo
            };
        }

        public static RM.NotificationEvent Parse(this MongoEN.NotificationEvent mongoNE)
        {
            if (mongoNE == null)
                return null;

            return new RM.NotificationEvent
            {
                CompanyID = mongoNE.CompanyID,
                CreatedBy = mongoNE.CreatedBy,
                CreatedOnUtc = mongoNE.CreatedOnUtc,
                CustomerID = mongoNE.CustomerID,
                MaxRetries = mongoNE.MaxRetries,
                NotificationEventID = mongoNE.NotificationEventID,
                NotificationTypeCode = mongoNE.NotificationTypeCode,
                OrderID = mongoNE.OrderID,
                Priority = mongoNE.Priority,
                QueueID = mongoNE.QueueID,
                ServiceID = mongoNE.ServiceID,
                ServiceTypeCode = mongoNE.ServiceTypeCode,
                ContractCode = mongoNE.ContractCode,
                UniqueContextCode = mongoNE.UniqueContextCode,
                LanguageIsoCode = mongoNE.LanguageIsoCode
            };
        }

        public static Common.PaginatedResult<Tout> Parse<Tin, Tout>(this MongoEN.PagedResult<Tin> value, List<Tout> items)
            where Tin : class
            where Tout : class
        {
            if (value == null)
                return null;

            return new Common.PaginatedResult<Tout>
            {
                PageNum = value.PageNum,
                TotalItems = value.TotalItems,
                Items = items
            };
        }

        public static MongoEN.DataSyncStatusesV2 ToMongoEntity(this RM.DeliveryDataSyncStatuses value)
        {
            return (MongoEN.DataSyncStatusesV2)((int)value);
        }

        public static MongoEN.NotificationEvent ToMongoEntity(this RM.NotificationEventWithParameters notificationEvent)
        {
            if (notificationEvent == null)
                return null;

            var parameters = notificationEvent.Parameters
                                .Select(p => new MongoEN.NotificationEventParameter
                                {
                                    CreatedBy = p.CreatedBy,
                                    CreatedOnUtc = p.CreatedOnUtc,
                                    NotificationEventID = p.NotificationEventID,
                                    ParameterName = p.ParameterName,
                                    ParameterValue = p.ToObfuscate ? "***" : p.ParameterValue,
                                    ParameterTypeID = p.ParameterTypeID,
                                    ToObfuscate = p.ToObfuscate
                                }).ToArray();

            return new MongoEN.NotificationEvent
            {
                CompanyID = notificationEvent.CompanyID,
                CreatedBy = notificationEvent.CreatedBy,
                CreatedOnUtc = notificationEvent.CreatedOnUtc,
                CustomerID = notificationEvent.CustomerID,
                MaxRetries = notificationEvent.MaxRetries,
                NotificationEventID = notificationEvent.NotificationEventID,
                NotificationTypeCode = notificationEvent.NotificationTypeCode,
                OrderID = notificationEvent.OrderID,
                Parameters = parameters,
                Priority = notificationEvent.Priority,
                QueueID = notificationEvent.QueueID,
                ServiceID = notificationEvent.ServiceID,
                ServiceTypeCode = notificationEvent.ServiceTypeCode,
                CustomInfo = notificationEvent.CustomInfo.ToBsonValue(),
                ContractCode = notificationEvent.ContractCode,
                UniqueContextCode = notificationEvent.UniqueContextCode,
                LanguageIsoCode = notificationEvent.LanguageIsoCode
            };
        }

        public static MongoEN.SentAttachmentV2 ToMongoEntity(this RM.SentAttachment value)
        {
            if (value == null)
                return null;

            return new MongoEN.SentAttachmentV2
            {
                SentAttachmentType = value.SentAttachmentType,
                FilePath = value.FilePath
            };
        }

        public static MongoEN.SentAttachmentV2[] ToMongoEntity(this RM.SentAttachment[] values)
        {
            if (values == null)
                return null;

            return values.Select(a => a.ToMongoEntity()).ToArray();
        }

        public static MongoEN.DeliveryDataV2 ToMongoEntity(this RM.DeliveryDataDetails deliveryData, RM.NotificationEventWithParameters notificationEvent)
        {
            if (deliveryData == null || notificationEvent == null)
                return null;

            return new MongoEN.DeliveryDataV2
            {
                Attachments = deliveryData.Attachments.ToMongoEntity(),
                ChannelID = deliveryData.ChannelID,
                CompanyID = notificationEvent.CompanyID,
                CreatedOnUtc = deliveryData.CreatedOnUtc,
                CustomerID = notificationEvent.CustomerID,
                TemplatedTitle = deliveryData.TemplatedTitle,
                DeliveryDataID = deliveryData.DeliveryDataID,
                FormatID = deliveryData.FormatID,
                LanguageID = deliveryData.LanguageID,
                MaxRetries = notificationEvent.MaxRetries,
                ModifiedOnUtc = deliveryData.ModifiedOnUtc,
                NotificationEventID = deliveryData.NotificationEventID,
                NotificationTypeCode = notificationEvent.NotificationTypeCode,
                OrderID = notificationEvent.OrderID,
                ParentMessageID = deliveryData.ParentMessageID,
                Priority = notificationEvent.Priority,
                QueueID = notificationEvent.QueueID,
                Recipient = deliveryData.Recipient,
                Retries = deliveryData.Retries,
                Sender = deliveryData.Sender,
                ServiceID = notificationEvent.ServiceID,
                ServiceTypeCode = notificationEvent.ServiceTypeCode,
                StatusID = deliveryData.StatusID,
                TemplatedContent = deliveryData.TemplatedContent,
                CustomInfo = notificationEvent.CustomInfo.ToBsonValue(),
                CreatedBy = deliveryData.CreatedBy,
                ModifiedBy = deliveryData.ModifiedBy,
                ContractCode = notificationEvent.ContractCode,
                UniqueContextCode = notificationEvent.UniqueContextCode,
                CertificationTypeID = deliveryData.CertificationTypeID,
                LanguageIsoCode = notificationEvent.LanguageIsoCode,
                Error = deliveryData.Error,
                ReplyTo = deliveryData.ReplyTo
            };
        }

        public static BsonValue ToBsonValue(this string str)
        {
            if (string.IsNullOrWhiteSpace(str))
                return BsonNull.Value;

            var jsonObj = Newtonsoft.Json.JsonConvert.DeserializeObject(str);

            using (var ms = new System.IO.MemoryStream())
            {
                using (var writer = new Newtonsoft.Json.Bson.BsonWriter(ms))
                {
                    var serializer = new Newtonsoft.Json.JsonSerializer();
                    serializer.Serialize(writer, jsonObj);
                }

                return BsonSerializer.Deserialize<BsonDocument>(ms.ToArray());
            }
        }

        public static object ToObject(this BsonValue val)
        {
            if (val == null || val is BsonNull)
                return null;


            var json = val.ToString();
            using (var reader = new MongoDB.Bson.IO.JsonReader(json))
            {
                var result = BsonSerializer.Deserialize(reader, typeof(object));
                return result;
            }
        }
    }
}
