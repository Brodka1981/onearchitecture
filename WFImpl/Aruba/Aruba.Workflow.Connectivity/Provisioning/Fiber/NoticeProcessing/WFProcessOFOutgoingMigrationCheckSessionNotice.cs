using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class WFProcessOFOutgoingMigrationCheckSessionNotice : WorkflowBase<DTO.OFOutgoingMigrationCheckSessionNotice, ReadModel.OFNoticeProcessingResult, NullWorkflowOperationValidator<DTO.OFOutgoingMigrationCheckSessionNotice>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        public WFProcessOFOutgoingMigrationCheckSessionNotice(MessageBrokerRequest message) : base(message) { }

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

        private void MapNotice(DTO.OFOutgoingMigrationCheckSessionNotice from, DTO.OFOutgoingMigrationWhsGenericNotice to)
        {
            to.OperatorCodeRecipient = from.OperatorCodeRecipient;
            to.OperatorCodeWholesale = from.OperatorCodeWholesale;
            to.OrderCodeWholesale = from.OrderCodeWholesale;
            to.NotificationId = from.NotificationId;
            to.NotificationDate = from.NotificationDate;
            to.EventType = DTO.OFOutgoingMigrationWhsGenericNoticeEventType.SessionCheck;
            to.CorCode = from.CorCode;
            to.Note = from.Note;
            to.SessionCode = from.SessionCode;
            to.DirectoryNumbers = from.DirectoryNumbers;
        }
    }
}