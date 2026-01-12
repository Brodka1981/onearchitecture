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
    public class UnitTest_WFAddAbuseCloudIP : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Test_WFAddAbuseCloudIP_OK()
        {
            Random r = new Random();
            var request = new AbuseIPAddress()
            {
                IDSegnalazione = 1,
                VMUniqueName = "ciao",
                IPAddress = r.Next(0, 255).ToString() + "." +
                r.Next(0, 255).ToString() + "." +
                r.Next(0, 255).ToString() + "." +
                r.Next(0, 255).ToString(),
                DataCenter = 1
            };

            var messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFAddAbuseCloudIP(messageBrokerRequest);

            string serialized = Aruba.JsonSerializer.ObjectToString(messageBrokerRequest);

            workflow.Run();

            Assert.IsTrue(workflow.IsSuccess);
            Assert.IsTrue(workflow.Result);
        }
    }
}
