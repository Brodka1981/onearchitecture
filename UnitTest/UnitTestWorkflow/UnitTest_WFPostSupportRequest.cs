using Aruba.Workflow.ArubaWF.WFSupportRequest;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;
using System.IO;
using DTO = Aruba.Business.DTO;
namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFPostSupportRequest : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Test_WFPostSupportRequest_OK()
        {
            var supportRequest = new DTO.PostSupportRequest();
            supportRequest.PriorityCode = "G3";
            supportRequest.ParentCode = "HOSTLIN";
            supportRequest.RequestTypeCode = "R0006";
            supportRequest.ServiceCode = "HOST";
            supportRequest.Subject = "eeeeeeeeeeeeeeeeeeee";
            supportRequest.Description = "eeeeeeeeeeeeeeeeeeeeee";
            supportRequest.Parameters = null;
            //supportRequest.Parameters.Add("ADDITIONALINFO", "Login: 7422582@aruba.it<br/>\r\nCloud Account: <br/>\r\n");
            //supportRequest.Parameters.Add("FIRSTBODYLINE", "A support request has been sent by");
            supportRequest.NotificationEmail = "teststaging@staff.aruba.it";
            supportRequest.ProductName = null;
            supportRequest.ProductType = "Hosting";
            supportRequest.Attachments = new List<DTO.PostSupportRequestFile>
            {
                //new DTO.PostSupportRequestFile { Name = "test.txt", Content = new byte[] { 123, 123, 123 } }
            };
            supportRequest.Attachments.Add(new DTO.PostSupportRequestFile
            {
                Name = "test2.7z",
                Content = File.ReadAllBytes(@"C:\Users\mamu\Desktop\test.7z")
            });
            supportRequest.Attachments.Add(new DTO.PostSupportRequestFile
            {
                Name = Path.GetFileName(@"C:\Users\mamu\Desktop\test.7z"),
                Content = File.ReadAllBytes(@"C:\Users\mamu\Desktop\test.7z")
            });
            //supportRequest.Attachments.Add(new DTO.PostSupportRequestFile
            //{
            //    Name = Path.GetFileName(@"D:\Public\Aruba\simple_file.txt"),
            //    Content = File.ReadAllBytes(@"D:\Public\Aruba\simple_file.txt")
            //});

            var messageBrokerRequest = GetMessageBrokerRequest(supportRequest, "Aruba", "24884@aruba.it");

            var workflow = new WFPostSupportRequest(messageBrokerRequest);

            workflow.Run();

            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}