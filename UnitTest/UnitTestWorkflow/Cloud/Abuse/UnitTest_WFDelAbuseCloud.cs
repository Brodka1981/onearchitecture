using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.Business.DTO;
using Aruba.Workflow.Cloud;

namespace UnitTestWorkflow.Cloud.Abuse
{
    [TestClass]
    public class UnitTest_WFDelAbuseCloud : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Test_WFDelAbuseCloud_OK()
        {
            int request = 1;

            var messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFDelAbuseCloud(messageBrokerRequest);

            string serialized = Aruba.JsonSerializer.ObjectToString(messageBrokerRequest);

            workflow.Run();

            Assert.IsTrue(workflow.IsSuccess);
            Assert.IsTrue(workflow.Result);
        }
    }
}
