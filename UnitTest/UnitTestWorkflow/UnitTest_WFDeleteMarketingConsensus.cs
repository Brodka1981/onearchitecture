using Aruba.Business.DTO;
using Aruba.Workflow.ArubaWF.WFContract;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFDeleteMarketingConsensus : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void UnitTest_WFDeleteDevice_Ok()
        {
            string hash = Aruba.HashProvider.GenerateMD5Hash("matteo.fioriti@staff.aruba.it");
            var request = new DeleteMarketingConsensusRequest
            {
                CustomerId = 8835784,
                CustomerEmailSha256 = hash,
                UnsubscribeFromMagnews = true,
            };

            var messageBrokerRequest = GetMessageBrokerRequest(request, "ARUBA", "admin-cart@aruba.it");

            var workflow = new WFDeleteMarketingConsensus(messageBrokerRequest);

            workflow.Run();

            Assert.IsTrue(workflow.IsSuccess, "Workflow success");
        }

    }
}
