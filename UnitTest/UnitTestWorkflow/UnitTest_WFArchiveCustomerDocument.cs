using Aruba.Business.DTO;
using Aruba.Workflow.ArubaWF.WFCustomer;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFArchiveCustomerDocument : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void WFArchiveCustomerDocument_OK()
        {
            // Create parameter to pass to workflow
            ArchiveCustomerDocumentRequest parameter = new ArchiveCustomerDocumentRequest
            {
                CustomerDocumentId = 335,
                LoginId = 10049901
            };            

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(parameter, "Aruba", "10767085@aruba.it");

            // Instantiate workflow 
            var workflow = new WFArchiveCustomerDocument(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}
