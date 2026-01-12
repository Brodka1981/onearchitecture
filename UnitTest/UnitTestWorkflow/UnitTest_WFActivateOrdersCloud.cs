using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Aruba.Workflow.Cloud;
using Aruba.Business.DTO;
using System.Collections.Generic;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFActivateOrdersCloud : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void WFActivateOrdersCloud_OK()
        {
            var request = new ActivateCloudOrders()
            {
                NumberOfOrders = 100,
                ProcessOnlyLogins = new List<string>() {  },
                ViesDelays = "8,12,160"
            };

            var messageBrokerRequest = GetMessageBrokerRequest(request);

            var workflow = new WFActivateOrdersCloud(messageBrokerRequest);

            string serialized = Aruba.JsonSerializer.ObjectToString(messageBrokerRequest);

            workflow.Run();

            Assert.IsTrue(workflow.IsSuccess);
        }
    }
}
