using Aruba.Business.DTO;
using Aruba.Business.DTO.Blacklist;
using Aruba.Workflow.ArubaWF.WFBlacklist;
using Aruba.Workflow.Cloud;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using UnitTestWorkflow;

namespace UnitTestWebApi
{
    [TestClass]
    public class UnitTest_WFSetOrderDetails : UnitTest_Workflow_Base
    {
        
        [TestMethod]
        public void Test_SetOrderDetails()
        {
            var req = new SetOrderDetailsRequest()
            {
                OrderID = 87100038,
                UserID = 22810,
                BeginPeriod = new DateTime(2019, 12, 28),
                EndPeriod = new DateTime(2020, 10, 28),
                ExpectedAmount = 363.6M
            };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(req);

            // Instantiate workflow 
            var workflow = new WFSetOrderDetails(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            var result = workflow.Result;

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}
