using DTO = Aruba.Business.DTO;
using Aruba.Interfaces.ReadModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.Interfaces.Common;

namespace Aruba.Workflow.ESecurity.Helpers
{
    public class VoucherUtilities
    {
        private UserContext _userContext;
        private VOUCHER_ReadModelInterface _voucher_ReadModelInterface;
        private Aruba.Interfaces.Model.VOUCHER_ModelInterface _voucher_ModelInterface;

        public VoucherUtilities(UserContext userContext)
        {
            _userContext = userContext;
            _voucher_ReadModelInterface = new VOUCHER_ReadModelInterface(_userContext);
            _voucher_ModelInterface = new Aruba.Interfaces.Model.VOUCHER_ModelInterface(_userContext);
        }

        public GetVoucherDiscountItemsResponse GetVoucherDiscountItems(string voucherCode, string productFamilyCode, string purchaseTypeCode, List<DTO.ArubaOrderItem> items, List<DTO.Voucher.Order.OrderItem> voucherItems = null)
        {
            var resultItems = new List<DTO.ArubaOrderItem>();
            DTO.Voucher.VoucherDiscountUsed postVoucherDiscountUsedRequest = null;

            if (!string.IsNullOrWhiteSpace(voucherCode))
            {
                var orderIds = items.Select(o => o.OrderID).Distinct().ToList();
                if (orderIds.Any())
                {
                    var firstOrderId = orderIds.FirstOrDefault();
                    int? salesAreaId = items.FirstOrDefault().SaleAreaID;

                    var voucherRequest = new DTO.Voucher.Order()
                    {
                        Code = firstOrderId.ToString(),
                        CompanyCode = _userContext.CompanyCode,
                        SalesAreaCode = salesAreaId.ToString(),
                        Username = _userContext.UserName,
                        VoucherCode = voucherCode,
                        Items = new List<DTO.Voucher.Order.OrderItem>()
                    };

                    if(voucherItems == null || !voucherItems.Any())
                    {
                        //Get All orders
                        foreach (var orderId in orderIds)
                        {
                            var currentOrderItems = items.Where(i => i.OrderID == orderId).ToList();
                            if (currentOrderItems.Any())
                            {
                                //int? salesAreaId = currentOrderItems.FirstOrDefault().SaleAreaID;
                                voucherRequest.Items.AddRange(currentOrderItems.Select((i, index) => new DTO.Voucher.Order.OrderItem()
                                {
                                    Amount = GetUnitPrice(i.Price, i.Duration), //Apply discount only for the first mounth
                                    Code = i.ItemsID.HasValue ? "I" + i.ItemsID.ToString() : "I" + (index + 1),// + article.Attributes.Where(x => x.Key == "IDITEM").First().Value, TODO
                                    ArticleCode = i.ArticleID.ToString(), //article.ProductID.ToString(),
                                    IsPromotionalArticle = false,
                                    MetadataItems = null,
                                    ProductFamilyCode = productFamilyCode,
                                    PurchaseTypeCode = purchaseTypeCode,
                                    VAT = 0 // vatRate                                
                                }).ToList());
                            }
                        }
                    }
                    else
                    {
                        voucherRequest.Items = voucherItems;
                    }

                    var voucherDiscount = _voucher_ReadModelInterface.GetVoucherDiscount(voucherRequest);

                    if (voucherDiscount != null && voucherDiscount.DiscountAmount>0)
                    {

                        var voucherUseId = Guid.NewGuid();
                        postVoucherDiscountUsedRequest = new DTO.Voucher.VoucherDiscountUsed()
                        {
                            Order = voucherRequest,
                            UseID = voucherUseId,
                            VoucherID = voucherDiscount.VoucherID,
                            VoucherVersion = voucherDiscount.VoucherVersion
                        };

                        //var voucherResult = voucher_ModelInterface.CreateVoucherDiscountUsed(postVoucherDiscountUsedRequest);


                        var pilotItem = items.FirstOrDefault();

                        resultItems.Add(new DTO.ArubaOrderItem()
                        {
                            OrderID = firstOrderId,
                            AnagFatID = pilotItem.AnagFatID,
                            ArticleID = voucherDiscount.DiscountArticleCode.ToInt(),
                            Price = -voucherDiscount.DiscountAmount,
                            Duration = 0,
                            FuturePrice = null,
                            LinkID = voucherDiscount.VoucherID, //pilotItem.LinkID,
                            SaleAreaID = pilotItem.SaleAreaID,
                            TableNameLink = "ArubaVoucher.Voucher", //pilotItem.TableNameLink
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

            return new GetVoucherDiscountItemsResponse()
            {
                OrderItems = resultItems,
                VoucherUsed = postVoucherDiscountUsedRequest
            };
        }

        private decimal GetUnitPrice(decimal? price, int? duration)
        {
            if (price.HasValue)
            {
                if ((duration ?? 0) > 0)
                {
                    return price.Value / (duration.Value / 12);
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

        public GetVoucherDiscountItemResponse GetVoucherDiscountItem(string voucherCode, string productFamilyCode, string purchaseTypeCode, List<DTO.ArubaOrderItem> items, int orderId, List<DTO.Voucher.Order.OrderItem> voucherItems = null)
        {
            var discountItemsResponse = GetVoucherDiscountItems(voucherCode, productFamilyCode, purchaseTypeCode, items, voucherItems);
            if (discountItemsResponse != null && discountItemsResponse.OrderItems.Any())
            {
                var totalDiscountAmount = discountItemsResponse.OrderItems.Sum(i => i.Price);
                var result = discountItemsResponse.OrderItems.FirstOrDefault(d => d.OrderID == orderId);
                if (result == null)
                {
                    result = discountItemsResponse.OrderItems.FirstOrDefault();
                }
                result.OrderID = orderId;
                result.Price = totalDiscountAmount;
                return new GetVoucherDiscountItemResponse() {
                    OrderItem = result,
                    VoucherUsed = discountItemsResponse.VoucherUsed
                };
            }else
            {
                return null;
            }
            
        }        

    }

    public class GetVoucherDiscountItemResponse
    {
        public DTO.ArubaOrderItem OrderItem { get; set; }
        public DTO.Voucher.VoucherDiscountUsed VoucherUsed { get; set; }
    }

    public class GetVoucherDiscountItemsResponse
    {
        public List<DTO.ArubaOrderItem> OrderItems { get; set; }
        public DTO.Voucher.VoucherDiscountUsed VoucherUsed { get; set; }
    }

}
