using System.Collections.ObjectModel;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.Notifications.Model.DTO;
using RM = Aruba.Business.Notifications.Model.ReadModel;
using Aruba.Workflow.Notifications.Sync.Operations;

namespace Aruba.Workflow.Notifications.Sync
{
    public class WFDeliveryDataSync : WorkflowBase<DTO.TakeNotificationEventsSnapshotParameters, 
        RM.CopyDataToMongoDBResult,
        NullWorkflowOperationValidator<DTO.TakeNotificationEventsSnapshotParameters>>
    {
        public override bool CanRetry { get { return false; } }

        public override bool CanReverse { get { return false; } }

        public WFDeliveryDataSync(MessageBrokerRequest message) : base(message)
        {
        }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            steps.Add(new OPTakeDeliveryDataSnapshot(Parameter));
            steps.Add(new OPCopyDeliveryDataToMongoDB(new DTO.CopyDeliveryDataToMongoDBParameters()));
            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
            switch (CurrentStepNumber)
            {
                case 2:
                    var takeDeliveryDataSnapshotOp = (OPTakeDeliveryDataSnapshot)previousOperation;
                    var copyDeliveryDataToMongoDBOp = (OPCopyDeliveryDataToMongoDB)operation;
                    copyDeliveryDataToMongoDBOp.Parameter.TotalDeliveryDataInSnapshot = takeDeliveryDataSnapshotOp.Result.TotalDeliveryDataInSnapshot;
                    copyDeliveryDataToMongoDBOp.Parameter.TotalNotificationEventsInSnapshot = takeDeliveryDataSnapshotOp.Result.TotalNotificationEventsInSnapshot;
                    copyDeliveryDataToMongoDBOp.Parameter.NumberOfNotificationEventsToTakePerCycle = Parameter.NumberOfNotificationEventsToTakePerCycle.GetValueOrDefault(100);
                    break;
            }
        }
    }
}
