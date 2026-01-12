using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ArubaWF.DcServices.WFOffer;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UnitTest.Common;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFImportOffers
    {
        [TestMethod]
        public void WFImportOffers_OK()
        {
            var offers = MockupFactory.GetFakeOffers();
            var messageBrokerRequest = MessageBrokerRequest.NewMessageBrokerRequest(offers);

            var workflow = new WFImportOffers(messageBrokerRequest);
            workflow.Run();

            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}