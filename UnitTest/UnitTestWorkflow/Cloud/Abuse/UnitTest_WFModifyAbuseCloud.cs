using Aruba.Business.DTO;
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
    public class UnitTest_WFModifyAbuseCloud : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Test_WFUpdateAbuseCloud_OK()
        {
            var request = new AbuseCloud()
            {
                //DataInvioMailDettagliAbuso = null,
                DataInvioMailAbuso = null,
                //DataRispostaDettagliAbuso = null,
                DataRispostaAbuso = null,
                Emergency = false,
                IDLogin = 7906153,
                IDSegnalazione = 4243,
                IDStatoCloud = 1,
                IDTipoAttacco = 1,
                Login = "ARU-1001",
                Operatore = "giacomobe.",
                UserID = 22455,
                Username = "ARU-23455",
                Dettaglio = "Test Dettaglio Edit",
                IDTipoSegnalazione = 1,
                IDStatoSegnalazione = 1
            };

            var messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFUpdateAbuseCloud(messageBrokerRequest);

            string serialized = Aruba.JsonSerializer.ObjectToString(messageBrokerRequest);

            workflow.Run();

            Assert.IsTrue(workflow.IsSuccess);
            Assert.IsTrue(workflow.Result);
        }
    }
}
