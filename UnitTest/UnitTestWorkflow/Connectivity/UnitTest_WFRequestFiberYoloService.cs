using Aruba.Business.DTO;
using Aruba.Workflow.Connectivity;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;

namespace UnitTestWorkflow.Connectivity
{
    [TestClass]
    public class UnitTest_WFRequestFiberYoloService : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Test_WFRequestFiberYoloCyberSecurityActivation_OK()
        {
            var request = new FiberYoloCyberSecurityActivationRequest
            {
                FiberServiceId = 123456,
                SerialNumber1 = "UT_SerialNumber1",
                SerialNumber2 = "UT_SerialNumber2",
                ContractSignatures = new List<LegalContractSignature>()
            };

            var messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFRequestFiberYoloCyberSecurityActivation(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void Test_WFRequestFiberYoloCyberSecurityDeactivation_OK()
        {
            var request = new FiberYoloCyberSecurityDeactivationRequest
            {
                FiberServiceId = 123456,
                Operator = "WF_UTUser",
                //IsCustomerRequest = true
            };

            var messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFRequestFiberYoloCyberSecurityDeactivation(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void Test_WFRequestFiberYoloHomeAssistanceActivation_OK()
        {
            var request = new FiberYoloHomeAssistanceActivationRequest
            {
                FiberServiceId = 123456,
                EgonAddressId = 380200331756419,
                ProvinceCode = "PI",
                ZipCode = "56123",
                CityName = "PISA",
                AddressName = "VIA NAPOLI",
                AddressNumber = "1",
                //AddressNumberExtension = ,
                ContractSignatures = new List<LegalContractSignature>()
            };

            var messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFRequestFiberYoloHomeAssistanceActivation(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void Test_WFRequestFiberYoloHomeAssistanceDeactivation_OK()
        {
            var request = new FiberYoloHomeAssistanceDeactivationRequest
            {
                FiberServiceId = 123456,
                Operator = "WF_UTUser",
                //IsCustomerRequest = true
            };

            var messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFRequestFiberYoloHomeAssistanceDeactivation(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}