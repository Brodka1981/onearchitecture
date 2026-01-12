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
    public class UnitTest_WFCommContractCommunications : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void UnitTest_WFSendEmailMistakenContractCommunication_OK()
        {
            string operationType = "RettificaEvasionExpDate";
            int? maxCommunicationsToProcess = 1;// null;
            DateTime? minDateToProcess=null;
            DateTime? maxDateToProcess = null;
                

                //MaxCommunicationsToProcess = 100, MinDateToProcess = new DateTime(2019, 12, 06), ProcessingLatencyDays = 20

            var request = new WFSendEmailMistakenContractCommunication_Request{ OperationType=operationType, MaxCommunicationsToProcess = maxCommunicationsToProcess, MinDateToProcess =minDateToProcess, MaxDateToProcess = maxDateToProcess};
            var messageBrokerRequest = GetMessageBrokerRequest(request, "Aruba", "op-admin@aruba.it");
            var workflow = new WFSendEmailMistakenContractCommunication(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

    }
}
