using Aruba.Business.DTO;
using Aruba.Workflow.Operator;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFSyncContractCommunications : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void UnitTest_WFSyncContractCommunications_OK()
        {
            var request = new WFSyncContractCommunications_Request { MaxCommunicationsToProcess = 200, MinDateToProcess = new DateTime(2020, 01, 21), ProcessingLatencyDays = 30 };
            var messageBrokerRequest = GetMessageBrokerRequest(request, "Aruba", "admin-cart@aruba.it");
            var workflow = new WFSyncContractCommunications(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

    }
}
