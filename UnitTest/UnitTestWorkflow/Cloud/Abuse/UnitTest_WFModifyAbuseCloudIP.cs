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
    public class UnitTest_WFUpdateAbuseCloudIP : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Test_WFUpdateAbuseCloudIP_OK()
        {
            var request = new AbuseIPAddress()
            {
                IDIp = 1,
                IDSegnalazione = 1,
                VMUniqueName = "ciao",
                IPAddress = "95.110.248.213",
                DataCenter = 1
            };

            var messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFUpdateAbuseCloudIP(messageBrokerRequest);

            string serialized = Aruba.JsonSerializer.ObjectToString(messageBrokerRequest);

            workflow.Run();

            Assert.IsTrue(workflow.IsSuccess, workflow.GetErrorDescription());
            Assert.IsTrue(workflow.Result, workflow.GetErrorDescription());
        }
    }
}
