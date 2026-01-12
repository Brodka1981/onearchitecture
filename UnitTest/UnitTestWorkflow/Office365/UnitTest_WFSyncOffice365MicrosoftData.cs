using Aruba.Business.DTO;
using Aruba.Workflow.Office365.Management;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace UnitTestWorkflow
{
    /// <summary>
    /// Summary description for UnitTest_WFCreateOffice365
    /// </summary>
    [TestClass]
    public class UnitTest_WFSyncOffice365MicrosoftData : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void WF_SyncOffice365MicrosoftData()
        {
            var randomData = new Random().Next(1, int.MaxValue);
            // Create parameter to pass to workflow
            var syncOffice365MicrosoftData = new SyncOffice365MicrosoftData()
            {
                ServiceID = 2622, //2056, //2238,
                Operator = "Test-" + randomData,
            };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(syncOffice365MicrosoftData);

            // Instantiate workflow 
            var workflow = new WFSyncOffice365MicrosoftData(messageBrokerRequest);
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}