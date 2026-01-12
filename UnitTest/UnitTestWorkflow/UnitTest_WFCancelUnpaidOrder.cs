using System;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ArubaWF.WFSales;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using DTO = Aruba.Business.DTO;
using UnitTest.Common;
using Aruba.Workflow.ArubaWF.WFOrder;
using Aruba;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFCancelUnpaidOrder : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void TestWFCancelUnpaidOrder_OK()
        {
            var cancelUnpaidOrder = MockupFactory.GetFakeCancelUnpaidOrder();

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(cancelUnpaidOrder);

            //var x = JsonSerializer.ObjectToString(messageBrokerRequest);

            // Instantiate workflow 
            var workflow = new WFCancelUnpaidOrders(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            Aruba.Business.ReadModel.CancelUnpaidOrderResult workflowResult = workflow.Result;

            // Test result            
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        
    }
}
