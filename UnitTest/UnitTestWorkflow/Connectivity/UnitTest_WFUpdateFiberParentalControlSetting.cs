using Aruba.Business.DTO;
using Aruba.Workflow.Connectivity;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFUpdateFiberParentalControlSetting : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Test_WFUpdateFiberParentalControlSetting_OK()
        {
            var request = new UpdateFiberParentalControlSettingRequest
            {
                ServiceId = 2216319,
                FilterIds = new List<int>() { 1, 2, 3, 4 },
                ForceUpdate = true,
                Operator = "unit.test",
                ApplyImmediately = true
            };

            var messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFUpdateFiberParentalControlSetting(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}