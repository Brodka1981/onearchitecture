using Aruba.Business.DTO;
using Aruba.Business.ReadModel.Enums;
using Aruba.Workflow.Operator.WFChangeDataNoAuthOnline;
using Aruba.Workflow.Operator.WFChangeDataNoAuthOnline.Jobs.CambioDatiPEC;
using Aruba.Workflow.Operator.WFChangeDataNoAuthOnline.Jobs.Communications;
using Aruba.Workflow.Operator.WFChangeDataNoAuthOnline.Jobs.EliminateDossierDraft;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Net.Http;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFChangeDataNoAuthOnliner : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void WFCreateDossier_OK()
        {
            var request = new RequestChangeDataNoAuthOnline
            {
                DossierType = "REM",
                Email = "OldMail_new_CreatedDossier@example.com",
                MobilePhone = "1234567890",
                NewEmail = "dossier@example.com",
                NewEmailValidationUtcDate = DateTime.UtcNow.AddDays(1),
                NewMobilePhone = "0987654321",
                NewMobilePhoneValidationUtcDate = DateTime.UtcNow.AddDays(2),
                Pec = "dossier@pecmail.com",
                PecHolderIdentified = true,
                SalesChannel = "Pannello Partner",
                Subject = new RequestChangeDataNoAuthOnlineSubject
                {
                    BusinessName = "new dossier business name",
                    FirstName = "Rashid",
                    FiscalCode = "WLTWHT34D87A851K",
                    LastName = "Khan",
                    SubjectType = "DI",
                    VatCode = "02154522352"
                },
            };
            var messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFCreateDossier(messageBrokerRequest);



            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFCreateDossier_Mandatory_OK()
        {
            var request = new RequestChangeDataNoAuthOnline
            {
                DossierType = "REM",
                SalesChannel = "Pannello Partner",
                Subject = new RequestChangeDataNoAuthOnlineSubject
                {
                    FirstName = "MRC",
                    LastName = "GLL",
                    SubjectType = "PF",
                    FiscalCode = "GLLMRC80A01A944C"
                },
                Pec = "testotp@arubapec.it",
                PecHolderIdentified = false,
                Email= "m.xheladini@fastcode.it",
                MobilePhone= "+393282597487",
                NewEmail= null,
                NewEmailValidationUtcDate= null,
                NewMobilePhone= null,
                NewMobilePhoneValidationUtcDate= null,
                NewOtpSerialNumber= null,
                NewOtpValidationUtcDate= null,
            };
            var messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFCreateDossier(messageBrokerRequest);



            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }


        [TestMethod]
        public void WFUpdateDossier_OK()
        {
            var request = new RequestChangeDataNoAuthOnlineUpdate
            {
                DossierGuid = "c72d3d22-6050-4c76-a88e-455f00f57101",
                //DossierGuid = "4C0AAD90-9D95-4969-BB4F-6C92EA0FF36C",
                
                SubmitDossier = true,
                NewEmail = "star@newemail.com",
                NewEmailValidationUtcDate = DateTime.Now,
                NewMobilePhone="123456789",
                NewMobilePhoneValidationUtcDate=DateTime.Now,
               NewOtpSerialNumber = "1234",
               NewOtpValidationUtcDate = DateTime.Now,
                };
            var messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFUpdateDossier(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void TEST_SetIdsTransactionStatus()
        {
            var request = new RequestIdsTransactionStatus
            {
                TransactionId = 2713583,
                 TransactionStatus = "LegalPersonCheckKO"
            };

            var request2 = new RequestIdsTransactionStatus
            {
                TransactionId = 123774,
                TransactionStatus = "status is going to be changed soon",
                TransactionType = "Type is going to be decided when necessary, in case its not decided , then the relevant person is oging to be notified soon"
            };
            var messBrokerReq2 = GetMessageBrokerRequest(request2);
            var messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFSetIdsTransactionStatus(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFDeleteDossier_OK()
        {
            var request = new RequestChangeDataNoAuthOnlineDelete
            {
                DossierGuid = "21714C55-73E4-4F41-B015-69D077F6D414"
            };
            var messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFDeleteDossier(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFOPChangeDataPEC_OK()
        {
            var messageBrokerRequest = GetMessageBrokerRequest(true);
            var workflow = new WFChangeDataPEC(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFDossierCommunications_OK()
        {
            var messageBrokerRequest = GetMessageBrokerRequest(true);
            var workflow = new WFDossierCommunications(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFEliminateDossierDrafts_OK()
        {
            var messageBrokerRequest = GetMessageBrokerRequest(true);
            var workflow = new WFEliminateDossierDraft(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}