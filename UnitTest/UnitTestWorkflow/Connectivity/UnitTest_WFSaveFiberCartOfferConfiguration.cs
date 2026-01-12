using Aruba.Business.DTO;
using Aruba.Workflow.Connectivity;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;

namespace UnitTestWorkflow.Connectivity
{
    [TestClass]
    public class UnitTest_WFSaveFiberCartOfferConfiguration : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Test_WFSaveFiberCartOfferConfiguration_OK()
        {
            var request = new FiberCartOfferConfigurationSaveRequest
            {
                ConfigurationEntries = new List<FiberCartOfferConfigurationSaveRequest.ConfigurationEntry>
                {
                    new FiberCartOfferConfigurationSaveRequest.ConfigurationEntry
                    {
                        Key = "Key_1",
                        Value = "Value_1"
                    },
                    new FiberCartOfferConfigurationSaveRequest.ConfigurationEntry
                    {
                        Key = "Key_2",
                        Value = "Value_2"
                    }
                },

                NotificationPhoneNumber = "+380000000000",
                NotificationEmailAddress = "test@aruba.it"
            };

            var messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFSaveFiberCartOfferConfiguration(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}
