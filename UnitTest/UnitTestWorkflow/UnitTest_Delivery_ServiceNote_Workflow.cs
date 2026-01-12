using Aruba.Business.DTO;
using Aruba.Workflow.ArubaWF.Delivery.WFServiceNote;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_Delivery_ServiceNote_Workflow : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void WFInsertServiceNote_OK()
        {
            // Instantiate workflow
            var note = new DeliveryServiceNote
            {
                Content = $"test note ({DateTime.Now})",
                Priority = 1,
                ServiceId = 2157951
            };

            var messageBrokerRequest = GetMessageBrokerRequest(note);
            var workflow = new WFInsertServiceNote(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}