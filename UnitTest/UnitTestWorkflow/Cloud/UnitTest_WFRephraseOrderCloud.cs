using System;
using Aruba.Business.DTO;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Cloud;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestWorkflow.Cloud
{
    [TestClass]
    public class UnitTest_WFRephraseOrderCloud : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Test_RephraseOrder_OK()
        {
            var rephraseOrder = new CloudRephraseOrder {OrderID = 53790598, VatRateCode = "22", Amount = (decimal) 0.819};
            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = MessageBrokerRequest.NewMessageBrokerRequest(rephraseOrder);

            var wf = new WFRephraseOrderCloud(messageBrokerRequest);
            wf.Run();

            // Test result
            Assert.IsTrue(wf.IsSuccess, "Workflow not success: {0}", wf.GetErrorDescription());
        }
    }

    [TestClass]
    public class UnitTest_WFRephraseOrdersCloud : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Test_RephraseOrders_OK()
        {
            //var rephraseOrder = new CloudRephraseOrdersRequest {VatNumber  = "esa9874521e", Operator = @"Aruba\sergio.garavaglia", VatRateCode = "22"};
            //var rephraseOrder = new CloudRephraseOrdersRequest { VatNumber = "JHNSTH68T30A089C", Operator = @"Aruba\giacomo.bertini", VatRateCode = "22" };
            var rephraseOrder = new CloudRephraseOrdersRequest {
                VatNumber = "92548976999",
                Operator = @"Aruba\giacomo.bertini",
                VatRateCode = "MAT1"
            };
            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = MessageBrokerRequest.NewMessageBrokerRequest(rephraseOrder);

            var wf = new WFRephraseOrdersCloud(messageBrokerRequest);
            wf.Run();

            // Test result
            Assert.IsTrue(wf.IsSuccess, "Workflow not success: {0}", wf.GetErrorDescription());
        }
    }
}
