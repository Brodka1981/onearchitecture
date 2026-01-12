using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class WFProcessOFOutgoingMigrationWhsEventNotice : WorkflowBase<DTO.OFOutgoingMigrationWhsEventNotice, ReadModel.OFNoticeProcessingResult, NullWorkflowOperationValidator<DTO.OFOutgoingMigrationWhsEventNotice>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        public WFProcessOFOutgoingMigrationWhsEventNotice(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            steps.Add(new OPProcessOFOutgoingMigrationWhsGenericNotice(new DTO.OFOutgoingMigrationWhsGenericNotice { FullNotice = Parameter }));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
            var processingStep = operation as OPProcessOFOutgoingMigrationWhsGenericNotice;

            if (processingStep != null)
            {
                MapNotice(Parameter, processingStep.Parameter);
            }
        }

        private void MapNotice(DTO.OFOutgoingMigrationWhsEventNotice from, DTO.OFOutgoingMigrationWhsGenericNotice to)
        {
            to.OperatorCodeRecipient = from.OperatorCodeRecipient;
            to.OperatorCodeWholesale = from.OperatorCodeWholesale;
            to.OrderCodeWholesale = from.OrderCodeWholesale;
            to.NotificationId = from.NotificationId;
            to.NotificationDate = from.NotificationDate;
            to.EventType = MapEventType(from.EventType);
            to.CorCode = from.CorCode;
            to.Note = from.Note;
            to.EventDay = from.EventDay;
            to.EventTime = from.EventTime;
        }

        private DTO.OFOutgoingMigrationWhsGenericNoticeEventType MapEventType(string eventType)
        {
            switch (eventType)
            {
                case DTO.OFOutgoingMigrationWhsEventNoticeEventType.Completion:
                    return DTO.OFOutgoingMigrationWhsGenericNoticeEventType.Completion;

                case DTO.OFOutgoingMigrationWhsEventNoticeEventType.CompletionKO:
                    return DTO.OFOutgoingMigrationWhsGenericNoticeEventType.CompletionKO;

                case DTO.OFOutgoingMigrationWhsEventNoticeEventType.DacNotification:
                    return DTO.OFOutgoingMigrationWhsGenericNoticeEventType.DacNotification;

                case DTO.OFOutgoingMigrationWhsEventNoticeEventType.Cancellation:
                    return DTO.OFOutgoingMigrationWhsGenericNoticeEventType.Cancellation;

                default:
                    return DTO.OFOutgoingMigrationWhsGenericNoticeEventType.Unknown;
            }
        }
    }
}