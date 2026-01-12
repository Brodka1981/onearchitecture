using System;
using System.Text;
using System.Collections.Generic;
using Aruba.Business.ReadModel.TECHNORAIL.Services.Office365;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Aruba.Business.DTO.Office365;
using Aruba.Workflow.ArubaWF.Delivery.WFOffice365;
using Aruba.Business.ReadModel;
using Aruba.Business.DTO.TECHNORAIL;

namespace UnitTestWorkflow
{
    /// <summary>
    /// Summary description for UnitTest_WFCreateOffice365
    /// </summary>
    [TestClass]
    public class UnitTest_WFProcessOffice365Renew : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void WFCreateOffice365_OK()
        {
            // Create parameter to pass to workflow
            var ordersToRenew = new OrderToRenew();

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(ordersToRenew);

            // Instantiate workflow 
            var workflow = new WFProcessOffice365Renew(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

    }
}
