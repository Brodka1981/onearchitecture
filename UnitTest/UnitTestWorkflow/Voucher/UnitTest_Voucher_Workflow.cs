using Aruba.Business.DTO.Enums;
using Aruba.Business.DTO.Voucher;
using Aruba.Interfaces.Common;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem;
using Aruba.Workflow.ArubaWF.Voucher.WFVoucher;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnitTest.Common;

namespace UnitTestWorkflow.Voucher
{
    [TestClass]
    public class UnitTest_Voucher_Workflow : UnitTest_Workflow_Base
    {
        
        [TestMethod]
        public void KeyGenerator_GetUniqueKey_Success()
        {
            
            var codes = new ConcurrentDictionary<string, int>();
            var keyArray = System.Security.Cryptography.TripleDES.Create().Key;

            Parallel.For(0, 1000000, (i) =>
            {
                codes.AddOrUpdate(KeyGenerator.GetRandomKey(8), i, (a, b) =>
                {
                    System.Diagnostics.Debug.WriteLine("duplicate entry:" + a);
                    return b;
                });
            });
        }

        [TestMethod]
        public void Get_Voucher_Success()
        {
            var userContext = new UserContext
            {
                CompanyID = 1,
                UserName = "voucher-admin@aruba.it",
            };

            var voucher_ReadModelInterface = new Aruba.Interfaces.ReadModel.VOUCHER_ReadModelInterface(userContext);
            var GetVoucherResult = voucher_ReadModelInterface.GetVoucher(276436);

            // Assert.IsTrue(", wfGenerateVoucher.GetErrorDescription());
        }

        [TestMethod]
        public void Get_Voucher_DiscountSuccess()
        {
            var userContext = new UserContext
            {
                CompanyID = 1,
                UserName = "voucher-admin@aruba.it",
            };

            Order.OrderItem.VoucherMetadataItem metaItem = new Order.OrderItem.VoucherMetadataItem() { Item = ".it" };
            List<Order.OrderItem.VoucherMetadataItem> list = new List<Order.OrderItem.VoucherMetadataItem>();
            list.Add(metaItem);

            var orderItem1 = new Order.OrderItem
            {
                Code = Guid.NewGuid().ToString(),
                ProductFamilyCode = "1",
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

                ProductFamilyCode = "1",
                ArticleCode = "1",
                PurchaseTypeCode = Guid.NewGuid().ToString(),
                Amount = 2m,
                VAT = 0.22m,
                IsPromotionalArticle = true,
                MetadataItems = list
            };

            var orderItem3 = new Order.OrderItem
            {
                Code = Guid.NewGuid().ToString(),
                ProductFamilyCode = "1",
                ArticleCode = "761",
                PurchaseTypeCode = Guid.NewGuid().ToString(),
                Amount = 2m,
                VAT = 0.22m,
                IsPromotionalArticle = true,
                MetadataItems = list
            };

            var order = new Order()
            {

                CompanyCode = "ARUBA",
                SalesAreaCode = Guid.NewGuid().ToString(),
                Username = null,
                Code = Guid.NewGuid().ToString(),
                VoucherCode = "oeomtlchypiudaye",
                Items = new List<Order.OrderItem>(new Order.OrderItem[] 
              {
                  orderItem1,orderItem2,orderItem3
              }),
            };



            var voucher_ReadModelInterface = new Aruba.Interfaces.ReadModel.VOUCHER_ReadModelInterface(userContext);
            var GetVoucherResult = voucher_ReadModelInterface.GetVoucherDiscount(order);

            // Assert.IsTrue(", wfGenerateVoucher.GetErrorDescription());
        }

        [TestMethod]
        public void Get_Voucher_Discount_MappingProducts_Success()
        {
            var userContext = new UserContext
            {
                CompanyID = 1,
                UserName = "admin-cart@aruba.it",
            };

            var orderItem1 = new Order.OrderItem
            {
                Code = Guid.NewGuid().ToString(),
                ProductFamilyCode = "2",
                ProductCode = "SPID_IDENTITY_LEGAL",
                ArticleCode = null,
                PurchaseTypeCode = Guid.NewGuid().ToString(),
                Amount = 0m,
                VAT = 0,
                IsPromotionalArticle = false
            };

            var orderItem2 = new Order.OrderItem
            {
                Code = Guid.NewGuid().ToString(),

                ProductFamilyCode = "2",
                ArticleCode = null,
                ProductCode = "SPID_OTP_DISPLAY",
                PurchaseTypeCode = Guid.NewGuid().ToString(),
                Amount = 2m,
                VAT = 0,
                IsPromotionalArticle = false
            };

            var orderItem3 = new Order.OrderItem
            {
                Code = Guid.NewGuid().ToString(),
                ProductFamilyCode = "2",
                ArticleCode = null,
                ProductCode = "SPID_IDENTIFICATION_DEVISU_ONLINE",
                PurchaseTypeCode = Guid.NewGuid().ToString(),
                Amount = 2m,
                VAT = 0,
                IsPromotionalArticle = false                
            };

            var order = new Order()
            {

                CompanyCode = "ARUBA",
                SalesAreaCode = Guid.NewGuid().ToString(),
                Username = null,
                Code = Guid.NewGuid().ToString(),
                VoucherCode = "ESECVOUCHER",
                Items = new List<Order.OrderItem>(new Order.OrderItem[]
              {
                  orderItem1,orderItem2,orderItem3
              }),
            };



            var voucher_ReadModelInterface = new Aruba.Interfaces.ReadModel.VOUCHER_ReadModelInterface(userContext);
            var GetVoucherResult = voucher_ReadModelInterface.GetVoucherDiscount(order);

            // Assert.IsTrue(", wfGenerateVoucher.GetErrorDescription());
        }


        [TestMethod]
        public void Generate_Voucher_Success()
        {
            var VoucherArticleNotAllowed = new List<VoucherArticleNotAllowed>();
            VoucherArticleNotAllowed.Add(new VoucherArticleNotAllowed() { Allow=true, ArticleCode="1", CompanyCode ="ARUBA"}); 

            var loginRules = new List<VoucherLoginRule>();
            loginRules.Add(new VoucherLoginRule(){Allow = true,CompanyCode = "ARUBA",Username = "1@aruba.it"});

            var metadataRules = new List<VoucherMetadataRule>();
            metadataRules.Add(new VoucherMetadataRule() {MetadataCode = ".it", CompanyCode = "ARUBA", Allow = true});
            
            var companyRules = new List<VoucherCompanyRule>();
            companyRules.Add(new VoucherCompanyRule()   { Allow = true, CompanyCode = "ARUBA" });
            companyRules.Add(new VoucherCompanyRule()   { Allow = true, CompanyCode = "ARUBA"  });

            var notificationUsers = new List<NotificationUser>();
            notificationUsers.Add(new NotificationUser()
            {
                CompanyCode = "ARUBA",
                BrandCode = "Aruba",
                LanguageID = 1,
                ExternalCode = "ORD.123",
                Username = "1@aruba.it",
                UserEmail = "teststaging@staff.aruba.it",
            });

            var notification = new VoucherNotification()
            {
                NotificationTypeID = 28,
                NotificationUsers = notificationUsers.ToArray(),
            };

            var voucherGeneration = new VoucherGeneration()
            {
                Code = Utils.RandomString(16),
                ExternalCode = "ORD.123",
                ValidityRangeRules = null,
                AllowOnlyCompanyRules = false,
                AllowOnlyMetadataRules = true,
                CompanyRules = null,
                MetadataRules = metadataRules,
                ArticlesNotAllowed = VoucherArticleNotAllowed,
                //LoginRules = loginRules,
                ProductFamilyRules = null,
                DiscountArticleCode = "DiscountArticleCode",
                DiscountValue = 5m,
                MaxNumberOfUses = 1,
                SameLoginMaxNumberOfUses = 1,
                // Notification = notification,
                VoucherCampaignID = 4
            };
            
            //var messageBrokerRequest = RuntimeAssemblyResolver.DeserializeMessage(msg, out ex);

            //var messageBrokerRequest = GetMessageBrokerRequest(voucherGeneration);
            // var wfGenerateVoucher = new WFGenerateVoucher(messageBrokerRequest);
            //wfGenerateVoucher.OnExecuteWorkflow = OnExecuteWorkflow_WFNotifyVoucher;
            //wfGenerateVoucher.Run();

            //Assert.IsTrue(wfGenerateVoucher.IsSuccess, "Workflow not success: {0}", wfGenerateVoucher.GetErrorDescription());
        }

        [TestMethod]
        public void Generate_Voucher_Auto_Code_Success()
        {
            var loginRules = new List<VoucherLoginRule>();
            loginRules.Add(new VoucherLoginRule()
            {
                Allow = true,
                CompanyCode = "ARUBA",
                Username = "1@aruba.it"
            });

            var validityRangeRules = new List<VoucherValidityRangeRule>();
            validityRangeRules.Add(new VoucherValidityRangeRule()
            {
                Allow = true,
                ValidityBeginUtc = DateTime.Now,
                ValidityEndUtc = DateTime.Now.AddDays(5)
            });

            var notificationUsers = new List<NotificationUser>();
            notificationUsers.Add(new NotificationUser()
            {
                CompanyCode = "ARUBA",
                BrandCode = "Aruba",
                LanguageID = 1,
                ExternalCode = "ORD.123",
                Username = "1@aruba.it",
                UserEmail = "teststaging@staff.aruba.it",
            });

            var notification = new VoucherNotification()
            {
                NotificationTypeID = 28,
                NotificationUsers = notificationUsers.ToArray(),
            };

            var voucherGeneration = new VoucherGeneration()
            {
                //Code = "GIORGINO SCONTICINO",
                ExternalCode = "ORD.123",
                AllowOnlyValidityRangeRules = true,
                ValidityRangeRules = validityRangeRules,
                CompanyRules = null,
                //LoginRules = loginRules,
                ProductFamilyRules = null,
                DiscountArticleCode = "DiscountArticleCode",
                DiscountValue = 5m,
                MaxNumberOfUses = 1,
                SameLoginMaxNumberOfUses = 1,
                //Notification = notification,
            };

            var messageBrokerRequest = GetMessageBrokerRequest(voucherGeneration);

            var wfGenerateVoucher = new WFGenerateVoucher(messageBrokerRequest);

            wfGenerateVoucher.OnExecuteWorkflow = OnExecuteWorkflow_WFNotifyVoucher;

            wfGenerateVoucher.Run();

            Assert.IsTrue(wfGenerateVoucher.IsSuccess, "Workflow not success: {0}", wfGenerateVoucher.GetErrorDescription());
        }

        [TestMethod]
        public void Generate_Voucher_Bulk_Success()
        {

            var metadataRules = new List<VoucherMetadataRule>();
            metadataRules.Add(new VoucherMetadataRule()
            {
                Allow = true,
                CompanyCode = "ARUBA",
                MetadataCode = ".edu.it"
            });

            var voucherGeneration = new VoucherBulkGeneration()
            {
                Quantity = 3,
                DiscountArticleCode = "DiscountArticleCode",
                DiscountValue = 5m,
                MaxNumberOfUses = 1,
                SameLoginMaxNumberOfUses = 1,
                Description = "UnitTest_" + DateTime.Now,
                ReportEmailAddress = "m.boschet@fastcode.it",
                AllowOnlyMetadataRules = true,
                MetadataRules = metadataRules

            };

            var messageBrokerRequest = GetMessageBrokerRequest(voucherGeneration);
            var wfGenerateVoucher = new WFGenerateVoucherBulk(messageBrokerRequest);

            wfGenerateVoucher.OnExecuteWorkflow = OnExecuteWorkflow_WFNotifyVoucher;

            wfGenerateVoucher.Run();

            Assert.IsTrue(wfGenerateVoucher.IsSuccess, "Workflow not success: {0}", wfGenerateVoucher.GetErrorDescription());
        }

        [TestMethod]
        public void Generate_Voucher_Campaign_Success()
        {

            var voucherGeneration = new VoucherCampaignCreate()
            {
                CompanyCode = "ARUBA",
                Description = "Automatic Test"
            };

            var messageBrokerRequest = GetMessageBrokerRequest(voucherGeneration);

            var wfGenerateVoucher = new WFCreateVoucherCampaign(messageBrokerRequest);

            wfGenerateVoucher.OnExecuteWorkflow = OnExecuteWorkflow_WFNotifyVoucher;

            wfGenerateVoucher.Run();

            Assert.IsTrue(wfGenerateVoucher.IsSuccess, "Workflow not success: {0}", wfGenerateVoucher.GetErrorDescription());
        }

        [TestMethod]
        public void Update_Voucher_Campaign_Success()
        {

            var voucherGeneration = new VoucherCampaignUpdate()
            {
                ID = 8,
                Description = "Automatic Test",
                ExternalCode = "Code"
            };

            var messageBrokerRequest = GetMessageBrokerRequest(voucherGeneration);

            var wfGenerateVoucher = new WFUpdateVoucherCampaign(messageBrokerRequest);

            wfGenerateVoucher.OnExecuteWorkflow = OnExecuteWorkflow_WFNotifyVoucher;

            wfGenerateVoucher.Run();

            Assert.IsTrue(wfGenerateVoucher.IsSuccess, "Workflow not success: {0}", wfGenerateVoucher.GetErrorDescription());
        }

        [TestMethod]
        public void Generate_Voucher_Auto_Code_Failure_AllowOnly()
        {
            var loginRules = new List<VoucherLoginRule>();
            loginRules.Add(new VoucherLoginRule()
            {
                Allow = true,
                CompanyCode = "ARUBA",
                Username = "1@aruba.it"
            });

            var validityRangeRules = new List<VoucherValidityRangeRule>();
            validityRangeRules.Add(new VoucherValidityRangeRule()
            {
                Allow = true,
                ValidityBeginUtc = DateTime.Now,
                ValidityEndUtc = DateTime.Now.AddDays(5)
            });

            var notificationUsers = new List<NotificationUser>();
            notificationUsers.Add(new NotificationUser()
            {
                CompanyCode = "ARUBA",
                BrandCode = "Aruba",
                LanguageID = 1,
                ExternalCode = "ORD.123",
                Username = "1@aruba.it",
                UserEmail = "teststaging@staff.aruba.it",
            });

            var notification = new VoucherNotification()
            {
                NotificationTypeID = 28,
                NotificationUsers = notificationUsers.ToArray(),
            };

            var voucherGeneration = new VoucherGeneration()
            {
                ExternalCode = "ORD.123",
                AllowOnlyValidityRangeRules = false,
                ValidityRangeRules = validityRangeRules,
                CompanyRules = null,
                ProductFamilyRules = null,
                DiscountArticleCode = "DiscountArticleCode",
                DiscountValue = 5m,
                MaxNumberOfUses = 1,
                SameLoginMaxNumberOfUses = 1,
            };

            var messageBrokerRequest = GetMessageBrokerRequest(voucherGeneration);

            var wfGenerateVoucher = new WFGenerateVoucher(messageBrokerRequest);

            wfGenerateVoucher.OnExecuteWorkflow = OnExecuteWorkflow_WFNotifyVoucher;

            wfGenerateVoucher.Run();

            Assert.IsFalse(wfGenerateVoucher.IsSuccess, "Workflow not success: {0}", wfGenerateVoucher.GetErrorDescription());
        }
        
        [TestMethod]
        public void Get_Voucher_Discount_Percentual()
        {
            var userContext = new UserContext
            {
                CompanyID = 1,
                UserName = "voucher-admin@aruba.it",
            };

            var items = new List<Order.OrderItem>();

            items.Add(new Order.OrderItem
            {
                Code = Guid.NewGuid().ToString(),

                ProductFamilyCode = "1",
                ArticleCode = "1",
                PurchaseTypeCode = "2",
                IsPromotionalArticle = false,
                Amount = 10m,
                VAT = 0.10m,
            });

            items.Add(new Order.OrderItem
            {
                Code = Guid.NewGuid().ToString(),

                ProductFamilyCode = "1",
                ArticleCode = "1",
                PurchaseTypeCode = "2",
                IsPromotionalArticle = false,
                Amount = 20m,
                VAT = 0.10m,
            });

            items.Add(new Order.OrderItem
            {
                Code = Guid.NewGuid().ToString(),

                ProductFamilyCode = "1",
                ArticleCode = "1",
                PurchaseTypeCode = "2",
                IsPromotionalArticle = false,
                Amount = 20.66m,
                VAT = 0.22m,
            });

            items.Add(new Order.OrderItem
            {
                Code = Guid.NewGuid().ToString(),

                ProductFamilyCode = "1",
                ArticleCode = "1",
                PurchaseTypeCode = "2",
                IsPromotionalArticle = false,
                Amount = 2.45m,
                VAT = 0.22m,
            });


            var order = new Order()
            {
                CompanyCode = "ARUBA_",
                SalesAreaCode = "4",
                Username = "",
                Code = Guid.NewGuid().ToString(),
                VoucherCode = "7P47BBHL",
                Items = items,
            };


            var voucher_ReadModelInterface = new Aruba.Interfaces.ReadModel.VOUCHER_ReadModelInterface(userContext);
            var voucherDiscountResult = voucher_ReadModelInterface.GetVoucherDiscount(order);

            Assert.AreEqual(61.19m, voucherDiscountResult.DiscountAmount);
        }
        
        [TestMethod]
        public void Get_Voucher_Discount_VAT_Castle()
        {
            var userContext = new UserContext
            {
                CompanyID = 1,
                UserName = "voucher-admin@aruba.it",
            };

            var voucher = new Aruba.Business.DTO.Voucher.Voucher
            {
                Code = Guid.NewGuid().ToString(),
                DiscountArticleCode = Guid.NewGuid().ToString(),
                DiscountValue = 100m,
            };

            var voucher_ModelInterface = new VOUCHER_ModelInterface(userContext);
            voucher_ModelInterface.InsertVoucher(voucher);

            var items = new List<Order.OrderItem>();

            items.Add(new Order.OrderItem
            {
                Code = Guid.NewGuid().ToString(),

                ProductFamilyCode = "1",
                ArticleCode = "1",
                PurchaseTypeCode = "2",
                IsPromotionalArticle = false,
                Amount = 10m,
                VAT = 0.10m,
            });

            items.Add(new Order.OrderItem
            {
                Code = Guid.NewGuid().ToString(),

                ProductFamilyCode = "1",
                ArticleCode = "1",
                PurchaseTypeCode = "2",
                IsPromotionalArticle = false,
                Amount = 20m,
                VAT = 0.10m,
            });

            items.Add(new Order.OrderItem
            {
                Code = Guid.NewGuid().ToString(),

                ProductFamilyCode = "1",
                ArticleCode = "1",
                PurchaseTypeCode = "2",
                IsPromotionalArticle = false,
                Amount = 20.66m,
                VAT = 0.22m,
            });

            items.Add(new Order.OrderItem
            {
                Code = Guid.NewGuid().ToString(),

                ProductFamilyCode = "1",
                ArticleCode = "1",
                PurchaseTypeCode = "2",
                IsPromotionalArticle = false,
                Amount = 2.45m,
                VAT = 0.22m,
            });


            var order = new Order()
            {
                CompanyCode = "ARUBA_",
                SalesAreaCode = "4",
                Username = "",
                Code = Guid.NewGuid().ToString(),
                VoucherCode = voucher.Code,
                Items = items,
            };


            var voucher_ReadModelInterface = new Aruba.Interfaces.ReadModel.VOUCHER_ReadModelInterface(userContext);
            var voucherDiscountResult = voucher_ReadModelInterface.GetVoucherDiscount(order);

            Assert.AreEqual(61.19m, voucherDiscountResult.DiscountAmount);
        }
        
        [TestMethod]
        public void Modify_And_Delete_Voucher_Success()
        {
            var voucherAdded = new Aruba.Business.DTO.Voucher.Voucher()
            {
                Code = Guid.NewGuid().ToString(),
                ExternalCode = Guid.NewGuid().ToString(),
                DiscountArticleCode = "1234",
                DiscountValue = 5m,
                MaxDiscountValue = 10m,
                MaxDiscountTypeID = (int)VoucherDiscountType.Fixed,
                MaxDiscountThresholdActionID = (int)VoucherDiscountThresholdAction.Fail,
                MinDiscountedTypeID = (int)VoucherDiscountType.Percentage,
                MinDiscountedValue = 20m,
                MinDiscountedThresholdActionID = (int)VoucherDiscountThresholdAction.Limit,
                MaxNumberOfUses = 2,
                SameLoginMaxNumberOfUses = 1,
                AllowOnlyArticleRules = true,
                AllowOnlyCompanyRules = false,
                AllowOnlyLoginRules = true,
                AllowOnlyProductFamilyRules = false,
                AllowOnlyPurchaseTypeRules = true,
                AllowOnlySalesAreaRules = false,
                AllowOnlyValidityRangeRules = true,
                AllowPromotionalArticles = false,
                ApplyOnlyOnFirstDiscountable = false,
                ValidityRangeRules = new List<VoucherValidityRangeRule>(new VoucherValidityRangeRule[]
                {
                    new VoucherValidityRangeRule
                    {
                        ValidityBeginUtc = DateTime.UtcNow.AddDays(-1),
                        ValidityEndUtc = DateTime.UtcNow.AddDays(1),
                        Allow = true,
                    }
                }),
                CompanyRules = new List<VoucherCompanyRule>(new VoucherCompanyRule[]
                {
                    new VoucherCompanyRule
                    {
                        CompanyCode = Guid.NewGuid().ToString(),
                        Allow = false,
                    }
                }),
                LoginRules = new List<VoucherLoginRule>(new VoucherLoginRule[]
                {
                    new VoucherLoginRule
                    {
                        CompanyCode = Guid.NewGuid().ToString(),
                        Username = Guid.NewGuid().ToString(),
                        Allow = true,
                    }
                }),
                SalesAreaRules = new List<VoucherSalesAreaRule>(new VoucherSalesAreaRule[]
                {
                    new VoucherSalesAreaRule
                    {
                        CompanyCode = Guid.NewGuid().ToString(),
                        SalesAreaCode =  Guid.NewGuid().ToString(),
                        Allow = false,
                    }
                }),
                ProductFamilyRules = new List<VoucherProductFamilyRule>(new VoucherProductFamilyRule[]
                {
                    new VoucherProductFamilyRule
                    {
                        CompanyCode = Guid.NewGuid().ToString(),
                        ProductFamilyCode =  Guid.NewGuid().ToString(),
                        Allow = true,
                    }
                }),
                ArticleRules = new List<VoucherArticleRule>(new VoucherArticleRule[]
                {
                    new VoucherArticleRule
                    {
                        ArticleCode = Guid.NewGuid().ToString(),
                        CompanyCode =  Guid.NewGuid().ToString(),
                        Allow = false,
                    }
                }),
                PurchaseTypeRules = new List<VoucherPurchaseTypeRule>(new VoucherPurchaseTypeRule[]
                {
                    new VoucherPurchaseTypeRule
                    {
                        PurchaseTypeCode = Guid.NewGuid().ToString(),
                        Allow = true,
                    }
                }),
            };

            var voucher_ModelInterface = new VOUCHER_ModelInterface(new UserContext { CompanyID = 1, UserName = "admin-intranet@aruba.it" });
            voucher_ModelInterface.InsertVoucher(voucherAdded);

            // modify

            var voucherModified = new Aruba.Business.DTO.Voucher.Voucher()
            {
                ID = voucherAdded.ID,
                Code = voucherAdded.Code,
                ExternalCode = Guid.NewGuid().ToString(),
                DiscountArticleCode = Guid.NewGuid().ToString(),
                DiscountValue = 6m,
                MaxDiscountValue = 11m,
                MaxDiscountTypeID = (int)VoucherDiscountType.Percentage,
                MaxDiscountThresholdActionID = (int)VoucherDiscountThresholdAction.Limit,
                MinDiscountedTypeID = (int)VoucherDiscountType.Fixed,
                MinDiscountedValue = 21m,
                MinDiscountedThresholdActionID = (int)VoucherDiscountThresholdAction.Fail,
                MaxNumberOfUses = 4,
                SameLoginMaxNumberOfUses = 3,
                AllowOnlyArticleRules = false,
                AllowOnlyCompanyRules = true,
                AllowOnlyLoginRules = false,
                AllowOnlyProductFamilyRules = true,
                AllowOnlyPurchaseTypeRules = false,
                AllowOnlySalesAreaRules = true,
                AllowOnlyValidityRangeRules = false,
                AllowPromotionalArticles = true,
                ApplyOnlyOnFirstDiscountable = false,
                ValidityRangeRules = new List<VoucherValidityRangeRule>(new VoucherValidityRangeRule[]
                {
                    new VoucherValidityRangeRule
                    {
                        ValidityBeginUtc = DateTime.UtcNow.AddDays(-2),
                        ValidityEndUtc = DateTime.UtcNow.AddDays(2),
                        Allow = false,
                    }
                }),
                CompanyRules = new List<VoucherCompanyRule>(new VoucherCompanyRule[]
                {
                    new VoucherCompanyRule
                    {
                        CompanyCode = Guid.NewGuid().ToString(),
                        Allow = true,
                    }
                }),
                LoginRules = new List<VoucherLoginRule>(new VoucherLoginRule[]
                {
                    new VoucherLoginRule
                    {
                        CompanyCode = Guid.NewGuid().ToString(),
                        Username = Guid.NewGuid().ToString(),
                        Allow = false,
                    }
                }),
                SalesAreaRules = new List<VoucherSalesAreaRule>(new VoucherSalesAreaRule[]
                {
                    new VoucherSalesAreaRule
                    {
                        CompanyCode = Guid.NewGuid().ToString(),
                        SalesAreaCode =  Guid.NewGuid().ToString(),
                        Allow = true,
                    }
                }),
                ProductFamilyRules = new List<VoucherProductFamilyRule>(new VoucherProductFamilyRule[]
                {
                    new VoucherProductFamilyRule
                    {
                        CompanyCode = Guid.NewGuid().ToString(),
                        ProductFamilyCode =  Guid.NewGuid().ToString(),
                        Allow = false,
                    }
                }),
                ArticleRules = new List<VoucherArticleRule>(new VoucherArticleRule[]
                {
                    new VoucherArticleRule
                    {
                        ArticleCode = Guid.NewGuid().ToString(),
                        CompanyCode =  Guid.NewGuid().ToString(),
                        Allow = true,
                    }
                }),
                PurchaseTypeRules = new List<VoucherPurchaseTypeRule>(new VoucherPurchaseTypeRule[]
                {
                    new VoucherPurchaseTypeRule
                    {
                        PurchaseTypeCode = Guid.NewGuid().ToString(),
                        Allow = false,
                    }
                }),
            };

            var messageBrokerRequest = GetMessageBrokerRequest(voucherModified, "ARUBA", "admin-intranet@aruba.it");

            var wfModifyVoucher = new WFModifyVoucher(messageBrokerRequest);
            wfModifyVoucher.Run();

            Assert.IsTrue(wfModifyVoucher.IsSuccess, "Workflow not success: {0}", wfModifyVoucher.GetErrorDescription());

            var arubaVoucherReadDAL = new Aruba.Managment.DAL.ReadDAL.ArubaVoucherReadDAL();
            var voucher = arubaVoucherReadDAL.Context.Select_Voucher_By_Code(voucherAdded.Code).Where(p => !p.Deleted).Single();

            Assert.AreEqual(2, voucher.Version);

            Assert.AreEqual(voucherModified.ExternalCode, voucher.ExternalCode);
            Assert.AreEqual(voucherModified.AllowOnlyArticleRules, voucher.AllowOnlyArticleRules);
            Assert.AreEqual(voucherModified.AllowOnlyCompanyRules, voucher.AllowOnlyCompanyRules);
            Assert.AreEqual(voucherModified.AllowOnlyLoginRules, voucher.AllowOnlyLoginRules);
            Assert.AreEqual(voucherModified.AllowOnlyProductFamilyRules, voucher.AllowOnlyProductFamilyRules);
            Assert.AreEqual(voucherModified.AllowOnlyPurchaseTypeRules, voucher.AllowOnlyPurchaseTypeRules);
            Assert.AreEqual(voucherModified.AllowOnlySalesAreaRules, voucher.AllowOnlySalesAreaRules);
            Assert.AreEqual(voucherModified.AllowOnlyValidityRangeRules, voucher.AllowOnlyValidRangeRules);
            Assert.AreEqual(voucherModified.AllowPromotionalArticles, voucher.AllowPromotionalArticles);
            Assert.AreEqual(voucherModified.DiscountValue, voucher.DiscountValue);
            Assert.AreEqual(voucherModified.DiscountTypeID, voucher.DiscountTypeID);
            Assert.AreEqual(voucherModified.MaxNumberOfUses, voucher.MaxNumberOfUses);
            Assert.AreEqual(voucherModified.SameLoginMaxNumberOfUses, voucher.SameLoginMaxNumberOfUses);

            var validityRangeRules = arubaVoucherReadDAL.Context.Select_VoucherValidityRangeRule(voucher.ID).ToList();

            Assert.AreEqual(voucherModified.ValidityRangeRules.Count, validityRangeRules.Count);
            Assert.AreEqual(voucherModified.ValidityRangeRules[0].Allow, validityRangeRules[0].Allow);
            Assert.AreEqual(voucherModified.ValidityRangeRules[0].ValidityBeginUtc.ToString("s"), validityRangeRules[0].ValidityBeginUtc.ToString("s"));
            Assert.AreEqual(voucherModified.ValidityRangeRules[0].ValidityEndUtc.ToString("s"), validityRangeRules[0].ValidityEndUtc.ToString("s"));

            var voucherCompanyRules = arubaVoucherReadDAL.Context.Select_VoucherCompanyRule(voucher.ID).ToList();

            Assert.AreEqual(voucherModified.CompanyRules.Count, voucherCompanyRules.Count);
            Assert.AreEqual(voucherModified.CompanyRules[0].Allow, voucherCompanyRules[0].Allow);
            Assert.AreEqual(voucherModified.CompanyRules[0].CompanyCode, voucherCompanyRules[0].CompanyCode);

            var voucherLoginRules = arubaVoucherReadDAL.Context.Select_VoucherLoginRule(voucher.ID).ToList();

            Assert.AreEqual(voucherModified.LoginRules.Count, voucherLoginRules.Count);
            Assert.AreEqual(voucherModified.LoginRules[0].Allow, voucherLoginRules[0].Allow);
            Assert.AreEqual(voucherModified.LoginRules[0].CompanyCode, voucherLoginRules[0].CompanyCode);

            var voucherSalesAreaRules = arubaVoucherReadDAL.Context.Select_VoucherSalesAreaRule(voucher.ID).ToList();

            Assert.AreEqual(voucherModified.SalesAreaRules.Count, voucherSalesAreaRules.Count);
            Assert.AreEqual(voucherModified.SalesAreaRules[0].Allow, voucherSalesAreaRules[0].Allow);
            Assert.AreEqual(voucherModified.SalesAreaRules[0].CompanyCode, voucherSalesAreaRules[0].CompanyCode);
            Assert.AreEqual(voucherModified.SalesAreaRules[0].SalesAreaCode, voucherSalesAreaRules[0].SalesAreaCode);

            var voucherProductFamilyRules = arubaVoucherReadDAL.Context.Select_VoucherProductFamilyRule(voucher.ID).ToList();

            Assert.AreEqual(voucherModified.ProductFamilyRules.Count, voucherProductFamilyRules.Count);
            Assert.AreEqual(voucherModified.ProductFamilyRules[0].Allow, voucherProductFamilyRules[0].Allow);
            Assert.AreEqual(voucherModified.ProductFamilyRules[0].CompanyCode, voucherProductFamilyRules[0].CompanyCode);
            Assert.AreEqual(voucherModified.ProductFamilyRules[0].ProductFamilyCode, voucherProductFamilyRules[0].ProductFamilyCode);

            var voucherArticleRules = arubaVoucherReadDAL.Context.Select_VoucherArticleRule(voucher.ID).ToList();

            Assert.AreEqual(voucherModified.ArticleRules.Count, voucherArticleRules.Count);
            Assert.AreEqual(voucherModified.ArticleRules[0].Allow, voucherArticleRules[0].Allow);
            Assert.AreEqual(voucherModified.ArticleRules[0].ArticleCode, voucherArticleRules[0].ArticleCode);
            Assert.AreEqual(voucherModified.ArticleRules[0].CompanyCode, voucherArticleRules[0].CompanyCode);

            var voucherPurchaseTypeRules = arubaVoucherReadDAL.Context.Select_VoucherPurchaseTypeRule(voucher.ID).ToList();

            Assert.AreEqual(voucherModified.PurchaseTypeRules.Count, voucherPurchaseTypeRules.Count);
            Assert.AreEqual(voucherModified.PurchaseTypeRules[0].Allow, voucherPurchaseTypeRules[0].Allow);
            Assert.AreEqual(voucherModified.PurchaseTypeRules[0].PurchaseTypeCode, voucherPurchaseTypeRules[0].PurchaseTypeCode);


            //delete 

            messageBrokerRequest = GetMessageBrokerRequest(new VoucherDeletion { VoucherID = voucherAdded.ID }, "ARUBA", "admin-intranet@aruba.it");

            var wfDeleteVoucher = new WFDeleteVoucher(messageBrokerRequest);
            wfDeleteVoucher.Run();

            Assert.IsTrue(wfDeleteVoucher.IsSuccess, "Workflow not success: {0}", wfDeleteVoucher.GetErrorDescription());

            var VOUCHER_ReadModelInterface = new VOUCHER_ReadModelInterface(new UserContext { CompanyID = 1, UserName = "admin-intranet@aruba.it" });

            var deletedVoucher = VOUCHER_ReadModelInterface.GetVouchers(voucherModified.Code, null, null, null, null, null, null, null, true, null, null, null, 0, 1).Vouchers.SingleOrDefault();

            Assert.IsNotNull(deletedVoucher);

        }

        [TestMethod]
        public void Get_Voucher_Discount_AllowOnly_NotAllowed()
        {
            Get_Voucher_Discount_AllowOnly_NotAllowed(true, false, false, false, false, false, false);
            Get_Voucher_Discount_AllowOnly_NotAllowed(false, true, false, false, false, false, false);
            Get_Voucher_Discount_AllowOnly_NotAllowed(false, false, true, false, false, false, false);
            Get_Voucher_Discount_AllowOnly_NotAllowed(false, false, false, true, false, false, false);
            Get_Voucher_Discount_AllowOnly_NotAllowed(false, false, false, false, true, false, false);
            Get_Voucher_Discount_AllowOnly_NotAllowed(false, false, false, false, false, true, false);
            Get_Voucher_Discount_AllowOnly_NotAllowed(false, false, false, false, false, false, true);
        }

        [TestMethod]
        public void Get_Voucher_Discount_NotAllowed()
        {
            Get_Voucher_Discount_NotAllowed(true, false, false, false, false, false, false);
            Get_Voucher_Discount_NotAllowed(false, true, false, false, false, false, false);
            Get_Voucher_Discount_NotAllowed(false, false, true, false, false, false, false);
            Get_Voucher_Discount_NotAllowed(false, false, false, true, false, false, false);
            Get_Voucher_Discount_NotAllowed(false, false, false, false, true, false, false);
            Get_Voucher_Discount_NotAllowed(false, false, false, false, false, true, false);
            Get_Voucher_Discount_NotAllowed(false, false, false, false, false, false, true);
        }

        [TestMethod]
        public void Get_Voucher_Discount_Username_Empty_NotAllowed()
        {
            var userContext = new UserContext
            {
                CompanyID = 1,
                UserName = "voucher-admin@aruba.it",
            };

            var voucher = new Aruba.Business.DTO.Voucher.Voucher
            {
                Code = Guid.NewGuid().ToString(),
                DiscountArticleCode = Guid.NewGuid().ToString(),
                DiscountValue = 5m,

                AllowOnlyLoginRules = true,
            };

            var voucher_ModelInterface = new VOUCHER_ModelInterface(userContext);
            voucher_ModelInterface.InsertVoucher(voucher);


            // get voucher discount

            var orderItem1 = new Order.OrderItem
            {
                Code = Guid.NewGuid().ToString(),

                ProductFamilyCode = Guid.NewGuid().ToString(),
                ArticleCode = Guid.NewGuid().ToString(),

                PurchaseTypeCode = Guid.NewGuid().ToString(),
                Amount = 123.456m,
            };

            var order = new Order()
            {
                CompanyCode = Guid.NewGuid().ToString(),
                SalesAreaCode = Guid.NewGuid().ToString(),
                Username = null,
                Code = Guid.NewGuid().ToString(),
                VoucherCode = voucher.Code,
                Items = new List<Order.OrderItem>(new Order.OrderItem[] 
                {
                    orderItem1,
                }),
            };


            var voucher_ReadModelInterface = new Aruba.Interfaces.ReadModel.VOUCHER_ReadModelInterface(userContext);
            var voucherDiscountResult = voucher_ReadModelInterface.GetVoucherDiscount(order);

            Assert.AreEqual(0, voucherDiscountResult.DiscountItems.Count);
            Assert.AreEqual(Aruba.Business.ReadModel.Enums.VoucherDiscountFailedReason.NotAllowed, voucherDiscountResult.DiscountFailedReason);
        }


       
        [TestMethod]
        public void Get_Voucher_Discount_PromotionalArticle_NotAllowed()
        {
            var userContext = new UserContext
            {
                CompanyID = 1,
                UserName = "voucher-admin@aruba.it",
            };

            var voucher = new Aruba.Business.DTO.Voucher.Voucher
            {
                Code = Guid.NewGuid().ToString(),
                DiscountArticleCode = Guid.NewGuid().ToString(),
                DiscountValue = 5m,

                AllowPromotionalArticles = false,
            };

            var voucher_ModelInterface = new VOUCHER_ModelInterface(userContext);
            voucher_ModelInterface.InsertVoucher(voucher);


            // get voucher discount

            var orderItem1 = new Order.OrderItem
            {
                Code = Guid.NewGuid().ToString(),

                ProductFamilyCode = Guid.NewGuid().ToString(),
                ArticleCode = Guid.NewGuid().ToString(),

                PurchaseTypeCode = Guid.NewGuid().ToString(),
                Amount = 123.456m,
                IsPromotionalArticle = true,
            };

            var order = new Order()
            {
                CompanyCode = Guid.NewGuid().ToString(),
                SalesAreaCode = Guid.NewGuid().ToString(),
                Username = null,
                Code = Guid.NewGuid().ToString(),
                VoucherCode = voucher.Code,
                Items = new List<Order.OrderItem>(new Order.OrderItem[] 
                {
                    orderItem1,
                }),
            };


            var voucher_ReadModelInterface = new Aruba.Interfaces.ReadModel.VOUCHER_ReadModelInterface(userContext);
            var voucherDiscountResult = voucher_ReadModelInterface.GetVoucherDiscount(order);

            Assert.AreEqual(1, voucherDiscountResult.DiscountItems.Count);
            Assert.AreEqual(Aruba.Business.ReadModel.Enums.VoucherDiscountItemFailedReason.NotAllowed, voucherDiscountResult.DiscountItems.Single().DiscountItemFailedReason);
        }


        [TestMethod]
        public void Voucher_Life()
        {
            #region "comment"
            /* VoucherMetadataRule metadataRule = new VoucherMetadataRule()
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
                AllowPromotionalArticles = true,
                AllowOnlyMetadataRules = true,
                AllowOnlyArticleRules = true,
                CompanyRules = null,
                DiscountArticleCode = "Test Metadata",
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

            voucherGeneration.ArticleRules.Add(new VoucherArticleRule() { Allow = true, ArticleCode = "58", CompanyCode = "Aruba" });

            var messageBrokerRequest = GetMessageBrokerRequest(voucherGeneration);
            var wfCreateVoucher = new WFGenerateVoucher(messageBrokerRequest);
            wfCreateVoucher.Run();
            var VoucherGenerationResult = wfCreateVoucher.GetResult(); */

            #endregion

          Order.OrderItem.VoucherMetadataItem metaItem = new Order.OrderItem.VoucherMetadataItem() { Item = ".it" };
          List<Order.OrderItem.VoucherMetadataItem> list = new List<Order.OrderItem.VoucherMetadataItem>();
          list.Add(metaItem);

          var orderItem1 = new Order.OrderItem
          {
              Code = Guid.NewGuid().ToString(),
              ProductFamilyCode = "1",
              ArticleCode = "58",
              PurchaseTypeCode = Guid.NewGuid().ToString(),
              Amount = 15.66m,
              VAT = 0.22m,
              IsPromotionalArticle = true
              // MetadataItems = list
          };

          var orderItem2 = new Order.OrderItem
          {
              Code = Guid.NewGuid().ToString(),

              ProductFamilyCode = "1",
              ArticleCode = "533",
              PurchaseTypeCode = Guid.NewGuid().ToString(),
              Amount = 2m,
              VAT = 0.22m,
              IsPromotionalArticle = true
              // MetadataItems = list
          };

          var orderItem3 = new Order.OrderItem
          {
              Code = Guid.NewGuid().ToString(),
              ProductFamilyCode = "1",
              ArticleCode = "761",
              PurchaseTypeCode = Guid.NewGuid().ToString(),
              Amount = 2m,
              VAT = 0.22m,
              IsPromotionalArticle = true
              // MetadataItems = list
          };

          var order = new Order()
          {
                
              CompanyCode = "ARUBA",
              SalesAreaCode = Guid.NewGuid().ToString(),
              Username = null,
              Code = Guid.NewGuid().ToString(),
              VoucherCode = "oeomtlchypiudaye",
              Items = new List<Order.OrderItem>(new Order.OrderItem[] 
              {
                  orderItem1,orderItem2,orderItem3
              }),
          };


          // var result = voucher_ReadModelInterface.GetVoucherDiscount(order);

          VoucherDiscountUsed voucherUsed = new VoucherDiscountUsed()
          {
              Order = order,
              UseID = Guid.NewGuid() ,
              VoucherID = 276406,
              VoucherVersion = 8

          };
          var messageBrokerDiscountUsed = GetMessageBrokerRequest(voucherUsed);
          var WFCreateVoucherDiscountUsed = new WFCreateVoucherDiscountUsed(messageBrokerDiscountUsed);
          WFCreateVoucherDiscountUsed.Run();
          var VoucherDiscountUsedResult = WFCreateVoucherDiscountUsed.GetResult();

            



          

         //  var apiResponse = Controller.PostVoucherGeneration(voucherGeneration);

         // Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);

          // -------------------------------------------------------
            
          /* Order.OrderItem.VoucherMetadataItem metaItem = new Order.OrderItem.VoucherMetadataItem() { Item = ".it" };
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

          var apiResponse2 = Controller.PostVoucherDiscountUsed(voucherDiscountUsed);

          Assert.IsTrue(apiResponse2.Success, "Web api error: {0}", apiResponse2.ResultMessage);

          // -------------------------------------------------------
          // DeleteVoucherDiscountUsed

          var apiResponse3 = Controller.DeleteVoucherDiscountUsed(apiResponse2.Body.UseID);

          Assert.IsTrue(apiResponse3.Success, "Web api error: {0}", apiResponse3.ResultMessage); */
        }




        [TestMethod]
        public void Get_Voucher_Discount_NotFound()
        {
            var userContext = new UserContext
            {
                CompanyID = 1,
                UserName = "voucher-admin@aruba.it",
            };


            var orderItem1 = new Order.OrderItem
            {
                Code = Guid.NewGuid().ToString(),

                ProductFamilyCode = Guid.NewGuid().ToString(),
                ArticleCode = Guid.NewGuid().ToString(),

                PurchaseTypeCode = Guid.NewGuid().ToString(),
                Amount = 4m
            };

            var order = new Order()
            {
                CompanyCode = Guid.NewGuid().ToString(),
                SalesAreaCode = Guid.NewGuid().ToString(),
                Username = Guid.NewGuid().ToString(),
                Code = Guid.NewGuid().ToString(),
                VoucherCode = Guid.NewGuid().ToString(),
                Items = new List<Order.OrderItem>(new Order.OrderItem[] 
                {
                    orderItem1,
                })
            };

            var voucher_ReadModelInterface = new Aruba.Interfaces.ReadModel.VOUCHER_ReadModelInterface(userContext);
            var voucherDiscountResult = voucher_ReadModelInterface.GetVoucherDiscount(order);

            Assert.AreEqual(Aruba.Business.ReadModel.Enums.VoucherDiscountFailedReason.NotFound, voucherDiscountResult.DiscountFailedReason);
        }

        [TestMethod]
        public void Get_Voucher_Discount_OrderAmount_Exceeed()
        {
            var userContext = new UserContext
            {
                CompanyID = 1,
                UserName = "voucher-admin@aruba.it",
            };

            VoucherMetadataRule metadataRule = new VoucherMetadataRule()
            {
                Allow = true,
                CompanyCode = "Aruba",
                MetadataCode = ".it"
            };
            List<VoucherMetadataRule> metadataRules = new List<VoucherMetadataRule>();
            metadataRules.Add(metadataRule);

            var voucher = new Aruba.Business.DTO.Voucher.Voucher
            {
                Code = Guid.NewGuid().ToString(),
                AllowOnlyMetadataRules = true,
                DiscountArticleCode = Guid.NewGuid().ToString(),
                MetadataRules = metadataRules,
                DiscountTypeID = (int)VoucherDiscountType.Fixed,
                DiscountValue = 5m,
            };


            var voucher_ModelInterface = new VOUCHER_ModelInterface(userContext);
            voucher_ModelInterface.InsertVoucher(voucher);

            var orderItem1 = new Order.OrderItem
            {
                Code = Guid.NewGuid().ToString(),
                ProductFamilyCode = Guid.NewGuid().ToString(),
                ArticleCode = Guid.NewGuid().ToString(),

                PurchaseTypeCode = Guid.NewGuid().ToString(),
                Amount = 4m,
                VAT = 0.1m,
            };

            var order = new Order()
            {
                CompanyCode = Guid.NewGuid().ToString(),
                SalesAreaCode = Guid.NewGuid().ToString(),
                Username = Guid.NewGuid().ToString(),
                Code = Guid.NewGuid().ToString(),
                VoucherCode = voucher.Code,
                Items = new List<Order.OrderItem>(new Order.OrderItem[] 
                {
                    orderItem1,
                })
            };

            var voucher_ReadModelInterface = new Aruba.Interfaces.ReadModel.VOUCHER_ReadModelInterface(userContext);
            var voucherDiscountResult = voucher_ReadModelInterface.GetVoucherDiscount(order);

            Assert.AreEqual(orderItem1.Amount + (orderItem1.Amount * orderItem1.VAT), voucherDiscountResult.DiscountAmount);
        }

        [TestMethod]
        public void Get_Voucher_Discount_MaxNumberOfUsesReached()
        {
            var userContext = new UserContext
            {
                CompanyID = 1,
                UserName = "voucher-admin@aruba.it",
            };


            var voucher = new Aruba.Business.DTO.Voucher.Voucher
            {
                Code = Guid.NewGuid().ToString(),
                DiscountArticleCode = Guid.NewGuid().ToString(),
                DiscountTypeID = (int)VoucherDiscountType.Fixed,
                DiscountValue = 2m,
                SameLoginMaxNumberOfUses = 1,
                MaxNumberOfUses = 2,
            };


            var voucher_ModelInterface = new VOUCHER_ModelInterface(userContext);
            voucher_ModelInterface.InsertVoucher(voucher);


            var orderItem1 = new Order.OrderItem
            {
                Code = Guid.NewGuid().ToString(),

                ProductFamilyCode = Guid.NewGuid().ToString(),
                ArticleCode = Guid.NewGuid().ToString(),

                PurchaseTypeCode = Guid.NewGuid().ToString(),
                Amount = 4m
            };

            var orderItem2 = new Order.OrderItem
            {
                Code = Guid.NewGuid().ToString(),

                ProductFamilyCode = Guid.NewGuid().ToString(),
                ArticleCode = Guid.NewGuid().ToString(),

                PurchaseTypeCode = Guid.NewGuid().ToString(),
                Amount = 6m
            };

            var order = new Order()
            {
                CompanyCode = Guid.NewGuid().ToString(),
                SalesAreaCode = Guid.NewGuid().ToString(),
                Username = Guid.NewGuid().ToString(),
                Code = Guid.NewGuid().ToString(),
                VoucherCode = voucher.Code,
                Items = new List<Order.OrderItem>(new Order.OrderItem[] 
                {
                    orderItem1,
                    orderItem2,
                })
            };


            //  voucher use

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
                                 IsPromotionalArticle = orderItem1.IsPromotionalArticle,
                         },
                         new Order.OrderItem
                         { 
                             Code = orderItem2.Code,
                              PurchaseTypeCode = orderItem2.PurchaseTypeCode,
                               Amount = orderItem2.Amount,
                                ArticleCode = orderItem2.ArticleCode,
                                 ProductFamilyCode = orderItem2.ProductFamilyCode,
                                 IsPromotionalArticle = orderItem2.IsPromotionalArticle,
                         }
                    }),
                },
                VoucherID = voucher.ID,
                VoucherVersion = 1,
            };


            var voucherDiscountUsedResult = voucher_ModelInterface.CreateVoucherDiscountUsed(voucherDiscountUsed);
            if (voucherDiscountUsedResult.DiscountUsedFailedReason != null)
                throw new Exception("DiscountUsedFailedReason: " + voucherDiscountUsedResult.DiscountUsedFailedReason.ToString());


            /* same login */

            // voucher use 

            var messageBrokerRequest = GetMessageBrokerRequest(voucherDiscountUsed);

            var wfCreateVoucherDiscountUsed = new WFCreateVoucherDiscountUsed(messageBrokerRequest);
            wfCreateVoucherDiscountUsed.Run();

            Assert.AreEqual(Aruba.Business.ReadModel.Enums.VoucherUsedFailedReason.MaxNumberOfUsesReached, wfCreateVoucherDiscountUsed.Result.DiscountUsedFailedReason);

            // get voucher discount 

            var voucher_ReadModelInterface = new Aruba.Interfaces.ReadModel.VOUCHER_ReadModelInterface(userContext);
            var voucherDiscountResult = voucher_ReadModelInterface.GetVoucherDiscount(order);

            Assert.AreEqual(Aruba.Business.ReadModel.Enums.VoucherDiscountFailedReason.MaxNumberOfUsesReached, voucherDiscountResult.DiscountFailedReason);


            /* other login */

            //  voucher use

            voucherDiscountUsed.Order.Username = Guid.NewGuid().ToString();

            voucherDiscountUsedResult = voucher_ModelInterface.CreateVoucherDiscountUsed(voucherDiscountUsed);
            if (voucherDiscountUsedResult.DiscountUsedFailedReason != null)
                throw new Exception("DiscountUsedFailedReason: " + voucherDiscountUsedResult.DiscountUsedFailedReason.ToString());


            messageBrokerRequest = GetMessageBrokerRequest(voucherDiscountUsed);

            wfCreateVoucherDiscountUsed = new WFCreateVoucherDiscountUsed(messageBrokerRequest);
            wfCreateVoucherDiscountUsed.Run();

            Assert.AreEqual(Aruba.Business.ReadModel.Enums.VoucherUsedFailedReason.MaxNumberOfUsesReached, wfCreateVoucherDiscountUsed.Result.DiscountUsedFailedReason);


            // get voucher discount

            voucherDiscountResult = voucher_ReadModelInterface.GetVoucherDiscount(order);

            Assert.AreEqual(Aruba.Business.ReadModel.Enums.VoucherDiscountFailedReason.MaxNumberOfUsesReached, voucherDiscountResult.DiscountFailedReason);
        }

        [TestMethod]
        public void Get_Voucher_Discount_And_Use_And_Undo()
        {
            Get_Voucher_Discount_And_Use_And_Undo(VoucherDiscountType.Fixed, null, null, true);

            Get_Voucher_Discount_And_Use_And_Undo(VoucherDiscountType.Fixed, null, null, false);
            Get_Voucher_Discount_And_Use_And_Undo(VoucherDiscountType.Fixed, VoucherDiscountType.Fixed, null, false);
            Get_Voucher_Discount_And_Use_And_Undo(VoucherDiscountType.Fixed, VoucherDiscountType.Percentage, null, false);
            Get_Voucher_Discount_And_Use_And_Undo(VoucherDiscountType.Fixed, null, VoucherDiscountType.Fixed, false);
            Get_Voucher_Discount_And_Use_And_Undo(VoucherDiscountType.Fixed, null, VoucherDiscountType.Percentage, false);

            Get_Voucher_Discount_And_Use_And_Undo(VoucherDiscountType.Percentage, null, null, false);
            Get_Voucher_Discount_And_Use_And_Undo(VoucherDiscountType.Percentage, VoucherDiscountType.Fixed, null, false);
            Get_Voucher_Discount_And_Use_And_Undo(VoucherDiscountType.Percentage, VoucherDiscountType.Percentage, null, false);
            Get_Voucher_Discount_And_Use_And_Undo(VoucherDiscountType.Percentage, null, VoucherDiscountType.Fixed, false);
            Get_Voucher_Discount_And_Use_And_Undo(VoucherDiscountType.Percentage, null, VoucherDiscountType.Percentage, false);
        }

        [TestMethod]
        public void Generate_Template_Voucher()
        {
            this.GenerateTemplateVoucher_OK("ARUBA", DateTime.Now, new List<string>() { "3" });
        }

        [TestMethod]
        public void Create_Voucher_Template()
        {
            var templateToCreate = CreateBrandNewVoucherTemplate();

            var messageBrokerRequest = GetMessageBrokerRequest(templateToCreate);

            var wfCreateVoucherTemplate = new WFCreateVoucherTemplate(messageBrokerRequest);
            wfCreateVoucherTemplate.Run();

            Assert.IsTrue(wfCreateVoucherTemplate.IsSuccess, "Workflow not success: {0}", wfCreateVoucherTemplate.GetErrorDescription());
            Assert.IsTrue(wfCreateVoucherTemplate.Result > 0);
        }

        [TestMethod]
        public void Create_Voucher_Template_OverlappingError()
        {
            var templateToCreate = CreateBrandNewVoucherTemplate();

            //Modify Template to be overlapping
            templateToCreate.ProductFamilyRules.Add(new TemplateProductFamilyRule()
            {
                Allow = true,
                ProductFamilyCode = "4" //Server Dedicati
            });
            templateToCreate.ValidityBeginUtc = new DateTime(2015, 10, 14, 22, 0, 0, DateTimeKind.Utc);
            templateToCreate.ValidityEndUtc = new DateTime(2015, 10, 17, 22, 0, 0, DateTimeKind.Utc);

            var messageBrokerRequest = GetMessageBrokerRequest(templateToCreate);

            var wfCreateVoucherTemplate = new WFCreateVoucherTemplate(messageBrokerRequest);
            wfCreateVoucherTemplate.Run();

            Assert.IsTrue(!wfCreateVoucherTemplate.IsSuccess, "Workflow success");
            Assert.IsTrue(wfCreateVoucherTemplate.Result == 0, "Warning: template created");
            Assert.AreEqual(wfCreateVoucherTemplate.Error.MessageCode.Code, Aruba.MessageCodesVoucher.ERR_SAVE_TEMPLATE_OVERLAPPING.Code, " Message Code Not Correct: {0}", wfCreateVoucherTemplate.Error.MessageCode.Code);
        }

        [TestMethod]
        public void Update_Voucher_Template()
        {
            int templateID = 5;

            #region GET TEMPLATE TO MODIFY
            var templateToUpdate = new VoucherTemplate();
            var userContext = new UserContext
            {
                CompanyID = 1,
                UserName = "voucher-admin@aruba.it",
            };
            var voucher_ReadModelInterface = new Aruba.Interfaces.ReadModel.VOUCHER_ReadModelInterface(userContext);
            var getTemplateResult = voucher_ReadModelInterface.GetTemplate("ARUBA", templateID);

            templateToUpdate.ID = getTemplateResult.ID;
            templateToUpdate.Description = getTemplateResult.Description;
            templateToUpdate.CompanyCode = "ARUBA";
            templateToUpdate.ValidityBeginUtc = getTemplateResult.ValidityBeginUtc;
            templateToUpdate.ValidityEndUtc = getTemplateResult.ValidityEndUtc;

            var productFamilyRules = new List<TemplateProductFamilyRule>();
            if (getTemplateResult.TemplateProductFamilyRules != null)
            {
                foreach (var rule in getTemplateResult.TemplateProductFamilyRules)
                {
                    productFamilyRules.Add(new TemplateProductFamilyRule()
                    {
                        Allow = true,
                        ProductFamilyCode = rule.ProductFamilyCode
                    });
                }
            }
            templateToUpdate.ProductFamilyRules = productFamilyRules;

            var getVoucherResult = voucher_ReadModelInterface.GetVoucher(getTemplateResult.VoucherID);

            templateToUpdate.Voucher = Map_GetVoucherResult_Voucher(getVoucherResult);

            #endregion GET TEMPLATE TO MODIFY

            #region MODIFY SOME DATA
            
            templateToUpdate.Description += " edited in UNIT TEST";

            var newSalesAreaRules = new List<VoucherSalesAreaRule>();
            newSalesAreaRules.Add(new VoucherSalesAreaRule
                {
                    Allow = true,
                    CompanyCode = "ARUBA",
                    SalesAreaCode = "2"
                });
            newSalesAreaRules.Add(new VoucherSalesAreaRule
                {
                    Allow = true,
                    CompanyCode = "ARUBA",
                    SalesAreaCode = "3"
                });
            templateToUpdate.Voucher.SalesAreaRules = newSalesAreaRules;

            var newProductFamilyRules = new List<VoucherProductFamilyRule>();
            newProductFamilyRules.Add(new VoucherProductFamilyRule
                {
                    Allow = true,
                    CompanyCode = "ARUBA",
                    ProductFamilyCode = "1"
                });
            newProductFamilyRules.Add(new VoucherProductFamilyRule
            {
                Allow = true,
                CompanyCode = "ARUBA",
                ProductFamilyCode = "2"
            });
            templateToUpdate.Voucher.ProductFamilyRules = newProductFamilyRules;

            var newArticleRules = new List<VoucherArticleRule>();
            newArticleRules.Add(new VoucherArticleRule
            {
                Allow = true,
                ArticleCode = "1246",
                CompanyCode = "ARUBA"
            });
            templateToUpdate.Voucher.ArticleRules = newArticleRules;
            #endregion MODIFY SOME DATA
            
            var messageBrokerRequest = GetMessageBrokerRequest(templateToUpdate);
            var wfUpdateVoucherTemplate = new WFUpdateVoucherTemplate(messageBrokerRequest);
            wfUpdateVoucherTemplate.Run();

            Assert.IsTrue(wfUpdateVoucherTemplate.IsSuccess, "Workflow not success: {0}", wfUpdateVoucherTemplate.GetErrorDescription());
        }

        [TestMethod]
        public void Delete_Voucher_Template_OK()
        {
            var templateDeletion = new TemplateDeletion()
                {
                    Operator = "Unit-Test",
                    TemplateID = 5
                };

            var messageBrokerRequest = GetMessageBrokerRequest(templateDeletion);
            var wfUpdateVoucherTemplate = new WFDeleteTemplate(messageBrokerRequest);
            wfUpdateVoucherTemplate.Run();

            Assert.IsTrue(wfUpdateVoucherTemplate.IsSuccess, "Workflow not success: {0}", wfUpdateVoucherTemplate.GetErrorDescription());
        }

        [TestMethod]
        public void Delete_Voucher_Template_KO()
        {
            var templateDeletion = new TemplateDeletion()
            {
                Operator = "Unit-Test",
                TemplateID = -1
            };

            var messageBrokerRequest = GetMessageBrokerRequest(templateDeletion);
            var wfUpdateVoucherTemplate = new WFDeleteTemplate(messageBrokerRequest);
            wfUpdateVoucherTemplate.Run();

            Assert.IsTrue(!wfUpdateVoucherTemplate.IsSuccess, "Workflow success");
        }

        [TestMethod]
        public void Get_Promotional_Vouchers()
        {
            var userContext = new UserContext
            {
                CompanyID = 1,
                UserName = "admin-intranet@aruba.it",
            };

            var promoVoucherRqList = new List<PromotionalVoucherRequest>();

            var promoVoucherRq = new PromotionalVoucherRequest()
            {
                CompanyCode = "ARUBA",
                RefCode = "UnitTestRequest",
                ValidityBeginUtc = new DateTime(2015, 12, 01),
                ValidityEndUtc = new DateTime(2016, 01, 31),
                ProductFamilyCode = "1",
                ArticleCode = "1881"
            };

            promoVoucherRqList.Add(promoVoucherRq);

            var voucher_ReadModelInterface = new Aruba.Interfaces.ReadModel.VOUCHER_ReadModelInterface(userContext);
            var promotionalVoucherResult = voucher_ReadModelInterface.GetPromotionalVouchers(promoVoucherRqList);

            Assert.IsTrue(promotionalVoucherResult.PromotionalVouchers.Count >= 0);
        }

        #region private

        private void Get_Voucher_Discount_AllowOnly_NotAllowed(bool allowOnlyValidRangeRules, bool allowOnlyCompanyRules, bool allowOnlyLoginRules, bool allowOnlySalesAreaRules, bool allowOnlyProductFamilyRules, bool allowOnlyArticleRules, bool allowOnlyPurchaseTypeRules)
        {
            var voucherCode = Guid.NewGuid().ToString();

            var orderItem1 = new Order.OrderItem
            {
                Code = Guid.NewGuid().ToString(),

                ProductFamilyCode = Guid.NewGuid().ToString(),
                ArticleCode = Guid.NewGuid().ToString(),

                PurchaseTypeCode = Guid.NewGuid().ToString(),

                Amount = 123.456m,
            };

            var order = new Order()
            {
                CompanyCode = Guid.NewGuid().ToString(),
                SalesAreaCode = Guid.NewGuid().ToString(),
                Username = Guid.NewGuid().ToString(),
                Code = Guid.NewGuid().ToString(),
                VoucherCode = voucherCode,
                Items = new List<Order.OrderItem>(new Order.OrderItem[] 
                {
                    orderItem1,
                })
            };

            var userContext = new UserContext
            {
                CompanyID = 1,
                UserName = "voucher-admin@aruba.it",
            };

            var voucher = new Aruba.Business.DTO.Voucher.Voucher
            {
                Code = voucherCode,
                DiscountArticleCode = Guid.NewGuid().ToString(),
                DiscountValue = 5m,
                AllowOnlyValidityRangeRules = allowOnlyValidRangeRules,
                AllowOnlyCompanyRules = allowOnlyCompanyRules,
                AllowOnlyLoginRules = allowOnlyLoginRules,
                AllowOnlySalesAreaRules = allowOnlySalesAreaRules,
                AllowOnlyProductFamilyRules = allowOnlyProductFamilyRules,
                AllowOnlyArticleRules = allowOnlyArticleRules,
                AllowOnlyPurchaseTypeRules = allowOnlyPurchaseTypeRules,
                ValidityRangeRules = new List<VoucherValidityRangeRule>(new VoucherValidityRangeRule[]
                {
                    new VoucherValidityRangeRule
                    {
                        ValidityBeginUtc = DateTime.UtcNow.AddDays(1),
                        ValidityEndUtc = DateTime.UtcNow.AddDays(2),
                        Allow = true,
                    }
                }),
                CompanyRules = new List<VoucherCompanyRule>(new VoucherCompanyRule[]
                {
                     new VoucherCompanyRule
                     {
                         CompanyCode = Guid.NewGuid().ToString(),
                         Allow = true,
                     }
                }),
                LoginRules = new List<VoucherLoginRule>(new VoucherLoginRule[]
                {
                    new VoucherLoginRule
                    {
                        CompanyCode = order.CompanyCode,
                        Username = Guid.NewGuid().ToString(),
                        Allow = true,
                    },
                    new VoucherLoginRule
                    {
                        CompanyCode = Guid.NewGuid().ToString(),
                        Username = order.Username,
                        Allow = true,
                    }
                }),
                SalesAreaRules = new List<VoucherSalesAreaRule>(new VoucherSalesAreaRule[]
                {
                     new VoucherSalesAreaRule
                     {
                         CompanyCode = order.CompanyCode,
                         SalesAreaCode = Guid.NewGuid().ToString(),
                         Allow = true,
                     },
                     new VoucherSalesAreaRule
                     {
                         CompanyCode = Guid.NewGuid().ToString(),
                         SalesAreaCode = order.SalesAreaCode,
                         Allow = true,
                     }
                }),
                ProductFamilyRules = new List<VoucherProductFamilyRule>(new VoucherProductFamilyRule[]
                {
                     new VoucherProductFamilyRule
                     {
                         CompanyCode = order.CompanyCode,
                         ProductFamilyCode = Guid.NewGuid().ToString(),
                         Allow = true,
                     },
                     new VoucherProductFamilyRule
                     {
                         CompanyCode = Guid.NewGuid().ToString(),
                         ProductFamilyCode = orderItem1.ProductFamilyCode,
                         Allow = true,
                     }
                }),
                ArticleRules = new List<VoucherArticleRule>(new VoucherArticleRule[]
                {
                     new VoucherArticleRule
                     {
                         CompanyCode = order.CompanyCode,
                         ArticleCode = Guid.NewGuid().ToString(),
                         Allow = true,
                     },
                     new VoucherArticleRule
                     {
                         CompanyCode = Guid.NewGuid().ToString(),
                         ArticleCode = orderItem1.ArticleCode,
                         Allow = true,
                     }
                }),
                PurchaseTypeRules = new List<VoucherPurchaseTypeRule>(new VoucherPurchaseTypeRule[]
                {
                     new VoucherPurchaseTypeRule
                     {
                        PurchaseTypeCode = Guid.NewGuid().ToString(),
                        Allow = true,
                     },
                }),
            };

            var voucher_ModelInterface = new VOUCHER_ModelInterface(userContext);
            voucher_ModelInterface.InsertVoucher(voucher);


            // get voucher discount

            var voucher_ReadModelInterface = new Aruba.Interfaces.ReadModel.VOUCHER_ReadModelInterface(userContext);
            var voucherDiscountResult = voucher_ReadModelInterface.GetVoucherDiscount(order);

            if (allowOnlyProductFamilyRules || allowOnlyArticleRules || allowOnlyPurchaseTypeRules)
            {
                Assert.AreEqual(1, voucherDiscountResult.DiscountItems.Count);
                Assert.AreEqual(Aruba.Business.ReadModel.Enums.VoucherDiscountItemFailedReason.NotAllowed, voucherDiscountResult.DiscountItems.Single().DiscountItemFailedReason);
            }
            else
            {
                Assert.AreEqual(0, voucherDiscountResult.DiscountItems.Count);
                Assert.AreEqual(Aruba.Business.ReadModel.Enums.VoucherDiscountFailedReason.NotAllowed, voucherDiscountResult.DiscountFailedReason);
            }
        }

        private void Get_Voucher_Discount_NotAllowed(bool validRangeNotAllowed, bool companyNotAllowed, bool loginNotAllowed, bool salesAreNotAllowed, bool productFamilyNotAllowed, bool articleNotAllowed, bool purchaseTypeNotAllowed)
        {
            var voucherValidityRangeRule_List = default(List<VoucherValidityRangeRule>);
            var voucherValidityRangeRule = default(VoucherValidityRangeRule);

            if (validRangeNotAllowed)
            {
                voucherValidityRangeRule = new VoucherValidityRangeRule
                {
                    ValidityBeginUtc = DateTime.UtcNow.AddDays(-1),
                    ValidityEndUtc = DateTime.UtcNow.AddDays(1),
                    Allow = false,
                };

                voucherValidityRangeRule_List = new List<VoucherValidityRangeRule>();
                voucherValidityRangeRule_List.Add(voucherValidityRangeRule);

                voucherValidityRangeRule_List.Add(new VoucherValidityRangeRule
                {
                    ValidityBeginUtc = DateTime.UtcNow.AddDays(1),
                    ValidityEndUtc = DateTime.UtcNow.AddDays(2),
                    Allow = true,
                });
            }


            var voucherCompanyRule_List = default(List<VoucherCompanyRule>);
            var voucherCompanyRule = default(VoucherCompanyRule);

            if (companyNotAllowed)
            {
                voucherCompanyRule = new VoucherCompanyRule
                {
                    CompanyCode = Guid.NewGuid().ToString(),
                    Allow = false,
                };

                voucherCompanyRule_List = new List<VoucherCompanyRule>();
                voucherCompanyRule_List.Add(voucherCompanyRule);

                voucherCompanyRule_List.Add(new VoucherCompanyRule
                {
                    CompanyCode = Guid.NewGuid().ToString(),
                    Allow = true,
                });
            }

            var voucherLoginRule_List = default(List<VoucherLoginRule>);
            var voucherLoginRule = default(VoucherLoginRule);

            if (loginNotAllowed)
            {
                voucherLoginRule = new VoucherLoginRule
                {
                    Username = Guid.NewGuid().ToString(),
                    CompanyCode = Guid.NewGuid().ToString(),
                    Allow = false,
                };

                voucherLoginRule_List = new List<VoucherLoginRule>();
                voucherLoginRule_List.Add(voucherLoginRule);

                voucherLoginRule_List.Add(new VoucherLoginRule
                {
                    Username = voucherLoginRule.Username,
                    CompanyCode = Guid.NewGuid().ToString(),
                    Allow = true,
                });

                voucherLoginRule_List.Add(new VoucherLoginRule
                {
                    Username = Guid.NewGuid().ToString(),
                    CompanyCode = voucherLoginRule.CompanyCode,
                    Allow = true,
                });
            }


            var voucherSalesAreaRule_List = default(List<VoucherSalesAreaRule>);
            var voucherSalesAreaRule = default(VoucherSalesAreaRule);

            if (salesAreNotAllowed)
            {
                voucherSalesAreaRule = new VoucherSalesAreaRule
                {
                    SalesAreaCode = Guid.NewGuid().ToString(),
                    CompanyCode = Guid.NewGuid().ToString(),
                    Allow = false,
                };

                voucherSalesAreaRule_List = new List<VoucherSalesAreaRule>();
                voucherSalesAreaRule_List.Add(voucherSalesAreaRule);

                voucherSalesAreaRule_List.Add(new VoucherSalesAreaRule
                {
                    SalesAreaCode = Guid.NewGuid().ToString(),
                    CompanyCode = voucherSalesAreaRule.CompanyCode,
                    Allow = true,
                });

                voucherSalesAreaRule_List.Add(new VoucherSalesAreaRule
                {
                    SalesAreaCode = voucherSalesAreaRule.SalesAreaCode,
                    CompanyCode = Guid.NewGuid().ToString(),
                    Allow = true,
                });
            }



            var voucherProductFamilyRule_List = default(List<VoucherProductFamilyRule>);
            var voucherProductFamilyRule = default(VoucherProductFamilyRule);

            if (productFamilyNotAllowed)
            {
                voucherProductFamilyRule = new VoucherProductFamilyRule
                {
                    ProductFamilyCode = Guid.NewGuid().ToString(),
                    CompanyCode = Guid.NewGuid().ToString(),
                    Allow = false,
                };

                voucherProductFamilyRule_List = new List<VoucherProductFamilyRule>();
                voucherProductFamilyRule_List.Add(voucherProductFamilyRule);

                voucherProductFamilyRule_List.Add(new VoucherProductFamilyRule
                {
                    ProductFamilyCode = voucherProductFamilyRule.ProductFamilyCode,
                    CompanyCode = Guid.NewGuid().ToString(),
                    Allow = true,
                });

                voucherProductFamilyRule_List.Add(new VoucherProductFamilyRule
                {
                    ProductFamilyCode = Guid.NewGuid().ToString(),
                    CompanyCode = voucherProductFamilyRule.CompanyCode,
                    Allow = true,
                });
            }


            var voucherArticleRule_List = default(List<VoucherArticleRule>);
            var voucherArticleRule = default(VoucherArticleRule);

            if (articleNotAllowed)
            {
                voucherArticleRule = new VoucherArticleRule
                {
                    CompanyCode = Guid.NewGuid().ToString(),
                    ArticleCode = Guid.NewGuid().ToString(),
                    Allow = false,
                };

                voucherArticleRule_List = new List<VoucherArticleRule>();
                voucherArticleRule_List.Add(voucherArticleRule);

                voucherArticleRule_List.Add(new VoucherArticleRule
                {
                    CompanyCode = voucherArticleRule.CompanyCode,
                    ArticleCode = Guid.NewGuid().ToString(),
                    Allow = true,
                });

                voucherArticleRule_List.Add(new VoucherArticleRule
                {
                    CompanyCode = Guid.NewGuid().ToString(),
                    ArticleCode = voucherArticleRule.ArticleCode,
                    Allow = true,
                });
            }


            var voucherPurchaseTypeRule_List = default(List<VoucherPurchaseTypeRule>);
            var voucherPurchaseTypeRule = default(VoucherPurchaseTypeRule);

            if (articleNotAllowed)
            {
                voucherPurchaseTypeRule = new VoucherPurchaseTypeRule
                {
                    PurchaseTypeCode = Guid.NewGuid().ToString(),
                    Allow = false,
                };

                voucherPurchaseTypeRule_List = new List<VoucherPurchaseTypeRule>();
                voucherPurchaseTypeRule_List.Add(voucherPurchaseTypeRule);

                voucherPurchaseTypeRule_List.Add(new VoucherPurchaseTypeRule
                {
                    PurchaseTypeCode = Guid.NewGuid().ToString(),
                    Allow = true,
                });
            }

            var userContext = new UserContext
            {
                CompanyID = 1,
                UserName = "voucher-admin@aruba.it",
            };

            var voucher = new Aruba.Business.DTO.Voucher.Voucher
            {
                Code = Guid.NewGuid().ToString(),
                DiscountArticleCode = Guid.NewGuid().ToString(),
                DiscountValue = 5m,

                AllowOnlyValidityRangeRules = validRangeNotAllowed,
                AllowOnlyCompanyRules = companyNotAllowed,
                AllowOnlyLoginRules = loginNotAllowed,
                AllowOnlySalesAreaRules = salesAreNotAllowed,
                AllowOnlyProductFamilyRules = productFamilyNotAllowed,
                AllowOnlyArticleRules = articleNotAllowed,
                AllowOnlyPurchaseTypeRules = purchaseTypeNotAllowed,

                ValidityRangeRules = voucherValidityRangeRule_List,
                CompanyRules = voucherCompanyRule_List,
                LoginRules = voucherLoginRule_List,
                SalesAreaRules = voucherSalesAreaRule_List,
                ProductFamilyRules = voucherProductFamilyRule_List,
                ArticleRules = voucherArticleRule_List,
                PurchaseTypeRules = voucherPurchaseTypeRule_List,
            };

            var voucher_ModelInterface = new VOUCHER_ModelInterface(userContext);
            voucher_ModelInterface.InsertVoucher(voucher);


            // get voucher discount

            var orderItem1 = new Order.OrderItem
            {
                Code = Guid.NewGuid().ToString(),

                ProductFamilyCode = productFamilyNotAllowed ? voucherProductFamilyRule.ProductFamilyCode : Guid.NewGuid().ToString(),
                ArticleCode = articleNotAllowed ? voucherArticleRule.ArticleCode : Guid.NewGuid().ToString(),
                PurchaseTypeCode = Guid.NewGuid().ToString(),
                Amount = 123.456m,
            };

            var companyCode = default(string);

            if (companyNotAllowed)
            {
                companyCode = voucherCompanyRule.CompanyCode;
            }
            else if (loginNotAllowed)
            {
                companyCode = voucherLoginRule.CompanyCode;
            }
            else if (salesAreNotAllowed)
            {
                companyCode = voucherSalesAreaRule.CompanyCode;
            }
            else if (productFamilyNotAllowed)
            {
                companyCode = voucherProductFamilyRule.CompanyCode;
            }
            else if (articleNotAllowed)
            {
                companyCode = voucherArticleRule.CompanyCode;
            }
            else
            {
                companyCode = Guid.NewGuid().ToString();
            }

            var order = new Order()
            {
                CompanyCode = companyCode,
                SalesAreaCode = salesAreNotAllowed ? voucherSalesAreaRule.SalesAreaCode : Guid.NewGuid().ToString(),
                Username = loginNotAllowed ? voucherLoginRule.Username : Guid.NewGuid().ToString(),
                Code = Guid.NewGuid().ToString(),
                VoucherCode = voucher.Code,
                Items = new List<Order.OrderItem>(new Order.OrderItem[] 
                {
                    orderItem1,
                }),
            };


            var voucher_ReadModelInterface = new Aruba.Interfaces.ReadModel.VOUCHER_ReadModelInterface(userContext);
            var voucherDiscountResult = voucher_ReadModelInterface.GetVoucherDiscount(order);

            if (productFamilyNotAllowed || articleNotAllowed || purchaseTypeNotAllowed)
            {
                Assert.AreEqual(1, voucherDiscountResult.DiscountItems.Count);
                Assert.AreEqual(Aruba.Business.ReadModel.Enums.VoucherDiscountItemFailedReason.NotAllowed, voucherDiscountResult.DiscountItems.Single().DiscountItemFailedReason);
            }
            else
            {
                Assert.AreEqual(0, voucherDiscountResult.DiscountItems.Count);
                Assert.AreEqual(Aruba.Business.ReadModel.Enums.VoucherDiscountFailedReason.NotAllowed, voucherDiscountResult.DiscountFailedReason);
            }
        }

        private void Get_Voucher_Discount_And_Use_And_Undo(VoucherDiscountType discountType, VoucherDiscountType? maxDiscountTypeLimited, VoucherDiscountType? minDiscountedTypeLimited, bool usernameEmpty)
        {
            var userContext = new UserContext
            {
                CompanyID = 1,
                UserName = "voucher-admin@aruba.it",
            };

            var voucherCode1 = Guid.NewGuid().ToString();
            var voucherCode2 = Guid.NewGuid().ToString();

            var orderItem1 = new Order.OrderItem
            {
                Code = Guid.NewGuid().ToString(),

                ProductFamilyCode = Guid.NewGuid().ToString(),
                ArticleCode = Guid.NewGuid().ToString(),

                PurchaseTypeCode = Guid.NewGuid().ToString(),
                IsPromotionalArticle = true,

                Amount = 4m
            };

            var orderItem2 = new Order.OrderItem
            {
                Code = Guid.NewGuid().ToString(),

                ProductFamilyCode = Guid.NewGuid().ToString(),
                ArticleCode = Guid.NewGuid().ToString(),

                PurchaseTypeCode = Guid.NewGuid().ToString(),
                IsPromotionalArticle = true,

                Amount = 6m
            };

            var order = new Order()
            {
                CompanyCode = Guid.NewGuid().ToString(),
                SalesAreaCode = Guid.NewGuid().ToString(),
                Username = usernameEmpty ? null : Guid.NewGuid().ToString(),
                Code = Guid.NewGuid().ToString(),
                Items = new List<Order.OrderItem>(new Order.OrderItem[] 
                {
                    orderItem1,
                    orderItem2,
                })
            };

            var expectedDiscountAmount_Voucher1 = 0m;
            var expectedDiscountAmount_Voucher2 = 0m;

            var discountValue = 0m;
            switch (discountType)
            {
                case VoucherDiscountType.Fixed:
                    discountValue = 3m;
                    expectedDiscountAmount_Voucher1 = 3m;
                    expectedDiscountAmount_Voucher2 = 3m;
                    break;
                case VoucherDiscountType.Percentage:
                    discountValue = 0.8m;
                    expectedDiscountAmount_Voucher1 = 3.2m;
                    expectedDiscountAmount_Voucher2 = 4.8m;
                    break;
            }

            var discountValueLimited = 0m;
            if (maxDiscountTypeLimited != null)
            {
                switch (maxDiscountTypeLimited)
                {
                    case VoucherDiscountType.Fixed:
                        discountValueLimited = 0.5m;
                        expectedDiscountAmount_Voucher1 = 0.5m;
                        expectedDiscountAmount_Voucher2 = 0.5m;
                        break;
                    case VoucherDiscountType.Percentage:
                        discountValueLimited = 0.1m;
                        expectedDiscountAmount_Voucher1 = 0.4m;
                        expectedDiscountAmount_Voucher2 = 0.6m;
                        break;
                }
            }
            else if (minDiscountedTypeLimited != null)
            {
                switch (minDiscountedTypeLimited)
                {
                    case VoucherDiscountType.Fixed:
                        discountValueLimited = 3.5m;
                        expectedDiscountAmount_Voucher1 = 0.5m;
                        break;
                    case VoucherDiscountType.Percentage:
                        discountValueLimited = 0.5m;
                        expectedDiscountAmount_Voucher1 = 2m;
                        expectedDiscountAmount_Voucher2 = 3m;
                        break;
                }
            }


            var voucher1 = new Aruba.Business.DTO.Voucher.Voucher
            {
                Code = voucherCode1,
                DiscountArticleCode = Guid.NewGuid().ToString(),
                DiscountTypeID = (int)discountType,
                DiscountValue = discountValue,
                MaxDiscountTypeID = (int?)maxDiscountTypeLimited,
                MaxDiscountValue = discountValueLimited,
                MaxDiscountThresholdActionID = (int)VoucherDiscountThresholdAction.Limit,
                MinDiscountedTypeID = (int?)minDiscountedTypeLimited,
                MinDiscountedValue = discountValueLimited,
                MinDiscountedThresholdActionID = (int)VoucherDiscountThresholdAction.Limit,
                AllowOnlyArticleRules = false,
                AllowOnlyProductFamilyRules = false,
                AllowOnlyPurchaseTypeRules = false,
                AllowPromotionalArticles = true,
                ProductFamilyRules = new List<VoucherProductFamilyRule>(new VoucherProductFamilyRule[]
                {
                     new VoucherProductFamilyRule
                     {
                         CompanyCode =order.CompanyCode,
                         ProductFamilyCode = orderItem2.ProductFamilyCode,
                         Allow = false,
                     }
                }),
                ArticleRules = new List<VoucherArticleRule>(new VoucherArticleRule[]
                {
                     new VoucherArticleRule
                     {
                         CompanyCode = order.CompanyCode,
                         ArticleCode = orderItem2.ArticleCode,
                         Allow = false,
                     }
                }),
                PurchaseTypeRules = new List<VoucherPurchaseTypeRule>(new VoucherPurchaseTypeRule[]
                {
                     new VoucherPurchaseTypeRule
                     {
                        PurchaseTypeCode = orderItem2.PurchaseTypeCode,
                        Allow = false,
                     },
                }),
            };

            if (minDiscountedTypeLimited == VoucherDiscountType.Fixed)
            {
                discountValueLimited = 5m;
                expectedDiscountAmount_Voucher2 = 1m;
            }

            var voucher2 = new Aruba.Business.DTO.Voucher.Voucher
            {
                Code = voucherCode2,
                DiscountArticleCode = Guid.NewGuid().ToString(),
                DiscountTypeID = (int)discountType,
                DiscountValue = discountValue,
                MaxDiscountTypeID = (int?)maxDiscountTypeLimited,
                MaxDiscountValue = discountValueLimited,
                MaxDiscountThresholdActionID = (int)VoucherDiscountThresholdAction.Limit,
                MinDiscountedTypeID = (int?)minDiscountedTypeLimited,
                MinDiscountedValue = discountValueLimited,
                MinDiscountedThresholdActionID = (int)VoucherDiscountThresholdAction.Limit,
                AllowOnlyArticleRules = true,
                AllowOnlyProductFamilyRules = true,
                AllowOnlyPurchaseTypeRules = true,
                AllowPromotionalArticles = true,
                ProductFamilyRules = new List<VoucherProductFamilyRule>(new VoucherProductFamilyRule[]
                {
                     new VoucherProductFamilyRule
                     {
                         CompanyCode =order.CompanyCode,
                         ProductFamilyCode = orderItem2.ProductFamilyCode,
                         Allow = true,
                     }
                }),
                ArticleRules = new List<VoucherArticleRule>(new VoucherArticleRule[]
                {
                     new VoucherArticleRule
                     {
                         CompanyCode = order.CompanyCode,
                         ArticleCode = orderItem2.ArticleCode,
                         Allow = true,
                     }
                }),
                PurchaseTypeRules = new List<VoucherPurchaseTypeRule>(new VoucherPurchaseTypeRule[]
                {
                     new VoucherPurchaseTypeRule
                     {
                        PurchaseTypeCode = orderItem2.PurchaseTypeCode,
                        Allow = true,
                     },
                }),
            };


            var voucher_ModelInterface = new VOUCHER_ModelInterface(userContext);
            voucher_ModelInterface.InsertVoucher(voucher1);
            voucher_ModelInterface.InsertVoucher(voucher2);


            // get voucher discount 

            var voucher_ReadModelInterface = new Aruba.Interfaces.ReadModel.VOUCHER_ReadModelInterface(userContext);

            order.VoucherCode = voucherCode1;

            var voucherDiscountResult = voucher_ReadModelInterface.GetVoucherDiscount(order);



            Assert.AreEqual(voucher1.DiscountArticleCode, voucherDiscountResult.DiscountArticleCode);
            Assert.AreEqual(expectedDiscountAmount_Voucher1, voucherDiscountResult.DiscountAmount);
            Assert.IsNull(voucherDiscountResult.DiscountFailedReason);

            Assert.AreEqual(1, voucherDiscountResult.VoucherVersion);

            Assert.AreEqual(2, voucherDiscountResult.DiscountItems.Count);

            var orderItemDiscount1 = voucherDiscountResult.DiscountItems.Where(oid => oid.OrderItemCode == orderItem1.Code).SingleOrDefault();
            var orderItemDiscount2 = voucherDiscountResult.DiscountItems.Where(oid => oid.OrderItemCode == orderItem2.Code).SingleOrDefault();

            Assert.IsNotNull(orderItemDiscount1);
            Assert.IsNotNull(orderItemDiscount2);

            Assert.AreEqual(Aruba.Business.ReadModel.Enums.VoucherDiscountItemFailedReason.NotAllowed, orderItemDiscount2.DiscountItemFailedReason);
            Assert.IsNull(orderItemDiscount1.DiscountItemFailedReason);

            //

            order.VoucherCode = voucherCode2;

            voucherDiscountResult = voucher_ReadModelInterface.GetVoucherDiscount(order);

            Assert.AreEqual(voucher2.DiscountArticleCode, voucherDiscountResult.DiscountArticleCode);
            Assert.AreEqual(expectedDiscountAmount_Voucher2, voucherDiscountResult.DiscountAmount);
            Assert.IsNull(voucherDiscountResult.DiscountFailedReason);

            Assert.AreEqual(1, voucherDiscountResult.VoucherVersion);

            Assert.AreEqual(2, voucherDiscountResult.DiscountItems.Count);

            orderItemDiscount1 = voucherDiscountResult.DiscountItems.Where(oid => oid.OrderItemCode == orderItem1.Code).SingleOrDefault();
            orderItemDiscount2 = voucherDiscountResult.DiscountItems.Where(oid => oid.OrderItemCode == orderItem2.Code).SingleOrDefault();

            Assert.IsNotNull(orderItemDiscount1);
            Assert.IsNotNull(orderItemDiscount2);

            Assert.AreEqual(Aruba.Business.ReadModel.Enums.VoucherDiscountItemFailedReason.NotAllowed, orderItemDiscount1.DiscountItemFailedReason);
            Assert.IsNull(orderItemDiscount2.DiscountItemFailedReason);


            //  voucher use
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
                                IsPromotionalArticle = orderItem1.IsPromotionalArticle,
                                 ProductFamilyCode = orderItem1.ProductFamilyCode
                         },
                         new Order.OrderItem
                         { 
                             Code = orderItem2.Code,
                              PurchaseTypeCode = orderItem2.PurchaseTypeCode,
                               Amount = orderItem2.Amount,
                                ArticleCode = orderItem2.ArticleCode,
                                IsPromotionalArticle = orderItem2.IsPromotionalArticle,
                                 ProductFamilyCode = orderItem2.ProductFamilyCode
                         }
                    }),
                },
                VoucherID = voucherDiscountResult.VoucherID,
                VoucherVersion = voucherDiscountResult.VoucherVersion,
            };

            var messageBrokerRequest = GetMessageBrokerRequest(voucherDiscountUsed);

            var wfCreateVoucherDiscountUsed = new WFCreateVoucherDiscountUsed(messageBrokerRequest);
            wfCreateVoucherDiscountUsed.Run();

            Assert.IsTrue(wfCreateVoucherDiscountUsed.IsSuccess, "Workflow not success: {0}", wfCreateVoucherDiscountUsed.GetErrorDescription());

            Assert.IsNull(wfCreateVoucherDiscountUsed.Result.DiscountUsedFailedReason);
            Assert.AreNotEqual(Guid.Empty, wfCreateVoucherDiscountUsed.Result.UseID);

            // delete  voucher use

            var voucherDiscountUsedDeletion = new VoucherDiscountUsedDeletion()
            {
                UseID = wfCreateVoucherDiscountUsed.Result.UseID,
            };

            messageBrokerRequest = GetMessageBrokerRequest(voucherDiscountUsedDeletion);

            var wfDeleteVoucherDiscountUsed = new WFDeleteVoucherDiscountUsed(messageBrokerRequest);
            wfDeleteVoucherDiscountUsed.Run();

            Assert.IsTrue(wfDeleteVoucherDiscountUsed.IsSuccess, "Workflow not success: {0}", wfDeleteVoucherDiscountUsed.GetErrorDescription());
        }
        
        private Aruba.MessageBrokerSystem.Entities.MessageBrokerResponse OnExecuteWorkflow_WFGenerateVoucherAsync(Aruba.MessageBrokerSystem.Entities.MessageBrokerRequest request)
        {
            var loginVoucherGeneration = request.WorkflowParameters[0].Value as VoucherGeneration;
            var messageBrokerRequest = GetMessageBrokerRequest(loginVoucherGeneration);
            var wfGenerateVoucher = new WFGenerateVoucher(messageBrokerRequest);

            wfGenerateVoucher.OnExecuteWorkflow = OnExecuteWorkflow_WFNotifyVoucher;

            wfGenerateVoucher.Run();

            Assert.IsTrue(wfGenerateVoucher.IsSuccess, "Workflow not success: {0}", wfGenerateVoucher.GetErrorDescription());

            return null;
        }

        private Aruba.MessageBrokerSystem.Entities.MessageBrokerResponse OnExecuteWorkflow_WFNotifyVoucher(Aruba.MessageBrokerSystem.Entities.MessageBrokerRequest request)
        {
            var voucherUserNotification = request.WorkflowParameters[0].Value as VoucherUserNotification;
            var messageBrokerRequest = GetMessageBrokerRequest(voucherUserNotification);
            var wfNotifyVoucher = new Aruba.Workflow.ArubaWF.Voucher.WFVoucher.WFNotifyVoucher(messageBrokerRequest);

            wfNotifyVoucher.Run();

            Assert.IsTrue(wfNotifyVoucher.IsSuccess, "Workflow not success: {0}", wfNotifyVoucher.GetErrorDescription());

            return null;
        }

        private void GenerateTemplateVoucher_OK(string companyCode, DateTime validityDate, List<string> productFamilyCodes)
        {
            var templateInfo = new Aruba.Business.DTO.Voucher.VoucherTemplateInfo();
            templateInfo.Company = companyCode;
            templateInfo.ValidityDate = validityDate;
            templateInfo.ProductFamilyCodes = productFamilyCodes;

            var messageBrokerRequest = GetMessageBrokerRequest(templateInfo);

            var wfGenerateTemplateVoucher = new WFGenerateTemplateVoucher(messageBrokerRequest);
            wfGenerateTemplateVoucher.Run();

            Assert.IsTrue(wfGenerateTemplateVoucher.IsSuccess, "Workflow not success: {0}", wfGenerateTemplateVoucher.GetErrorDescription());
            Assert.AreNotEqual(string.Empty, wfGenerateTemplateVoucher.Result.Code);
        }

        private Aruba.Business.DTO.Voucher.Voucher GenerateVoucherForTemplate()
        {

            var pruductFamilyRules = new List<VoucherProductFamilyRule>();
            pruductFamilyRules.Add(new VoucherProductFamilyRule()
            {
                Allow = true,
                CompanyCode = "ARUBA",
                ProductFamilyCode = "1"
            });

            var voucher = new Aruba.Business.DTO.Voucher.Voucher()
            {
                //"ID": 0,
                //"Code": "non mettere",

                AllowOnlyValidityRangeRules = false,
                AllowOnlyCompanyRules = false,
                AllowOnlyLoginRules = false,
                AllowOnlySalesAreaRules = false,
                AllowOnlyProductFamilyRules = true,
                AllowOnlyArticleRules = false,
                AllowOnlyPurchaseTypeRules = false,
                AllowPromotionalArticles = false,
                ValidityRangeRules = null,
                CompanyRules = null,
                LoginRules = null,
                SalesAreaRules = null,
                ArticleRules = null,
                PurchaseTypeRules = null,

                ProductFamilyRules = pruductFamilyRules,
                Description = "UnitTest voucher for Template",
                VoucherCampaignID = null,
                ExternalCode = null,
                DiscountArticleCode = "3151",
                DiscountTypeID = 0,
                DiscountValue = 11.1M,
                MaxDiscountTypeID = null,
                MaxDiscountValue = null,
                MaxDiscountThresholdActionID = null,
                MinDiscountedTypeID = null,
                MinDiscountedValue = null,
                MinDiscountedThresholdActionID = null,
                MaxNumberOfUses = null,
                SameLoginMaxNumberOfUses = null,
                Operator = "UNIT TEST"
            };

            return voucher;

        }

        private Aruba.Business.DTO.Voucher.Voucher Map_GetVoucherResult_Voucher(Aruba.Business.ReadModel.Voucher.GetVoucherResult voucherResult)
        {

            var productFamilyRules = new List<VoucherProductFamilyRule>();
            foreach (var rule in voucherResult.ProductFamilyRules)
            {
                productFamilyRules.Add(new VoucherProductFamilyRule()
                {
                    Allow = true,
                    ProductFamilyCode = rule.ProductFamilyCode,
                    CompanyCode = rule.CompanyCode
                });
            }

            var voucher = new Aruba.Business.DTO.Voucher.Voucher()
            {
                ID = voucherResult.ID,
                Code = voucherResult.Code,

                AllowOnlyValidityRangeRules = voucherResult.AllowOnlyValidRangeRules,
                AllowOnlyCompanyRules = voucherResult.AllowOnlyCompanyRules,
                AllowOnlyLoginRules = voucherResult.AllowOnlyLoginRules,
                AllowOnlySalesAreaRules = voucherResult.AllowOnlySalesAreaRules,
                AllowOnlyProductFamilyRules = voucherResult.AllowOnlyProductFamilyRules,
                AllowOnlyArticleRules = voucherResult.AllowOnlyArticleRules,
                AllowOnlyPurchaseTypeRules = voucherResult.AllowOnlyPurchaseTypeRules,
                AllowPromotionalArticles = voucherResult.AllowPromotionalArticles,

                ValidityRangeRules = new List<VoucherValidityRangeRule>(),
                CompanyRules = new List<VoucherCompanyRule>(),
                LoginRules = new List<VoucherLoginRule>(),
                SalesAreaRules = new List<VoucherSalesAreaRule>(),
                ArticleRules = new List<VoucherArticleRule>(),
                PurchaseTypeRules = new List<VoucherPurchaseTypeRule>(),

                ProductFamilyRules = productFamilyRules,
                Description = voucherResult.Description,
                VoucherCampaignID = voucherResult.VoucherCampaignID,
                ExternalCode = voucherResult.ExternalCode,
                DiscountArticleCode = voucherResult.DiscountArticleCode,
                DiscountTypeID = voucherResult.DiscountTypeID,
                DiscountValue = voucherResult.DiscountValue,
                MaxDiscountTypeID = null, //voucherResult.MaxDiscountTypeID,
                MaxDiscountValue = null, //voucherResult.MaxDiscountValue,
                MaxDiscountThresholdActionID = null, //voucherResult.MaxDiscountThresholdActionID,
                MinDiscountedTypeID = null, //voucherResult.MinDiscountedTypeID,
                MinDiscountedValue = null, //voucherResult.MinDiscountedValue,
                MinDiscountedThresholdActionID = null, //voucherResult.MinDiscountedThresholdActionID,
                MaxNumberOfUses = voucherResult.MaxNumberOfUses,
                SameLoginMaxNumberOfUses = voucherResult.SameLoginMaxNumberOfUses,
                Operator = "UNIT TEST OPERATOR"
            };

            return voucher;

        }

        private Aruba.Business.DTO.Voucher.VoucherTemplate CreateBrandNewVoucherTemplate()
        {
            var productFamilyRules = new List<TemplateProductFamilyRule>();
            productFamilyRules.Add(new TemplateProductFamilyRule()
            {
                Allow = true,
                //ProductFamilyCode = "1" //hosting
                ProductFamilyCode = "2" //pec
            });

            var voucher = GenerateVoucherForTemplate();

            return new VoucherTemplate()
            {
                CompanyCode = "ARUBA",
                Description = "UnitTestTemplate",
                ProductFamilyRules = productFamilyRules,
                ValidityBeginUtc = DateTime.Now,
                ValidityEndUtc = DateTime.Now.AddMonths(1),
                Voucher = voucher
            };
        }

        #endregion

        public Aruba.Business.DTO.Voucher.VoucherTemplate CreateBrandNewVoucherTemplateForController()
        {
            return this.CreateBrandNewVoucherTemplate();
        }
    }

}