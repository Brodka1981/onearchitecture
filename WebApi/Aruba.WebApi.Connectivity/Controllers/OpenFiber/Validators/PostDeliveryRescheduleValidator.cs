using Aruba.Business.DTO;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.WebApi.Connectivity.Controllers.OpenFiber.Helpers;
using Aruba.Workflow.WebApi.Common.Controllers.Base;

namespace Aruba.WebApi.Connectivity.Controllers.OpenFiber
{
    public class PostDeliveryRescheduleValidator : ApiControllerValidatorBase<OFDeliveryRescheduleNotice>
    {
        private readonly NoticeValidationHelper helper = new NoticeValidationHelper(new OpenFiberNoticeValidationResultFormatter());

        public PostDeliveryRescheduleValidator(ApiControllerBase controller) : base(controller) { }

        public override void Validate(OFDeliveryRescheduleNotice notice)
        {
            if (notice == null) throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_OPENFIBERNOTICE_PAYLOADMISSING);

            helper.ValidateString("CODICE_OPERATORE", nameof(notice.OperatorCode), notice.OperatorCode, true, 3);

            helper.ValidateString("CODICE_ORDINE_OLO", nameof(notice.OrderCodeOLO), notice.OrderCodeOLO, true, 18);

            helper.ValidateString("CODICE_ORDINE_OF", nameof(notice.OrderCodeOF), notice.OrderCodeOF, true, 18);

            helper.ValidateDate("DATA_NOTIFICA", nameof(notice.NotificationDate), notice.NotificationDate, true);

            helper.ValidateString("ID_NOTIFICA", nameof(notice.NotificationId), notice.NotificationId, true, 100);

            //helper.ValidateString("NOME_CLIENTE", nameof(notice.CustomerName), notice.CustomerName, false, 20);

            //helper.ValidateString("COGNOME_CLIENTE", nameof(notice.CustomerSurname), notice.CustomerSurname, false, 70);

            //helper.ValidateString("RECAPITO_TELEFONICO_CLIENTE_1", nameof(notice.CustomerPhoneNumber), notice.CustomerPhoneNumber, false, 20);

            //helper.ValidateString("RECAPITO_TELEFONICO_CLIENTE_2", nameof(notice.CustomerSecondaryPhoneNumber), notice.CustomerSecondaryPhoneNumber, false, 20);

            helper.ValidateDate("DATA_PREVISTA_ATTIVAZIONE", nameof(notice.NewActivationAppointmentDay), notice.NewActivationAppointmentDay, true);

            helper.ValidateString("CODICE_MOTIVAZIONE", nameof(notice.RescheduleReasonCode), notice.RescheduleReasonCode, true, 3);

            helper.ValidateString("MOTIVAZIONE", nameof(notice.RescheduleReasonMessage), notice.RescheduleReasonMessage, true, 255);

            //helper.ValidateString("NOTE", nameof(notice.Note), notice.Note, false, 255);
        }
    }
}