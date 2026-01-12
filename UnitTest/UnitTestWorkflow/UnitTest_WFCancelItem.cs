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
    public class UnitTest_WFCancelItem : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Test_WFCancelItem()
        {
            //var messageBrokerRequest = GetMessageBrokerRequest(new Aruba.Business.DTO.CancelItemRequest
            //{
            //    ServiceId = 1602,
            //    ItemIds = new List<int>() { 11027, 11029 }
            //});

            //var messageBrokerRequest = GetMessageBrokerRequest(new Aruba.Business.DTO.CancelItemRequest
            //{
            //    ServiceId = 2327,
            //    ItemIds = new List<int>() { 16286, 16287, 16288, 16289 },
            //    ServiceArticleId = 3183
            //});

            //var workflow = new WFCancelItem(messageBrokerRequest);

            var workflow = new WFCancelService(GetMessageBrokerRequest(new Aruba.Business.DTO.CancelServiceRequest() { ServiceId = 1963, ServiceArticleId = 3183 }));

            workflow.Run();

            var result = workflow.Result;
            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}