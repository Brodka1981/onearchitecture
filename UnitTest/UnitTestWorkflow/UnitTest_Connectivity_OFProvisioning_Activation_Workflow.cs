using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_Connectivity_OFProvisioning_Activation_Workflow : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void WFCancelFiberActivation_OK()
        {
            // Instantiate workflow
            var request = new CancelFiberActivationRequest
            {
                ServiceId = 2213947, // Correct serviceId: 2158061
                Operator = "WF_UTUser"
            };

            MessageBrokerRequest messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFCancelFiberActivation(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFChangeFiberActivationAppointmentDate_OK()
        {
            // Instantiate workflow
            var request = new ChangeFiberActivationAppointmentDateRequest
            {
                ServiceId = 2175528, // Correct serviceId: 2192437
                NewActivationAppointmentDate = DateTime.Now.AddDays(10),
                NewContactData = new ChangeFiberActivationAppointmentDateRequestContactData
                {
                    FirstName = "John",
                    LastName = "Smith",
                    PhoneNumber = "000000000",
                    PhoneCountryCode = "IT"
                },
                Operator = "WF_UTUser"
            };

            MessageBrokerRequest messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFChangeFiberActivationAppointmentDate(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFResumeFiberActivation_OK()
        {
            // Instantiate workflow
            var request = new ResumeFiberActivationRequest
            {
                ServiceId = 2175528, // Correct serviceId: 2157950
                Operator = "WF_UTUser",
                Note = "Test"
            };

            MessageBrokerRequest messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFResumeFiberActivation(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFStartFiberActivation_OK()
        {
            // Instantiate workflow
            var request = new StartFiberActivationRequest
            {
                //order id = 87117644
                ServiceId = 2213069,
                Operator = "WF_UTUser",
                NewActivationData = new StartFiberActivationRequestActivationData
                {
                    ActivationAppointmentDay = DateTime.Now.AddDays(10),
                    ActivationBuildingId = "09_050_050026_8000066229_2",
                    ActivationAddress = "Via funziona tutto",
                    ActivationAddressNumber = "22"
                },
                NewContactData = new StartFiberActivationRequestContactData
                {
                    FirstName = "MPTest",
                    LastName = "MPTest",
                    PhoneNumber = "+39321321321",
                    PhoneCountryCode = "IT"
                }
            };

            MessageBrokerRequest messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFStartFiberActivation(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFSendFiberActivationEmail_OK()
        {
            // Instantiate workflow
            var request = new SendFiberActivationEmailRequest
            {
                ServiceId = 2213657,
                Operator = "WF_UTUser"
            };

            MessageBrokerRequest messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFSendFiberActivationEmail(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}