using System;
using MongoDB.Bson.Serialization.Attributes;

namespace Aruba.Notification.MongoDB.DAL.Entities
{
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

    [BsonIgnoreExtraElements]
    public class DataSyncOperationV2 : DataSyncOperationBaseV2
    {
        public DataSyncOperationBaseV2 LastExecution { get; set; }
    }
}
