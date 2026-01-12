using MongoDB.Bson.Serialization.Attributes;
using System;

namespace Aruba.Notification.MongoDB.DAL.Entities
{
    public enum DeliveryDataSyncStatuses
    {
        /// <summary>
        /// Ready to sync
        /// </summary>
        Ready = 0,

        /// <summary>
        /// Taking a snapshot of data to be deleted
        /// </summary>
        TakeSnapshot,

        /// <summary>
        /// Getting data to sync
        /// </summary>
        GetData,

        /// <summary>
        /// Deleting old data on dest db for replace
        /// </summary>
        DeleteOldData,

        /// <summary>
        /// Writing new data
        /// </summary>
        WriteData,

        /// <summary>
        /// Deleting sinched data from source db and from snapshot
        /// </summary>
        DeleteSnapshot,

        /// <summary>
        /// Operation failed
        /// </summary>
        Failed
    }

    public class DeliveryDataSyncOperationBase
    {
        [BsonId]
        public int ID { get; set; }
        public bool IsRunning { get; set; }
        public DateTime? StartOnUtc { get; set; }
        public DateTime? EndOnUtc { get; set; }
        public DateTime? UpdateOnUtc { get; set; }
        public int? Current { get; set; }
        public int? Total { get; set; }
        public DeliveryDataSyncStatuses Status { get; set; }
        public Exception Error { get; set; }
    }

    public class DeliveryDataSyncOperation : DeliveryDataSyncOperationBase
    {
        public DeliveryDataSyncOperationBase LastExecution { get; set; }
    }
}
