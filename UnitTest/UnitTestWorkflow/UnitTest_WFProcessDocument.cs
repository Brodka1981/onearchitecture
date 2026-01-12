using Aruba.Business.DTO;
using Aruba.Workflow.ArubaWF.CustomerDocument;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFProcessDocument : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void WFProcessDocumentRemoval_OK()
        {
            // Create parameter to pass to workflow
            ProcessDocumentRemovalRequest parameter = new ProcessDocumentRemovalRequest
            {
                DaysAfterDelete = 10
            };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(parameter, "Aruba", "10766666@aruba.it");

            // Instantiate workflow
            var workflow = new WFProcessDocumentRemoval(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFProcessDocumentConservation_OK()
        {
            // Create parameter to pass to workflow
            ProcessDocumentConservationRequest parameter = new ProcessDocumentConservationRequest
            {                
            };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(parameter, "Aruba", "10766666@aruba.it");

            // Instantiate workflow
            var workflow = new WFCustomerDocumentConservation(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFProcessDeleteDocument_OK()
        {
            // Create parameter to pass to workflow
            ProcessDeleteCustomerDocumentRequest parameter = new ProcessDeleteCustomerDocumentRequest
            {
                DaysAfterDelete = 240
            };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(parameter, "Aruba", "10766666@aruba.it");

            // Instantiate workflow
            var workflow = new WFDeleteCustomerDocument(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }


        [TestMethod]
        public void WFProcessDocumentConservationUpdateStatus_OK()
        {
            // Create parameter to pass to workflow
            DocFlyStatusUpdateRequest parameter = new DocFlyStatusUpdateRequest
            {
                Timestamp = 1617016246860,
                Type = "pdacons",
                Version = "1.0",
                Payload = Newtonsoft.Json.Linq.JObject.Parse(@"{
    'pdaName' : 'PDA_06_04_2021_1d9378ed - 2315 - 43ac - b8eb - 9c681c2bd6bb',
    'pdvId' : [ 'PDV_06_04_2021_07_59_09_a3c0a5a7-0417-438d-b89e-7c5dc7ed2659' ],
    'archNoderef' : 'arc:94248678091179270_432661',
    'archName' : '12345678901',
    'pdvNoderef' : [ 'pdv:97346364803241291_440514' ],
    'pdaNoderef' : 'pda:97344522403573092_802185'
  }")
            };

        

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(parameter, "Aruba", "10766666@aruba.it");

            // Instantiate workflow
            var workflow = new WFProcessDocFlyUpdateStatus(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    

        [TestMethod]
        public void WFProcessDocumentConservationUpdateStatus_KO()
        {
            // Create parameter to pass to workflow
            DocFlyStatusUpdateRequest parameter = new DocFlyStatusUpdateRequest
            {
                Timestamp = 1617016246860,
                Type = "pdvvalidator",
                Version = "1.0",
                Payload = Newtonsoft.Json.Linq.JObject.Parse(@"{
    'person' : 'arubaconn',
    'errors' : [ ],
    'document' : 'PDA_01_04_2021_20207111-24e9-4260-913a-8a8a1a9e3722'
  }")
            };



            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(parameter, "Aruba", "10766666@aruba.it");

            // Instantiate workflow
            var workflow = new WFProcessDocFlyUpdateStatus(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}