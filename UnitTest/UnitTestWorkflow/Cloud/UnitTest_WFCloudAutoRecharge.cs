using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Cloud;
using Aruba;
using DTO = Aruba.Business.DTO;

namespace UnitTestWorkflow.Cloud
{
    [TestClass]
    public class UnitTest_WFCloudAutoRecharge : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void AutoRecharge_OK()
        {
            try
            {
                var request = new DTO.CloudAutoRechargeRequest()
                {
                    Username = "AES-99466"
                };

                // Incapsulate parameter in MessageBrokerRequest
                var messageBrokerRequest = GetMessageBrokerRequest(request);

                // Instantiate workflow
                var workflow = new WFCloudAutoRecharge(messageBrokerRequest);
                workflow.OnExecuteWorkflow = base.MockOnExecuteWorkflow;

                // Run workflow
                workflow.Run();

                // Test result
                Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
            }
            catch (WorkflowOperationException woe)
            {
                Assert.Fail(woe.Message);
            }
            catch (Exception e)
            {
                Assert.Fail(e.Message);
            }
        }

        [TestMethod]
        public void AutoRecharge_PayCloudAutoRecharge()
        {
            try
            {
                var request = new DTO.MakeCloudAutoRechargeParameter()
                {
                    CloudComputingId = 206785,
                    OrderId = null,
                    SendMail = false
                };
                // Incapsulate parameter in MessageBrokerRequest
                var messageBrokerRequest = GetMessageBrokerRequest(request);

                var workflow = new WFMakeCloudAutoRecharge(messageBrokerRequest);

                //workflow.OnExecuteWorkflow = base.MockOnExecuteWorkflow;

                // Run workflow
                workflow.Run();

                // Test result
                Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
            }
            catch (WorkflowOperationException woe)
            {
                Assert.Fail(woe.Message);
            }
            catch (Exception e)
            {
                Assert.Fail(e.Message);
            }
        }
    }
}
