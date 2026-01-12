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
    public class UnitTest_WFPostPriceListElement : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void TestWFPostPriceListElement_OK()
        {
            // Create parameter to pass to workflow
            var productPricings = new List<DTO.ProductPricing>();
            productPricings.Add(new DTO.ProductPricing { DurationPeriods = 1, Price = 6.66M, 
                PeriodTypeID = 10, PricingTypeID = 1, StatusID = 1 });
            var priceListElement = new DTO.PriceListElement { ProductCode = "DOM-PARK", PriceListCode = "1", Details = productPricings };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(priceListElement);
            //messageBrokerRequest.CompanyID = 4;
            //messageBrokerRequest.Login = "PostPriceListElement";

            // Instantiate workflow 
            var workflow = new WFPostPriceListElement(messageBrokerRequest);
            
            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess || workflow.Error.MessageCode.Code == "VLD_PRICELISTELEMENT_WITH_SAME_PRODUCTCODE_AND_PRICINGTYPE_ALREADY_EXISTS", "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}
