using Aruba.Interfaces.Model;
using ReadModel = Aruba.Business.ReadModel;
using DTO = Aruba.Business.DTO;
using System;
using System.Configuration;
using Aruba.Interfaces.ReadModel;
using Aruba.Interfaces.Common;
using System.Collections.Generic;
using System.Linq;
using Aruba.MessageBrokerSystem.Entities;

namespace Aruba.Workflow.ArubaWF.DcServices.MyDatacenter
{
    public class MyDatacenterOrderHelper
    {
        private readonly TECHNO_COMM_ModelInterface _technoCommModelInterface;
        private readonly TECHNO_COMM_ReadModelInterface _technoCommReadModelInterface;
        private readonly COMM_ReadModelInterface _commReadModelInterface;
        private readonly TECHNO_SERV_ReadModelInterface _technoServReadModelInterface;
        public MyDatacenterOrderHelper(TECHNO_COMM_ModelInterface technoCommModelInterface, TECHNO_COMM_ReadModelInterface technoCommReadModelInterface, COMM_ReadModelInterface commReadModelInterface, TECHNO_SERV_ReadModelInterface technoServReadModelInterface)
        {
            _technoCommModelInterface = technoCommModelInterface;
            _commReadModelInterface = commReadModelInterface;
            _technoCommReadModelInterface = technoCommReadModelInterface;
            _technoServReadModelInterface = technoServReadModelInterface;
        }

        public int InsertOrder(int articleID, int customerID, string paymentType, int? currencyID, string ipAddress, DateTime? orderDate, int? rivAna, string vatRateCode)
        {
            int result;

            var newOrder = new DTO.ArubaOrder()
            {
                ArticleID = articleID,
                CustomerID = customerID,
                PaymentType = (string.IsNullOrEmpty(paymentType)) ? null : paymentType,
                CurrencyID = currencyID,
                IpAddress = (string.IsNullOrEmpty(ipAddress)) ? "0.0.0.0" : ipAddress,
                OrderDate = (orderDate.HasValue) ? orderDate.Value : DateTime.Now,
                RivAna = rivAna,
                VatRateCode = vatRateCode
            };

            var insertOrderResult = _technoCommModelInterface.InsertOrder(newOrder);
            result = insertOrderResult.ReturnValue;

            return result;
        }

        public DTO.ArubaOrderItem GenerateItem(int articleID, decimal totalPrice, int duration, int orderId, int serviceId, int? anagraphicID, int salesAreaID, string tableNameLink, int? paymentID, bool renew = false, decimal? futurePrice = null)
        {
            DTO.ArubaOrderItem result;

            result = new DTO.ArubaOrderItem()
            {
                OrderID = orderId,
                ArticleID = articleID,
                Price = totalPrice,
                Duration = duration,
                FuturePrice = futurePrice,
                LinkID = serviceId,
                SaleAreaID = salesAreaID,
                TableNameLink = tableNameLink,
                AnagFatID = anagraphicID,
                AnagraphicCode = 0,
                Quantity = 1,
                DismissFlag = false,
                EvadedFlag = false,
                Renew = renew ? 1 : 0,
                InvoiceClosedFlag = false,
                ModifyType = 0,
                SaleTypeID = renew ? 2 : 1,
                LooseCreditFlag = false,
                PaymentTypeId = paymentID,
                ConversionTypeId = 0
            };

            return result;
        }

        public int? InsertOrderItem(DTO.ArubaOrderItem item)
        {
            int? result = null;

            var insertItemResult = _technoCommModelInterface.InsertItem(item);
            result = insertItemResult.ReturnValue;

            return result;
        }

        public ApplyVoucherResult ApplyVoucher(UserContext userContext, string voucherCode, int orderID, string productFamilyCode, DTO.ArubaOrderItem item, List<ReadModel.DiscountApplied> discountsApplied = null, string rootServerCategory = "", string purchaseTypeCode = "2")
        {
            decimal totalDiscountOrder = 0;
            var items = new List<DTO.ArubaOrderItem>() { item };

            var voucherUtilities = new Common.VoucherUtilities(userContext);
            var orderItems = new List<Business.DTO.ArubaOrderItem>();
            var discountItemResult = voucherUtilities.GetVoucherDiscountItem(voucherCode, productFamilyCode, purchaseTypeCode, rootServerCategory, items, discountsApplied, orderID);

            var discountItem = discountItemResult.OrderItem;

            if (discountItem != null && discountItem.Price != 0)
            {
                var insertResult = _technoCommModelInterface.InsertItem(discountItem);
                totalDiscountOrder = -(discountItem.Price ?? 0);
            }

            return new ApplyVoucherResult
            {
                TotalDiscountOrder = totalDiscountOrder,
                VoucherUsed = discountItemResult.VoucherUsed
            };
        }

        public string GetVatRateCode(UserContext userContext)
        {
            ReadModel.VatRateMOSSInternal vatRate;
            if (!string.IsNullOrEmpty(ConfigurationManager.AppSettings["UseVatMOSS"]) && ConfigurationManager.AppSettings["UseVatMOSS"] == "true" && (userContext != null && userContext.IDAnagraficaTechnorail.HasValue))
            {
                vatRate = _commReadModelInterface.GetVatRateForCustomer(userContext.IDAnagraficaTechnorail.Value.ToString());
            }
            else
            {
                vatRate = _commReadModelInterface.GetMOSSVatRateDefault();
            }

            return vatRate.VatRateCode;
        }

        public ReadModel.TechnorailArticleInfo GetTechnorailArticle(string productCode)
        {
            ReadModel.TechnorailArticleInfo result = null;
            var articleID = _commReadModelInterface.GetTechnorailArticleIdByCommSysProductCode(productCode);

            if (articleID.HasValue)
            {
                result = _technoCommReadModelInterface.GetArticleInfo(articleID.Value);
            }

            return result;
        }

        public ReadModel.TechnorailArticleInfo GetTechnorailArticle(int articleId)
        {
            ReadModel.TechnorailArticleInfo result = null;
            result = _technoCommReadModelInterface.GetArticleInfo(articleId);

            return result;
        }


        ///*** FUNZIONE PER IL CALCOLO DEL TOTALE (COMPRESO DI CONGUAGLIO) DELL'ITEM DA AGGIUNGERE ALL' ORDINE***
        public decimal CalculateTotalPriceWithAdjustment(decimal requestedArticlePrice, decimal existingdArticlePrice, DateTime existingdItemExpirationDate, int orderDuration)
        {
            decimal result = 0;
            var missingMonths = GetMissingMonthsToExpirationDate(existingdItemExpirationDate);
            var priceDifference = requestedArticlePrice - existingdArticlePrice;

            //if new article costs less then the previous, something went wrong => setting as no price difference:
            priceDifference = priceDifference > 0 ? priceDifference : 0;

            //upgrade: multiplicating the price adjustment until the old order expiration (in months):
            result = priceDifference * missingMonths;

            if (orderDuration > 0)
            {
                //upgrade+renewal: adding new article price price
                result += (requestedArticlePrice * orderDuration);
            }

            return result;
        }

        public int GetMissingMonthsToExpirationDate(DateTime expirationDate, int renewalTheresold = 1)
        {
            int missingMonths = 0;

            var dayToExpiring = (double)expirationDate.Subtract(DateTime.UtcNow.Date).TotalDays; 
            if (dayToExpiring > 0)
            {
                if (dayToExpiring > renewalTheresold)
                {
                    double missingMonthDbl = dayToExpiring / 30;
                    if (missingMonthDbl - ((int)missingMonthDbl) <= 0.5)
                    {
                        missingMonths = (int)missingMonthDbl;
                    }
                    else
                    {
                        missingMonths = (int)missingMonthDbl + 1;
                    }
                }
            }

            return missingMonths;
        }

        public int GetMissingMonthsToExpirationDate(DateTime startDate, DateTime endDate, int renewalTheresold = 1)
        {
            int missingMonths = 0;

            var dayToExpiring = (double)endDate.Subtract(startDate).TotalDays;

            if (dayToExpiring > 0)
            {
                if (dayToExpiring > renewalTheresold)
                {
                    double missingMonthDbl = dayToExpiring / 30;
                    if (missingMonthDbl - ((int)missingMonthDbl) <= 0.5)
                    {
                        missingMonths = (int)missingMonthDbl;
                    }
                    else
                    {
                        missingMonths = (int)missingMonthDbl + 1;
                    }
                }
            }

            return missingMonths;
        }

        public int? GetCustomerID(int? loginID)
        {
            int? result = null;

            if (loginID.HasValue)
            {
                var login = _technoServReadModelInterface.GetLoginNameByLoginIds(new List<int>() { loginID.Value }).FirstOrDefault();
                if (login != null)
                {
                    result = login.IdAnagrafica;
                }
            }
            else
            {
                throw new WorkflowOperationException(MessageCodesMyDatacenter.ERR_MYDC_IDLOGIN_MISSING);
            }

            return result;
        }

        public class ApplyVoucherResult
        {
            public decimal TotalDiscountOrder { get; set; }
            public DTO.Voucher.VoucherDiscountUsed VoucherUsed { get; set; }
        }

        /// <summary>
        /// Returns the max discount rate to be applied the whole order linked to any products specified by a list of product-codes
        /// </summary>
        /// <param name="singlePricelistAllDiscounts">List of discounts from which get retrieved the discount rate</param>
        /// <param name="productCodes">list of product-codes eventually linked to discounts</param>
        /// <param name="orderDuration"></param>
        /// <param name="context"></param>
        /// <param name="isRenewal"></param>
        /// <returns> <see cref="ReadModel.DiscountOrder"/> - fields: ProductCodeDiscount and DiscountRate</returns>
        /// <remarks>List of discounts from which get retrieved the discount rate must belong to a given pricelist.</remarks>
        public ReadModel.DiscountOrder GetMaxDiscountRateOnOrder(List<ReadModel.Discount> singlePricelistAllDiscounts, List<string> productCodes, int orderDuration, string context, bool isRenewal)
        {
            var pricingTypeId = isRenewal ? 3 : 2;

            //get discount with max DiscountRate into a list of articles
            return singlePricelistAllDiscounts
                .Where(d => d.ApplyToOrder == true && d.PricingTypeID == pricingTypeId && (d.Context == null || (d.Context ?? "") == (context ?? ""))
                       && productCodes.Any(pc => pc == d.ProductCode) && d.DiscountRate.HasValue && d.DiscountRate.Value > 0
                       && d.FromDuration <= orderDuration && (d.ToDuration == null || d.ToDuration >= orderDuration))
                .OrderByDescending(d => d.DiscountRate)
                .Select(d => new ReadModel.DiscountOrder
                {
                    DiscountRate = d.DiscountRate,
                    ProductCodeDiscount = d.ProductCodeDiscount
                }).FirstOrDefault();
        }

        /// <summary>
        /// Inserts the item related to the discount on the entire order into the database and sets the DiscountsApplied property of orderResult
        /// </summary>
        /// <param name="customerId"></param>
        /// <param name="orderResult"></param>
        /// <param name="orderItemsInserted"></param>
        /// <param name="discountOnOrder"></param>
        /// <param name="discountAmount"></param>
        /// <returns>the discount item entered into db</returns>
        /// <remarks>It is important that the orderResult parameter is not null and that its OrderID and ServiceID properties are set.</remarks>
        public DTO.ArubaOrderItem InsertItemForDiscountOnOrder(int customerId, ReadModel.DcServiceOrderResult orderResult, ReadModel.DiscountOrder discountOnOrder, decimal discountAmount, int salesTypeId)
        {
            List<ReadModel.DiscountApplied> discountsApplied = null;

            var discountItem = InsertItemForDiscountOnOrder(orderResult.OrderID, orderResult.ServiceID.Value, customerId, ref discountsApplied, discountOnOrder, discountAmount, salesTypeId);

            orderResult.DiscountsApplied = discountsApplied;

            return discountItem;
        }


        /// <summary>
        /// Inserts the item related to the discount on the entire order into the db and sets the list of DiscountApplied items
        /// </summary>
        /// <param name="customerId"></param>
        /// <param name="orderResult"></param>
        /// <param name="orderItemsInserted"></param>
        /// <param name="discountOnOrder"></param>
        /// <param name="discountAmount"></param>
        /// <returns>the discount item entered into db</returns>
        public DTO.ArubaOrderItem InsertItemForDiscountOnOrder(int orderId, int serviceId, int customerId, ref List<ReadModel.DiscountApplied> discountsApplied, ReadModel.DiscountOrder discountOnOrder, decimal discountAmount, int salesTypeId)
        {
            var articlesDict = _commReadModelInterface.GetProductTechnorailMappingArticleIDs(new List<string>() { discountOnOrder.ProductCodeDiscount }).FirstOrDefault();
            if (articlesDict.Value > 0)
            {
                var insertedItem = InsertItem(orderId, articlesDict.Value, 6, customerId, -discountAmount, null, 0, 1, serviceId, 0, salesTypeId);

                var discountProd = _commReadModelInterface.GetProductFromTechnorailArticleId(articlesDict.Value);

                if (discountsApplied == null)
                {
                    discountsApplied = new List<ReadModel.DiscountApplied>();
                }

                discountsApplied.Add(new ReadModel.DiscountApplied()
                {
                    IsTotalDiscount = true,
                    DiscountAmount = discountAmount,
                    DiscountArticleId = articlesDict.Value,
                    DiscountProductName = discountProd.ProductName,
                });

                return insertedItem;
            }

            return null;
        }

        /// <summary>
        /// Insert order items into technorail database
        /// </summary>
        /// <remarks>This method is actually used only by <see cref="OPSaveOrdersServer"/> class and to insert discounts items (for all services) into db </remarks>
        public DTO.ArubaOrderItem InsertItem(int orderID, int articleId, int salesAreaId, int customerID, decimal price, decimal? futurePrice, int duration, int quantity, int serviceId, int isRenew, int salestypeId, int? orderedPackageId = null)
        {
            var orderItem = new DTO.ArubaOrderItem()
            {
                OrderID = orderID,
                ArticleID = articleId,
                Price = price,
                Duration = duration,
                FuturePrice = futurePrice,
                LinkID = serviceId,
                SaleAreaID = salesAreaId,
                TableNameLink = null,  
                AnagFatID = customerID,//TODO 04 ciro: InsertItem - verificare il valore impostato in AnagFatID e customerID sia lo stesso o vari (casi server/servizi....)
                AnagraphicCode = 0,
                Quantity = quantity,
                DismissFlag = false,
                EvadedFlag = false,
                Renew = isRenew,
                InvoiceClosedFlag = false,
                ModifyType = 0,
                SaleTypeID = salestypeId,
                LooseCreditFlag = false,
                //PaymentTypeId = null
                ConversionTypeId = 0,
                OrderedPackageID = orderedPackageId,
            };

            var res = _technoCommModelInterface.InsertItem(orderItem);
            orderItem.ItemsID = res.ReturnValue;

            return orderItem;
        }
    }
}
