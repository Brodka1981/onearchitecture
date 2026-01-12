using Aruba.Business.DTO;
using Aruba.Workflow.ArubaWF.CustomerDocument;
using Aruba.Workflow.ArubaWF.WFCustomer;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFSetCustomerDocumentStatus : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void WFSetCustomerDocumentStatus_OK()
        {
            // Create parameter to pass to workflow
            SetCustomerDocumentStatus parameter = new SetCustomerDocumentStatus
            {
                CustomerDocumentId = 972,
                RejectionReasonDescription = "SDFSDFSFSFSD",
                OperatorName = "Test Test",
                ValidationStatus = Aruba.Business.DTO.Enums.CustomerDocumentValidationStatus.Valid,
                MISEStatus = Aruba.Business.DTO.Enums.CustomerDocumentMISEStatus.Rejected,
                ValidationByDateTime = DateTime.UtcNow,
                ModifiedEventLogId = 16640
            };            

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(parameter, "Aruba", "10769357@aruba.it");

            // Instantiate workflow 
            var workflow = new WFSetCustomerDocumentStatus(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFSetCustomerDocumentMISEStatus_OK()
        {
            // Create parameter to pass to workflow
            SetCustomerDocumentMISEStatus parameter = new SetCustomerDocumentMISEStatus
            {
                CustomerDocumentId = 345,
                
                OperatorName = "Test Test",
                MISEStatus = Aruba.Business.DTO.Enums.CustomerDocumentMISEStatus.MissingDocument,
                ValidationByDateTime = DateTime.UtcNow,
                ModifiedEventLogId = 10838
            };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(parameter, "Aruba", "10766666@aruba.it");

            // Instantiate workflow 
            var workflow = new WFSetCustomerDocumentMISEStatus(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFSetCustomerDocumentFileValidStatus_OK()
        {
            
            // Create parameter to pass to workflow
            SetCustomerDocumentFileStatus parameter = new SetCustomerDocumentFileStatus
            {
                CustomerDocumentId = 414,
                CustomerDocumentFileId = 455,
                OperatorName = "Test Test",
                ValidationStatus = Aruba.Business.DTO.Enums.CustomerDocumentFileStatus.Valid,
                RejectionReason = null,
                ValidationByDateTime = DateTime.UtcNow,
                ModifiedEventLogId = 10838
            };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(parameter, "Aruba", "10769249@aruba.it");

            // Instantiate workflow 
            var workflow = new WFSetCustomerDocumentFileStatus(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFSetCustomerDocumentFileInvalidStatus_OK()
        {

            // Create parameter to pass to workflow
            SetCustomerDocumentFileStatus parameter = new SetCustomerDocumentFileStatus
            {
                CustomerDocumentId = 414,
                CustomerDocumentFileId = 452,
                OperatorName = "Test Test",
                ValidationStatus = Aruba.Business.DTO.Enums.CustomerDocumentFileStatus.Invalid,
                RejectionReason = Aruba.Business.DTO.Enums.CustomerDocumentRejectionReason.MISEMunicipalityNotAllowed,
                ValidationByDateTime = DateTime.UtcNow,
                ModifiedEventLogId = 10838
            };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(parameter, "Aruba", "10766666@aruba.it");

            // Instantiate workflow 
            var workflow = new WFSetCustomerDocumentFileStatus(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}
