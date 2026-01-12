using Aruba.Workflow.Operator;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFChangeServicesActivationStatuses : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Test_ChangeServicesActivationStatuses()
        {
            var messageBrokerRequest = GetMessageBrokerRequest(0);

            var workflow = new WFChangeServicesActivationStatuses(messageBrokerRequest);

            workflow.Run();

            var result = workflow.Result;
            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}
