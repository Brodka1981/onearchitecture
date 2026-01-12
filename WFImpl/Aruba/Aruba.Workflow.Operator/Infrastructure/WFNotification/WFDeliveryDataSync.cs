using System.Collections.ObjectModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Operator.Infrastructure.WFNotification.Operations;
using DTO = Aruba.Business.Infrastructure.Model.DTO;
using RM = Aruba.Business.Infrastructure.Model.ReadModel;

namespace Aruba.Workflow.Operator.Infrastructure.WFNotification
{
    public class WFDeliveryDataSync : WorkflowBase<DTO.Notification.TakeDeliveryDataSnapshotParameters, 
        RM.Notification.CopyDeliveryDataToMongoDBResult,
        NullWorkflowOperationValidator<DTO.Notification.TakeDeliveryDataSnapshotParameters>>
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
            steps.Add(new OPCopyDeliveryDataToMongoDB(new DTO.Notification.CopyDeliveryDataToMongoDBParameters()));
            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
            switch (CurrentStepNumber)
            {
                case 2:
                    var takeDeliveryDataSnapshotOp = (OPTakeDeliveryDataSnapshot)previousOperation;
                    var copyDeliveryDataToMongoDBOp = (OPCopyDeliveryDataToMongoDB)operation;
                    copyDeliveryDataToMongoDBOp.Parameter.TotalItemsInSnapshot = takeDeliveryDataSnapshotOp.Result.TotalItemsInSnapshot;
                    copyDeliveryDataToMongoDBOp.Parameter.ItemsPerPage = takeDeliveryDataSnapshotOp.Parameter.ItemsPerPage;
                    break;
            }
        }
    }
}
