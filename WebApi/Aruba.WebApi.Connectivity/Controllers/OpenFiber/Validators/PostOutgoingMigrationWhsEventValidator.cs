using Aruba.Business.DTO;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.WebApi.Connectivity.Controllers.OpenFiber.Helpers;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using System.Linq;

namespace Aruba.WebApi.Connectivity.Controllers.OpenFiber
{
    public class PostOutgoingMigrationWhsEventValidator : ApiControllerValidatorBase<OFOutgoingMigrationWhsEventNotice>
    {
        private readonly NoticeValidationHelper helper = new NoticeValidationHelper(new OpenFiberNoticeValidationResultFormatter());

        public PostOutgoingMigrationWhsEventValidator(ApiControllerBase controller) : base(controller) { }

        public override void Validate(OFOutgoingMigrationWhsEventNotice notice)
        {
            if (notice == null) throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_OPENFIBERNOTICE_PAYLOADMISSING);

            helper.ValidateString("CODICE_OPERATORE_REC", nameof(notice.OperatorCodeRecipient), notice.OperatorCodeRecipient, true, 3);

            helper.ValidateString("CODICE_OPERATORE_WHS", nameof(notice.OperatorCodeWholesale), notice.OperatorCodeWholesale, true, 3);

            helper.ValidateString("CODICE_ORDINE_WHS", nameof(notice.OrderCodeWholesale), notice.OrderCodeWholesale, true, 18);

            helper.ValidateString("ID_NOTIFICA", nameof(notice.NotificationId), notice.NotificationId, true, 100);

            helper.ValidateDate("DATA_NOTIFICA", nameof(notice.NotificationDate), notice.NotificationDate, true);

            helper.ValidateString("COR", nameof(notice.CorCode), notice.CorCode, true, 12);

            helper.ValidateOption("EVENTO", nameof(notice.EventType), notice.EventType, false, OFOutgoingMigrationWhsEventNoticeEventType.ValidOptions);

            bool isEventDateRequired = new[] {
                OFOutgoingMigrationWhsEventNoticeEventType.Completion,
                OFOutgoingMigrationWhsEventNoticeEventType.CompletionKO,
                OFOutgoingMigrationWhsEventNoticeEventType.DacNotification
            }.Any(status => status == notice.EventType);

            helper.ValidateDate("DATA", nameof(notice.EventDay), notice.EventDay, isEventDateRequired);

            helper.ValidateTime("ORA", nameof(notice.EventTime), notice.EventTime, isEventDateRequired);

            helper.ValidateString("NOTE", nameof(notice.Note), notice.Note, false, 255);
        }
    }
}