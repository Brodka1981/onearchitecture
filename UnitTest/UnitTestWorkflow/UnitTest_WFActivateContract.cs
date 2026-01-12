using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.Business.DTO.Enums;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ArubaWF.WFContract;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using DTO = Aruba.Business.DTO;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFActivateContract : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void WFActivateContract_OK()
        {
            // Create parameter to pass to workflow
            var modifiedOrderStatus = new DTO.ContractToActivation { OrderCode = "01/2014/00001" };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = MessageBrokerRequest.NewMessageBrokerRequest(modifiedOrderStatus);

            // Instantiate workflow 
            var workflow = new WFActivateContract(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}
