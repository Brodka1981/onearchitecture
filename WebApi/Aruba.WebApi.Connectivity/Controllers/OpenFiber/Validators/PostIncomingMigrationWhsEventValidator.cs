using Aruba.Business.DTO;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.WebApi.Connectivity.Controllers.OpenFiber.Helpers;
using Aruba.Workflow.WebApi.Common.Controllers.Base;

namespace Aruba.WebApi.Connectivity.Controllers.OpenFiber
{
    public class PostIncomingMigrationWhsEventValidator : ApiControllerValidatorBase<OFIncomingMigrationWhsEventNotice>
    {
        private readonly NoticeValidationHelper helper = new NoticeValidationHelper(new OpenFiberNoticeValidationResultFormatter());

        public PostIncomingMigrationWhsEventValidator(ApiControllerBase controller) : base(controller) { }

        public override void Validate(OFIncomingMigrationWhsEventNotice notice)
        {
            if (notice == null) throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_OPENFIBERNOTICE_PAYLOADMISSING);

            helper.ValidateString("CODICE_OPERATORE_REC", nameof(notice.OperatorCodeRecipient), notice.OperatorCodeRecipient, true, 3);

            helper.ValidateString("CODICE_ORDINE_REC", nameof(notice.OrderCodeRecipient), notice.OrderCodeRecipient, true, 18);

            helper.ValidateString("CODICE_OPERATORE_WHS", nameof(notice.OperatorCodeWholesale), notice.OperatorCodeWholesale, true, 3);

            helper.ValidateString("CODICE_ORDINE_WHS", nameof(notice.OrderCodeWholesale), notice.OrderCodeWholesale, true, 18);

            helper.ValidateString("ID_NOTIFICA", nameof(notice.NotificationId), notice.NotificationId, true, 100);

            helper.ValidateDate("DATA_NOTIFICA", nameof(notice.NotificationDate), notice.NotificationDate, true);

            helper.ValidateDate("DATA_AVVIO_POLICY_CONTATTO", nameof(notice.FirstContactDate), notice.FirstContactDate, true);

            helper.ValidateOption("TIPOLOGIA_EVENTO", nameof(notice.EventType), notice.EventType, true, OFIncomingMigrationWhsEventNoticeEventType.ValidOptions);

            //helper.ValidateString("NOTE", nameof(notice.Note), notice.Note, false, 255);
        }
    }
}