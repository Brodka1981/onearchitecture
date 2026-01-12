using Aruba.Business.DTO;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Cloud;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnitTestWorkflow.Cloud
{
    [TestClass]
    public class UnitTest_WFActivateOrdersCloud : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Test_DoNotRetrieveOrders()
        {
            var activateCloudOrdersDTO = new ActivateCloudOrders()
            {
                NumberOfOrders = 5,
                ProcessOnlyLogins = new List<string>()
                {
                    
                },
                ViesDelays = "8,16,24"
            };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(activateCloudOrdersDTO);

            // Instantiate workflow
            var workflow = new WFActivateOrdersCloud(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void RetrieveJSON()
        {
            var activateCloudOrdersDTO = new ActivateCloudOrders()
            {
                NumberOfOrders = 100,
                ProcessOnlyLogins = new List<string>()
                {
                    "7417901@aruba.it"
                },
                ViesDelays = "8,16,24"
            };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(activateCloudOrdersDTO);

            // Instantiate workflow
            var workflow = new WFActivateOrdersCloud(messageBrokerRequest);

            string serialized = Aruba.JsonSerializer.ObjectToString(messageBrokerRequest);

            workflow.Run();

            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
            Assert.AreNotEqual(0, workflow.Result.ItemsProcessed.Count);
        }

        [TestMethod]
        public void ActivateOrders()
        {
            var activateCloudOrdersDTO = new ActivateCloudOrders()
            {
                NumberOfOrders = 100,
                ViesDelays = "8,16,24"
            };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(activateCloudOrdersDTO);

            // Instantiate workflow
            var workflow = new WFActivateOrdersCloud(messageBrokerRequest);
            workflow.Run();

            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
            Assert.AreNotEqual(0, workflow.Result.ItemsProcessed.Count);
        }
    }
}
