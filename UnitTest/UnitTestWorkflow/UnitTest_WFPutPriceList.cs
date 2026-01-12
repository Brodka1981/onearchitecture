using System;
using Aruba.Business.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ArubaWF.WFSales;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UnitTest.Common;
using DTO = Aruba.Business.DTO;
namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFPutPriceList : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void TestWFPutPriceList_OK()
        {
            // Create parameter to pass to workflow
            var priceListInternal = MockupFactory.GetExistingPriceList();

            priceListInternal.Name = "Test" + DateTime.Now;

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(priceListInternal);
            //messageBrokerRequest.CompanyID = 4;
            //messageBrokerRequest.Login = "TestWFPostPriceList_OK";
            // Instantiate workflow 
            var workflow = new WFPutPriceList(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
            Assert_PriceListInfo(workflow.Result, priceListInternal);
            
        }

        private static void Assert_PriceListInfo(PriceListInfo expectedValue, DTO.PriceList priceListInfo)
        {
            Assert.AreEqual(expectedValue.PriceListCode, priceListInfo.PriceListCode);
            Assert.AreEqual(expectedValue.BrandCode, priceListInfo.BrandCode);
            Assert.AreEqual(expectedValue.CompanyCode, priceListInfo.CompanyCode);
            Assert.AreEqual(expectedValue.CurrencyCode, priceListInfo.CurrencyCode);
            Assert.AreEqual(expectedValue.Name, priceListInfo.Name);
        }
    }
}
