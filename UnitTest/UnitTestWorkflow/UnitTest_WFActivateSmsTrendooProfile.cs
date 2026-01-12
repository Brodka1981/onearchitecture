using Aruba.Business.DTO;
using Aruba.Workflow.Sms;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFActivateSmsTrendooProfile : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Test_WFActivateSmsTrendooProfile()
        {
            var messageBrokerRequest = GetMessageBrokerRequest(new SmsActivationProfileInfo
            {
                ActivationCode = "aa",
                ProfileName = "Sms48329"
            });
            var workflow = new WFActivateSmsTrendooProfile(messageBrokerRequest);

            workflow.Run();

            var result = workflow.Result;

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}
