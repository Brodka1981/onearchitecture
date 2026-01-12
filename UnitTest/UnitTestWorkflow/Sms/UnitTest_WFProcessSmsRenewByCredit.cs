using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ArubaWF.WFPayment;
using Aruba.Workflow.Sms;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace UnitTestWorkflow.Sms
{
    /// <summary>
    /// Summary description for UnitTest_WFProcessSmsRenewByCredit
    /// </summary>
    [TestClass]
    public class UnitTest_WFProcessSmsRenewByCredit : UnitTest_Workflow_Base
    {

        [TestMethod]
        public void Test_WFProcessSmsRenewByCredit()
        {
            SmsRenew requestDTO = new SmsRenew()
            {

            };
            var messageBrokerRequest = GetMessageBrokerRequest(requestDTO);
            var workflow = new WFProcessSmsRenewByCredit(messageBrokerRequest);
            workflow.OnExecuteWorkflow = base.MockOnExecuteWorkflow;

            workflow.Run();

            var result = workflow.Result;

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

    }
}
