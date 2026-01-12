using DTO = Aruba.Business.DTO;
using Aruba.Interfaces.ReadModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.Interfaces.Common;
using Aruba;

namespace Aruba.Workflow.ArubaWF.DcServices.Common
{
    class VoucherUtilities
    {
        private UserContext _userContext;
        public VoucherUtilities(UserContext userContext)
        {
            _userContext = userContext;
        }

        public GetVoucherDiscountItemsResponse GetVoucherDiscountItems(string voucherCode, string productFamilyCode, string purchaseTypeCode,string rootServerCategory, List<DTO.ArubaOrderItem> items, List<Business.ReadModel.DiscountApplied> discountsApplied)
        {
            var voucher_ReadModelInterface = new VOUCHER_ReadModelInterface(_userContext);

            var resultItems = new List<DTO.ArubaOrderItem>();
            var postVoucherDiscountUsedRequests = new List<DTO.Voucher.VoucherDiscountUsed>();
            if (!string.IsNullOrWhiteSpace(voucherCode))
            {
                var orderIds = items.Select(o => o.OrderID).Distinct().ToList();
                if (orderIds.Any())
                {
                    //Get All orders
                    foreach (var orderId in orderIds)
                    {
                        var currentOrderItems = items.Where(i => i.OrderID == orderId).ToList();
                        if (currentOrderItems.Any())
                        {
                            int? salesAreaId = currentOrderItems.FirstOrDefault().SaleAreaID;

                            var voucherRequest = new DTO.Voucher.Order()
                            {
                                Code = orderId.ToString(),
                                CompanyCode = _userContext.CompanyCode,
                                SalesAreaCode = salesAreaId.ToString(),
                                Username = _userContext.UserName,
                                VoucherCode = voucherCode,                                
                                Items = currentOrderItems.Select((i, index) => new DTO.Voucher.Order.OrderItem()
                                {
                                    Amount = (i.Price ?? 0) - GetDiscountAmount(discountsApplied,i.ArticleID),
                                    Code = "I" + i.ItemsID,
                                    ArticleCode = i.ArticleID.ToString(), 
                                    IsPromotionalArticle = false,//discountsApplied != null && discountsApplied.Any(da=>(da.DiscountArticleId == i.ArticleID) && (da.DiscountAmount>0)), RIMOSSO PER VOUCHER SERVER CON FEES
                                    MetadataItems = null,
                                    Duration = i.Duration,
                                    ProductFamilyCode = productFamilyCode,
                                    PurchaseTypeCode = purchaseTypeCode,
                                    VAT = 0                                
                                }).ToList()
                            };

                            if (!string.IsNullOrWhiteSpace(rootServerCategory))
                            {
                                voucherRequest.Items.ForEach(i =>
                                    i.MetadataItems = new List<Business.DTO.Voucher.Order.OrderItem.VoucherMetadataItem>() {
                                        new Business.DTO.Voucher.Order.OrderItem.VoucherMetadataItem()
                                        {
                                            Item = rootServerCategory
                                        }
                                    });
                            }

                            var voucherDiscount = voucher_ReadModelInterface.GetVoucherDiscount(voucherRequest);

                            if (voucherDiscount != null)
                            {
                                //var postVoucherDiscountUsedRequest = voucher_ModelInterface.MapToReadModelUsedVoucherDiscount(new DTO.Voucher.VoucherDiscountUsed {
                                var postVoucherDiscountUsedRequest = new DTO.Voucher.VoucherDiscountUsed {
                                    Order = voucherRequest,
                                    VoucherID = voucherDiscount.VoucherID,
                                    VoucherVersion = voucherDiscount.VoucherVersion
                                };
                                postVoucherDiscountUsedRequests.Add(postVoucherDiscountUsedRequest);

                                var pilotItem = currentOrderItems.FirstOrDefault();

                                resultItems.Add(new DTO.ArubaOrderItem()
                                {
                                    OrderID = orderId,
                                    AnagFatID = pilotItem.AnagFatID,
                                    ArticleID = voucherDiscount.DiscountArticleCode.ToInt(),
                                    Price = -voucherDiscount.DiscountAmount,
                                    Duration = 0,
                                    FuturePrice = null,
                                    LinkID = pilotItem.LinkID,
                                    SaleAreaID = pilotItem.SaleAreaID,
                                    TableNameLink = pilotItem.TableNameLink,
                                    AnagraphicCode = pilotItem.AnagraphicCode,
                                    Quantity = 1,
                                    DismissFlag = false,
                                    EvadedFlag = false,
                                    Renew = 0,
                                    InvoiceClosedFlag = true,
                                    ModifyType = 0,
                                    SaleTypeID = 2,
                                    LooseCreditFlag = false,
                                    PaymentTypeId = null
                                });
                            }
                        }
                    }
                }
            }

            return new GetVoucherDiscountItemsResponse()
            {
                OrderItems = resultItems,
                VouchersUsed = postVoucherDiscountUsedRequests
            };
        }

        private decimal GetDiscountAmount(List<Business.ReadModel.DiscountApplied> discountsApplied, int? articleId)
        {
            if (!articleId.HasValue || discountsApplied == null)
            {
                return 0;
            }

            var discountItem = discountsApplied.FirstOrDefault(da => (da.DiscountedArticleId == articleId && !da.DiscountArticleId.HasValue));  //Escluso sconto voucher fee se è già applicato
            if (discountItem != null)
            {
                return discountItem.DiscountAmount;
            }else
            {
                return 0;
            }
        }

        private decimal GetUnitPrice(decimal? price, int? duration)
        {
            if (price.HasValue)
            {
                if ((duration ?? 0) > 0)
                {
                    return price.Value / (duration.Value);
                }
                else
                {
                    return price.Value;
                }
            }
            else
            {
                return 0;
            }
        }

        public GetVoucherDiscountItemResponse GetVoucherDiscountItem(string voucherCode, string productFamilyCode, string purchaseTypeCode, string rootServerCategory, List<DTO.ArubaOrderItem> items, List<Business.ReadModel.DiscountApplied> discountsApplied, int orderId)
        {
            //retrieve all discount-Items for a given multi-order (one for each single order)
            var discountItemsResult = GetVoucherDiscountItems(voucherCode, productFamilyCode, purchaseTypeCode,rootServerCategory, items, discountsApplied);
            var discountItems = discountItemsResult.OrderItems;
            if (discountItems.Any())
            {
                var totalDiscountAmount = discountItems.Sum(i => i.Price);
                
                //select a given discount-Item by its orderId
                var discountItem = discountItems.FirstOrDefault(d => d.OrderID == orderId);
                if (discountItem == null) {
                    discountItem = discountItems.FirstOrDefault();
                }
                discountItem.OrderID = orderId;
                discountItem.Price = totalDiscountAmount;
                return new GetVoucherDiscountItemResponse()
                {
                    OrderItem = discountItem,
                    VoucherUsed = discountItemsResult.VouchersUsed.FirstOrDefault(v => v.Order.Code == orderId.ToString())
                };
            }
            else
            {
                return null;
            }
        }


        /// <summary>
        /// Convert a dto VoucherDiscountUsed into a readmodel UsedVoucherDiscount
        /// </summary>
        /// <param name="source"></param>
        public Aruba.Business.ReadModel.Voucher.UsedVoucherDiscount MapToReadModelUsedVoucherDiscount(Aruba.Business.DTO.Voucher.VoucherDiscountUsed source)
        {
            return _MapToReadModelUsedVoucherDiscount(source);
        }

        /// <summary>
        /// Convert a readmodel UsedVoucherDiscount into a dto VoucherDiscountUsed
        /// </summary>
        /// <param name="source"></param>
        public Aruba.Business.DTO.Voucher.VoucherDiscountUsed MapToDTOVoucherDiscountUsed(Business.ReadModel.Voucher.UsedVoucherDiscount source)
        {
            return _MapToDTOVoucherDiscountUsed(source);
        }


        /// <summary>
        /// Convert a dto VoucherDiscountUsed into a readmodel UsedVoucherDiscount
        /// </summary>
        /// <param name="source"></param>
        /// <returns></returns>
        public static Aruba.Business.ReadModel.Voucher.UsedVoucherDiscount _MapToReadModelUsedVoucherDiscount(Aruba.Business.DTO.Voucher.VoucherDiscountUsed source)
        {

            if (source == null) return null;

            return new Aruba.Business.ReadModel.Voucher.UsedVoucherDiscount()
            {
                UseID = source.UseID,
                VoucherID = source.VoucherID,
                VoucherVersion = source.VoucherVersion,
                Order = new Aruba.Business.ReadModel.Voucher.VoucherOrder
                {
                    Code = source.Order.Code,
                    CompanyCode = source.Order.CompanyCode,
                    Username = source.Order.Username,
                    SalesAreaCode = source.Order.SalesAreaCode,
                    VoucherCode = source.Order.VoucherCode,
                    Items = source.Order.Items.Select(item => new Aruba.Business.ReadModel.Voucher.VoucherOrder.OrderItem
                    {
                        Code = item.Code,
                        ProductCode = item.ProductCode,
                        ProductFamilyCode = item.ProductFamilyCode,
                        PurchaseTypeCode = item.PurchaseTypeCode,
                        Duration = item.Duration,
                        ArticleCode = item.ArticleCode,
                        IsPromotionalArticle = item.IsPromotionalArticle,
                        Amount = item.Amount,
                        VAT = item.VAT,
                        MetadataItems = item.MetadataItems?.Select(metaItem => new Aruba.Business.ReadModel.Voucher.VoucherOrder.OrderItem.VoucherMetadataItem
                        {
                            Item = metaItem?.Item
                        })?.ToList()
                    }).ToList()
                }
            };
        }


        /// <summary>
        /// Convert a readmodel UsedVoucherDiscount into a dto VoucherDiscountUsed
        /// </summary>
        /// <param name="source"></param>
        /// <returns></returns>
        public static Aruba.Business.DTO.Voucher.VoucherDiscountUsed _MapToDTOVoucherDiscountUsed(Business.ReadModel.Voucher.UsedVoucherDiscount source)
        {

            if (source == null) return null;

            return new Aruba.Business.DTO.Voucher.VoucherDiscountUsed()
            {
                UseID = source.UseID,
                VoucherID = source.VoucherID,
                VoucherVersion = source.VoucherVersion,
                Order = new Aruba.Business.DTO.Voucher.Order
                {
                    Code = source.Order.Code,
                    CompanyCode = source.Order.CompanyCode,
                    Username = source.Order.Username,
                    SalesAreaCode = source.Order.SalesAreaCode,
                    VoucherCode = source.Order.VoucherCode,
                    Items = source.Order.Items.Select(item => new Aruba.Business.DTO.Voucher.Order.OrderItem
                    {
                        Code = item.Code,
                        ProductCode = item.ProductCode,
                        ProductFamilyCode = item.ProductFamilyCode,
                        PurchaseTypeCode = item.PurchaseTypeCode,
                        Duration = item.Duration,
                        ArticleCode = item.ArticleCode,
                        IsPromotionalArticle = item.IsPromotionalArticle,
                        Amount = item.Amount,
                        VAT = item.VAT,
                        MetadataItems = item.MetadataItems?.Select(metaItem => new Aruba.Business.DTO.Voucher.Order.OrderItem.VoucherMetadataItem
                        {
                            Item = metaItem?.Item
                        })?.ToList()
                    }).ToList()
                }
            };
        }

    }

    public class GetVoucherDiscountItemResponse
    {
        public DTO.ArubaOrderItem OrderItem { get; set; } //Discount voucher order item
        public DTO.Voucher.VoucherDiscountUsed VoucherUsed { get; set; } //Details related to the used voucher for logging and counting purposes
    }

    public class GetVoucherDiscountItemsResponse
    {
        public List<DTO.ArubaOrderItem> OrderItems { get; set; } //List of order items with discount vouchers from various orders (if different discount vouchers are used for different orders)
        public List<DTO.Voucher.VoucherDiscountUsed> VouchersUsed { get; set; } //List of used vouchers
    }

}
