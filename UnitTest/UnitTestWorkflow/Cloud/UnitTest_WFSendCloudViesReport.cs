using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.Business.DTO;
using Aruba.Workflow.Cloud;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestWorkflow.Cloud
{
    [TestClass]
    public class UnitTest_WFSendCloudViesReport : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Test_GetNotValidVATAndSendReport()
        {
            var sendCloudViesReportIn = new SendCloudViesReportInput
            {
                MaxViesRetry = 4,
                RecipientEmailAddress = "", 
                SenderEmailAddress = "reportcloud@staff.aruba.it"
            };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(sendCloudViesReportIn);

            // Instantiate workflow
            var workflow = new WFSendCloudViesReport(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }

    [TestClass]
    public class UnitTest_WfSuspendedOrdersCloudReport : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Test_Ok()
        {
            var par = new SuspendedOrdersCloudReport
            {
                ExecutionDate = DateTime.Now.ToString(CultureInfo.InvariantCulture)
            };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(par);

            // Instantiate workflow
            var workflow = new WfSuspendedOrdersCloudReport(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }



    [TestClass]
    public class UnitTest_WfAbuseMonthlyReport : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Test_Ok()
        {
            var par = new AbuseCloudMonthlyReport
            {
                ExecutionDate = DateTime.Now.ToString(CultureInfo.InvariantCulture)
            };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(par);

            // Instantiate workflow
            var workflow = new WFAbuseCloudMonthlyReportsAsync(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }


}
