using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Aruba.Workflow.Cloud;
using Aruba.Business.DTO;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestWorkflow.Cloud
{

    [TestClass]
    public class UnitTest_WFSetCloudAutoRecharge : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Test_SetCloudAutoRecharge()
        {
            //var autorechargeDTO = new SetCloudAutoRechargeParameter()
            //{
            //    CloudComputingId = 285514,
            //    EnableAutoRecharge = true,
            //    CreditThreshold = 5m,
            //    CreditToRecharge = 10m
            //};
            var autorechargeDTO = new SetCloudAutoRechargeParameter()
            {
                CloudComputingId = 285514,
                EnableAutoRecharge = false
            };


            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(autorechargeDTO);

            // Instantiate workflow
            var workflow = new WFSetCloudAutoRecharge(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsNotNull(workflow.Result);
            Assert.IsNotNull(workflow.Result.CloudComputingID);
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}