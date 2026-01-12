using Microsoft.VisualStudio.TestTools.UnitTesting;
using Aruba.Workflow.Notifications.File;
using Aruba.Business.Notifications.Model.DTO;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFCleanTempAttachments : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Test_WFCleanTempAttachments()
        {
            var input = new WFCleanTempAttachmentsInternal()
            {
                Limit = 5
            };

            var request = GetMessageBrokerRequest(input);

            var wf = new WFCleanTempAttachments(request);
            wf.Run();

            // Test result
            Assert.IsTrue(wf.IsSuccess, "Workflow success: {0}", "");
        }
    }

}
