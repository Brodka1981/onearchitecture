using Aruba.Business.DTO;
using Aruba.Business.ReadModel.Enums;
using Aruba.MessageBrokerSystem.Entities;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Web.UI;
using System;
using System.Linq;
using Aruba.Workflow.ArubaWF.DcServices;

namespace UnitTestWorkflow.TuxCare
{
    [TestClass]
    public class UnitTest_TuxCare_Workflow : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Test_WFProcessSDTuxCareELS_OK()
        {
            // Create parameter to pass to workflow
            var param = new ProcessSDTuxCareELSParameter()
            {
                ELSCostTreshold = (decimal)50
            };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = MessageBrokerRequest.NewMessageBrokerRequest(param);

            string serialized = Aruba.JsonSerializer.ObjectToString(messageBrokerRequest);

            // Instantiate workflow
            var workflow = new WFProcessSDTuxCareELS(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}
