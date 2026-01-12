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
    public class UnitTest_WFSendNotificationsProcessingError : UnitTest_Workflow_Base
    {
        /// <summary>
        /// Verifica il cambio di stato da ProcessedWithErrors = 4 a ToBeProcessed = 2
        /// </summary>
        [TestMethod]
        public void Test_WFSendNotificationsProcessingError_OK()
        {
            var parameters = new DTO.FiberServiceComplianceSendNotificationsErrorRequest();
            parameters.Id = 1;

            var messageBrokerRequest = GetMessageBrokerRequest(parameters);
            var workflow = new WFSendNotificationsProcessingError(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess);
        }
    }
}
