using System;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ArubaWF.WFSales;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using DTO = Aruba.Business.DTO;
namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFPostPriceList : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void TestWFPostPriceList_OK()
        {
            // Create parameter to pass to workflow
            var priceList = new DTO.PriceList()
            {
                BrandCode = "WebSolutions",
                CompanyCode = "ARUBA",
                CurrencyCode = "EUR",
                Name = "Test" + DateTime.Now
            };            
          
            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(priceList);
            //messageBrokerRequest.CompanyID = 4;
            //messageBrokerRequest.Login = "TestWFPostPriceList_OK";
            // Instantiate workflow 
            var workflow = new WFPostPriceList(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}
