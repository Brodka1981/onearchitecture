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
    public class UnitTest_WFInsertAbuseCloud : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Test_WFInsertAbuseCloud_OK()
        {
            var request = new AbuseCloud()
            {
                IDSegnalazione = null,
                Login = "6564345@aruba.it",
                IDLogin = null,
                Username = null,
                UserID = null,
                Emergency = false,
                IDStatoCloud = null,
                IDStatoSegnalazione = 1,
                IDTipoAttacco =  0,
                DataInvioMailAbuso =  null,
                DataRispostaAbuso =  null,
                //DataInvioMailDettagliAbuso =  null,
                //DataRispostaDettagliAbuso =  null,
                Operatore =  "sergio.garavaglia",
                Ips = new List<AbuseIPAddress>(),
                Note = new List<AbuseNota>(),
                Dettaglio =  "kjluklu",
                AskmeTicketID =  null,
                IDTipoSegnalazione =  1,
                OrderId = 43857648


            };


    var messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFInsertAbuseCloud(messageBrokerRequest);

            string serialized = Aruba.JsonSerializer.ObjectToString(messageBrokerRequest);

            workflow.Run();

            Assert.IsTrue(workflow.IsSuccess);
        }
    }
}
