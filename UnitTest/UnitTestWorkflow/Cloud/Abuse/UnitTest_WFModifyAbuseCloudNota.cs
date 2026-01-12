using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.Business.DTO;
using Aruba.Workflow.Cloud;


namespace UnitTestWorkflow.Cloud.Abuse
{
    [TestClass]
    public class UnitTest_WFModifyAbuseCloudNota : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Test_WFUpdateAbuseCloudNota_OK()
        {
            var request = new AbuseNota()
            {
                IDNota = 1,
                IDSegnalazione = 1,
                Operatore = "giacomobe.",
                Nota = "nota modificata"
            };

            var messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFUpdateAbuseCloudNota(messageBrokerRequest);

            string serialized = Aruba.JsonSerializer.ObjectToString(messageBrokerRequest);

            workflow.Run();

            Assert.IsTrue(workflow.IsSuccess, workflow.GetErrorDescription());
            Assert.IsTrue(workflow.Result, workflow.GetErrorDescription());
        }
    }
}
