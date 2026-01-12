using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.Infrastructure.Model.ReadModel.Notification
{
    public enum DeliveryDataSyncStatuses
    {
        Ready = 0,
        TakeSnapshot,
        GetData,
        DeleteOldData,
        WriteData,
        DeleteSnapshot,
        Failed
    }

    public class DeliveryDataSyncOperationBase
    {
        public bool IsRunning { get; set; }
        public DateTime? StartOnUtc { get; set; }
        public DateTime? EndOnUtc { get; set; }
        public DateTime? UpdateOnUtc { get; set; }
        public int? Current { get; set; }
        public int? Total { get; set; }
        public int Status { get; set; }
        public Exception Error { get; set; }
    }

    public class DeliveryDataSyncOperation : DeliveryDataSyncOperationBase
    {
        public DeliveryDataSyncOperationBase LastExecution { get; set; }
    }
}
