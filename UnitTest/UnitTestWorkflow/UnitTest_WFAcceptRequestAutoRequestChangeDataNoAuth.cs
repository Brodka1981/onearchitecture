using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ArubaWF.WFContract;
using Aruba.Workflow.Operator;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using DTO = Aruba.Business.DTO;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFAcceptRequestAutoRequestChangeDataNoAuth : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void CreateOrUpdateRequestDraft_OK()
        {
            var operationPar = new RequestChangeDataNoAuthAcceptRequestAuto();
            operationPar.RequestId = Guid.Parse("2FA8B9DD-9F54-4BFA-9351-AAB83441042F");


            var messageBrokerRequest = GetMessageBrokerRequest(operationPar);

            var workflow = new WFAcceptRequestAutoRequestChangeDataNoAuth(messageBrokerRequest);
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}
