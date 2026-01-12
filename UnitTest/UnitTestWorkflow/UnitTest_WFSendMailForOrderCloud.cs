using Aruba.Business.DTO;
using Aruba.Workflow.Cloud;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFSendMailForOrderCloud : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void SendMailForOrderCloud()
        {
            SendMailForCloudOrderInfo dto = new SendMailForCloudOrderInfo()
            {
                CloudComputingID = 27924,
                CustomerID = 6047765,
                OrderDate = DateTime.Now,
                OrderID = 48264448,
                TotalRecharge = 20,                
            };
            
            var messageBrokerRequest = GetMessageBrokerRequest(dto);
            var workflow = new WFSendMailForOrderCloud(messageBrokerRequest);

            workflow.Run();

            var result = workflow.Result;
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}
