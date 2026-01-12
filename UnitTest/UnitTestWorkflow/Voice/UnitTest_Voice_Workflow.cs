using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.Workflow.ArubaWF.WFCustomer;
using Aruba.Workflow.Connectivity;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Configuration;
using System.IO;

namespace UnitTestWorkflow.Voice
{
    [TestClass]
    public class UnitTest_Voice_Workflow : UnitTest_Workflow_Base
    {

        [TestMethod]
        public void WFFiberServiceVoiceStartActivation_OK()
        {
            // Instantiate workflow
            var request = new FiberServiceVoiceStartActivationRequest
            {
                ServiceId = 2213997,
                //ActivationType = FiberServiceVoiceActivationType.NewActivation,
                ActivationType = FiberServiceVoiceActivationType.Migration,
                PhoneNumber = "327",
                MigrationCode = "123",
                ContractAccepted = true
            };

            var messageBrokerRequest = GetMessageBrokerRequest(request, userName: "10768981@aruba.it");
            //var messageBrokerRequest = GetMessageBrokerRequest(request, userName: "10768272@aruba.it");
            var workflow = new WFFiberServiceVoiceStartActivation(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFFiberServiceVoiceStartDeactivation_OK()
        {
            // Instantiate workflow
            var request = new FiberServiceVoiceStartDeactivationRequest
            {
                ServiceId = 5923489,
                OperatorName = "Pippo"
            };

            var messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFFiberServiceVoiceStartDeactivation(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFFiberServiceVoiceProvisioning_OK()
        {
            // Instantiate workflow
            var request = new FiberServiceVoiceProvisioningRequest
            {
            };

            var messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFFiberServiceVoiceProvisioning(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFFiberServiceVoiceOperatorNotification_StartActivation()
        {
            // Instantiate workflow
            var request = new FiberVoiceServiceEventOperatorNotification
            {
                ServiceId = 2215477,
                EventType = FiberServiceEventType.VoiceActivationRequested,
                EventDate = System.DateTime.Now.AddDays(5)
            };

            var messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFNotifyFiberVoiceServiceEventToOperator(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFFiberServiceVoiceOperatorNotification_StartDeactivation()
        {
            // Instantiate workflow
            var request = new FiberVoiceServiceEventOperatorNotification
            {
                ServiceId = 2215477,
                EventType = FiberServiceEventType.VoiceDeactivationRequested,
                EventDate = System.DateTime.Now.AddDays(5)
            };

            var messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFNotifyFiberVoiceServiceEventToOperator(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFFiberServiceVoiceOperatorNotification_LineActivated()
        {
            // Instantiate workflow
            var request = new FiberVoiceServiceEventOperatorNotification
            {
                ServiceId = 2216144,
                EventType = FiberServiceEventType.LineActivated,
                EventDate = System.DateTime.Now.AddDays(5)
            };

            var messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFNotifyFiberVoiceServiceEventToOperator(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFFiberServiceVoiceRequestActivation_OK()
        {
            // Instantiate workflow
            var request = new FiberServiceVoiceRequestActivationRequest
            {
                ServiceId = 2213997
            };

            var messageBrokerRequest = GetMessageBrokerRequest(request, userName: "10768981@aruba.it");
            //var messageBrokerRequest = GetMessageBrokerRequest(request, userName: "10768272@aruba.it");
            var workflow = new WFFiberServiceVoiceRequestActivation(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFFiberServiceVoiceAddModules_OK()
        {
            // Instantiate workflow
            var request = new FiberServiceVoiceAddModulesRequest
            {
                ServiceId = 2214019,
                OperatorName = null
            };

            var messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFFiberServiceVoiceAddModules(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFFiberServiceVoiceLoadNpDocument()
        {
            var serviceId = 2217219; // Change me!
            var identityFile = @"C:\Progetti\Aruba\zDocumenti e varie\CI Fibra.jpg";
            var filesFolderPath = @"C:\Aruba\NPDocuments";

            var userContext = GetUserContext(DefaultCompanyCode, DefaultLogin);
            var documentPath = ConfigurationManager.AppSettings["CustomerDocumentPath"];

            var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(userContext);
            var deliveryModelInterface = new DELIVERY_ModelInterface(userContext);

            var fiberService = deliveryReadModelInterface.GetFiberService(serviceId);
            var fiberServiceVoice = deliveryReadModelInterface.GetFiberServiceVoice(serviceId);
            var eligibleFiles = Directory.EnumerateFiles(filesFolderPath);

            // Create IdentityDocument (with a file) if not exists
            if (!fiberService.ServiceCustomerDocumentId.HasValue)
            {
                // Create document
                var parameter = new CreateCustomerDocumentRequestInternal
                {
                    DocumentType = CustomerDocumentType.IdentityCard,
                    ExpiringDate = DateTime.UtcNow,
                    LoginId = fiberService.LoginID,
                    Login = fiberService.Login,
                    Name = new Aruba.SecureString("CATest"),
                    Surname = new Aruba.SecureString("CATest"),
                    Number = new Aruba.SecureString("23213/345435345"),
                    IssuingBody = new Aruba.SecureString("President"),
                    IssueDate = new Aruba.SecureString(DateTime.UtcNow.ToLongDateString()),
                    ServiceType = ServiceType.Fiber,
                    ValidationStatus = CustomerDocumentValidationStatus.Waiting,
                    UploadIPAddress = new Aruba.SecureString("127.0.0.1"),
                    //CreateDateTimeOnUtc = DateTime.UtcNow
                };

                var messageBrokerRequest = GetMessageBrokerRequest(parameter, DefaultCompanyCode, DefaultLogin);
                var workflow = new WFCreateCustomerDocument(messageBrokerRequest);
                workflow.Run();

                var documentId = workflow.GetResult();

                // Upload file
                var documentFile = new CreateCustomerDocumentFileRequest
                {
                    Login = fiberService.Login,
                    LoginId = fiberService.LoginID,
                    CustomerDocumentId = documentId,
                    CustomerDocumentFileType = CustomerDocumentFileType.Identity,
                    SourceFileName = Path.GetFileName(identityFile),
                    SecureContent = new Aruba.SecureBinary(File.ReadAllBytes(identityFile))
                };

                deliveryModelInterface.UploadCustomerDocument(documentPath, documentFile, DateTime.UtcNow);

                // Confirm
                var parameter2 = new ConfirmCustomerDocumentChangesRequest
                {
                    CustomerDocumentId = documentId
                };
                var messageBrokerRequest2 = GetMessageBrokerRequest(parameter2, DefaultCompanyCode, DefaultLogin);
                var workflow2 = new WFCreateCustomerDocument(messageBrokerRequest2);
                workflow2.Run();

                fiberService.ServiceCustomerDocumentId = documentId;

                deliveryModelInterface.SetFiberServiceCustomerDocumentId(serviceId, documentId);
            }

            // Create PortabilityDocument (with a file) if not exists (and necessary)
            if (!fiberServiceVoice.ServiceCustomerDocumentId.HasValue && fiberServiceVoice.VoiceServiceActivationType == Aruba.Business.ReadModel.Enums.FiberServiceVoiceActivationType.Migration)
            {
                // Create document
                var parameter = new CreateCustomerDocumentRequestInternal
                {
                    DocumentType = CustomerDocumentType.Voice,
                    ExpiringDate = DateTime.UtcNow,
                    LoginId = fiberService.LoginID,
                    Login = fiberService.Login,
                    Name = new Aruba.SecureString("CATest_Voice"),
                    Surname = new Aruba.SecureString("CATest_Voice"),
                    Number = new Aruba.SecureString("23213/345435345"),
                    IssuingBody = new Aruba.SecureString("President"),
                    IssueDate = new Aruba.SecureString(DateTime.UtcNow.ToLongDateString()),
                    ServiceType = ServiceType.Fiber,
                    ValidationStatus = CustomerDocumentValidationStatus.Waiting,
                    UploadIPAddress = new Aruba.SecureString("127.0.0.1"),
                    //CreateDateTimeOnUtc = DateTime.UtcNow
                };

                var messageBrokerRequest = GetMessageBrokerRequest(parameter, DefaultCompanyCode, DefaultLogin);
                var workflow = new WFCreateCustomerDocument(messageBrokerRequest);
                workflow.Run();

                var documentId = workflow.GetResult();

                deliveryModelInterface.SetFiberServiceVoiceCustomerDocumentId(fiberService.ServiceID, documentId);
                fiberServiceVoice.ServiceCustomerDocumentId = documentId;

                // Upload files
                foreach (var eligibleFile in eligibleFiles)
                {
                    var documentFile = new CreateCustomerDocumentFileRequest
                    {
                        Login = fiberService.Login,
                        LoginId = fiberService.LoginID,
                        CustomerDocumentId = fiberServiceVoice.ServiceCustomerDocumentId.Value,
                        CustomerDocumentFileType = CustomerDocumentFileType.Voice,
                        SourceFileName = Path.GetFileName(eligibleFile),
                        SecureContent = new Aruba.SecureBinary(File.ReadAllBytes(eligibleFile))
                    };

                    deliveryModelInterface.UploadCustomerDocument(documentPath, documentFile, DateTime.UtcNow);
                }

                // Add Modules
                var parameter3 = new FiberServiceVoiceAddModulesRequest
                {
                    ServiceId = fiberService.ServiceID,
                    DocumentId = fiberServiceVoice.ServiceCustomerDocumentId,
                    OperatorName = "unittest"
                };
                var messageBrokerRequest3 = GetMessageBrokerRequest(parameter3, DefaultCompanyCode, DefaultLogin);
                var workflow3 = new WFFiberServiceVoiceAddModules(messageBrokerRequest3);
                workflow3.Run();
            }
        }

        [TestMethod]
        public void WFFiberServiceVoiceCancelActivation_OK()
        {
            // Instantiate workflow
            var request = new FiberServiceVoiceCancelActivationRequest
            {
                ServiceId = 2217000,
                OperatorName = "pippo"
            };

            var messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFFiberServiceVoiceCancelActivation(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFFiberServiceVoiceForceActivation_OK()
        {
            // Instantiate workflow
            var request = new FiberServiceVoiceForceActivationRequest
            {
                ServiceId = 2217000,
                OperatorName = "pippo"
            };

            var messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFFiberServiceVoiceForceActivation(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}
