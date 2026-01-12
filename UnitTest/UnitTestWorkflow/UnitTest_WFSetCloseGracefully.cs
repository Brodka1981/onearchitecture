using Aruba.Workflow.Cloud;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO = Aruba.Business.DTO;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFSetCloseGracefully : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Test_WFSetCloseGracefully_OK()
        {
            int request = 3966;
            var a = new DTO.AbuseCloud() { IDSegnalazione = request };
            var messageBrokerRequest = GetMessageBrokerRequest(a);
            var workflow = new WFSetCloseGracefully(messageBrokerRequest);

            workflow.Run();

            Assert.IsTrue(workflow.IsSuccess, workflow.GetErrorDescription());
        }
    }
}
