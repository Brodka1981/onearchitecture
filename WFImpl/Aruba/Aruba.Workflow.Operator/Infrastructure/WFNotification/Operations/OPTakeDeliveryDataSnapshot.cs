using System;
using System.Configuration;
using Aruba.Business.Infrastructure.Model.DTO.Notification;
using Aruba.Business.Infrastructure.Model.ReadModel.Notification;
using Aruba.Interfaces.Infrastructure.Model;

namespace Aruba.Workflow.Operator.Infrastructure.WFNotification.Operations
{
    public class OPTakeDeliveryDataSnapshot : OperationBase<TakeDeliveryDataSnapshotParameters, TakeDeliveryDataSnapshotResult, NullWorkflowOperationValidator<TakeDeliveryDataSnapshotParameters>>
    {
        public OPTakeDeliveryDataSnapshot(TakeDeliveryDataSnapshotParameters parameter) : base(parameter)
        {
        }

        public override bool CanRetry { get { return false; } }

        public override bool CanReverse { get { return false; } }

        public override void Run()
        {
            var model = new NOTIFICATION_ModelInterface(UserContext);
            model.StartNewDeliveryDataSync(status: DeliveryDataSyncStatuses.TakeSnapshot);
            try
            {
                var snapshotRowsCount = model.TakeDeliveryDataSnapshot(Parameter.TimeOutForFailedDataInMinutes);
                Result = new TakeDeliveryDataSnapshotResult()
                {
                    TotalItemsInSnapshot = snapshotRowsCount
                };
            }
            catch (Exception ex)
            {
                model.EndDeliveryDataSync(ex);
                throw;
            }
        }

        public override void Reverse()
        {
            throw new NotImplementedException();
        }
    }
}
