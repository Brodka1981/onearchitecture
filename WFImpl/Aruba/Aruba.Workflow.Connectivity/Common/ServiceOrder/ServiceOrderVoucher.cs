using Aruba.Interfaces.Common;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity.Common.ServiceOrder
{
    public class ServiceOrderVoucher
    {
        private readonly List<ItemMapping> orderItemMappings = new List<ItemMapping>();

        public DTO.Voucher.Order VoucherOrder { get; }

        public int SalesAreaId { set { VoucherOrder.SalesAreaCode = value.ToString(); } }
        public int OrderDuration { private get; set; }
        public List<DiscountToApply> DiscountsToApply { private get; set; }
        public List<ServiceOrderItem> ServiceOrderItems
        {
            set
            {
                foreach (ServiceOrderItem item in value)
                {
                    AddOrderItem(item);
                }
            }
        }
        public UserContext UserContext
        {
            set
            {
                VoucherOrder.CompanyCode = value.CompanyCode;
                VoucherOrder.Username = value.UserName;
            }
        }

        public ServiceOrderVoucher(string code)
        {
            VoucherOrder = new DTO.Voucher.Order
            {
                VoucherCode = code.Trim(),
                Code = Guid.NewGuid().ToString(),
                Items = new List<DTO.Voucher.Order.OrderItem>()
            };
        }

        public void AddOrderItem(ServiceOrderItem orderItem)
        {
            decimal regularPrice = orderItem.IsOneTime ? orderItem.Price : orderItem.Price * OrderDuration;
            decimal discountAmount = DiscountsToApply.Where(discount => discount.ProductCode == orderItem.Product.ProductCode && discount.IsOneTime == orderItem.IsOneTime).Sum(discount => discount.Amount);
            decimal discountedPrice = Math.Max(regularPrice - discountAmount, 0);

            var voucherItem = new DTO.Voucher.Order.OrderItem
            {
                ArticleCode = orderItem.ArticleId.ToString(),
                Amount = discountedPrice,
                Duration = OrderDuration,
                VAT = 0,
                IsPromotionalArticle = discountedPrice < regularPrice,

                Code = Guid.NewGuid().ToString(),
                ProductFamilyCode = ((int)DTO.Enums.ProductFamily.Connectivity).ToString(),
                PurchaseTypeCode = ((int)ReadModel.Enums.PricingType.FirstPurchase).ToString()
            };

            orderItemMappings.Add(new ItemMapping { OrderItem = orderItem, VoucherItem = voucherItem });
            VoucherOrder.Items.Add(voucherItem);
        }

        public void SetOrderId(int orderId)
        {
            VoucherOrder.Code = $"O{orderId}";
        }

        public void SetOrderItemId(ServiceOrderItem orderItem, int orderItemId)
        {
            DTO.Voucher.Order.OrderItem voucherItem = orderItemMappings.SingleOrDefault(mapping => mapping.OrderItem == orderItem)?.VoucherItem;
            if (voucherItem != null)
            {
                voucherItem.Code = $"I{orderItemId}";
            }
        }

        class ItemMapping
        {
            public ServiceOrderItem OrderItem { get; set; }
            public DTO.Voucher.Order.OrderItem VoucherItem { get; set; }
        }
    }

    public class ServiceOrderVoucherBroker
    {
        private readonly VOUCHER_ModelInterface voucherModelInterface;
        private readonly VOUCHER_ReadModelInterface voucherReadModelInterface;
        private readonly DELIVERY_ReadModelInterface deliveryReadModelInterface;

        private ReadModel.Voucher.GetVoucherResult voucherInfo;
        private ReadModel.Voucher.VoucherDiscountResult voucherDiscount;
        private ReadModel.FiberServiceDiscountVoucherCampaign voucherCampaign;
        private ReadModel.Voucher.VoucherDiscountUsedResult voucherUseResult;

        public ServiceOrderVoucher Voucher { get; private set; }
        public string NormalizedVoucherCode { get; private set; }
        public string DiscountContext { get; private set; }

        public ServiceOrderVoucherBroker(UserContext userContext, DELIVERY_ReadModelInterface deliveryReadModelInterface)
        {
            voucherModelInterface = new VOUCHER_ModelInterface(userContext);
            voucherReadModelInterface = new VOUCHER_ReadModelInterface(userContext);
            this.deliveryReadModelInterface = deliveryReadModelInterface;
        }

        public void Apply(ServiceOrderVoucher voucher)
        {
            try
            {
                voucherInfo = voucherReadModelInterface.GetActiveVoucher(voucher.VoucherOrder.VoucherCode);
                if (voucherInfo == null)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_ORDER_VOUCHER_APPLYFAILURE.AddPar("voucher not found"));
                }

                voucherDiscount = voucherReadModelInterface.GetVoucherDiscount(voucher.VoucherOrder);
                if (voucherDiscount.DiscountFailedReason.HasValue || voucherDiscount.DiscountItems?.Any(item => !item.DiscountItemFailedReason.HasValue) != true)
                {
                    if (voucherDiscount.DiscountFailedReason.HasValue)
                    {
                        throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_ORDER_VOUCHER_APPLYFAILURE.AddPar($"{voucherDiscount.DiscountFailedReason} ({voucherDiscount.DiscountMessage})"));
                    }

                    if (voucherDiscount.DiscountItems?.Count > 0)
                    {
                        throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_ORDER_VOUCHER_APPLYFAILURE.AddPar(string.Join(", ", voucherDiscount.DiscountItems.Select(item => $"{item.DiscountItemFailedReason} ({item.DiscountMessage})").Distinct())));
                    }

                    throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_ORDER_VOUCHER_APPLYFAILURE.AddPar("unknown"));
                }

                if (string.IsNullOrWhiteSpace(voucherDiscount.VoucherCampaign))
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_ORDER_VOUCHER_APPLYFAILURE.AddPar("voucher has no campaign assigned"));
                }

                voucherCampaign = deliveryReadModelInterface.GetFiberServiceDiscountVoucherCampaigns(voucherDiscount.VoucherCampaign).SingleOrDefault();
                if (voucherCampaign?.DiscountContext == null)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_ORDER_VOUCHER_APPLYFAILURE.AddPar($"discount context for campaign {voucherDiscount.VoucherCampaign} not found"));
                }
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_ORDER_VOUCHER_APPLYFAILURE.AddPar("exception"), ex);
            }

            Voucher = voucher;
            NormalizedVoucherCode = voucherInfo.Code;
            DiscountContext = voucherCampaign.DiscountContext;
        }

        public void RegisterUsage()
        {
            var useId = Guid.NewGuid();

            try
            {
                voucherUseResult = voucherModelInterface.CreateVoucherDiscountUsed(new DTO.Voucher.VoucherDiscountUsed
                {
                    VoucherID = voucherDiscount.VoucherID,
                    VoucherVersion = voucherDiscount.VoucherVersion,
                    UseID = useId,
                    Order = Voucher.VoucherOrder
                });
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_ORDER_VOUCHER_USAGEFAILURE.AddPar(useId.ToString(), "exception"), ex);
            }

            if (voucherUseResult.DiscountUsedFailedReason.HasValue)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_ORDER_VOUCHER_USAGEFAILURE.AddPar(useId.ToString(), $"{voucherUseResult.DiscountUsedFailedReason} ({voucherUseResult.DiscountUsedMessage})"));
            }
        }

        public void RevertUsage()
        {
            if (voucherUseResult == null || voucherUseResult.DiscountUsedFailedReason.HasValue) return;

            try
            {
                voucherModelInterface.DeleteVoucherDiscountUsed(new DTO.Voucher.VoucherDiscountUsedDeletion
                {
                    UseID = voucherUseResult.UseID
                });
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_ORDER_VOUCHER_REVERTFAILURE.AddPar(voucherUseResult.UseID.ToString()), ex);
            }
        }
    }
}