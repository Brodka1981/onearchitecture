using Aruba.Business.DTO.Voucher;
using Aruba.MessageBrokerSystem.Entities;
using System.Linq;

namespace Aruba.Workflow.ArubaWF.Voucher.WFVoucher
{
    public class WFCreateVoucherDiscountUsedValidator : WorkflowOperationValidatorBase<VoucherDiscountUsed>
    {
        public override void Validate(VoucherDiscountUsed body)
        {
            if (body == null) throw new WorkflowOperationException(MessageCodesVoucher.VLD_CREATE_VOUCHER_DISCOUNT_USED_DATA_REQUIRED.AddPar(""));

            if (body.VoucherID <= 0) throw new WorkflowOperationException(MessageCodesVoucher.VLD_CREATE_VOUCHER_DISCOUNT_USED_DATA_REQUIRED.AddPar("VoucherID"));

            if (body.VoucherVersion <= 0) throw new WorkflowOperationException(MessageCodesVoucher.VLD_CREATE_VOUCHER_DISCOUNT_USED_DATA_REQUIRED.AddPar("VoucherVersion"));

            if (body.Order == null) throw new WorkflowOperationException(MessageCodesVoucher.VLD_CREATE_VOUCHER_DISCOUNT_USED_DATA_REQUIRED.AddPar("Order"));

            if (string.IsNullOrEmpty(body.Order.CompanyCode)) throw new WorkflowOperationException(MessageCodesVoucher.VLD_CREATE_VOUCHER_DISCOUNT_USED_DATA_REQUIRED.AddPar("Order.CompanyCode"));

            if (string.IsNullOrEmpty(body.Order.SalesAreaCode)) throw new WorkflowOperationException(MessageCodesVoucher.VLD_CREATE_VOUCHER_DISCOUNT_USED_DATA_REQUIRED.AddPar("Order.SalesAreaCode"));

            if (string.IsNullOrEmpty(body.Order.Code)) throw new WorkflowOperationException(MessageCodesVoucher.VLD_CREATE_VOUCHER_DISCOUNT_USED_DATA_REQUIRED.AddPar("Order.Code"));

            if (string.IsNullOrEmpty(body.Order.VoucherCode)) throw new WorkflowOperationException(MessageCodesVoucher.VLD_CREATE_VOUCHER_DISCOUNT_USED_DATA_REQUIRED.AddPar("Order.VoucherCode"));

            if (body.Order.Items == null || body.Order.Items.Count == 0) throw new WorkflowOperationException(MessageCodesVoucher.VLD_CREATE_VOUCHER_DISCOUNT_USED_DATA_REQUIRED.AddPar("Order.Items"));

            if (body.Order.Items.Any(i => string.IsNullOrEmpty(i.Code))) throw new WorkflowOperationException(MessageCodesVoucher.VLD_CREATE_VOUCHER_DISCOUNT_USED_DATA_REQUIRED.AddPar("Order.Items.Code"));

            if (body.Order.Items.Select(i => i.Code).Distinct().Count() < body.Order.Items.Count) throw new WorkflowOperationException(MessageCodesVoucher.VLD_CREATE_VOUCHER_DISCOUNT_USED_DUPLICATED_ITEM_CODEs);

            if (body.Order.Items.Any(i => string.IsNullOrEmpty(i.PurchaseTypeCode))) throw new WorkflowOperationException(MessageCodesVoucher.VLD_CREATE_VOUCHER_DISCOUNT_USED_DATA_REQUIRED.AddPar("Order.Items.PurchaseTypeCode"));

            if (body.Order.Items.Any(i => string.IsNullOrEmpty(i.ProductFamilyCode))) throw new WorkflowOperationException(MessageCodesVoucher.VLD_CREATE_VOUCHER_DISCOUNT_USED_DATA_REQUIRED.AddPar("Order.Items.ProductFamilyCode"));

            if (body.Order.Items.Any(i => string.IsNullOrEmpty(i.ArticleCode))) throw new WorkflowOperationException(MessageCodesVoucher.VLD_CREATE_VOUCHER_DISCOUNT_USED_DATA_REQUIRED.AddPar("Order.Items.ArticleCode"));

            if (body.Order.Items.Any(i => i.VAT < 0)) throw new WorkflowOperationException(MessageCodesVoucher.VLD_CREATE_VOUCHER_DISCOUNT_USED_DATA_REQUIRED.AddPar("Order.Items.VAT"));

            if (body.Order.Items.Any(i => i.Amount < 0)) throw new WorkflowOperationException(MessageCodesVoucher.VLD_CREATE_VOUCHER_DISCOUNT_USED_DATA_REQUIRED.AddPar("Order.Items.Amount"));

            if (!body.UseID.HasValue) throw new WorkflowOperationException(MessageCodesVoucher.VLD_CREATE_VOUCHER_DISCOUNT_USED_DATA_REQUIRED.AddPar("Order.UseID"));
        }
    }
}
