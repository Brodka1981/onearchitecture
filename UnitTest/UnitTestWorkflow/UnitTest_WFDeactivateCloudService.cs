using System;
using Aruba.Business.DTO;
using Aruba.Workflow.Cloud;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFDeactivateCloudService : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void WFDeactivateCloudService_KO()
        {
            var request = new DeactivateCloudServiceRequest()
            {
                CloudComputingID = 919191919,
                Note = new DeactivateCloudServiceNote() {Text = "Test", Operator = "Danilo"}
            };

            var messageBrokerRequest = GetMessageBrokerRequest(request);
            var wf = new WFDeactivateCloudService(messageBrokerRequest);
            wf.Run();

            Assert.IsFalse(wf.IsSuccess);
        }

        [TestMethod]
        public void WFDeactivateCloudService_OK()
        {
            var request = new DeactivateCloudServiceRequest()
            {
                CloudComputingID = 34231,
                Note = new DeactivateCloudServiceNote() { Text = "Test annullamento ordine", Operator = "Danilo" }
            };

            var messageBrokerRequest = GetMessageBrokerRequest(request);
            var wf = new WFDeactivateCloudService(messageBrokerRequest);
            wf.Run();

            Assert.IsTrue(wf.IsSuccess);
        }
    }   
}
