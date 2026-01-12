using Aruba.Business.DTO;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.WebApi.Connectivity.Controllers.OpenFiber.Helpers;
using Aruba.Workflow.WebApi.Common.Controllers.Base;

namespace Aruba.WebApi.Connectivity.Controllers.OpenFiber
{
    public class PostOutgoingMigrationOlo2oloEventValidator : ApiControllerValidatorBase<OFOutgoingMigrationOlo2oloEventNotice>
    {
        private readonly NoticeValidationHelper helper = new NoticeValidationHelper(new Olo2oloNoticeValidationResultFormatter());

        public PostOutgoingMigrationOlo2oloEventValidator(ApiControllerBase controller) : base(controller) { }

        public override void Validate(OFOutgoingMigrationOlo2oloEventNotice notice)
        {
            if (notice == null) throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_OPENFIBERNOTICE_PAYLOADMISSING);

            helper.ValidateOption("tipo_comunicazione", nameof(notice.EventType), notice.EventType, true, OFOutgoingMigrationOlo2oloEventNoticeEventType.ValidOptions);

            helper.ValidateString("order_code", nameof(notice.Olo2oloOrderCode), notice.Olo2oloOrderCode, true, 18);

            helper.ValidateString("codice_operatore_recipient", nameof(notice.RecipientOperatorCode), notice.RecipientOperatorCode, false, 3);

            helper.ValidateString("denominazione_recipient", nameof(notice.RecipientName), notice.RecipientName, false, 255);

            helper.ValidateDate("data_invio_richiesta", nameof(notice.RequestDate), notice.RequestDate, false);

            helper.ValidateString("cor", nameof(notice.CorCode), notice.CorCode, true, 12);

            helper.ValidateString("cos", nameof(notice.CosCode), notice.CosCode, true, 3);

            helper.ValidateString("codice_sessione", nameof(notice.SessionCode), notice.SessionCode, false, 255);

            helper.ValidateOption("errore_formale", nameof(notice.FormalErrorStatus), notice.FormalErrorStatus, notice.EventType == OFOutgoingMigrationOlo2oloEventNoticeEventType.FormalVerification, OFOutgoingMigrationOlo2oloEventNoticeFormalErrorStatus.ValidOptions);

            helper.ValidateString("codice_errore_formale", nameof(notice.FormalErrorCode), notice.FormalErrorCode, false, 4);

            helper.ValidateString("descr_errore_formale", nameof(notice.FormalErrorMessage), notice.FormalErrorMessage, false, 255);

            helper.ValidateOption("errore_gestionale", nameof(notice.ManagementErrorStatus), notice.ManagementErrorStatus, false, OFOutgoingMigrationOlo2oloEventNoticeManagementErrorStatus.ValidOptions);

            helper.ValidateString("codice_errore_gestionale", nameof(notice.ManagementErrorCode), notice.ManagementErrorCode, false, 4);

            helper.ValidateString("desc_errore_gestionale", nameof(notice.ManagementErrorMessage), notice.ManagementErrorMessage, false, 255);

            helper.ValidateString("additional_error_details", nameof(notice.AdditionalErrors), notice.AdditionalErrors, false, 255);

            helper.ValidateDate("data_inizio_wait_time", nameof(notice.WaitingStartDate), notice.WaitingStartDate, false);

            helper.ValidateNumber("periodo_pre_validita_cs", nameof(notice.DaysToSessionCodeValidity), notice.DaysToSessionCodeValidity, false, 0, int.MaxValue);

            helper.ValidateDate("data_fine_wait_time", nameof(notice.WaitingEndDate), notice.WaitingEndDate, false);

            if (notice.DirectoryNumbers != null)
            {
                for (int i = 0; i < notice.DirectoryNumbers.Count; i++)
                {
                    helper.ValidateString($"directory_number{i + 1}", $"{nameof(notice.DirectoryNumbers)}[{i}]", notice.DirectoryNumbers[i], false, 20);
                }
            }
        }
    }
}