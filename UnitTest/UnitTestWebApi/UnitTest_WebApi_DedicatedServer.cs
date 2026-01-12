using System;
using System.Net.Http;
using System.Linq;
using System.Collections.Generic;
using Aruba.Business.DTO;
using Aruba.Common.Extensions.DedicatedServerCustomPriceListModifiers;
using Aruba.Common.Extensions.DedicatedServerRenewOrderModifiers;
using Aruba.WebApi.DcService.Controllers.DedicatedServer;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Aruba.Business.ReadModel;
using Aruba.Common.Extensions.DTO;
using Aruba.Common.Extensions.DedicatedServerCustomCatalogRules.Rules;
using PriceListElement = Aruba.Business.ReadModel.PriceListElement;
using PriceModifierRule = Aruba.Business.ReadModel.PriceModifierRule;
using ProductPricing = Aruba.Business.ReadModel.ProductPricing;
using Newtonsoft.Json;

namespace UnitTestWebApi
{
    [TestClass]
    public class UnitTest_WebApi_DedicatedServer : UnitTest_WebApi_Base<DedicatedServerController>
    {
        private const string PRICE_MODIFIER_TEST_PRODUCT_CODE_01 = "PriceModifierProduct_01";
        private const string PRICE_MODIFIER_TEST_PRODUCT_CODE_02 = "TS2";


        [TestMethod]
        public void Test_GetIsRenewable_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetIsRenewable");

            DefaultUserAuthData.Login = "5219271@aruba.it";

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthDataWebSolOperator);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Validate parameter
            //var apiResponseValidate = ValidateParameter(apiRequest.Body);
            //Assert.IsTrue(apiResponseValidate.Success, "Web api validation error: {0} - ({1})", apiResponseValidate.ResultMessage, apiResponseValidate.GetValidationResultSummaryInfoDetails());

            // Call WebAPi
            var apiResponse = Controller.GetIsRenewable(1234);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }


        [TestMethod]
        public void TestGetDedicatedServers_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "GetDedicatedServers");

            //DefaultUserAuthData.Login = "5219271@aruba.it";
            DefaultUserAuthData.Login = "10769335@aruba.it";
            DefaultUserAuthData.Password = "Password1_";

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Validate parameter
            //var apiResponseValidate = ValidateParameter(apiRequest.Body);
            //Assert.IsTrue(apiResponseValidate.Success, "Web api validation error: {0} - ({1})", apiResponseValidate.ResultMessage, apiResponseValidate.GetValidationResultSummaryInfoDetails());

            // Call WebAPi
            var apiResponse = Controller.GetServers();
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void TestGetDedicatedServersWithPaging_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "GetDedicatedServers");

            //DefaultUserAuthData.Login = "1322383@aruba.it";
            DefaultUserAuthData.Login = "10769335@aruba.it";
            DefaultUserAuthData.Password = "Password1_";

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare data
            int? numberOfPage = 1;
            int? pageSize = 2;

            // Validate parameter
            //var apiResponseValidate = ValidateParameter(apiRequest.Body);
            //Assert.IsTrue(apiResponseValidate.Success, "Web api validation error: {0} - ({1})", apiResponseValidate.ResultMessage, apiResponseValidate.GetValidationResultSummaryInfoDetails());

            // Call WebAPi
            var apiResponse = Controller.GetServers(null, numberOfPage, pageSize);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        private List<CatalogRuleInfo> GetFakeCatalogRules()
        {
            var rules = new List<CatalogRuleInfo>();

            for (var i = 1; i <= 40; i++)
            {
                rules.Add(new CatalogRuleInfo
                {
                    ProductACode = "Product-" + i
                });
            }

            return rules;
        }


        [TestMethod]
        public void TestDedicatedServerRenewOrderModifier_OK2()
        {
            //ASSIGN
            var modifier = new DedicatedServerRenewOrderModifier();
            int numberOfMOnthToRepay = 2;
            var validAdditionalCost = 10 * numberOfMOnthToRepay;//15 for each month(2 months to repay).

            var expirationDate = DateTime.UtcNow;
            if (expirationDate.AddDays(2).Month > DateTime.UtcNow.Month)
                expirationDate = expirationDate.AddMonths(numberOfMOnthToRepay + 1);
            else
                expirationDate = expirationDate.AddMonths(numberOfMOnthToRepay);

            var input = new ServerRenewOrderModifierInput();
            input.NumberOfSkipDaysBeforeEndOfMonth = 2;
            input.OldServerDetail = new List<ServerDetailsInfoElement>(new[] { new ServerDetailsInfoElement() { ProductCode = "Code1", UnitPrice = 10, Quantity = 2, ServerExpiration = expirationDate, ProductCategoryCode = "Category1" } });
            input.OrderedProducts = new List<Product>(new[] { new Product() { ProductCode = "Code1", Quantity = 3, ProductCategoryCode = "Category1" } });//add one unit of product to new order
            input.PriceListElements.Add(new PriceListElement()
            {
                ProductCode = "Code1",
                ProductPricings = new List<ProductPricing>(new[]
                {
                    new ProductPricing()
                    {
                        Price = 10
                    }
                }),
                ProductCategoryCode = "Category1"
            });

            //ACT
            var output = modifier.ApplyModifier(input);


            //ASSERT
            Assert.IsTrue(output.AdditionalCosts.Any());
            Assert.AreEqual(numberOfMOnthToRepay, output.AdditionalCostDuration);
            Assert.AreEqual(validAdditionalCost, output.AdditionalCosts["Code1"].AdditionalUnitCost * output.AdditionalCostDuration);
        }


        [TestMethod]
        public void TestDedicatedServerRenewOrderModifier_OK3()
        {
            //ASSIGN
            var modifier = new DedicatedServerRenewOrderModifier();
            int numberOfMOnthToRepay = 2;
            var validAdditionalCost_Code1 = 10 * numberOfMOnthToRepay;//15 for each month(2 months to repay).
            var validAdditionalCost_Code2 = 19 * numberOfMOnthToRepay;//15 for each month(2 months to repay).

            var expirationDate = DateTime.UtcNow;
            if (expirationDate.AddDays(2).Month > DateTime.UtcNow.Month)
                expirationDate = expirationDate.AddMonths(numberOfMOnthToRepay + 1);
            else
                expirationDate = expirationDate.AddMonths(numberOfMOnthToRepay);

            var input = new ServerRenewOrderModifierInput();
            input.NumberOfSkipDaysBeforeEndOfMonth = 2;
            input.OldServerDetail = new List<ServerDetailsInfoElement>(new[] { new ServerDetailsInfoElement() { ProductCode = "Code1", UnitPrice = 10, Quantity = 2, ServerExpiration = expirationDate, ProductCategoryCode = "Category1" } });
            input.OrderedProducts = new List<Product>(new[]
            {
                new Product() { ProductCode = "Code1", Quantity = 3, ProductCategoryCode = "Category1" },
                new Product() { ProductCode = "Code2", Quantity = 3, ProductCategoryCode = "Category2" }
            });
            input.PriceListElements = new List<PriceListElement>(new[]
            {
                new PriceListElement()
                {
                    ProductCode = "Code1",
                    ProductPricings = new List<ProductPricing>(new[] {new ProductPricing() {Price = 10}}),
                    ProductCategoryCode = "Category1"
                },
                new PriceListElement()
                {
                    ProductCode = "Code2",
                    ProductPricings = new List<ProductPricing>(new[] {new ProductPricing() {Price = 19}}),
                    ProductCategoryCode = "Category2"
                }
            });
            //ACT
            var output = modifier.ApplyModifier(input);


            //ASSERT
            Assert.IsTrue(output.AdditionalCosts.Any());
            Assert.AreEqual(numberOfMOnthToRepay, output.AdditionalCostDuration);
            Assert.AreEqual(validAdditionalCost_Code1, output.AdditionalCosts["Code1"].AdditionalUnitCost * output.AdditionalCostDuration);
            Assert.AreEqual(validAdditionalCost_Code2, output.AdditionalCosts["Code2"].AdditionalUnitCost * output.AdditionalCostDuration);
        }

        [TestMethod]
        public void TestDedicatedServerRenewOrderModifier_OK_AddSecondLicenceSample()
        {
            //ASSIGN
            var modifier = new DedicatedServerRenewOrderModifier();
            int numberOfMOnthToRepay = 2;
            var validAdditionalCost_Code1 = 15 * numberOfMOnthToRepay;//15 for each month(2 months to repay).
            var validAdditionalCost_Code2 = 19 * numberOfMOnthToRepay;//15 for each month(2 months to repay).

            var expirationDate = DateTime.UtcNow;
            if (expirationDate.AddDays(2).Month > DateTime.UtcNow.Month)
                expirationDate = expirationDate.AddMonths(numberOfMOnthToRepay + 1);
            else
                expirationDate = expirationDate.AddMonths(numberOfMOnthToRepay);

            var input = new ServerRenewOrderModifierInput();
            input.NumberOfSkipDaysBeforeEndOfMonth = 2;
            input.OldServerDetail = new List<ServerDetailsInfoElement>(new[] { new ServerDetailsInfoElement() { ProductCode = "Code1", UnitPrice = 15, Quantity = 1, ServerExpiration = expirationDate, ProductCategoryCode = "Category1" } });
            input.OrderedProducts = new List<Product>(new[]
            {
                new Product() { ProductCode = "Code1", Quantity = 1, ProductCategoryCode = "Category1" },
                new Product() { ProductCode = "Code2", Quantity = 3, ProductCategoryCode = "Category2" }
            });
            input.PriceListElements = new List<PriceListElement>(new[]
            {
                new PriceListElement()
                {
                    ProductCode = "Code1",
                    ProductPricings = new List<ProductPricing>(new[] {new ProductPricing() {Price = 30}}),
                    ProductCategoryCode = "Category1"
                },
                new PriceListElement()
                {
                    ProductCode = "Code2",
                    ProductPricings = new List<ProductPricing>(new[] {new ProductPricing() {Price = 19}}),
                    ProductCategoryCode = "Category2"
                }
            });
            //ACT
            var output = modifier.ApplyModifier(input);


            //ASSERT
            Assert.IsTrue(output.AdditionalCosts.Any());
            Assert.AreEqual(numberOfMOnthToRepay, output.AdditionalCostDuration);
            Assert.AreEqual(validAdditionalCost_Code1, output.AdditionalCosts["Code1"].AdditionalUnitCost * output.AdditionalCostDuration);
            Assert.AreEqual(validAdditionalCost_Code2, output.AdditionalCosts["Code2"].AdditionalUnitCost * output.AdditionalCostDuration);
        }

        [TestMethod]
        public void TestDedicatedServerRenewOrderModifier_OK4()
        {
            //ASSIGN
            var modifier = new DedicatedServerRenewOrderModifier();
            int numberOfMOnthToRepay = 2;
            var validAdditionalCost_Code3 = 5 * numberOfMOnthToRepay;//15 for each month(2 months to repay).
            var validAdditionalCost_Code2 = 19 * numberOfMOnthToRepay;//15 for each month(2 months to repay).

            var expirationDate = DateTime.UtcNow;
            if (expirationDate.AddDays(2).Month > DateTime.UtcNow.Month)
                expirationDate = expirationDate.AddMonths(numberOfMOnthToRepay + 1);
            else
                expirationDate = expirationDate.AddMonths(numberOfMOnthToRepay);

            var input = new ServerRenewOrderModifierInput();
            input.NumberOfSkipDaysBeforeEndOfMonth = 2;
            input.OldServerDetail = new List<ServerDetailsInfoElement>(new[] { new ServerDetailsInfoElement() { ProductCode = "Code1", UnitPrice = 10, Quantity = 2, ServerExpiration = expirationDate, ProductCategoryCode = "Category1" } });
            input.OrderedProducts = new List<Product>(new[]
            {
                new Product() { ProductCode = "Code3", Quantity = 2, ProductCategoryCode = "Category1" },
                new Product() { ProductCode = "Code2", Quantity = 3, ProductCategoryCode = "Category2" }
            });
            input.PriceListElements = new List<PriceListElement>(new[]
            {
                new PriceListElement()
                {
                    ProductCode = "Code3",
                    ProductPricings = new List<ProductPricing>(new[] {new ProductPricing() {Price = 15}}),
                    ProductCategoryCode = "Category1"
                },
                new PriceListElement()
                {
                    ProductCode = "Code2",
                    ProductPricings = new List<ProductPricing>(new[] {new ProductPricing() {Price = 19}}),
                    ProductCategoryCode = "Category2"
                }
            });

            //ACT
            var output = modifier.ApplyModifier(input);

            //ASSERT
            Assert.IsTrue(output.AdditionalCosts.Any());
            Assert.AreEqual(numberOfMOnthToRepay, output.AdditionalCostDuration);
            Assert.AreEqual(validAdditionalCost_Code3, output.AdditionalCosts["Code3"].AdditionalUnitCost * output.AdditionalCostDuration);
            Assert.AreEqual(validAdditionalCost_Code2, output.AdditionalCosts["Code2"].AdditionalUnitCost * output.AdditionalCostDuration);
        }


        [TestMethod]
        public void TestDedicatedServerRenewOrderModifier_OK5()
        {
            //ASSIGN
            var modifier = new DedicatedServerRenewOrderModifier();
            int numberOfMOnthToRepay = 2;
            var validAdditionalCost_Code3 = 5 * numberOfMOnthToRepay;//15 for each month(2 months to repay).
            var validAdditionalCost_Code2 = 19 * numberOfMOnthToRepay;//15 for each month(2 months to repay).

            var expirationDate = DateTime.UtcNow;
            if (expirationDate.AddDays(2).Month > DateTime.UtcNow.Month)
                expirationDate = expirationDate.AddMonths(numberOfMOnthToRepay + 1);
            else
                expirationDate = expirationDate.AddMonths(numberOfMOnthToRepay);

            var input = new ServerRenewOrderModifierInput();
            input.NumberOfSkipDaysBeforeEndOfMonth = 2;
            input.OldServerDetail = new List<ServerDetailsInfoElement>(new[] { new ServerDetailsInfoElement() { ProductCode = "Code1", UnitPrice = 10, Quantity = 2, ServerExpiration = expirationDate, ProductCategoryCode = "Category1" } });
            input.OrderedProducts = new List<Product>(new[]
            {
                new Product() { ProductCode = "Code3", Quantity = 2, ProductCategoryCode = "Category1" },
                new Product() { ProductCode = "Code2", Quantity = 3, ProductCategoryCode = "Category1" }
            });
            input.PriceListElements = new List<PriceListElement>(new[]
            {
                new PriceListElement()
                {
                    ProductCode = "Code3",
                    ProductPricings = new List<ProductPricing>(new[] {new ProductPricing() {Price = 15}}),
                    ProductCategoryCode = "Category1"
                },
                new PriceListElement()
                {
                    ProductCode = "Code2",
                    ProductPricings = new List<ProductPricing>(new[] {new ProductPricing() {Price = 19}}),
                    ProductCategoryCode = "Category2"
                }
            });

            //ACT
            var output = modifier.ApplyModifier(input);

            //ASSERT
            Assert.IsTrue(output.AdditionalCosts.Any());
            Assert.AreEqual(numberOfMOnthToRepay, output.AdditionalCostDuration);
            Assert.AreEqual(validAdditionalCost_Code3, output.AdditionalCosts["Code3"].AdditionalUnitCost * output.AdditionalCostDuration);
            Assert.AreEqual(validAdditionalCost_Code2, output.AdditionalCosts["Code2"].AdditionalUnitCost * output.AdditionalCostDuration);
        }

        private ServerRenewOrderModifierInput CreateServerRenewOrderModifierInput(DateTime expirationDate)
        {
            var input = new ServerRenewOrderModifierInput();
            input.NumberOfSkipDaysBeforeEndOfMonth = 2;

            //generates old products, and same products to new order
            for (int i = 1; i <= 10; i++)
            {   //fill old server details
                input.OldServerDetail.Add(new ServerDetailsInfoElement()
                {
                    ServerExpiration = expirationDate,
                    ProductCode = string.Format("ProductCode{0}", i),
                    ProductId = i,
                    Quantity = i,
                    UnitPrice = 10 + i,
                    ProductCategoryCode = string.Format("ProductCategoryCode{0}", i),
                });
                //fill new order details
                input.OrderedProducts.Add(new Product()
                {
                    ProductCode = string.Format("ProductCode{0}", i),
                    Quantity = i + i,
                    ProductCategoryCode = string.Format("ProductCategoryCode{0}", i),
                });
                //fill new order price details
                input.PriceListElements.Add(new PriceListElement()
                {
                    ProductCode = string.Format("ProductCode{0}", i),
                    ProductPricings = new List<ProductPricing>(new[] { new ProductPricing() { Price = 15 + i } })
                });
            }
            //ads additional new products to new order
            for (int i = 11; i <= 15; i++)
            {
                input.OrderedProducts.Add(new Product()
                {
                    ProductCode = string.Format("ProductCode{0}", i),
                    Quantity = i + i,
                    ProductCategoryCode = string.Format("ProductCategoryCode{0}", i),
                });

                input.PriceListElements.Add(new PriceListElement()
                {
                    ProductCode = string.Format("ProductCode{0}", i),
                    ProductPricings = new List<ProductPricing>(new[] { new ProductPricing() { Price = 15 + i } })
                });
            }

            input.OrderedProducts[2].ProductCode = "FunkyCode";
            input.OldServerDetail[2].ProductCode = "FunkyCode3";
            input.PriceListElements[2].ProductCode = "FunkyCode";

            return input;
        }


        private List<Product> GetFakeProducts()
        {
            var products = new List<Product>();

            for (var i = 1; i <= 10; i++)
            {
                var product = new Product
                {
                    ProductCode = "Product-" + i,
                    ProductCategoryCode = "ProductCategory-" + i,
                    Quantity = i,
                    ProductFeatures = new List<ProductFeature>(),
                    Children = new List<Product>()
                };

                for (var j = 1; j <= 10; j++)
                {
                    product.Children.Add(new Product
                    {
                        ProductCode = "Product-" + i + "-" + j,
                        ProductCategoryCode = "ProductCategory-" + i + "-" + j,
                        Quantity = j,
                        ProductFeatures = new List<ProductFeature>(),
                        Children = null
                    });
                }

                products.Add(product);
            }

            return products;
        }

        [TestMethod]
        public void TestCustomCatalogRamRule_NoneApply()
        {
            CatalogRuleInput input = new CatalogRuleInput();
            input.OrderedProducts = GetFakeProducts();
            input.OrderedProducts[0].ProductFeatures = new List<ProductFeature>()
            {
                new ProductFeature() { ProductFeatureCode = "NUM_CPU", Value = "2" },
                new ProductFeature() { ProductFeatureCode = "MIN_CPU", Value = "3" },
            };
            input.Rules = GetFakeCatalogRules();
            foreach (var rule in input.Rules)
                rule.ApplicabilityVerifier = "aruba.common.extensions.dedicatedservercustomcatalogrules.rules.ramrule";
            input.EvaluatedProductCodes = input.OrderedProducts.Select(p => p.ProductCode).ToList();

            RamRule ramRule = new RamRule();
            var result = ramRule.Apply(input);

            Assert.IsTrue(result.RuleApplicability.Any(r => !r.Value));
            Assert.IsFalse(result.Success);
        }

        [TestMethod]
        public void TestCustomCatalogRamRule_OneApply()
        {
            CatalogRuleInput input = new CatalogRuleInput();
            input.OrderedProducts = GetFakeProducts();
            input.OrderedProducts[0].ProductFeatures = new List<ProductFeature>()
            {
                new ProductFeature() { ProductFeatureCode = "NUM_CPU", Value = "3" },
                new ProductFeature() { ProductFeatureCode = "MIN_CPU", Value = "3" },
            };
            input.Rules = GetFakeCatalogRules();
            foreach (var rule in input.Rules)
                rule.ApplicabilityVerifier = "ARUBA.COMMON.EXTENSIONS.DEDICATEDSERVERCUSTOMCATALOGRULES.RULES.RAMRULE";
            input.EvaluatedProductCodes = input.OrderedProducts.Select(p => p.ProductCode).ToList();

            RamRule ramRule = new RamRule();
            var result = ramRule.Apply(input);

            Assert.IsTrue(result.RuleApplicability.Any(r => r.Value));
            Assert.IsTrue(result.Success);
        }

        [TestMethod]
        public void TestCustomCatalogRamRule_AllApply()
        {
            CatalogRuleInput input = new CatalogRuleInput();
            input.OrderedProducts = GetFakeProducts();
            foreach (var product in input.OrderedProducts)
            {
                product.ProductFeatures = new List<ProductFeature>()
                {
                    new ProductFeature() { ProductFeatureCode = "NUM_CPU", Value = "2" },
                    new ProductFeature() { ProductFeatureCode = "MIN_CPU", Value = "2" },
                };
            }
            input.Rules = GetFakeCatalogRules();
            foreach (var rule in input.Rules)
                rule.ApplicabilityVerifier = "ARUBA.COMMON.EXTENSIONS.DEDICATEDSERVERCUSTOMCATALOGRULES.RULES.RAMRULE";
            input.EvaluatedProductCodes = input.OrderedProducts.Select(p => p.ProductCode).ToList();

            RamRule ramRule = new RamRule();
            var result = ramRule.Apply(input);

            Assert.IsTrue(result.RuleApplicability.All(r => r.Value));
            Assert.IsTrue(result.Success);
        }

        [TestMethod]
        public void TestCustomCatalogRamRule_NoMatchingRules()
        {
            CatalogRuleInput input = new CatalogRuleInput();
            input.OrderedProducts = GetFakeProducts();
            input.OrderedProducts[0].ProductFeatures = new List<ProductFeature>()
            {
                new ProductFeature() { ProductFeatureCode = "NUM_CPU", Value = "2" },
                new ProductFeature() { ProductFeatureCode = "MIN_CPU", Value = "3" },
            };
            input.Rules = GetFakeCatalogRules();
            input.EvaluatedProductCodes = input.OrderedProducts.Select(p => p.ProductCode).ToList();

            RamRule ramRule = new RamRule();
            var result = ramRule.Apply(input);

            Assert.IsTrue(result.RuleApplicability.All(r => r.Value));
            Assert.IsTrue(result.Success);
        }

        [TestMethod]
        public void TestCustomCatalogDiskRule_OK1()
        {
            // MIN_DISK=2 and two identical hard drives present (as separate products)
            var result = TestCustomCatalogDiskRule(2, 2, 1, true);

            Assert.IsTrue(result.Success);
        }

        [TestMethod]
        public void TestCustomCatalogDiskRule_OK2()
        {
            // MIN_DISK=2 and two identical hard drives present (as Quantity=2 on single product)
            var result = TestCustomCatalogDiskRule(2, 1, 2, true);

            Assert.IsTrue(result.Success);
        }

        [TestMethod]
        public void TestCustomCatalogDiskRule_OK3()
        {
            // MIN_DISK=1
            var result = TestCustomCatalogDiskRule(1, 0, 0, true);

            Assert.IsTrue(result.Success);
        }

        [TestMethod]
        public void TestCustomCatalogDiskRule_NoMatchingRules()
        {
            var result = TestCustomCatalogDiskRule(1, 0, 0, false);

            Assert.IsTrue(result.Success);
        }

        [TestMethod]
        public void TestCustomCatalogDiskRule_KO1()
        {
            // MIN_DISK=2 and no two identical hard drives present
            var result = TestCustomCatalogDiskRule(2, 0, 0, true);

            Assert.IsFalse(result.Success);
        }

        [TestMethod]
        public void TestCustomCatalogDiskRule_KO2()
        {
            // MIN_DISK=2 and no only one hard disk present
            var result = TestCustomCatalogDiskRule(2, 1, 1, true);

            Assert.IsFalse(result.Success);
        }

        [TestMethod]
        public void TestPriceModifier_CPU_OK()
        {
            var multiplier = 2;
            var input = CreatePriceModifierInput(multiplier, multiplier, "Aruba.Common.Extensions.DedicatedServerCustomPriceListModifiers.CPULicenseModifier");
            var priceBefore = input.PriceListElements.First(price => price.ProductCode == PRICE_MODIFIER_TEST_PRODUCT_CODE_01)
                                   .ProductPricings.First(x => x.PriceListCode == input.PriceList.PriceListCode).Price;
            var priceAfter = multiplier * priceBefore;

            var result = new CPULicenseModifier().Apply(input);

            Assert.IsTrue(result.Success);
            Assert.IsTrue(result.CustomModifierResults.Any(prod => prod.RootProductCode.ToUpperInvariant() == PRICE_MODIFIER_TEST_PRODUCT_CODE_01.ToUpperInvariant() && prod.PriceListElements
                                                      .Any(price => price.Value.ProductPricings.Any(pp => pp.Price == priceAfter))));
        }

        [TestMethod]
        public void TestPriceModifier_CORE_OK()
        {
            var multiplier = 2;
            var input = CreatePriceModifierInput(multiplier, multiplier, "Aruba.Common.Extensions.DedicatedServerCustomPriceListModifiers.CoreLicenseModifier");

            var priceBefore = input.PriceListElements.First(price => price.ProductCode == PRICE_MODIFIER_TEST_PRODUCT_CODE_01)
                                 .ProductPricings.First(x => x.PriceListCode == input.PriceList.PriceListCode).Price;
            var priceAfter = multiplier * priceBefore;

            var result = new CoreLicenseModifier().Apply(input);

            Assert.IsTrue(result.Success);
            Assert.IsTrue(result.CustomModifierResults.Any(prod => prod.RootProductCode == PRICE_MODIFIER_TEST_PRODUCT_CODE_01.ToUpperInvariant() && prod.PriceListElements
                                                      .Any(price => price.Value.ProductPricings.Any(pp => pp.Price == priceAfter))));
        }

        [TestMethod]
        public void TestPriceModifier_Manager_OK()
        {
            var multiplier = 2;
            var input = CreatePriceModifierInput(multiplier, multiplier, "Aruba.Common.Extensions.DedicatedServerCustomPriceListModifiers.CoreLicenseModifier");
            input.ModifierRules[4].CustomModifier = "Aruba.Common.Extensions.DedicatedServerCustomPriceListModifiers.CPULicenseModifier";

            var priceBefore = input.PriceListElements.First(price => price.ProductCode == PRICE_MODIFIER_TEST_PRODUCT_CODE_01)
                                 .ProductPricings.First(x => x.PriceListCode == input.PriceList.PriceListCode).Price;
            var priceAfter = multiplier * priceBefore;

            var result = new CustomPriceModifierManager().ApplyModifiers(input);

            Assert.IsTrue(result.Success);
            Assert.IsTrue(result.CustomModifierResults.Any(prod => prod.RootProductCode == PRICE_MODIFIER_TEST_PRODUCT_CODE_01 && prod.PriceListElements
                                                      .Any(price => price.Value.ProductPricings.Any(pp => pp.Price == priceAfter))));
        }


        [TestMethod]
        public void TestPriceModifier_ManagedServerFirewallModifier_OK()
        {
            var multiplier = 2;
            var input = CreatePriceModifierInput(multiplier, multiplier, "Aruba.Common.Extensions.DedicatedServerCustomPriceListModifiers.ManagedServerFirewallModifier");
            input.ModifierRules[0].CustomModifier = "Aruba.Common.Extensions.DedicatedServerCustomPriceListModifiers.ManagedServerFirewallModifier";
            input.ModifierRules[0].Price = 2000;
            input.ModifierRules[0].ProductCode = PRICE_MODIFIER_TEST_PRODUCT_CODE_02;
            input.ModifierRules = new List<PriceModifierRule>(input.ModifierRules.Take(1).ToList());

            var priceBefore = input.PriceListElements.First(price => price.ProductCode == PRICE_MODIFIER_TEST_PRODUCT_CODE_02)
                                   .ProductPricings.First(x => x.PriceListCode == input.PriceList.PriceListCode).Price;
            var priceAfter = priceBefore + 50;

            var result = new CustomPriceModifierManager().ApplyModifiers(input);

            Assert.IsTrue(result.Success);
            Assert.IsTrue(result.CustomModifierResults.Any(prod => prod.RootProductCode == PRICE_MODIFIER_TEST_PRODUCT_CODE_02 && prod.PriceListElements
                                                      .Any(price => price.Value.ProductPricings.Any(pp => pp.Price == priceAfter))));
        }

        [TestMethod]
        public void TestGetServerDetails_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "GetServerDetails");

            //DefaultUserAuthData.Login = "710886@aruba.it";
            //DefaultUserAuthData.Password = "123aruba";
            DefaultUserAuthData.Login = "2229373@aruba.it";
            DefaultUserAuthData.Password = "123Aruba.it";

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            var apiResponse = Controller.GetServerDetails(49808); // 49813, 49808
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void TestGetServerRenewInfo_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetServerRenewInfo");

            // Authenticate login & get token
            DefaultUserAuthData.Login = "445186@aruba.it";

            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            List<dynamic> serverRenewInfoList = new List<dynamic>();
            serverRenewInfoList.AddRange(new[] {
                new { ServerId = 426, ServiceType = 3 },
                new { ServerId = 611, ServiceType = 3 },
                new { ServerId = 454, ServiceType = 3 }
                });
            //serverRenewInfoList.Add(
            //    new { ServerId = 426, ServiceType = 3 }
            //    );

            string body = JsonConvert.SerializeObject(serverRenewInfoList);
            // Call WebAPI
            var apiResponse = Controller.GetServerRenewInfo(body);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void TestRebootServer_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "RebootServer");

            // Authenticate login & get token
            DefaultUserAuthData.Login = "24884@aruba.it";
            DefaultUserAuthData.Password = "123aruba";

            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            var apiResponse = Controller.RebootServer(new RebootServerInfo() { ServerId = 49128, CheckOnly = true });
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }


        [TestMethod]
        public void TestParentNoRootCustomModifier()
        {
            var modifier = new ParentNotRootCustomModifier();
            var input = new PriceModifierInput()
            {
                ModifierRules = new List<PriceModifierRule>()
                {
                    new PriceModifierRule(){
                        BrandCode = "Aruba",
                        CustomModifier = "Aruba.Common.Extensions.DedicatedServerCustomPriceListModifiers.ParentNotRootCustomModifier",
                        ParentProductCode = "TS2",
                        Price = 0,
                        PriceListCode = "default2015",
                        PriceModifierRuleID = 5935,
                        PricingTypeID = 2,
                        ProductCode = "PSKN2"                        
                    }
                },
                OrderedProducts = new List<Product>()
                {
                    new Product(){
                        ProductCode = "TS2",
                        Quantity = 1,
                        ProductCategoryCode = "TSM"                        
                    },
                    new Product(){
                        ProductCode = "PSKN2",
                        Quantity = 1,
                        ProductCategoryCode = "PSK"                        
                    }
                },
                PriceList = new PriceListInfo()
                {
                    BrandCode = "Aruba",
                    CompanyCode = "ARUBA",
                    PriceListCode = "Default2015"
                },
                PriceListElements = new List<PriceListElement>()
                {
                    new PriceListElement(){
                        ProductCategoryCode = "TSM",
                        ProductCode = "TS2",
                        ProductPricings = new List<ProductPricing>(){
                            new ProductPricing(){
                                PricingTypeID = 2,
                                Price = 20,
                                PriceListCode = "Default2015"
                            }
                        }
                    },
                    new PriceListElement(){
                        ProductCategoryCode = "PSK",
                        ProductCode = "PSKN2",
                        ProductPricings = new List<ProductPricing>(){
                            new ProductPricing(){
                                PricingTypeID = 2,
                                Price = 4,
                                PriceListCode = "Default2015"
                            }
                        }
                    }
                }
            };            

            var result = new CustomPriceModifierManager().ApplyModifiers(input);

            Assert.IsTrue(result.Success);
            Assert.IsTrue(result.CustomModifierResults.Any(prod => prod.RootProductCode == "PSKN2" && prod.PriceListElements
                                                      .Any(price => price.Value.ProductPricings.Any(pp => pp.Price == 0))));

        }

        private CatalogRuleOutput TestCustomCatalogDiskRule(int minDiskValue, int diskNumber, int diskQuantity, bool compatibleVerifier)
        {
            var customRule = new Aruba.Common.Extensions.DedicatedServerCustomCatalogRules.Rules.DiskRule();

            var catalogRules = GetFakeCatalogRules();
            var products = GetFakeProducts();


            catalogRules.Add(new CatalogRuleInfo
            {
                ProductACode = "Product-1",
                ApplicabilityVerifier = compatibleVerifier ? "Aruba.Common.Extensions.DedicatedServerCustomCatalogRules.Rules.DiskRule" : ""
            });

            products[0].ProductFeatures.Add(new ProductFeature
            {
                ProductFeatureCode = "MIN_DISK",
                Value = minDiskValue.ToString()
            });

            if (diskNumber > 0)
            {
                var hdd1 = products[4].Children[3];
                hdd1.ProductCategoryCode = "HDD";
                hdd1.ProductCode = "SOME_HDD";
                hdd1.Quantity = diskQuantity;
            }
            if (diskNumber > 1)
            {
                var hdd2 = products[2].Children[4];
                hdd2.ProductCategoryCode = "HDD";
                hdd2.ProductCode = "SOME_HDD";
                hdd2.Quantity = 1;
            }

            var result = customRule.Apply(new CatalogRuleInput
            {
                Rules = catalogRules,
                OrderedProducts = products,
                EvaluatedProductCodes = new List<string>()
            });

            return result;
        }


        private List<PriceModifierRule> GetFakePriceModifierRules(string customModifierName, List<Product> products)
        {
            var result = new List<PriceModifierRule>();
            int i = 0;
            foreach (var prod in products)
            {
                result.Add(new PriceModifierRule()
                {
                    Price = 123 % (i + 1),
                    PriceModifierRuleID = i,
                    CustomModifier = i % 2 == 0 ? customModifierName : string.Empty,
                    ProductCode = prod.ProductCode
                });
                i++;
            }
            return result;
        }

        private PriceModifierInput CreatePriceModifierInput(int minCPUValue, int minCoreNum, string validateTypeName)
        {
            var result = new PriceModifierInput();

            var products = GetFakeProducts();

            var priceListCode = "SomeFakePriceListCode";

            var testProduct_01 = products[2];
            var testProduct_02 = products[4];

            testProduct_01.ProductCode = PRICE_MODIFIER_TEST_PRODUCT_CODE_01;
            testProduct_02.ProductCode = PRICE_MODIFIER_TEST_PRODUCT_CODE_02;

            var priceModifierRules = GetFakePriceModifierRules(validateTypeName, products);

            testProduct_02.Children[2].ProductFeatures.Add(new ProductFeature
            {
                ProductFeatureCode = "NUM_CPU",
                Value = minCPUValue.ToString()
            });
            testProduct_02.Children[2].ProductFeatures.Add(new ProductFeature
            {
                ProductFeatureCode = "NUM_CORE",
                Value = minCoreNum.ToString()
            });
            testProduct_01.Children[0].ProductFeatures.Add(new ProductFeature
            {
                ProductFeatureCode = "NUM_CORE",
                Value = minCoreNum.ToString()
            });
            testProduct_01.Children[0].ProductFeatures.Add(new ProductFeature
            {
                ProductFeatureCode = "NUM_CPU",
                Value = minCPUValue.ToString()
            });

            var hdd1 = testProduct_02.Children[3];
            hdd1.ProductCategoryCode = "CPU";
            hdd1.ProductCode = "NUM_CPU";
            hdd1.Quantity = minCPUValue;

            var hdd2 = testProduct_01.Children[4];
            hdd2.ProductCategoryCode = "CORE";
            hdd2.ProductCode = "NUM_CORE";
            hdd2.Quantity = minCoreNum;

            result.PriceList = new PriceListInfo()
            {
                PriceListCode = priceListCode
            };

            result.PriceListElements.Add(new PriceListElement()
            {
                ProductCode = PRICE_MODIFIER_TEST_PRODUCT_CODE_02,
                ProductPricings = new List<ProductPricing> { new ProductPricing() { PriceListCode = priceListCode, Price = new Random().Next(1, 100) } }
            });
            result.PriceListElements.Add(new PriceListElement()
            {
                ProductCode = products[1].ProductCode,
                ProductPricings = new List<ProductPricing> { new ProductPricing() { PriceListCode = priceListCode, Price = new Random().Next(1, 100) } }
            });

            result.PriceListElements.Add(new PriceListElement()
            {
                ProductCode = PRICE_MODIFIER_TEST_PRODUCT_CODE_01,
                ProductPricings = new List<ProductPricing> { new ProductPricing() { PriceListCode = priceListCode, Price = new Random().Next(1, 100) } }
            });

            result.PriceListElements.Add(new PriceListElement()
            {
                ProductCode = testProduct_01.Children[2].ProductCode,
                ProductPricings = new List<ProductPricing> { new ProductPricing() { PriceListCode = priceListCode, Price = new Random().Next(1, 100) } }
            });

            result.OrderedProducts.AddRange(products);
            result.ModifierRules.AddRange(priceModifierRules);

            return result;
        }
        [TestMethod]
        public void Test_GetStatistics_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetStatistics");

            DefaultUserAuthData.Login = "10765174@aruba.it";
            DefaultUserAuthData.Password = "aruba123";
            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var apiResponse = Controller.GetStatistics(
                serverId: 49187,               
                startDate: DateTime.Now.AddDays(-10));

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetBackupAccount_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetBackupAccount");

            DefaultUserAuthData.Login = "10765174@aruba.it";
            DefaultUserAuthData.Password = "123456Aruba";

            var serverId = 49187;
           

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            var apiResponse = Controller.GetBackupAccount(serverId);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void TestRestoreBackupAccount_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "RestoreBackupAccount");

            DefaultUserAuthData.Login = "10765174@aruba.it";
            DefaultUserAuthData.Password = "aruba123";

            var param = new RestoreBackupAccount() { ServerId = 49477 };

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            var apiResponse = Controller.RestoreBackupAccount(param);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }
    }
}