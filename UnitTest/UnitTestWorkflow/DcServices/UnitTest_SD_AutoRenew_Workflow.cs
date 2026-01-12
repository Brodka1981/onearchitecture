using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ArubaWF.DcServices.WFAutoRenewSD;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestWorkflow.DedicatedServer
{
    [TestClass]
    public class UnitTest_SD_AutoRenew_Workflow : UnitTest_Workflow_Base
    {

        [TestMethod]
        public void Test_WFMakeDcServiceAutoRenew_OK()
        {
            // Create parameter to pass to workflow
            var cs = new MakeDcServiceAutoRenewParameter()
            {
                ServiceId = 44111,
                ServiceType = DcServiceType.DedicatedServer,
                DurationRenew = 4,
                SendOrderMail = false,
                OrderIdRenew = 73336264
            };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = MessageBrokerRequest.NewMessageBrokerRequest(cs);

            // Instantiate workflow
            var workflow = new WFMakeDcServiceAutoRenew(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            //Assert.IsFalse(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void Test_WFSetDcServiceAutoRenew_OK()
        {
            // Create parameter to pass to workflow
            var cs = new SetDcServiceAutoRenewParameter()
            {
                ServiceId = 44107,
                ServiceType = DcServiceType.DedicatedServer,
                DeviceId = 1905641,
                DeviceType = DeviceType.CreditCard,
                EnableAutoRenew = true,
                FrequencyDuration = 1,
                OrderId = "8923457"
            };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = MessageBrokerRequest.NewMessageBrokerRequest(cs);

            // Instantiate workflow
            var workflow = new WFSetDcServiceAutoRenew(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsFalse(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }


        [TestMethod]
        public void Test_WFSchedulerDcServiceAutoRenew_OK()
        {
            // Create parameter to pass to workflow
            var cs = new SchedulerDcServiceAutoRenewParameter()
            {
                DaysBeforeExpire = 7,
                IsAsync = false                
            };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = MessageBrokerRequest.NewMessageBrokerRequest(cs);
            //var json = messageBrokerRequest.GetJson();
            // Instantiate workflow
            var workflow = new WFSchedulerDcServiceAutoRenew(messageBrokerRequest);

            // Run workflow
            workflow.Run();
            var res = workflow.GetResult();

            // Test result
            Assert.IsFalse(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }

}