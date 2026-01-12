using Aruba.Business.DTO;
using Aruba.Workflow.Cloud;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnitTestWorkflow.Cloud
{
    [TestClass]
    public class UnitTest_WFCMPFolders : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void TestGetFolder()
        {
            WFCMPFoldersParameter wFCMPFoldersParameter = new WFCMPFoldersParameter();
            wFCMPFoldersParameter.userId = "aru-25198";
            var messageBrokerRequest = GetMessageBrokerRequest(wFCMPFoldersParameter); 

            var workflow = new WFCMPFolders(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void TestPutFolder()
        {
            WFCMPFoldersParameter wFCMPFoldersParameter = new WFCMPFoldersParameter();
            wFCMPFoldersParameter.userId = "aru-25198";
            var messageBrokerRequest = GetMessageBrokerRequest(wFCMPFoldersParameter);

            var workflow = new WFCMPFoldersUpdate(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        


    }
}
