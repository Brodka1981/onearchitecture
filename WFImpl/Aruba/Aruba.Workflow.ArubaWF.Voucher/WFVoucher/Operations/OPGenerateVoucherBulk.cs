using Aruba.Business.DTO.Voucher;
using Aruba.Business.ReadModel.Voucher;
using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;
using System;
using Notifications = Aruba.WebApi.Client.Notifications;

namespace Aruba.Workflow.ArubaWF.Voucher.WFVoucher.Operations
{
    public class OPGenerateVoucherBulk : OperationBase<VoucherBulkGeneration, VoucherBulkGenerationResult, NullWorkflowOperationValidator<VoucherBulkGeneration>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public OPGenerateVoucherBulk(VoucherBulkGeneration parameter) : base(parameter) { }

        public override void Run()
        {
            this.Result = new VoucherBulkGenerationResult();

            try
            {
                var _parameter = this.Parameter;
                var _isAsync = this.ParentWorkflow != null && this.ParentWorkflow.IsAsync;
                var voucher_ModelInterface = new VOUCHER_ModelInterface(UserContext);

                for (var i = 0; i < _parameter.Quantity; i++)
                {
                    var voucher = Utility.InsertVoucher(_parameter, voucher_ModelInterface);

                    this.Result.VoucherInsertedNumber++;
                    if (!_isAsync)
                        this.Result.VoucherCodes.Add(voucher.Code);
                }

                if (!string.IsNullOrWhiteSpace(_parameter.ReportEmailAddress))
                {
                    SendReportNotification();
                }
            }
            catch (Exception e)
            {
                if (!string.IsNullOrWhiteSpace(this.Parameter.ReportEmailAddress))
                {
                    SendReportNotification(e.Message);
                }

                if (this.Result.VoucherInsertedNumber == 0)
                { 
                    throw new WorkflowOperationException(MessageCodesVoucher.ERR_GENERATE_VOUCHER_BULK)
                    {
                        SystemException = e
                    };
                }
            }
        }

        private void SendReportNotification(string error = null)
        {
            var detailLink = "https://intranet.aruba.it/technorail/Voucher/Default.aspx?Search=1";
            if (this.Parameter.VoucherCampaignID.HasValue)
                detailLink += "&CampaingId=" + this.Parameter.VoucherCampaignID.Value;

            if (!string.IsNullOrWhiteSpace(this.Parameter.Description))
                detailLink += "&Description=" + this.Parameter.Description;
            
            var notificationServiceType = Aruba.WebApi.Client.Notifications.ServiceTypes.VOUCHER;
            var notificationType = Notifications.NotificationTypes.VoucherReportBulkGeneration;
            var addresses = new System.Collections.Generic.List<string>() { this.Parameter.ReportEmailAddress };
            var languageCode = "IT";
            var notificationsParameters = new System.Collections.Generic.List<Notifications.Parameter>()
            {
                new Notifications.Parameter("ERROR", (error == null) ? "Nessuno" : error),
                new Notifications.Parameter("LINKINTRANET", detailLink),
                new Notifications.Parameter("NUMEROVOUCHER", (this.Result.VoucherInsertedNumber + "/" + this.Parameter.Quantity))
            };
            var notificationAdditionalInfo = new Notifications.AdditionalInfo()
            {
                CompanyID = UserContext.CompanyID,
                UniqueContextCode = String.Format("VOUCHER_BULK_REPORT_NOTIFICATION_{0:dd/MM/yyyy}", DateTime.Now)
            };
            Notifications.NotificationsCaller.SendNotification(notificationServiceType, notificationType, addresses, notificationsParameters, languageCode, notificationAdditionalInfo);

            this.Result.EmailSent = true;
        }

        public override void Reverse()
        {
            throw new NotImplementedException();
        }
    }
}
