using System.Linq;
using Aruba.Business.DTO;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.WebApi.Connectivity.Controllers.OpenFiber.Helpers;
using Aruba.Workflow.WebApi.Common.Controllers.Base;

namespace Aruba.WebApi.Connectivity.Controllers.OpenFiber
{
    public class PostCompletionOrderValidator : ApiControllerValidatorBase<OFDeliveryCompletionOrderNotice>
    {
        private readonly NoticeValidationHelper helper = new NoticeValidationHelper();

        public PostCompletionOrderValidator(ApiControllerBase controller) : base(controller) { }

        public override void Validate(OFDeliveryCompletionOrderNotice notice)
        {
            if (notice == null) throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_OPENFIBERNOTICE_PAYLOADMISSING);

            helper.ValidateString("CODICE_OPERATORE", nameof(notice.OperatorCode), notice.OperatorCode, true, 3);

            helper.ValidateString("CODICE_ORDINE_OLO", nameof(notice.OrderCodeOLO), notice.OrderCodeOLO, true, 18);

            helper.ValidateString("CODICE_ORDINE_OF", nameof(notice.OrderCodeOF), notice.OrderCodeOF, true, 18);

            helper.ValidateDate("DATA_NOTIFICA", nameof(notice.NotificationDate), notice.NotificationDate, true);

            helper.ValidateString("ID_NOTIFICA", nameof(notice.NotificationId), notice.NotificationId, true, 100);

            helper.ValidateOption("STATO_ORDINE", nameof(notice.CompletionResult), notice.CompletionResult, true, OFDeliveryCompletionOrderNoticeCompletionResult.ValidOptions);

            helper.ValidateString("CODICE_MOTIVAZIONE", nameof(notice.ResultReasonCode), notice.ResultReasonCode, true, 3);

            helper.ValidateString("MOTIVAZIONE", nameof(notice.ResultReasonMessage), notice.ResultReasonMessage, true, 255);

            helper.ValidateString("ID_RISORSA", nameof(notice.ResourceId), notice.ResourceId, notice.CompletionResult == OFDeliveryCompletionOrderNoticeCompletionResult.Success, 50);

            helper.ValidateDate("DATA_ESPLETAMENTO_ORDINE", nameof(notice.CompletionDate), notice.CompletionDate, true);

            helper.ValidateString("SCALA_PALAZZINA", nameof(notice.ActivationLineAddressNumberSecondary), notice.ActivationLineAddressNumberSecondary, false, 21);

            helper.ValidateString("DDT", nameof(notice.TransportDocument), notice.TransportDocument, false, 255);

            helper.ValidateString("NOTE", nameof(notice.Note), notice.Note, false, 255);

            helper.ValidateString("COLLEGAMENTO_FO", nameof(notice.ConnectionFo), notice.ConnectionFo, false, 5);

            helper.ValidateString("COSTO_EXTRA", nameof(notice.ExtraCost), notice.ExtraCost, false, 10);

            helper.ValidateString("ID_BUILDING", nameof(notice.BuildingId), notice.BuildingId, false, 150);

            helper.ValidateString("COS", nameof(notice.CosCode), notice.CosCode, notice.CompletionResult == OFDeliveryCompletionOrderNoticeCompletionResult.Success, 3);

            if (notice.AdditionalServiceDeliveries != null)
            {
                foreach (OFDeliveryCompletionOrderNoticeAdditionalServiceDelivery serviceDelivery in notice.AdditionalServiceDeliveries)
                {
                    ValidateAdditionalServiceDelivery(serviceDelivery);
                }
            }

            if (notice.DeviceDeliveries != null)
            {
                foreach (OFDeliveryCompletionOrderNoticeDeviceDelivery deviceDelivery in notice.DeviceDeliveries)
                {
                    ValidateDeviceDelivery(deviceDelivery);
                }
            }
        }

        private void ValidateAdditionalServiceDelivery(OFDeliveryCompletionOrderNoticeAdditionalServiceDelivery serviceDelivery)
        {
            helper.ValidateString("NOME_SERVIZIO", nameof(serviceDelivery.ServiceName), serviceDelivery.ServiceName, true, 50);

            helper.ValidateOption("ESITO_SERVIZIO", nameof(serviceDelivery.DeliveryResult), serviceDelivery.DeliveryResult, true, OFDeliveryCompletionOrderNoticeAdditionalServiceDeliveryResult.ValidOptions);

            //bool isReasonRequired = serviceDelivery.DeliveryResult == OFDeliveryCompletionOrderNoticeAdditionalServiceDeliveryResult.Failure;

            helper.ValidateString("CODICE_MOTIVAZIONE_SERVIZIO", nameof(serviceDelivery.ResultReasonCode), serviceDelivery.ResultReasonCode, false, 3);

            helper.ValidateString("MOTIVAZIONE_SERVIZIO", nameof(serviceDelivery.ResultReasonMessage), serviceDelivery.ResultReasonMessage, false, 255);

            helper.ValidateString("ESTENSIONE_IMPIANTO", nameof(serviceDelivery.SocketDistanceSlot), serviceDelivery.SocketDistanceSlot, false, 15);

            helper.ValidateString("METRI_TOT", nameof(serviceDelivery.SocketDistanceMeters), serviceDelivery.SocketDistanceMeters, false, 5);
        }

        private void ValidateDeviceDelivery(OFDeliveryCompletionOrderNoticeDeviceDelivery deviceDelivery)
        {
            helper.ValidateString("TIPOLOGIA_APPARATO", nameof(deviceDelivery.DeviceType), deviceDelivery.DeviceType, true, 100);

            helper.ValidateOption("ESITO_CONSEGNA_APPARATO", nameof(deviceDelivery.DeliveryResult), deviceDelivery.DeliveryResult, true, OFDeliveryCompletionOrderNoticeDeviceDeliveryResult.ValidOptions);

            //bool isDeviceIdRequired = new[] {
            //    OFDeliveryCompletionOrderNoticeDeviceDeliveryResult.OnlyDelivered,
            //    OFDeliveryCompletionOrderNoticeDeviceDeliveryResult.DeliveredAndInstalled,
            //    OFDeliveryCompletionOrderNoticeDeviceDeliveryResult.DeliveredNotInstalled
            //}.Any(status => status == deviceDelivery.DeliveryResult);

            helper.ValidateString("ID_APPARATO_CONSEGNATO", nameof(deviceDelivery.DeviceId), deviceDelivery.DeviceId, false, 50);

            //bool isReasonRequired = new[] {
            //    OFDeliveryCompletionOrderNoticeDeviceDeliveryResult.NotDelivered,
            //    OFDeliveryCompletionOrderNoticeDeviceDeliveryResult.DeliveredNotInstalled,
            //    OFDeliveryCompletionOrderNoticeDeviceDeliveryResult.NotInstalled
            //}.Any(status => status == deviceDelivery.DeliveryResult);

            helper.ValidateString("CODICE_MOTIVAZIONE_CONSEGNA", nameof(deviceDelivery.ResultReasonCode), deviceDelivery.ResultReasonCode, false, 3);

            helper.ValidateString("MOTIVAZIONE_CONSEGNA", nameof(deviceDelivery.ResultReasonMessage), deviceDelivery.ResultReasonMessage, false, 255);
        }
    }
}