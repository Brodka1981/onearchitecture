using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.Workflow.Cloud;
using DTO = Aruba.Business.DTO;

namespace UnitTestWorkflow.Cloud.Abuse
{
    [TestClass]
    public class UnitTest_WFAbuseSuspendUser : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Test_WFAbuseSuspendUser_OK()
        {
            //{"IDSegnalazione":3947,"SoftSuspend":true}
            int idSegnalazione = 3914;
            DTO.SetUserSuspendedAbuseRequest request = new DTO.SetUserSuspendedAbuseRequest()
            {
                IDSegnalazione = idSegnalazione,
                SoftSuspend = false
            };

            var mbsRequest = GetMessageBrokerRequest(request);

            var wf = new WFAbuseSuspendUser(mbsRequest);
            wf.Run();

            Assert.IsTrue(wf.IsSuccess);
        }

        [TestMethod]
        public void Test_WFAbuseSuspendUser_Soft_OK()
        {
            int idSegnalazione = 3914;
            DTO.SetUserSuspendedAbuseRequest request = new DTO.SetUserSuspendedAbuseRequest()
            {
                IDSegnalazione = idSegnalazione,
                SoftSuspend = true
            };

            var mbsRequest = GetMessageBrokerRequest(request);

            var wf = new WFAbuseSuspendUser(mbsRequest);
            wf.Run();

            Assert.IsTrue(wf.IsSuccess);
        }

        [TestMethod]
        public void Test_WFSuspendUser_NotExistingUser_KO()
        {
            int idSegnalazione = 10;
            DTO.SetUserSuspendedAbuseRequest request = new DTO.SetUserSuspendedAbuseRequest()
            {
                IDSegnalazione = idSegnalazione                
            };

            var mbsRequest = GetMessageBrokerRequest(request);

            var wf = new WFAbuseSuspendUser(mbsRequest);
            wf.Run();

            Assert.IsFalse(wf.IsSuccess);            
        }
    }
}
