using Aruba.Business.DTO;
using Aruba.Workflow.Cloud;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnitTestWorkflow.Cloud.Abuse
{
    [TestClass]
    public class UnitTest_WFAbuseCloseSupportRequest : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Test_WFAbuseCloseSupportRequest_OK()
        {
            var request = new AbuseCloseSupportRequest()
            {
                AskmeTicketID = 890,
                EsitoChiusuraRichiesta = false,
                EsitoInvioEmail = false
            };

            var messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFAbuseCloseSupportRequestAsync(messageBrokerRequest);

            string serialized = Aruba.JsonSerializer.ObjectToString(messageBrokerRequest);

            workflow.Run();

            Assert.IsTrue(workflow.IsSuccess, workflow.GetErrorDescription());
        }
    }
}
