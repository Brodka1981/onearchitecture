using Aruba.Business.DTO;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.WebApi.Connectivity.Controllers.OpenFiber.Helpers;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using System;
using System.Linq;

namespace Aruba.WebApi.Connectivity.Controllers.OpenFiber
{
    public class PostIncomingMigrationStatusUpdateValidator : ApiControllerValidatorBase<OFIncomingMigrationStatusUpdateNotice>
    {
        private readonly NoticeValidationHelper helper = new NoticeValidationHelper(new OpenFiberNoticeValidationResultFormatter());

        public PostIncomingMigrationStatusUpdateValidator(ApiControllerBase controller) : base(controller) { }

        public override void Validate(OFIncomingMigrationStatusUpdateNotice notice)
        {
            if (notice == null) throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_OPENFIBERNOTICE_PAYLOADMISSING);

            helper.ValidateString("CODICE_OPERATORE_REC", nameof(notice.OperatorCodeRecipient), notice.OperatorCodeRecipient, true, 3);

            helper.ValidateString("CODICE_ORDINE_REC", nameof(notice.OrderCodeRecipient), notice.OrderCodeRecipient, true, 18);

            helper.ValidateString("CODICE_OPERATORE_WHS", nameof(notice.OperatorCodeWholesale), notice.OperatorCodeWholesale, true, 3);

            helper.ValidateString("CODICE_ORDINE_WHS", nameof(notice.OrderCodeWholesale), notice.OrderCodeWholesale, true, 18);

            helper.ValidateString("ID_NOTIFICA", nameof(notice.NotificationId), notice.NotificationId, true, 100);

            helper.ValidateDate("DATA_NOTIFICA", nameof(notice.NotificationDate), notice.NotificationDate, true);

            helper.ValidateOption("STATO_ORDINE", nameof(notice.NewStatus), notice.NewStatus, true, OFIncomingMigrationStatusUpdateNoticeStatus.ValidOptions);

            bool isReasonRequired = new[] {
                OFIncomingMigrationStatusUpdateNoticeStatus.AcquisitionKO,
                OFIncomingMigrationStatusUpdateNoticeStatus.AcceptationKO,
                OFIncomingMigrationStatusUpdateNoticeStatus.Suspended,
                OFIncomingMigrationStatusUpdateNoticeStatus.Cancelled
            }.Any(status => status == notice.NewStatus);

            helper.ValidateString("CODICE_MOTIVAZIONE", nameof(notice.StatusReasonCode), notice.StatusReasonCode, isReasonRequired, 3);

            helper.ValidateString("MOTIVAZIONE", nameof(notice.StatusReasonMessage), notice.StatusReasonMessage, isReasonRequired, 255);

            helper.ValidateDate("DATA_PREVISTA_ATTIVAZIONE", nameof(notice.NewActivationAppointmentDay), notice.NewActivationAppointmentDay, false);

            //helper.ValidateString("ID_BUILDING", nameof(notice.BuildingId), notice.BuildingId, false, 150);

            helper.ValidateOption("FLAG_DESOSPENSIONE", nameof(notice.UnsuspensionFlag), notice.UnsuspensionFlag, false, OFIncomingMigrationStatusUpdateNoticeUnsuspensionFlag.ValidOptions);

            //helper.ValidateString("NOTE", nameof(notice.Note), notice.Note, false, 255);

            //helper.ValidateString("GPON_DI_ATTESTAZIONE", nameof(notice.FtthService.GponAttestation), notice.FtthService?.GponAttestation, false, 30);

            helper.ValidateString("ID_SERVIZIO", nameof(notice.FtthService.ServiceId), notice.FtthService?.ServiceId, notice.NewStatus == OFIncomingMigrationStatusUpdateNoticeStatus.Accepted && !string.Equals(notice.UnsuspensionFlag, OFIncomingMigrationStatusUpdateNoticeUnsuspensionFlag.True, StringComparison.InvariantCultureIgnoreCase), 50);

            //helper.ValidateString("PIN_INTERVENTO_A_VUOTO", nameof(notice.FtthService.PinCode), notice.FtthService?.PinCode, false, 8);

            if (notice.FtthService?.Vlans != null)
            {
                foreach (OFIncomingMigrationStatusUpdateNoticeVlanInfo vlanInfo in notice.FtthService.Vlans)
                {
                    ValidateVlanInfo(vlanInfo);
                }
            }
        }

        private void ValidateVlanInfo(OFIncomingMigrationStatusUpdateNoticeVlanInfo vlanInfo)
        {
            //helper.ValidateString("USER_VLAN", nameof(vlanInfo.UserVlanId), vlanInfo.UserVlanId, true, 4);

            //helper.ValidateString("SERVICE_VLAN", nameof(vlanInfo.ServiceVlanId), vlanInfo.ServiceVlanId, true, 4);

            //helper.ValidateString("CUSTOMER_VLAN", nameof(vlanInfo.CustomerVlanId), vlanInfo.CustomerVlanId, true, 4);
        }
    }
}