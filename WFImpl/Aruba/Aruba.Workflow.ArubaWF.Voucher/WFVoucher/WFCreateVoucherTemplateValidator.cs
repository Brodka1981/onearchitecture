using Aruba.Business.DTO.Voucher;
using Aruba.Managment.DAL.ReadDAL;
using Aruba.MessageBrokerSystem.Entities;
using System.Linq;

namespace Aruba.Workflow.ArubaWF.Voucher.WFVoucher
{
    public class WFCreateVoucherTemplateValidator : WorkflowOperationValidatorBase<VoucherTemplate>
    {
        public override void Validate(VoucherTemplate body)
        {

            var dal = new ArubaVoucherReadDAL();

            if (body.ProductFamilyRules != null)
            {
                // CHECK FOR INCOMPATIBILITY (ProductFamily + ValidityDates)
                var productFamilyCodes = string.Join(",", body.ProductFamilyRules.Select(r => r.ProductFamilyCode).ToList());
                var templatesCount = dal.Context.USP_Count_Templates_FamilyAndValidity(body.ID, productFamilyCodes, body.ValidityBeginUtc, body.ValidityEndUtc).FirstOrDefault();
                if (templatesCount != null)
                {
                    if (templatesCount.Value > 0)
                    {
                        throw new WorkflowOperationException(MessageCodesVoucher.ERR_SAVE_TEMPLATE_OVERLAPPING.AddPar("CREATING"));
                    }
                }
            }


        }
    }

}
