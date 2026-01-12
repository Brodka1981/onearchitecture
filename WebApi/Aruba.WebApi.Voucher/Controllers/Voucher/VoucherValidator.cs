using Aruba.Business.DTO.SslCertificate;
using Aruba.Business.DTO.Voucher;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.WebApi.Voucher.Controllers.Voucher;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;


namespace Aruba.WebApi.Voucher.Controllers.Voucher
{
    public class PostVoucherGenerationValidator : ApiControllerValidatorBase<VoucherGeneration>
    {
        public PostVoucherGenerationValidator(ApiControllerBase controller)
            : base(controller)
        {
        }

        public override void Validate(VoucherGeneration body)
        {

        }
    }

    public class PostVoucherUniqueForLoginRuleGenerationValidator : ApiControllerValidatorBase<VoucherUniqueForLoginRuleGeneration>
    {
        public PostVoucherUniqueForLoginRuleGenerationValidator(ApiControllerBase controller)
            : base(controller)
        {
        }

        public override void Validate(VoucherUniqueForLoginRuleGeneration body)
        {

        }
    }

    public class GetVoucherDiscountValidator : ApiControllerValidatorBase<Order>
    {
        public GetVoucherDiscountValidator(ApiControllerBase controller)
            : base(controller)
        {
        }

        public override void Validate(Order order)
        {
            if (order == null) throw new WorkflowOperationException(MessageCodesVoucher.VLD_GET_VOUCHER_DISCOUNT_DATA_REQUIRED.AddPar("Order"));

            if (string.IsNullOrEmpty(order.CompanyCode)) throw new WorkflowOperationException(MessageCodesVoucher.VLD_GET_VOUCHER_DISCOUNT_DATA_REQUIRED.AddPar("Order.CompanyCode"));

            if (string.IsNullOrEmpty(order.SalesAreaCode)) throw new WorkflowOperationException(MessageCodesVoucher.VLD_GET_VOUCHER_DISCOUNT_DATA_REQUIRED.AddPar("Order.SalesAreaCode"));

            if (string.IsNullOrEmpty(order.VoucherCode)) throw new WorkflowOperationException(MessageCodesVoucher.VLD_GET_VOUCHER_DISCOUNT_DATA_REQUIRED.AddPar("Order.VoucherCode"));

            if (order.Items == null || order.Items.Count == 0) throw new WorkflowOperationException(MessageCodesVoucher.VLD_GET_VOUCHER_DISCOUNT_DATA_REQUIRED.AddPar("Order.Items"));

            if (order.Items.Any(i => string.IsNullOrEmpty(i.Code))) throw new WorkflowOperationException(MessageCodesVoucher.VLD_GET_VOUCHER_DISCOUNT_DATA_REQUIRED.AddPar("Order.Items.Code"));

            if (order.Items.Select(i => i.Code).Distinct().Count() < order.Items.Count) throw new WorkflowOperationException(MessageCodesVoucher.VLD_GET_VOUCHER_DISCOUNT_DUPLICATED_ITEM_CODEs);

            if (order.Items.Any(i => string.IsNullOrEmpty(i.PurchaseTypeCode))) throw new WorkflowOperationException(MessageCodesVoucher.VLD_GET_VOUCHER_DISCOUNT_DATA_REQUIRED.AddPar("Order.Items.PurchaseTypeCode"));

            if (order.Items.Any(i => string.IsNullOrEmpty(i.ProductFamilyCode))) throw new WorkflowOperationException(MessageCodesVoucher.VLD_GET_VOUCHER_DISCOUNT_DATA_REQUIRED.AddPar("Order.Items.ProductFamilyCode"));

            if (order.Items.Any(i => string.IsNullOrEmpty(i.ArticleCode) && string.IsNullOrEmpty(i.ProductCode))) throw new WorkflowOperationException(MessageCodesVoucher.VLD_GET_VOUCHER_DISCOUNT_DATA_REQUIRED.AddPar("Order.Items.ArticleCode"));

            if(order.Items.Where(x => x.MetadataItems != null)
                .Select(x => x.MetadataItems)
                .SelectMany(x => x).ToList()
                .Any(z => string.IsNullOrEmpty(z.Item)))
            {
                throw new WorkflowOperationException(MessageCodesVoucher.VLD_GET_VOUCHER_DISCOUNT_DATA_REQUIRED.AddPar("Order.Items.MetadataCode"));
            }

            if (order.Items.Any(i => i.VAT < 0)) throw new WorkflowOperationException(MessageCodesVoucher.VLD_GET_VOUCHER_DISCOUNT_DATA_REQUIRED.AddPar("Order.Items.VAT"));

            if (order.Items.Any(i => i.Amount < 0)) throw new WorkflowOperationException(MessageCodesVoucher.VLD_GET_VOUCHER_DISCOUNT_DATA_REQUIRED.AddPar("Order.Items.Amount"));

        }
    }
}