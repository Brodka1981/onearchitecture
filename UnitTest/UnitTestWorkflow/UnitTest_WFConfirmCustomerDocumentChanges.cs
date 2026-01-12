using Aruba.Business.DTO;
using Aruba.Workflow.ArubaWF.CustomerDocument;
using Aruba.Workflow.ArubaWF.WFCustomer;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFConfirmCustomerDocumentChanges : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void WFConfirmCustomerDocumentChanges_OK()
        {
            // Create parameter to pass to workflow
            ConfirmCustomerDocumentChangesRequest parameter = new ConfirmCustomerDocumentChangesRequest
            {
                CustomerDocumentId = 1410
            };            

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(parameter, "Aruba", "10771165@aruba.it");

            // Instantiate workflow 
            var workflow = new WFConfirmCustomerDocumentChanges(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}
