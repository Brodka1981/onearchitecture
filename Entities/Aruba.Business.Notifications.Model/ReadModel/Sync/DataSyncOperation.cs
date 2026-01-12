using System;

namespace Aruba.Business.Notifications.Model.ReadModel
{
    public enum DeliveryDataSyncStatuses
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

    public class DataSyncOperationBase
    {
        public bool IsRunning { get; set; }
        public bool IsFailed { get; set; }
        public DateTime? StartOnUtc { get; set; }
        public DateTime? EndOnUtc { get; set; }
        public DateTime? UpdateOnUtc { get; set; }
        public int? CurrentNotificationEvent { get; set; }
        public int? CurrentDeliveryData { get; set; }
        public int? TotalNotificationEvents { get; set; }
        public int? TotalDeliveryData { get; set; }
        public int Status { get; set; }
        public string Error { get; set; }
    }

    public class DataSyncOperation : DataSyncOperationBase
    {
        public DataSyncOperationBase LastExecution { get; set; }
    }
}
