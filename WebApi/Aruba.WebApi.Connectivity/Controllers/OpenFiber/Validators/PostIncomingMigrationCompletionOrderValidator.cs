using Aruba.Business.DTO;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.WebApi.Connectivity.Controllers.OpenFiber.Helpers;
using Aruba.Workflow.WebApi.Common.Controllers.Base;

namespace Aruba.WebApi.Connectivity.Controllers.OpenFiber
{
    public class PostIncomingMigrationCompletionOrderValidator : ApiControllerValidatorBase<OFIncomingMigrationCompletionOrderNotice>
    {
        private readonly NoticeValidationHelper helper = new NoticeValidationHelper(new OpenFiberNoticeValidationResultFormatter());

        public PostIncomingMigrationCompletionOrderValidator(ApiControllerBase controller) : base(controller) { }

        public override void Validate(OFIncomingMigrationCompletionOrderNotice notice)
        {
            if (notice == null) throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_OPENFIBERNOTICE_PAYLOADMISSING);

            helper.ValidateString("CODICE_OPERATORE_REC", nameof(notice.OperatorCodeRecipient), notice.OperatorCodeRecipient, true, 3);

            helper.ValidateString("CODICE_ORDINE_REC", nameof(notice.OrderCodeRecipient), notice.OrderCodeRecipient, true, 18);

            helper.ValidateString("CODICE_OPERATORE_WHS", nameof(notice.OperatorCodeWholesale), notice.OperatorCodeWholesale, true, 3);

            helper.ValidateString("CODICE_ORDINE_WHS", nameof(notice.OrderCodeWholesale), notice.OrderCodeWholesale, true, 18);

            helper.ValidateString("ID_NOTIFICA", nameof(notice.NotificationId), notice.NotificationId, true, 100);

            helper.ValidateDate("DATA_NOTIFICA", nameof(notice.NotificationDate), notice.NotificationDate, true);

            helper.ValidateOption("STATO_ORDINE", nameof(notice.CompletionResult), notice.CompletionResult, true, OFIncomingMigrationCompletionOrderNoticeCompletionResult.ValidOptions);

            helper.ValidateString("CODICE_MOTIVAZIONE", nameof(notice.ResultReasonCode), notice.ResultReasonCode, notice.CompletionResult == OFIncomingMigrationCompletionOrderNoticeCompletionResult.Failure, 3);

            helper.ValidateString("MOTIVAZIONE", nameof(notice.ResultReasonMessage), notice.ResultReasonMessage, notice.CompletionResult == OFIncomingMigrationCompletionOrderNoticeCompletionResult.Failure, 255);

            helper.ValidateString("COR", nameof(notice.CorCode), notice.CorCode, notice.CompletionResult == OFIncomingMigrationCompletionOrderNoticeCompletionResult.Success, 12);

            helper.ValidateString("COS", nameof(notice.CosCode), notice.CosCode, notice.CompletionResult == OFIncomingMigrationCompletionOrderNoticeCompletionResult.Success, 3);

            helper.ValidateDate("DATA_ESPLETAMENTO_ORDINE", nameof(notice.CompletionDay), notice.CompletionDay, true);

            helper.ValidateTime("ORARIO_ESPLETAMENTO_ORDINE", nameof(notice.CompletionTime), notice.CompletionTime, notice.CompletionResult == OFIncomingMigrationCompletionOrderNoticeCompletionResult.Success);

            //helper.ValidateString("NOTE", nameof(notice.Note), notice.Note, false, 255);

            //helper.ValidateString("DDT", nameof(notice.FtthService.TransportDocument), notice.FtthService?.TransportDocument, false, 255);

            //helper.ValidateString("PARAMETRI_TRASMISSIVI_OTTICI", nameof(notice.FtthService.OpticalParameters), notice.FtthService?.OpticalParameters, false, 255);

            //helper.ValidateString("ID_SPLITTER_SECONDARIO", nameof(notice.FtthService.SecondarySplitterId), notice.FtthService?.SecondarySplitterId, false, 50);

            //helper.ValidateString("POSIZIONE_SPLITTER_SECONDARIO", nameof(notice.FtthService.SecondarySplitterPosition), notice.FtthService?.SecondarySplitterPosition, false, 50);

            if (notice.OptionalServices?.AdditionalServiceDeliveries != null)
            {
                foreach (OFIncomingMigrationCompletionOrderNoticeAdditionalServiceDelivery serviceDelivery in notice.OptionalServices.AdditionalServiceDeliveries)
                {
                    ValidateAdditionalServiceDelivery(serviceDelivery);
                }
            }

            if (notice.OptionalServices?.DeviceDeliveries != null)
            {
                foreach (OFIncomingMigrationCompletionOrderNoticeDeviceDelivery deviceDelivery in notice.OptionalServices.DeviceDeliveries)
                {
                    ValidateDeviceDelivery(deviceDelivery);
                }
            }
        }

        private void ValidateAdditionalServiceDelivery(OFIncomingMigrationCompletionOrderNoticeAdditionalServiceDelivery serviceDelivery)
        {
            helper.ValidateString("NOME_SERVIZIO", nameof(serviceDelivery.ServiceName), serviceDelivery.ServiceName, true, 50);

            helper.ValidateOption("ESITO_SERVIZIO", nameof(serviceDelivery.DeliveryResult), serviceDelivery.DeliveryResult, true, OFIncomingMigrationCompletionOrderNoticeAdditionalServiceDeliveryResult.ValidOptions);

            helper.ValidateString("CODICE_MOTIVAZIONE_SERVIZIO", nameof(serviceDelivery.ResultReasonCode), serviceDelivery.ResultReasonCode, false, 3);

            helper.ValidateString("MOTIVAZIONE_SERVIZIO", nameof(serviceDelivery.ResultReasonMessage), serviceDelivery.ResultReasonMessage, false, 255);

            //helper.ValidateString("ESTENSIONE_IMPIANTO", nameof(serviceDelivery.SocketDistanceSlot), serviceDelivery.SocketDistanceSlot, false, 15);

            //helper.ValidateString("METRI_TOT", nameof(serviceDelivery.SocketDistanceMeters), serviceDelivery.SocketDistanceMeters, false, 5);
        }

        private void ValidateDeviceDelivery(OFIncomingMigrationCompletionOrderNoticeDeviceDelivery deviceDelivery)
        {
            helper.ValidateString("TIPOLOGIA_APPARATO", nameof(deviceDelivery.DeviceType), deviceDelivery.DeviceType, true, 100);

            helper.ValidateOption("ESITO_CONSEGNA_APPARATO", nameof(deviceDelivery.DeliveryResult), deviceDelivery.DeliveryResult, true, OFIncomingMigrationCompletionOrderNoticeDeviceDeliveryResult.ValidOptions);

            helper.ValidateString("ID_APPARATO_CONSEGNATO", nameof(deviceDelivery.DeviceId), deviceDelivery.DeviceId, false, 50);

            helper.ValidateString("CODICE_MOTIVAZIONE_CONSEGNA", nameof(deviceDelivery.ResultReasonCode), deviceDelivery.ResultReasonCode, false, 3);

            helper.ValidateString("MOTIVAZIONE_CONSEGNA", nameof(deviceDelivery.ResultReasonMessage), deviceDelivery.ResultReasonMessage, false, 255);
        }
    }
}