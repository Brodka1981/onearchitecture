using Aruba.Business.DTO.Voucher;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Workflow.ArubaWF.Voucher.WFVoucher
{
    public class WFGenerateVoucherUniqueForLoginRuleValidator : WorkflowOperationValidatorBase<VoucherUniqueForLoginRuleGeneration>
    {
        public override void Validate(VoucherUniqueForLoginRuleGeneration body)
        {
            if (body == null) throw new WorkflowOperationException(MessageCodesVoucher.VLD_GENERATE_VOUCHER_DATA_REQUIRED);

            if (body.LoginRules != null)
            {
                if (body.LoginRules.Any(p => string.IsNullOrEmpty(p.CompanyCode))) throw new WorkflowOperationException(MessageCodesVoucher.VLD_GENERATE_VOUCHER_DATA_REQUIRED.AddPar("LoginRules.Code"));
                if (body.LoginRules.Any(p => string.IsNullOrEmpty(p.Username))) throw new WorkflowOperationException(MessageCodesVoucher.VLD_GENERATE_VOUCHER_DATA_REQUIRED.AddPar("LoginRules.Username"));
            }

            if (body.Notification != null)
            {
                // notvalidatedNotificationTypeID not exists

                if (body.Notification.NotificationUsers != null)
                {
                    if (body.Notification.NotificationUsers.Any(p => string.IsNullOrEmpty(p.CompanyCode))) throw new WorkflowOperationException(MessageCodesVoucher.VLD_GENERATE_VOUCHER_DATA_REQUIRED.AddPar("Notification.NotificationUsers.CompanyCode"));
                    if (body.Notification.NotificationUsers.Any(p => string.IsNullOrEmpty(p.BrandCode))) throw new WorkflowOperationException(MessageCodesVoucher.VLD_GENERATE_VOUCHER_DATA_REQUIRED.AddPar("Notification.NotificationUsers.BrandCode"));
                    if (body.Notification.NotificationUsers.Any(p => string.IsNullOrEmpty(p.Username))) throw new WorkflowOperationException(MessageCodesVoucher.VLD_GENERATE_VOUCHER_DATA_REQUIRED.AddPar("Notification.NotificationUsers.Username"));
                    if (body.Notification.NotificationUsers.Any(p => string.IsNullOrEmpty(p.UserEmail))) throw new WorkflowOperationException(MessageCodesVoucher.VLD_GENERATE_VOUCHER_DATA_REQUIRED.AddPar("Notification.NotificationUsers.UserEmail"));

                    // notvalidatedLanguageID not exists 
                }
            }

            var baseValidator = new GenerateVoucherValidatorBase();
            baseValidator.Validate(body);
        }
    }
}
