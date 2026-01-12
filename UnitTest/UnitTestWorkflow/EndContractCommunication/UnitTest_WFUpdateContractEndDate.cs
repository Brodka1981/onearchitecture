using Aruba.Workflow.Connectivity.EndContractCommunication;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO = Aruba.Business.DTO;

namespace UnitTestWorkflow.EndContractComunication
{
    [TestClass]
    public class UnitTest_WFUpdateContractEndDate : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Test_WFUpdateContractEndDate_OK()
        {
            var parameters = new DTO.EndContractCommunicationUpdateContractEndDateParameters();

            var messageBrokerRequest = GetMessageBrokerRequest(parameters);
            var workflow = new WFUpdateContractEndDate(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess);
        }
    }
}
