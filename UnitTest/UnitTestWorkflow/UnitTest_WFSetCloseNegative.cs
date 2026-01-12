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
    public class UnitTest_WFSetCloseNegative : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Test_WFSetCloseNegative_OK()
        {
            int request = 3914;
            var messageBrokerRequest = GetMessageBrokerRequest(new AbuseCloud() { IDSegnalazione = request });
            var workflow = new WFSetCloseNegative(messageBrokerRequest);

            workflow.Run();

            Assert.IsTrue(workflow.IsSuccess, workflow.GetErrorDescription());
        }
    }
}
