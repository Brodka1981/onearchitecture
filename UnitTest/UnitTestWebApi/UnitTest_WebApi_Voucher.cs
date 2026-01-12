using System;
using Aruba.WebApi.Voucher.Controllers.Voucher;
using Aruba.Business.DTO.Voucher;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Net.Http;
using System.Collections.Generic;
using static Aruba.Business.DTO.Voucher.Order;
using Aruba.Interfaces.Common;
using Aruba.Interfaces.Model;

namespace UnitTestWebApi
{
    [TestClass]
    public class UnitTest_WebApi_Voucher : UnitTest_WebApi_Base<VoucherController>
    {

        [TestMethod]
        public void Voucher_Life()
        {

            // Configure controller
            ConfigureController(HttpMethod.Get, "PostVoucherGeneration");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest();

            // -------------------------------------------------------
            // PostVoucherGeneration

            VoucherMetadataRule metadataRule = new VoucherMetadataRule()
            {
                Allow = true,
                MetadataCode = ".it",
                CompanyCode = "ARUBA"
            };

            var voucherGeneration = new VoucherGeneration()
            {
                AllowOnlyCompanyRules = false,
                AllowOnlyProductFamilyRules = false,
                AllowOnlySalesAreaRules = false,
                AllowOnlyValidityRangeRules = false,
                AllowPromotionalArticles = false,
                AllowOnlyMetadataRules = true,
                // Code = "GIORGINO SCONTICINO",
                CompanyRules = null,
                DiscountArticleCode = "DiscountArticleCode",
                DiscountValue = 5m,
                ExternalCode = "ORD.123.1",
                ValidityRangeRules = null,
                // LoginRules = loginRules,
                ProductFamilyRules = null,
                SalesAreaRules = null,
                MetadataRules = new List<VoucherMetadataRule>(),
                ArticleRules = new List<VoucherArticleRule>(),
                MaxNumberOfUses = 10,
                SameLoginMaxNumberOfUses = 1,
                ApplyOnlyOnFirstDiscountable = true
                // Notification = notification,
            };

            voucherGeneration.MetadataRules.Add(metadataRule);

            voucherGeneration.ArticleRules.Add(new VoucherArticleRule(){ Allow=true, ArticleCode="58", CompanyCode="Aruba"});

           



            var apiResponse = Controller.PostVoucherGeneration(voucherGeneration);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);

            // -------------------------------------------------------
            Order.OrderItem.VoucherMetadataItem metaItem = new Order.OrderItem.VoucherMetadataItem() { Item = ".it" };
            List<Order.OrderItem.VoucherMetadataItem> list = new List<Order.OrderItem.VoucherMetadataItem>();
            list.Add(metaItem);
            // GetVoucherDiscount
            var orderItem1 = new Order.OrderItem
            {
                Code = Guid.NewGuid().ToString(),

                ProductFamilyCode = Guid.NewGuid().ToString(),
                ArticleCode = "58",
                PurchaseTypeCode = Guid.NewGuid().ToString(),
                Amount = 15.66m,
                VAT = 0.22m,
                IsPromotionalArticle = true,
                MetadataItems = list
            };

            var orderItem2 = new Order.OrderItem
            {
                Code = Guid.NewGuid().ToString(),

                ProductFamilyCode = Guid.NewGuid().ToString(),
                ArticleCode = "533",
                PurchaseTypeCode = Guid.NewGuid().ToString(),
                Amount = 2m,
                VAT = 0.22m,
                IsPromotionalArticle = true,
                MetadataItems = list
            };

            var orderItem3 = new Order.OrderItem
            {
                Code = Guid.NewGuid().ToString(),

                ProductFamilyCode = Guid.NewGuid().ToString(),
                ArticleCode = "761",
                PurchaseTypeCode = Guid.NewGuid().ToString(),
                Amount = 2m,
                VAT = 0.22m,
                IsPromotionalArticle = true,
                MetadataItems = list
            };

            var order = new Order()
            {
                CompanyCode = Guid.NewGuid().ToString(),
                SalesAreaCode = Guid.NewGuid().ToString(),
                Username = null,
                Code = Guid.NewGuid().ToString(),
                VoucherCode = "ma55imofake",
                Items = new List<Order.OrderItem>(new Order.OrderItem[] 
                {
                    orderItem1,orderItem2,orderItem3
                }),
            };

            var apiResponse1 = Controller.GetVoucherDiscount(order);

            Assert.IsTrue(apiResponse1.Success, "Web api error: {0}", apiResponse1.ResultMessage);

            // -------------------------------------------------------
            // PostVoucherDiscountUsed

            var voucherDiscountUsed = new VoucherDiscountUsed()
            {
                Order = new Order()
                {
                    CompanyCode = order.CompanyCode,
                    SalesAreaCode = order.SalesAreaCode,
                    Username = order.Username,
                    VoucherCode = order.VoucherCode,

                    Code = order.Code,
                    Items = new List<Order.OrderItem>(new Order.OrderItem[] 
                    {
                         new Order.OrderItem
                         { 
                           Code = orderItem1.Code,
                           PurchaseTypeCode = orderItem1.PurchaseTypeCode,
                           Amount = orderItem1.Amount,
                           ArticleCode = orderItem1.ArticleCode,
                           ProductFamilyCode = orderItem1.ProductFamilyCode,
                           VAT = orderItem1.VAT
                         },
                         new Order.OrderItem
                         { 
                           Code = orderItem2.Code,
                           PurchaseTypeCode = orderItem2.PurchaseTypeCode,
                           Amount = orderItem2.Amount,
                           ArticleCode = orderItem2.ArticleCode,
                           ProductFamilyCode = orderItem2.ProductFamilyCode,
                           VAT = orderItem2.VAT
                         },
                         new Order.OrderItem
                         { 
                           Code = orderItem3.Code,
                           PurchaseTypeCode = orderItem3.PurchaseTypeCode,
                           Amount = orderItem3.Amount,
                           ArticleCode = orderItem3.ArticleCode,
                           ProductFamilyCode = orderItem3.ProductFamilyCode,
                           VAT = orderItem3.VAT 
                         }
                    }),
                },
                VoucherID = apiResponse1.Body.VoucherID,
                VoucherVersion = 1,
            };

            // test voucher Otp Firma Remota PostVoucherDiscountUsed 
            try
            {
                Order vOrder = new Order();
                vOrder.Code = "87079064";
                vOrder.CompanyCode = "ARUBA";

                OrderItem orderItemMobile = new OrderItem();
                orderItemMobile.Amount = 36;
                orderItemMobile.ArticleCode = "1642";
                orderItemMobile.Code = "I60071107";
                orderItemMobile.Duration = null;
                orderItemMobile.IsPromotionalArticle = false;
                orderItemMobile.MetadataItems = null;
                orderItemMobile.ProductCode = null;
                orderItemMobile.ProductFamilyCode = "2";
                orderItemMobile.VAT = 22;

                OrderItem orderItemToken1 = new OrderItem();
                orderItemToken1.Amount = 36;
                orderItemToken1.ArticleCode = "1640";
                orderItemToken1.Code = "I60071139";
                orderItemToken1.Duration = null;
                orderItemToken1.IsPromotionalArticle = false;
                orderItemToken1.MetadataItems = null;
                orderItemToken1.ProductCode = null;
                orderItemToken1.ProductFamilyCode = "2";
                orderItemToken1.VAT = 22;


                OrderItem orderItemToken2 = new OrderItem();
                orderItemToken2.Amount = 7;
                orderItemToken2.ArticleCode = "1443";
                orderItemToken2.Code = "I60071140";
                orderItemToken2.Duration = null;
                orderItemToken2.IsPromotionalArticle = false;
                orderItemToken2.MetadataItems = null;
                orderItemToken2.ProductCode = null;
                orderItemToken2.ProductFamilyCode = "2";
                orderItemToken2.PurchaseTypeCode = "2";

                orderItemToken2.VAT = 22;


                vOrder.Items = new List<OrderItem>();
                vOrder.Items.Add(orderItemToken1);
                vOrder.Items.Add(orderItemToken2);
                vOrder.SalesAreaCode = "22";
                vOrder.Username = "10764393@aruba.it";
                vOrder.VoucherCode = "LWYY8PZA";

                VoucherDiscountUsed postVDU = new VoucherDiscountUsed()
                {
                    Order = vOrder,
                    VoucherID = 538889,
                    VoucherVersion = 1
                };


                var userContext = new UserContext
                {
                    CompanyID = 1,
                    UserName = "voucher-admin@aruba.it",
                };
                var voucher_ModelInterface = new VOUCHER_ModelInterface(userContext);


                var apiResponsePostVDU = Controller.PostVoucherDiscountUsed(postVDU);
                Assert.IsTrue(apiResponsePostVDU.Success);
            }
            catch(Exception ex)
            {
                Console.Out.WriteLine(ex);
            }

            //
            var apiResponse2 = Controller.PostVoucherDiscountUsed(voucherDiscountUsed);

            Assert.IsTrue(apiResponse2.Success, "Web api error: {0}", apiResponse2.ResultMessage);

            // -------------------------------------------------------
            // DeleteVoucherDiscountUsed

            var apiResponse3 = Controller.DeleteVoucherDiscountUsed(apiResponse2.Body.UseID);

            Assert.IsTrue(apiResponse3.Success, "Web api error: {0}", apiResponse3.ResultMessage);
        }

        [TestMethod]
        public void GetVoucherUsesByItemCode()
        {
            ConfigureController(HttpMethod.Get, "GetVoucherUsesByItemCode");
            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var apiResponse = Controller.GetVoucherUsesByItemCode("ARUBA", "53785282", "33200319");

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Voucher_Delete()
        {
            ConfigureController(HttpMethod.Delete, "DeleteVoucher");
            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var apiResponse = Controller.DeleteVoucher(17);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);

        }

        [TestMethod]
        public void VoucherTemplate_Create()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "PostTemplateAndVoucher");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest

            var WF_Voucher = new UnitTestWorkflow.Voucher.UnitTest_Voucher_Workflow();
            var templateToCreate = WF_Voucher.CreateBrandNewVoucherTemplateForController();

            var apiResponse = Controller.PostTemplateAndVoucher(templateToCreate);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
            Assert.IsTrue(apiResponse.Body > 0, "Web api error: {0}", apiResponse.ResultMessage);
        }
    }
}