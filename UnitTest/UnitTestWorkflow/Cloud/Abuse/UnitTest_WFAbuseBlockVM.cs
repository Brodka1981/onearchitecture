using Aruba.Business.DTO;
using Aruba.Interfaces.Model;
using Aruba.Workflow.Cloud;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnitTestWorkflow.Cloud.Abuse
{
    [TestClass]
    public class UnitTest_WFAbuseBlockVM : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Test_WFAbuseBlockVM_OK()
        {
            var request = new SetAbuseBlockVMRequest()
            {
                IDSegnalazione = 3981 //468
            };

            var messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFAbuseBlockVM(messageBrokerRequest);

            string serialized = Aruba.JsonSerializer.ObjectToString(messageBrokerRequest);

            workflow.Run();

            Assert.IsTrue(workflow.IsSuccess, workflow.GetErrorDescription());
        }

        [TestMethod]
        public void Test_WFAbuseUnlockVM_OK()
        {
            var request = new SetAbuseBlockVMRequest()
            {
                IDSegnalazione = 3969
            };

            var messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFAbuseBlockVM(messageBrokerRequest);

            //string serialized = Aruba.JsonSerializer.ObjectToString(messageBrokerRequest);

            //workflow.Run();
            var cloudModelInterface = new TECHNO_CLOUD_ModelInterface(workflow.UserContext);
            cloudModelInterface.UnlockVirtualMachine("Giacomo Bertini",
                    string.Format("VM unlocked due to positive closure of abuse report id: {0}", 123),
                    "10.254.4.48",
                    1,
                    "DC1_ARU-2500_TEST-HEADER-PRO_1488",
                    1500);

            //Assert.IsTrue(workflow.IsSuccess, workflow.GetErrorDescription());
        }
    }
}
