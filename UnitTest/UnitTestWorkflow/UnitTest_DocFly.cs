using System;
using System.Net;
using Aruba;
using Aruba.Business.DTO;
using Aruba.Interfaces.Helpers;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ArubaWF.WFCustomer;
using Aruba.Workflow.Operator;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_DocFly : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Test_Download_OK()
        {
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;

            var apiUrl = "https://demo.docfly.it/docflyfe";
            var username = "cambiodati_aru_dev";
            var password = "SviluppoSpa2021?SicuroComunicaz";
            var owner = "CAMBIODATI_NA";
            var prod = "arubaspa";            
            var pdaName = "PDA_19_08_2021_18727373-0350-440a-91a7-07b17c351d1d";

            var helper = new DocFlyGenericProcessingHelper(apiUrl, 1000, username, password, owner, prod);

            var documents = helper.GetDocumentsByPda(pdaName);

            foreach (var document in documents.listConservationDocumentInfo)
            {
                var file = helper.DownloadDocument(document.DocNodeRef);
            }
        }

        [TestMethod]
        public void WFProcessDocFlyRequestAttachmentsChangeDataNoAuth_OK()
        {
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
            // Instantiate workflow
            var par = new ProcessDocFlyRequestAttachmentsChangeDataNoAuthParameter
            {
                
            };

            MessageBrokerRequest messageBrokerRequest = GetMessageBrokerRequest(par, "Aruba", "admin-infrastructure@aruba.it");
            var workflow = new WFProcessDocFlyRequestAttachmentsChangeDataNoAuth(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
        

        [TestMethod]
        public void WFDeleteRequestChangeDataNoAuthAttachment_OK()
        {
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
            // Instantiate workflow
            var par = new RequestChangeDataNoAuthAttachmentDeleteRequest
            {
                RequestId =Guid.Parse("409AF151-7666-4D88-BFAE-D112D81DADB4"),
                Name = "9511054.png",
                TenantName = "change-contact",
                BaseUrlApi = "https://storage.devops.aruba.it/api/v1/storage/objects",
                Token = "eyJhbGciOiJSUzI1NiIsInR5cCIgOiAiSldUIiwia2lkIiA6ICJYVENTOGZIaHFua2JWeWhZTkJmRG5jSzVRenhqMUZ4d2VsWHVhSGRBaDhvIn0.eyJleHAiOjE3NTgxMjU1MDQsImlhdCI6MTc1ODExODMwNCwianRpIjoidHJydGNjOmE1OGQ0MGEyLTVkMmItNTM5Zi05MTJkLTIwZTI5NjNlMGU5YyIsImlzcyI6Imh0dHBzOi8vbXlsb2dpbi5kZXZvcHMuYXJ1YmEuaXQvYXV0aC9yZWFsbXMvYXJ1YmEtaW50Iiwic3ViIjoiZWEzMTI3N2EtMmU3Ni00MTk1LWFjOTEtZDA1ZjNjNDQ2M2IxIiwidHlwIjoiQmVhcmVyIiwiYXpwIjoiY2hhbmdlLWNvbnRhY3QtY2xpZW50IiwiYWNyIjoiMSIsImFsbG93ZWQtb3JpZ2lucyI6WyIvKiJdLCJzY29wZSI6InByb2ZpbGUgZW1haWwiLCJhY2NvdW50SUQiOiJlYTMxMjc3YS0yZTc2LTQxOTUtYWM5MS1kMDVmM2M0NDYzYjEiLCJlbWFpbF92ZXJpZmllZCI6ZmFsc2UsImNsaWVudEhvc3QiOiIxMjcuMC4wLjYiLCJyZWFsbSI6ImFydWJhLWludCIsInByZWZlcnJlZF91c2VybmFtZSI6InNlcnZpY2UtYWNjb3VudC1jaGFuZ2UtY29udGFjdC1jbGllbnQiLCJyZXNvdXJjZURlZmluaXRpb25Db2RlIjoiKiIsImNsaWVudEFkZHJlc3MiOiIxMjcuMC4wLjYiLCJjbGllbnRfaWQiOiJjaGFuZ2UtY29udGFjdC1jbGllbnQifQ.XxpRYA2XvTRr5-7piaVxjnHKl_hmNnd7aHpafhLl7g2OdSsEQAPhKSEgslpgsrH1qvNh5MssUw8A95QIO3cKIG67TyJpMU8U6_aPtt1IJEScLRE_1m_QeUbPgSMpgg7zpjdLnipRq3XegfcGNBdWAjXlo14dqjV-ZrmZXgwLjtdvDbZrBCGP7hps7lQXHlQ7uJjgpXSbTkQBam93WqC0Fnqfmp8tCaL9eOhpcEfpVvclicSS_8G66JYTJl5DfC_Sqs69O_wqV_155k6esMMBs2mAIkG7ZQlBMsYe4DFiGT0ZxRFDmBn6KQvDph0r87h6yv9WoGOKLrKC8OePC68FXw"

            };

            MessageBrokerRequest messageBrokerRequest = GetMessageBrokerRequest(par, "Aruba", "admin-infrastructure@aruba.it");
            var workflow = new WFDeleteRequestChangeDataNoAuthAttachment(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFDeleteExpiredRequestChangeDataNoAuth_OK()
        {
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
            // Instantiate workflow
            var par = new DeleteExpiredRequestChangeDataNoAuthParameter
            {

            };

            MessageBrokerRequest messageBrokerRequest = GetMessageBrokerRequest(par, "Aruba", "admin-infrastructure@aruba.it");
            var workflow = new WFDeleteExpiredRequestChangeDataNoAuth(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
        [TestMethod]
        public void WFConservationRemediationRequestChangeDataNoAuth_OK()
        {
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
            // Instantiate workflow
            int par = 0;

            MessageBrokerRequest messageBrokerRequest = GetMessageBrokerRequest(par, "Aruba", "admin-infrastructure@aruba.it");
            var workflow = new WFConservationRemediationRequestChangeDataNoAuth(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}
