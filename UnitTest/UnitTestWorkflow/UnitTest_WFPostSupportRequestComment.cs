using Aruba.Workflow.ArubaWF.WFSupportRequest;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;
using System.IO;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFPostSupportRequestComment : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Test_WFPostSupportRequestComment_OK()
        {
            var supportRequestComment = new Aruba.Business.DTO.PostSupportRequestComment();
            supportRequestComment.RequestId = 805330;
            supportRequestComment.Note = "Note 242";
            //supportRequestComment.Attachments = new List<Aruba.Business.DTO.PostSupportRequestFile>() {

            //    new  Aruba.Business.DTO.PostSupportRequestFile {
            //    Name = Path.GetFileName(@"D:\Public\Aruba\simple_file.txt"),
            //    Content = File.ReadAllBytes(@"D:\Public\Aruba\simple_file.txt")
            //    },
            //    new  Aruba.Business.DTO.PostSupportRequestFile {
            //    Name = Path.GetFileName(@"D:\Public\Aruba\simple_file.txt"),
            //    Content = File.ReadAllBytes(@"D:\Public\Aruba\simple_file.txt")
            //    }
            //};
            var messageBrokerRequest = GetMessageBrokerRequest(supportRequestComment, "Aruba", "24884@aruba.it");

            var workflow = new WFPostSupportRequestComment(messageBrokerRequest);

            workflow.Run();

            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}