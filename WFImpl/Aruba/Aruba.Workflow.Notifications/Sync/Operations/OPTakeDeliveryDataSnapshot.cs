using System;
using Aruba.Interfaces.Notifications.Model;
using DTO = Aruba.Business.Notifications.Model.DTO;
using RM = Aruba.Business.Notifications.Model.ReadModel;

namespace Aruba.Workflow.Notifications.Sync.Operations
{
    public class OPTakeDeliveryDataSnapshot : OperationBase<
        DTO.TakeNotificationEventsSnapshotParameters, RM.TakeNotificationEventsSnapshotResult,
        NullWorkflowOperationValidator<DTO.TakeNotificationEventsSnapshotParameters>>
    {
        public OPTakeDeliveryDataSnapshot(DTO.TakeNotificationEventsSnapshotParameters parameter) : base(parameter)
        {
        }

        public override bool CanRetry { get { return false; } }

        public override bool CanReverse { get { return false; } }

        public override void Run()
        {
            var model = new NOTIFICATIONV2_ModelInterface(UserContext);
            model.StartNewDataSync(status: RM.DeliveryDataSyncStatuses.TakeSnapshot);
            try
            {
                var snapshotResult = model.TakeNotificationEventsSnapshot();
                Result = new RM.TakeNotificationEventsSnapshotResult()
                {
                    TotalDeliveryDataInSnapshot = snapshotResult.TotalDeliveryDataInSnapshot,
                    TotalNotificationEventsInSnapshot = snapshotResult.TotalNotificationEventsInSnapshot
                };
            }
            catch (Exception ex)
            {
                model.EndDataSync(ex);
                throw;
            }
        }

        public override void Reverse()
        {
            throw new NotImplementedException();
        }
    }
}
