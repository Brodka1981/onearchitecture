using Aruba.Business.DTO;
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
    public class UnitTest_WFSendOrdersOceanoTechnorail : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void UnitTest_WFInsertCommercialContract_OK()
        {
            var request = new WFSendOrdersOceanoTechnorail_Request { MaxOrdersToProcess = 200, MinDateToProcess = new DateTime(2018, 09, 27), ProcessingLatencyDays = 0 };
            var messageBrokerRequest = GetMessageBrokerRequest(request, "Aruba", "admin-cart@aruba.it");
            var workflow = new WFSendOrdersOceanoTechnorail(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}
