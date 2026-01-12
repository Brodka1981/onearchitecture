using Aruba;
using Aruba.Business.DTO;
using Aruba.Workflow.Office365.Management;
using Aruba.Workflow.Office365.Order;
using Aruba.Workflow.Office365.Schedulers;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFCancelOffice365Order : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void CancelOffice365Order()
        {
            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(new WFCancelOffice365OrdersRequest
            {
                DaysFromOrder = 90,
            });

            messageBrokerRequest.UserContext.UserName = "UnitTest_WFCancelOffice365Order";

            // Instantiate workflow 
            var workflow = new WFCancelOffice365Orders(messageBrokerRequest);
            workflow.OnExecuteWorkflow = base.MockOnExecuteWorkflow;
            workflow.Run();

            var result = workflow.Result;

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}