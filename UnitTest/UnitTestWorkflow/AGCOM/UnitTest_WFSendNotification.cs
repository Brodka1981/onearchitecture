using Aruba.Workflow.Connectivity.AGCOM;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace UnitTestWorkflow.AGCOM
{
    [TestClass]
    public class UnitTest_WFSendNotification : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Test_WFSendNotification_OK()
        {
            var parameters = new DTO.FiberServiceComplianceSendNotificationsRequest();
            parameters.Year = 2025;
            parameters.CommunicationType = DTO.Enums.FiberServiceComplianceCommunicationTypes.EconomicAgreementCommunication;

            var messageBrokerRequest = GetMessageBrokerRequest(parameters);
            var workflow = new WFSendNotifications(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess);
        }
    }
}
