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
    public class UnitTest_WFDelAbuseCloudIP : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Test_WFDelAbuseCloudIP_OK()
        {
            int request = 62;

            var messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFDelAbuseCloudIP(messageBrokerRequest);

            string serialized = Aruba.JsonSerializer.ObjectToString(messageBrokerRequest);

            workflow.Run();

            Assert.IsTrue(workflow.IsSuccess);            
        }
    }
}
