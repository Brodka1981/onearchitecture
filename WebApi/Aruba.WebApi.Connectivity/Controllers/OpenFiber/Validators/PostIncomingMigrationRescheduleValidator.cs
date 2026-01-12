using Aruba.Business.DTO;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.WebApi.Connectivity.Controllers.OpenFiber.Helpers;
using Aruba.Workflow.WebApi.Common.Controllers.Base;

namespace Aruba.WebApi.Connectivity.Controllers.OpenFiber
{
    public class PostIncomingMigrationRescheduleValidator : ApiControllerValidatorBase<OFIncomingMigrationRescheduleNotice>
    {
        private readonly NoticeValidationHelper helper = new NoticeValidationHelper(new OpenFiberNoticeValidationResultFormatter());

        public PostIncomingMigrationRescheduleValidator(ApiControllerBase controller) : base(controller) { }

        public override void Validate(OFIncomingMigrationRescheduleNotice notice)
        {
            if (notice == null) throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_OPENFIBERNOTICE_PAYLOADMISSING);

            helper.ValidateString("CODICE_OPERATORE_REC", nameof(notice.OperatorCodeRecipient), notice.OperatorCodeRecipient, true, 3);

            helper.ValidateString("CODICE_ORDINE_REC", nameof(notice.OrderCodeRecipient), notice.OrderCodeRecipient, true, 18);

            helper.ValidateString("CODICE_OPERATORE_WHS", nameof(notice.OperatorCodeWholesale), notice.OperatorCodeWholesale, true, 3);

            helper.ValidateString("CODICE_ORDINE_WHS", nameof(notice.OrderCodeWholesale), notice.OrderCodeWholesale, true, 18);

            helper.ValidateString("ID_NOTIFICA", nameof(notice.NotificationId), notice.NotificationId, true, 100);

            helper.ValidateDate("DATA_NOTIFICA", nameof(notice.NotificationDate), notice.NotificationDate, true);

            helper.ValidateDate("DATA_PREVISTA_ATTIVAZIONE", nameof(notice.NewActivationAppointmentDay), notice.NewActivationAppointmentDay, true);

            helper.ValidateString("CODICE_MOTIVAZIONE", nameof(notice.RescheduleReasonCode), notice.RescheduleReasonCode, true, 3);

            helper.ValidateString("MOTIVAZIONE", nameof(notice.RescheduleReasonMessage), notice.RescheduleReasonMessage, true, 255);

            //helper.ValidateString("NOTE", nameof(notice.Note), notice.Note, false, 255);
        }
    }
}