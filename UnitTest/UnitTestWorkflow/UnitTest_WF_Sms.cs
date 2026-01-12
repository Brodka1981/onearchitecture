using Aruba.Business.DTO;
using Aruba.Workflow.Sms;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WF_Sms : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void SetSmsFirstOrdersToBeProvisioned()
        {
            var setSmsOrdersToBeProvisioned = new SetSmsOrdersToBeProvisioned();

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(setSmsOrdersToBeProvisioned);

            // Instantiate workflow 
            var workflow = new WFSetSmsFirstOrdersToBeProvisioned(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            var result = workflow.Result;

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void SetSmsRenewOrdersToBeProvisioned()
        {
            var setSmsOrdersToBeProvisioned = new SetSmsOrdersToBeProvisioned();

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(setSmsOrdersToBeProvisioned);

            // Instantiate workflow 
            var workflow = new WFSetSmsRenewOrdersToBeProvisioned(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            var result = workflow.Result;

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void CheckMobytProfilesStatus()
        {
            var request = new SmsCheckMobytProfilesStatus {EmailsToNotify = "teststaging@staff.aruba.it" };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(request);

            // Instantiate workflow 
            var workflow = new WFSmsCheckMobytProfilesStatus(messageBrokerRequest);
            workflow.OnExecuteWorkflow = base.MockOnExecuteWorkflow;

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void TestWFProcessSmsRenewByCredit()
        {
            var _SmsRenew = new SmsRenew();

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(_SmsRenew);

            // Instantiate workflow 
            var workflow = new WFProcessSmsRenewByCredit(messageBrokerRequest);
            workflow.OnExecuteWorkflow = base.MockOnExecuteWorkflow;

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());




        }
    }
}
