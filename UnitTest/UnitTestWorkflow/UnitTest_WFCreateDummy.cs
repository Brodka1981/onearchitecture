using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Aruba.Workflow;
using Aruba.Workflow.ArubaWF.WFDummy;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.Workflow.ArubaWF.WFMonitor;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFCreateDummy
    {
        /// <summary>
        /// WFCreateCompany is a workflow for test purpose only
        ///   it take a parameter of class Company 
        /// </summary>
        [TestMethod]
        public void WFCreateDummy_OK()
        {
            // Create parameter to pass to workflow
            var dummy = new DTO.Dummy() { Name = "Unit test new dummy", PrefixCode = "NCP" };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = MessageBrokerRequest.NewMessageBrokerRequest(dummy);

            // Instantiate workflow 
            var workflow = new WFCreateDummy(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFCreateDummy_KO()
        {
            // Create parameter to pass to workflow
            var company = new DTO.Dummy() { Name = "Unit test new dummy", PrefixCode = "NCP" };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = MessageBrokerRequest.NewMessageBrokerRequest(company);

            // Force this test workflow to return error
            messageBrokerRequest.AddWorkflowParameter<bool>("GenerateTestError", true);

            // Instantiate workflow 
            var workflow = new WFCreateDummy(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(!workflow.IsSuccess, "Workflow success");
        }

        [TestMethod]
        public void WFCreateDummy_KO_IsReversed()
        {
            // Create parameter to pass to workflow
            var company = new DTO.Dummy() { Name = "Unit test new dummy", PrefixCode = "NCP" };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = MessageBrokerRequest.NewMessageBrokerRequest(company);

            // Force this test workflow to return error
            messageBrokerRequest.AddWorkflowParameter<bool>("GenerateTestError", true);

            // Instantiate workflow 
            var workflow = new WFCreateDummy(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(!workflow.IsSuccess, "Workflow success");
            Assert.IsTrue(workflow.IsReversed, "Workflow not reversed: {0}", workflow.GetReverseErrorDescription());
        }

        [TestMethod]
        public void WFPing_OK()
        {
            // Create parameter to pass to workflow
            var stringPar = "Test";
            
            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = MessageBrokerRequest.NewMessageBrokerRequest(stringPar);

            var json = Aruba.JsonSerializer.ObjectToString(messageBrokerRequest);

            // Instantiate workflow 
            var workflow = new WFPing(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}
