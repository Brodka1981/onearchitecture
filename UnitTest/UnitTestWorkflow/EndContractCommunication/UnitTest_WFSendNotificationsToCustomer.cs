using Aruba.Workflow.Connectivity.EndContractCommunication;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO = Aruba.Business.DTO;

namespace UnitTestWorkflow.EndContractCommunication
{
    [TestClass]
    public class UnitTest_WFSendNotificationsToCustomer : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Test_WFSendNotificationsToCustomer_OK()
        {
            var parameters = new DTO.EndContractCommunicationSendNotificationParameters();

            var messageBrokerRequest = GetMessageBrokerRequest(parameters);
            var workflow = new WFSendNotificationsToCustomer(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess);
        }
    }
}
