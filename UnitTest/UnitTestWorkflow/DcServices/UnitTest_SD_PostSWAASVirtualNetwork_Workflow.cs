using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ArubaWF.DcServices.MyDatacenter;
using Aruba.Workflow.ArubaWF.DcServices.WFAutoRenewSD;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestWorkflow.DedicatedServer
{
    [TestClass]
    public class UnitTest_SD_PostSWAASVirtualNetwork_Workflow : UnitTest_Workflow_Base
    {

        [TestMethod]
        public void Test_WFPostSWAASVirtualNetwork()
        {
            //region must be "IT1-IT2" or "IT3"
            //friendlyName must be different from other virtualnetowrk of the same swaas
            var cs = new PostSWAASVirtualNetwork()
            {
                //CallbackUrl = null,
                FriendlyName = "test003",
                //Region = "IT3",
                IdSwitch = 68,
                //IdLogin = 10051691
            };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = MessageBrokerRequest.NewMessageBrokerRequest(cs);

            // Instantiate workflow
            var workflow = new WFSaveSWAASVirtualNetwork(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsFalse(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }


    }

}