using Aruba.Business.DTO;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.WebApi.Connectivity.Controllers.OpenFiber.Helpers;
using Aruba.Workflow.WebApi.Common.Controllers.Base;

namespace Aruba.WebApi.Connectivity.Controllers.OpenFiber
{
    public class PostIncomingMigrationOlo2oloEventValidator : ApiControllerValidatorBase<OFIncomingMigrationOlo2oloEventNotice>
    {
        private readonly NoticeValidationHelper helper = new NoticeValidationHelper(new Olo2oloNoticeValidationResultFormatter());

        public PostIncomingMigrationOlo2oloEventValidator(ApiControllerBase controller) : base(controller) { }

        public override void Validate(OFIncomingMigrationOlo2oloEventNotice notice)
        {
            if (notice == null) throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_OPENFIBERNOTICE_PAYLOADMISSING);

            helper.ValidateString("order_code", nameof(notice.Olo2oloOrderCode), notice.Olo2oloOrderCode, true, 18);

            helper.ValidateOption("tipo_comunicazione", nameof(notice.EventType), notice.EventType, true, OFIncomingMigrationOlo2oloEventNoticeEventType.ValidOptions);

            helper.ValidateString("codice_operatore_recipient", nameof(notice.RecipientOperatorCode), notice.RecipientOperatorCode, false, 3);

            helper.ValidateString("codice_ordine_recipient", nameof(notice.RecipientOrderCode), notice.RecipientOrderCode, false, 18);

            helper.ValidateString("codice_olo_donating", nameof(notice.DonatorOloCode), notice.DonatorOloCode, false, 3);

            helper.ValidateString("denominazione_donating", nameof(notice.DonatorName), notice.DonatorName, false, 255);

            helper.ValidateString("codice_olo_recipient", nameof(notice.RecipientOloCode), notice.RecipientOloCode, false, 3);

            helper.ValidateString("denominazione_recipient", nameof(notice.RecipientName), notice.RecipientName, false, 255);

            helper.ValidateString("cor", nameof(notice.CorCode), notice.CorCode, false, 12);

            helper.ValidateString("cos", nameof(notice.CosCode), notice.CosCode, false, 3);

            helper.ValidateOption("stato_richiesta", nameof(notice.RequestStatus), notice.RequestStatus, true, OFIncomingMigrationOlo2oloEventNoticeRequestStatus.ValidOptions);

            helper.ValidateString("codice_motivo_rifiuto", nameof(notice.StatusReasonCode), notice.StatusReasonCode, false, 2);

            helper.ValidateString("motivo_rifiuto", nameof(notice.StatusReasonMessage), notice.StatusReasonMessage, false, 255);

            helper.ValidateNumber("periodo_pre_validita_cs", nameof(notice.DaysToSessionCodeValidity), notice.DaysToSessionCodeValidity, false, 0, int.MaxValue);

            helper.ValidateString("codice_sessione", nameof(notice.SessionCode), notice.SessionCode, false, 255);

            helper.ValidateDate("data_invio_richiesta", nameof(notice.RequestDate), notice.RequestDate, false);

            helper.ValidateDate("data_elaborazione", nameof(notice.ProcessingDate), notice.ProcessingDate, false);

            helper.ValidateDate("data_inizio_wait_time", nameof(notice.WaitingStartDate), notice.WaitingStartDate, false);

            helper.ValidateDate("data_fine_wait_time", nameof(notice.WaitingEndDate), notice.WaitingEndDate, false);

            if (notice.DirectoryNumbers != null)
            {
                for (int i = 0; i < notice.DirectoryNumbers.Count; i++)
                {
                    helper.ValidateString($"directory_number_{i + 1}", $"{nameof(notice.DirectoryNumbers)}[{i}]", notice.DirectoryNumbers[i], false, 20);
                }
            }
        }
    }
}