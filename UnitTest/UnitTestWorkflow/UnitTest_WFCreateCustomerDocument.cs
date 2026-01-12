using Aruba.Business.DTO;
using Aruba.Workflow.ArubaWF.CustomerDocument;
using Aruba.Workflow.ArubaWF.WFCustomer;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFCreateCustomerDocument : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void WFCreateCustomerDocument_OK()
        {
            // Create parameter to pass to workflow
            CreateCustomerDocumentRequestInternal parameter = new CreateCustomerDocumentRequestInternal
            {
                DocumentType = Aruba.Business.DTO.Enums.CustomerDocumentType.IdentityCard,
                ExpiringDate = DateTime.UtcNow,
                LoginId = 10049916,
                Login = "10769109@aruba.it",
                Name = new Aruba.SecureString("CATest"),
                Surname = new Aruba.SecureString("CATest"),
                Number = new Aruba.SecureString("23213/345435345"),
                IssuingBody = new Aruba.SecureString("President"),
                IssueDate = new Aruba.SecureString(DateTime.UtcNow.ToLongDateString()),
                ServiceType = Aruba.Business.DTO.Enums.ServiceType.Fiber,
                ValidationStatus = Aruba.Business.DTO.Enums.CustomerDocumentValidationStatus.Waiting,
                UploadIPAddress = new Aruba.SecureString("127.0.0.1")  
                
            };            

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(parameter, "Aruba", "10769109@aruba.it");

            // Instantiate workflow 
            var workflow = new WFCreateCustomerDocument(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFUpdateCustomerDocument_OK()
        {
            // Create parameter to pass to workflow
            UpdateCustomerDocumentRequestInternal parameter = new UpdateCustomerDocumentRequestInternal
            {
                CustomerDocumentId = 408,
                DocumentType = Aruba.Business.DTO.Enums.CustomerDocumentType.IdentityCard,
                ExpiringDate = DateTime.UtcNow,
                LoginId = 10049917,
                Login = "10769109@aruba.it",
                Number = new Aruba.SecureString("23213/345435345"),
                IssuingBody = new Aruba.SecureString("President"),
                IssueDate = new Aruba.SecureString(DateTime.UtcNow.ToLongDateString()),
                ServiceType = Aruba.Business.DTO.Enums.ServiceType.Fiber,
                ValidationStatus = Aruba.Business.DTO.Enums.CustomerDocumentValidationStatus.Incomplete,                
                UploadIPAddress = new Aruba.SecureString("127.0.0.1"),                
                Name = new Aruba.SecureString("TTTT RRRRR"),
                Surname = new Aruba.SecureString("KKKKK RRRRR"),
                ServiceId = 2215417,                
            };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(parameter, "Aruba", "10769109@aruba.it");

            // Instantiate workflow 
            var workflow = new WFUpdateCustomerDocument(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}
