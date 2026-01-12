using System;
using Aruba.MessageBrokerSystem.Entities;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.Workflow.ArubaWF.WFSales;
using System.Collections.Generic;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFPutPriceListElement : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void TestWFPutPriceListElement_OK()
        {
            // Create parameter to pass to workflow
            var productPricings = new List<DTO.ModifiedProductPricing>();
            productPricings.Add(new DTO.ModifiedProductPricing
            {
                PriceListElementID = 1837,
                DurationPeriods = 1,
                MaxDurationPeriods = 5,
                Price = 6.66M,
                PeriodTypeID = 10,
                PricingTypeID = 1,
                StatusID = 1
            });
            var priceListElement = new DTO.ModifiedPriceListElement
            {
                ProductCode = "DOM-ALIAS",
                PriceListCode = "9e3581d7-d518-4cf9-8f6c-67e2c037c3a3",
                Details = productPricings
            };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(priceListElement);
            //messageBrokerRequest.CompanyID = 4;
            //messageBrokerRequest.Login = "PutPriceListElement";

            // Instantiate workflow 
            var workflow = new WFPutPriceListElement(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}