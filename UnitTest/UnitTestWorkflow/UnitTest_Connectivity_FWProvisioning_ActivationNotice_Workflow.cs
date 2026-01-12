using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_Connectivity_FWProvisioning_ActivationNotice_Workflow : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void WFProcessFWManualActivationStartNotice_OK()
        {
            // Instantiate workflow
            var manualActivationStartNotice = new FWManualActivationStartNotice
            {
                ServiceId = 123456,
                OrderCode = "OR-123456",
                ActivationRequestDate = DateTime.Now
            };

            MessageBrokerRequest messageBrokerRequest = GetMessageBrokerRequest(manualActivationStartNotice);
            var workflow = new WFProcessFWManualActivationStartNotice(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFProcessFWManualActivationStatusUpdateNotice_OK()
        {
            // Instantiate workflow
            var manualActivationStatusUpdateNotice = new FWManualActivationStatusUpdateNotice
            {
                ServiceId = 123456,
                EventType = FiberServiceEventType.ActivationAccepted,
                ActivationAppointmentDate = null
            };

            MessageBrokerRequest messageBrokerRequest = GetMessageBrokerRequest(manualActivationStatusUpdateNotice);
            var workflow = new WFProcessFWManualActivationStatusUpdateNotice(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFProcessFWManualActivationSuccessNotice_OK()
        {
            // Instantiate workflow

            var manualActivationSuccessNotice = new FWManualActivationSuccessNotice
            {
                ServiceId = 123456,
                ResourceId = "ResourceId",
                CosCode = "Cos",
                RouterId = "RouterId",
                E2eId = "E2eId",
                ActivationDate = DateTime.Now
            };

            MessageBrokerRequest messageBrokerRequest = GetMessageBrokerRequest(manualActivationSuccessNotice);
            var workflow = new WFProcessFWManualActivationSuccessNotice(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}