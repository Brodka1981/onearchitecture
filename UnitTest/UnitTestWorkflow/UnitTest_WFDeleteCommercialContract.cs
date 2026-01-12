using System;
using System.Collections.Generic;
using Aruba.Business.DTO;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow;
using Aruba.Workflow.ArubaWF.WFContract;
using Aruba.Workflow.Operator;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UnitTest.Common;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFDeleteCommercialContract : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void UnitTest_WFDeleteCommercialContract_OK()
        {
            int contractId = 1;
            var messageBrokerRequest = GetMessageBrokerRequest(contractId, "Aruba", "admin-cart@aruba.it");
            var workflow = new WFDeleteCommercialContract(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}