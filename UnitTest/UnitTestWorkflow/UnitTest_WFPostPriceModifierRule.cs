using System;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ArubaWF.WFSales;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using DTO = Aruba.Business.DTO;
using UnitTest.Common;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFPostPriceModifierRule : UnitTest_WebApi_Base
    {
        [TestMethod]
        public void TestWFPostPriceModifierRule_OK()
        {
            Assert.Inconclusive();
            //var COMM_Brands_1 = Create_COMM_Brands(1);
            //var COMM_PriceLists_1 = Create_COMM_PriceLists(COMM_Brands_1, "EUR");
            //var COMM_ProductCategory_1 = Get_Or_Create_COMM_ProductCategories("HOSTING-TEST");
            //var COMM_Product_1 = Get_Or_Create_COMM_Product("HOST-PROD-TEST", COMM_ProductCategory_1.ProductCategoryCode);

            //// Create parameter to pass to workflow
            //var priceModifierRule = new DTO.PriceModifierRule
            //{
            //    BrandID = COMM_Brands_1.BrandId,
            //    CustomerID = null,
            //    PriceListCode = COMM_PriceLists_1.PriceListCode,
            //    ProductCode = COMM_Product_1.ProductCode,
            //    CategoryCode = COMM_ProductCategory_1.ProductCategoryCode,
            //    ParentProductCode = null,
            //    ParentCategoryCode = null,
            //    ProvisioningParameterName = null,
            //    ProvisioningParameterValueExpression = null,
            //    PricingTypeID = (int)Aruba.Business.ReadModel.Enums.PricingType.Activation,
            //    DiscountRate = 0.5M,
            //    Price = 99M
            //};


            //// Incapsulate parameter in MessageBrokerRequest
            //var messageBrokerRequest = MessageBrokerRequest.NewMessageBrokerRequest(priceModifierRule);
            //messageBrokerRequest.CompanyID = 4;
            //messageBrokerRequest.Login = "TestWFPostPriceModifierRule_OK";
            //// Instantiate workflow 
            //var workflow = new WFPostPriceModifierRule(messageBrokerRequest);

            //// Run workflow
            //workflow.Run();

            //// Test result
            //Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void TestWPutPriceModifierRule_OK()
        {
            Assert.Inconclusive();
            // insert or a modifierrule
            //var COMM_Brands_1 = Create_COMM_Brands(1);
            //var COMM_PriceLists_1 = Create_COMM_PriceLists(COMM_Brands_1, "EUR");
            //var COMM_PriceLists_2 = Create_COMM_PriceLists(COMM_Brands_1, "EUR");
            //var COMM_ProductCategory_1 = Get_Or_Create_COMM_ProductCategories("HOSTING-TEST");
            //var COMM_Products_1 = Get_Or_Create_COMM_Product("WS-HOST-BASIC-WIN-TEST", COMM_ProductCategory_1.ProductCategoryCode);

            //var Create_COMM_PriceModifierRules_1 = Create_COMM_PriceModifierRules(
            //    COMM_Brands_1, COMM_PriceLists_1, COMM_Products_1,null,null,null,99M,Aruba.Business.ReadModel.Enums.PricingType.Activation,null,null
            //    );
            
            ////modify 
            //var priceModifierRule = new DTO.PriceModifierRule
            //{
            //    PriceModifierRuleID = Create_COMM_PriceModifierRules_1.PriceModifierRuleID,
            //    BrandID = COMM_Brands_1.BrandId,
            //    CustomerID = null,
            //    PriceListCode = COMM_PriceLists_2.PriceListCode,
            //    ProductCode = COMM_Products_1.ProductCode,
            //    CategoryCode = COMM_ProductCategory_1.ProductCategoryCode,
            //    ParentProductCode = null,
            //    ParentCategoryCode = null,
            //    ProvisioningParameterName = "TestParameter",
            //    ProvisioningParameterValueExpression = "expression",
            //    PricingTypeID = (int)Aruba.Business.ReadModel.Enums.PricingType.Activation,
            //    DiscountRate = 0.4M,
            //};


            //// Incapsulate parameter in MessageBrokerRequest
            //var messageBrokerRequest = MessageBrokerRequest.NewMessageBrokerRequest(priceModifierRule);
            //messageBrokerRequest.CompanyID = 4;
            //messageBrokerRequest.Login = "TestWFPutPriceModifierRule_OK";
            //// Instantiate workflow 
            //var workflow = new WFPutPriceModifierRule(messageBrokerRequest);

            //// Run workflow
            //workflow.Run();

            //// Test result
            //Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}
