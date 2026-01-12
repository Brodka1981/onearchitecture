using Aruba.Workflow.Cloud;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFBlackListFps : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void TestOP()
        {
            var mbreq = GetMessageBrokerRequest(new Aruba.Business.DTO.BlacklistFps
            {
                //BlacklistKind = "BLACKLIST_CLOUD_INT",
                //BlacklistKind = "BLACKLIST_LOGIN_CLOUD",
                BlacklistKind = "BLACKLIST_LOGIN_CLOUD_ABUSE",
                ForceExecution = true
            });

            var wf = new WFBlackListFps(mbreq);
            wf.Validate();
            wf.Run();

            Assert.IsTrue(wf.IsSuccess);
        }
    }
}
