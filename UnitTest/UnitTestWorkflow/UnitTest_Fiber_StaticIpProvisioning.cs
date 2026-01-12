using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_Fiber_StaticIpProvisioning : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void WFRequestFiberStaticIpv4Activation_OK()
        {
            // Instantiate workflow
            var request = new FiberStaticIpv4ActivationRequest
            {
                ServiceId = 2213723,
                Operator = "WF_UTUser"
            };

            MessageBrokerRequest messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFRequestFiberStaticIpv4Activation(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFRequestFiberStaticIpv4Deactivation_OK()
        {
            // Instantiate workflow
            var request = new FiberStaticIpv4DeactivationRequest
            {
                ServiceId = 2213723,
                Operator = "WF_UTUser"
            };

            MessageBrokerRequest messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFRequestFiberStaticIpv4Deactivation(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFRequestFiberStaticIpv6Activation_OK()
        {
            // Instantiate workflow
            var request = new FiberStaticIpv6ActivationRequest
            {
                ServiceId = 2213723,
                Operator = "WF_UTUser"
            };

            MessageBrokerRequest messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFRequestFiberStaticIpv6Activation(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFRequestFiberStaticIpv6Deactivation_OK()
        {
            // Instantiate workflow
            var request = new FiberStaticIpv6DeactivationRequest
            {
                ServiceId = 2213723,
                Operator = "WF_UTUser"
            };

            MessageBrokerRequest messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFRequestFiberStaticIpv6Deactivation(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}