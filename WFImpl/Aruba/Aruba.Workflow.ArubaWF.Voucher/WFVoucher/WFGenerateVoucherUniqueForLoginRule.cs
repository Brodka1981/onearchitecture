using Aruba.Business.DTO.Voucher;
using Aruba.Business.ReadModel.Voucher;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Workflow.ArubaWF.Voucher.WFVoucher
{
    public class WFGenerateVoucherUniqueForLoginRule : WorkflowBase<VoucherUniqueForLoginRuleGeneration, VoucherUniqueForLoginRuleGenerationResult, WFGenerateVoucherUniqueForLoginRuleValidator>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public WFGenerateVoucherUniqueForLoginRule(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }

        public override void ExecuteNextWorkflowAsync()
        {
            if (this.Parameter.LoginRules != null)
            {
                var voucherDefaultLength = int.Parse(System.Configuration.ConfigurationManager.AppSettings["Voucher_Default_Length"]);

                foreach (var loginRule in this.Parameter.LoginRules)
                {
                    var voucher = new VoucherGeneration()
                    {
                        ExternalCode = loginRule.ExternalCode,
                        ValidityRangeRules = this.Parameter.ValidityRangeRules,
                        CompanyRules = this.Parameter.CompanyRules,
                        LoginRules = new List<VoucherLoginRule>() { loginRule },
                        ProductFamilyRules = this.Parameter.ProductFamilyRules,
                        VoucherFamilyID = this.Parameter.VoucherFamilyID,
                        DiscountArticleCode = this.Parameter.DiscountArticleCode,
                        DiscountValue = this.Parameter.DiscountValue,
                        MaxNumberOfUses = this.Parameter.MaxNumberOfUses,
                        SameLoginMaxNumberOfUses = this.Parameter.SameLoginMaxNumberOfUses,
                    };

                    if (this.Parameter.Notification != null && this.Parameter.Notification.NotificationUsers != null)
                    {
                        voucher.Notification = this.Parameter.Notification;
                        voucher.Notification.NotificationUsers = this.Parameter.Notification.NotificationUsers
                            .Where(p => p.Username == loginRule.Username)
                            .ToArray();
                    }

                    ExecuteWorkflowAsync("Aruba.Workflow.ArubaWF.Voucher",
                        "Aruba.Workflow.ArubaWF.Voucher.WFVoucher.WFGenerateVoucher",
                        voucher);
                }
            }
        }

        public override VoucherUniqueForLoginRuleGenerationResult GetResult()
        {
            return new VoucherUniqueForLoginRuleGenerationResult() { };
        }
    }
}
