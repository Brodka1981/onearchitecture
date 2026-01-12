using Aruba.Workflow.Cloud;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO = Aruba.Business.DTO;

namespace UnitTestWorkflow.Cloud.Abuse
{
    [TestClass]
    public class UnitTest_WFAbuseCloudPostAskmeComment : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Test_WFAbuseCloudPostAskmeComment_OK()
        {

            //{"AskmeTicketId":854,"IDSegnalazione":3948,"Text":"testo del dettaglio"}
            int request = 3948;
            //var a = new DTO.AbuseCloud() { IDSegnalazione = request };
            var a = new DTO.AskmeCommentPostDTO() { IDSegnalazione = request,
                Text = "testo del dettaglio n2",
                AskmeTicketId = 854
            };
            var messageBrokerRequest = GetMessageBrokerRequest(a);
            var workflow = new WFAbuseCloudPostAskmeCommentAsync(messageBrokerRequest);

            workflow.Run();

            Assert.IsTrue(workflow.IsSuccess, workflow.GetErrorDescription());
        }
    }
}
