using Aruba.Business.DTO;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.WebApi.Connectivity.Controllers.OpenFiber.Helpers;
using Aruba.Workflow.WebApi.Common.Controllers.Base;

namespace Aruba.WebApi.Connectivity.Controllers.OpenFiber
{
    public class PostOutgoingMigrationCheckSessionValidator : ApiControllerValidatorBase<OFOutgoingMigrationCheckSessionNotice>
    {
        private readonly NoticeValidationHelper helper = new NoticeValidationHelper(new OpenFiberNoticeValidationResultFormatter());

        public PostOutgoingMigrationCheckSessionValidator(ApiControllerBase controller) : base(controller) { }

        public override void Validate(OFOutgoingMigrationCheckSessionNotice notice)
        {
            if (notice == null) throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_OPENFIBERNOTICE_PAYLOADMISSING);

            helper.ValidateString("CODICE_OPERATORE_REC", nameof(notice.OperatorCodeRecipient), notice.OperatorCodeRecipient, true, 3);

            helper.ValidateString("CODICE_OPERATORE_WHS", nameof(notice.OperatorCodeWholesale), notice.OperatorCodeWholesale, true, 3);

            helper.ValidateString("CODICE_ORDINE_WHS", nameof(notice.OrderCodeWholesale), notice.OrderCodeWholesale, true, 18);

            helper.ValidateString("ID_NOTIFICA", nameof(notice.NotificationId), notice.NotificationId, true, 100);

            helper.ValidateDate("DATA_NOTIFICA", nameof(notice.NotificationDate), notice.NotificationDate, true);

            helper.ValidateString("CODICE_SESSIONE", nameof(notice.SessionCode), notice.SessionCode, true, 50);

            helper.ValidateString("COR", nameof(notice.CorCode), notice.CorCode, true, 12);

            helper.ValidateString("NOTE", nameof(notice.Note), notice.Note, false, 255);

            helper.ValidateCollection("DN", nameof(notice.DirectoryNumbers), notice.DirectoryNumbers, 0, 10);

            if (notice.DirectoryNumbers != null)
            {
                for (int i = 0; i < notice.DirectoryNumbers.Count; i++)
                {
                    helper.ValidateString($"DN[{i}]", $"{nameof(notice.DirectoryNumbers)}[{i}]", notice.DirectoryNumbers[i], false, 20);
                }
            }
        }
    }
}