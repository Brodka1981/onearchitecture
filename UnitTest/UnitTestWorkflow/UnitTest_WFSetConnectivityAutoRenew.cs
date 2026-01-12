using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.Workflow.ArubaWF.WFPayment;
using Aruba.Workflow.Connectivity;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFSetConnectivityAutoRenew : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void UnitTest_EnableAutomaticRenew_Ok()
        {
            var request = new SetConnectivityAutoRenewParameter
            {
                DeviceId = 776,
                DeviceType = DeviceType.Sdd,
                ServiceId = 2214291,
                ConnectivityType = ConnectivityType.Fiber,
                EnableAutoRenew = true,
                Frequency = 1
            };

            var messageBrokerRequest = GetMessageBrokerRequest(request);

            var workflow = new WFSetConnectivityAutoRenew(messageBrokerRequest);

            workflow.Run();

            Assert.IsTrue(workflow.IsSuccess, "Workflow success");
        }

        
    }
}