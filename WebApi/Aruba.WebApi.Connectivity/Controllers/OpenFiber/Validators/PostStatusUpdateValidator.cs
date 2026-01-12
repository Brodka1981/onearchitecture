using System;
using System.Linq;
using Aruba.Business.DTO;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.WebApi.Connectivity.Controllers.OpenFiber.Helpers;
using Aruba.Workflow.WebApi.Common.Controllers.Base;

namespace Aruba.WebApi.Connectivity.Controllers.OpenFiber
{
    public class PostStatusUpdateValidator : ApiControllerValidatorBase<OFDeliveryStatusUpdateNotice>
    {
        private readonly NoticeValidationHelper helper = new NoticeValidationHelper();

        public PostStatusUpdateValidator(ApiControllerBase controller) : base(controller) { }

        public override void Validate(OFDeliveryStatusUpdateNotice notice)
        {
            if (notice == null) throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_OPENFIBERNOTICE_PAYLOADMISSING);

            helper.ValidateString("CODICE_OPERATORE", nameof(notice.OperatorCode), notice.OperatorCode, true, 3);

            helper.ValidateString("CODICE_ORDINE_OLO", nameof(notice.OrderCodeOLO), notice.OrderCodeOLO, true, 18);

            helper.ValidateString("CODICE_ORDINE_OF", nameof(notice.OrderCodeOF), notice.OrderCodeOF, true, 18);

            helper.ValidateDate("DATA_NOTIFICA", nameof(notice.NotificationDate), notice.NotificationDate, true);

            helper.ValidateString("ID_NOTIFICA", nameof(notice.NotificationId), notice.NotificationId, true, 100);

            helper.ValidateOption("STATO_ORDINE", nameof(notice.NewStatus), notice.NewStatus, true, OFDeliveryStatusUpdateNoticeStatus.ValidOptions);

            bool isReasonRequired = new[] {
                OFDeliveryStatusUpdateNoticeStatus.AcquisitionKO,
                OFDeliveryStatusUpdateNoticeStatus.AcceptationKO,
                OFDeliveryStatusUpdateNoticeStatus.Suspended,
                OFDeliveryStatusUpdateNoticeStatus.Cancelled,
                OFDeliveryStatusUpdateNoticeStatus.Deactivated,
                OFDeliveryStatusUpdateNoticeStatus.DeactivationKO,
                OFDeliveryStatusUpdateNoticeStatus.ModificationKO
            }.Any(status => status == notice.NewStatus);

            helper.ValidateString("CODICE_MOTIVAZIONE", nameof(notice.StatusReasonCode), notice.StatusReasonCode, isReasonRequired, 3);

            helper.ValidateString("MOTIVAZIONE", nameof(notice.StatusReasonMessage), notice.StatusReasonMessage, isReasonRequired, 255);

            helper.ValidateString("GPON_DI_ATTESTAZIONE", nameof(notice.GponAttestation), notice.GponAttestation, false, 30);

            helper.ValidateString("ID_SERVIZIO", nameof(notice.ServiceId), notice.ServiceId, notice.NewStatus == OFDeliveryStatusUpdateNoticeStatus.Accepted && !string.Equals(notice.UnsuspensionFlag, OFDeliveryStatusUpdateNoticeUnsuspensionFlag.True, StringComparison.InvariantCultureIgnoreCase), 50);

            helper.ValidateString("NOME_CLIENTE", nameof(notice.CustomerName), notice.CustomerName, false, 20);

            helper.ValidateString("COGNOME_CLIENTE", nameof(notice.CustomerSurname), notice.CustomerSurname, false, 70);

            helper.ValidateString("RECAPITO_TELEFONICO_CLIENTE", nameof(notice.CustomerPhoneNumber), notice.CustomerPhoneNumber, false, 20);

            helper.ValidateDate("DATA_PREVISTA_ATTIVAZIONE", nameof(notice.NewActivationAppointmentDay), notice.NewActivationAppointmentDay, false);

            helper.ValidateString("PIN_INTERVENTO_A_VUOTO", nameof(notice.PinCode), notice.PinCode, false, 8);

            helper.ValidateString("NOTE", nameof(notice.Note), notice.Note, false, 255);

            helper.ValidateString("COLLEGAMENTO_FO", nameof(notice.ConnectionFo), notice.ConnectionFo, false, 5);

            helper.ValidateString("COSTO_EXTRA", nameof(notice.ExtraCost), notice.ExtraCost, false, 10);

            if (notice.DeviceReturns != null)
            {
                foreach (OFDeliveryStatusUpdateNoticeDeviceReturn deviceReturn in notice.DeviceReturns)
                {
                    ValidateDeviceReturn(deviceReturn);
                }
            }

            if (notice.Vlans != null)
            {
                foreach (OFDeliveryStatusUpdateNoticeVlanInfo vlanInfo in notice.Vlans)
                {
                    ValidateVlanInfo(vlanInfo);
                }
            }
        }

        private void ValidateDeviceReturn(OFDeliveryStatusUpdateNoticeDeviceReturn deviceReturn)
        {
            helper.ValidateString("TIPOLOGIA_APPARATO", nameof(deviceReturn.DeviceType), deviceReturn.DeviceType, true, 100);

            helper.ValidateOption("ESITO_RITIRO_APPARATO", nameof(deviceReturn.ReturnResult), deviceReturn.ReturnResult, true, OFDeliveryStatusUpdateNoticeDeviceReturnResult.ValidOptions);

            //bool isReasonRequired = deviceReturn.ReturnResult == OFDeliveryStatusUpdateNoticeDeviceReturnResult.NotReturned;

            helper.ValidateString("CODICE_MOTIVAZIONE_RITIRO", nameof(deviceReturn.ResultReasonCode), deviceReturn.ResultReasonCode, false, 3);

            helper.ValidateString("MOTIVAZIONE_RITIRO", nameof(deviceReturn.ResultReasonMessage), deviceReturn.ResultReasonMessage, false, 255);

            helper.ValidateString("ID_APPARATO", nameof(deviceReturn.DeviceId), deviceReturn.DeviceId, false, 50);
        }

        private void ValidateVlanInfo(OFDeliveryStatusUpdateNoticeVlanInfo vlanInfo)
        {
            helper.ValidateString("USER_VLAN", nameof(vlanInfo.UserVlanId), vlanInfo.UserVlanId, true, 4);

            helper.ValidateString("SERVICE_VLAN", nameof(vlanInfo.ServiceVlanId), vlanInfo.ServiceVlanId, true, 4);

            helper.ValidateString("CUSTOMER_VLAN", nameof(vlanInfo.CustomerVlanId), vlanInfo.CustomerVlanId, true, 4);
        }
    }
}