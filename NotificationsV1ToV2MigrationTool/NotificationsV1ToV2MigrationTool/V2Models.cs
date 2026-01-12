using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using NotificationsV1;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NotificationsV1ToV2MigrationTool
{
    public class MongoNotificationEventV2
    {
        [BsonId]
        public int NotificationEventID { get; set; }
        public int V1_NotificationEventID { get; set; }
        public string ServiceTypeCode { get; set; }
        public string NotificationTypeCode { get; set; }
        public int Priority { get; set; }
        public int MaxRetries { get; set; }
        public int? CompanyID { get; set; }
        public int? CustomerID { get; set; }
        public string OrderID { get; set; }
        public int? ServiceID { get; set; }
        public BsonValue CustomInfo { get; set; }
        public DateTime CreatedOnUtc { get; set; }
        public string CreatedBy { get; set; }
        public string ContractCode { get; set; }
        public string UniqueContextCode { get; set; }
        public MongoNotificationEventParameterV2[] Parameters { get; set; }

        public MongoNotificationEventV2()
        { }

        public MongoNotificationEventV2(NotificationEvent ne, int id, string notificationType, string serviceTypeCode)
        {
            NotificationEventID = id;
            V1_NotificationEventID = ne.NotificationEventID;
            CompanyID = ne.CompanyID;
            CreatedBy = ne.CreatedBy;
            CreatedOnUtc = ne.CreatedOnUtc.GetValueOrDefault();
            CustomerID = ne.CustomerID;
            CustomInfo = new BsonDocument(new Dictionary<string, object>()
            {
                ["ImportedFromV1"] = true,
                ["V1_NotificationEventID"] = ne.NotificationEventID,                
                ["V1_NotificationTypeID"] = ne.Notification.NotificationTypeID,
                ["V1_ServiceTypeID"] = ne.Notification.ServiceTypeID,
                ["V1_NotificationID"] = ne.NotificationID,
                ["V1_NotifiedOnUtc"] = ne.NotifiedOnUtc,
                ["V1_IsRead"] = ne.IsRead,
                ["V1_IsExpired"] = ne.IsExpired,
                ["V1_ReadOnUtc"] = ne.ReadOnUtc,
                ["V1_ModifiedOnUtc"] = ne.ModifiedOnUtc,
                ["V1_ModifiedBy"] = ne.ModifiedBy,
                ["V1_OrderCode"] = ne.OrderCode
            });
            MaxRetries = 0;
            NotificationTypeCode = notificationType;
            OrderID = ne.OrderID.HasValue ? ne.OrderID.Value.ToString() : null;
            Priority = 0;
            ServiceID = ne.ServiceID;
            ServiceTypeCode = serviceTypeCode;
            ContractCode = ne.ContractCode;
            UniqueContextCode = ne.UniqueContextCode;

            Parameters = ne.NotificationEventParameters.Select(p =>
            new MongoNotificationEventParameterV2
            {
                CreatedBy = p.CreatedBy,
                CreatedOnUtc = p.CreatedOnUtc.GetValueOrDefault(),
                NotificationEventID = p.NotificationID,
                ParameterName = p.ParameterName,
                ParameterTypeID = 1, //String 
                ParameterValue = p.ParameterValue,
                ToObfuscate = false
            }).ToArray();
        }
    }

    public class MongoNotificationEventParameterV2
    {
        public int NotificationEventID { get; set; }
        public string ParameterName { get; set; }
        public string ParameterValue { get; set; }
        public int ParameterTypeID { get; set; }
        public bool ToObfuscate { get; set; }
        public DateTime CreatedOnUtc { get; set; }
        public string CreatedBy { get; set; }
    }

    public class MongoDeliveryDataV2
    {
        [BsonId]
        public int DeliveryDataID { get; set; }
        public Guid V1_DeliveryDataID { get; set; }
        public int NotificationEventID { get; set; }
        public int StatusID { get; set; }
        public int ChannelID { get; set; }
        public int FormatID { get; set; }
        public int LanguageID { get; set; }
        public string Sender { get; set; }
        public string Recipient { get; set; }
        public MongoSentAttachmentV2[] Attachments { get; set; }
        public int Retries { get; set; }
        public int ParentMessageID { get; set; }
        public DateTime CreatedOnUtc { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? ModifiedOnUtc { get; set; }
        public string ModifiedBy { get; set; }
        public string ServiceTypeCode { get; set; }
        public string NotificationTypeCode { get; set; }
        public int Priority { get; set; }
        public int MaxRetries { get; set; }
        public int? CompanyID { get; set; }
        public int? CustomerID { get; set; }
        public string OrderID { get; set; }
        public int? ServiceID { get; set; }
        public string ContractCode { get; set; }
        public string UniqueContextCode { get; set; }
        public string TemplatedTitle { get; set; }
        public string TemplatedContent { get; set; }
        public int CertificationTypeID { get; set; }
        public BsonValue CustomInfo { get; set; }

        public MongoDeliveryDataV2()
        { }

        const int V1_DefaultLangId = 10;
        const int V2_DefaultLangId = 1;

        public MongoDeliveryDataV2(MongoDeliveryDataV1 deliveryData, int v2DeliveryDataId,
            MongoNotificationEventV2 notificationEvent)
        {
            var customInfo = notificationEvent.CustomInfo.DeepClone().AsBsonDocument;
            customInfo.Add("V1_IsCopy", BsonValue.Create(deliveryData.IsCopy));

            var convertedLangId =
                deliveryData.LanguageID == V1_DefaultLangId ? V2_DefaultLangId : deliveryData.LanguageID + 1;

            DeliveryDataID = v2DeliveryDataId;
            V1_DeliveryDataID = deliveryData.ID;
            Attachments = null;
            ChannelID = deliveryData.ChannelID;
            CompanyID = notificationEvent.CompanyID;
            CreatedOnUtc = deliveryData.CreatedOnUtc.GetValueOrDefault();
            CustomerID = notificationEvent.CustomerID;
            TemplatedTitle = deliveryData.Title;
            FormatID = 1; //PlainText
            LanguageID = convertedLangId;
            MaxRetries = 0;
            ModifiedOnUtc = deliveryData.ModifiedOnUtc;
            NotificationEventID = notificationEvent.NotificationEventID;
            NotificationTypeCode = notificationEvent.NotificationTypeCode;
            OrderID = notificationEvent.OrderID;
            ParentMessageID = 0;
            Priority = 1;
            Recipient = string.Join(",", deliveryData.Recipient);
            Retries = 0;
            Sender = string.Join(",", deliveryData.Sender);
            ServiceID = notificationEvent.ServiceID;
            ServiceTypeCode = notificationEvent.ServiceTypeCode;
            StatusID = deliveryData.StatusID;
            TemplatedContent = deliveryData.Content;
            CustomInfo = customInfo;
            CreatedBy = notificationEvent.CreatedBy;
            ModifiedBy = notificationEvent.CreatedBy;
            ContractCode = notificationEvent.ContractCode;
            UniqueContextCode = notificationEvent.UniqueContextCode;
            CertificationTypeID = 0;
        }
    }

    public class MongoSentAttachmentV2
    {
        public int SentAttachmentType { get; set; }
        public string FilePath { get; set; }
    }

    public enum DataSyncStatusesV2
    {
        Ready = 0,
        TakeSnapshot,
        PreparingForSync,
        FetchingNotificationEventFromSQLServer,
        InsertingNotificationEventInMongoDB,
        FetchingDeliveryDataFromSQLServer,
        UpdatingDeliveryDataInMongoDB,
        DeleteSnapshot
    }

    [BsonIgnoreExtraElements]
    public class DataSyncOperationBaseV2
    {
        [BsonId]
        public int ID { get; set; }
        public bool IsRunning { get; set; }
        public bool IsFailed { get; set; }
        public DateTime? StartOnUtc { get; set; }
        public DateTime? EndOnUtc { get; set; }
        public DateTime? UpdateOnUtc { get; set; }
        public int? CurrentNotificationEvent { get; set; }
        public int? CurrentDeliveryData { get; set; }
        public int? TotalNotificationEvents { get; set; }
        public int? TotalDeliveryData { get; set; }
        public DataSyncStatusesV2 Status { get; set; }
        public string Error { get; set; }
    }
}
