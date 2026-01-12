using Aruba.Business.DTO;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_Connectivity_OFProvisioning_OutgoingMigrationNotice_Workflow : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void WFProcessOFOutgoingMigrationCheckSessionNotice_OK()
        {
            // Instantiate workflow
            var completionOrderNotice = new OFOutgoingMigrationCheckSessionNotice()
            {
                OperatorCodeRecipient = "REC",
                OperatorCodeWholesale = "WHS",
                OrderCodeWholesale = "CODICE_ORDINE_WHS",
                NotificationId = "ID_NOTIFICA",
                NotificationDate = DateTime.Now,
                SessionCode = "CODICE_SESSIONE",
                CorCode = "COR",
                Note = "NOTE",
                DirectoryNumbers = new List<string> { "000000000", "000000000", "000000000", "000000000", "000000000", "000000000", "000000000", "000000000", "000000000", "000000000" }
            };

            MessageBrokerRequest messageBrokerRequest = GetMessageBrokerRequest(completionOrderNotice, "Aruba", "proxyapi-openfiber@aruba.it");
            var workflow = new WFProcessOFOutgoingMigrationCheckSessionNotice(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFProcessOFOutgoingMigrationWhsEventNotice_OK()
        {
            // Instantiate workflow
            var whsEventNotice = new OFOutgoingMigrationWhsEventNotice()
            {
                OperatorCodeRecipient = "REC",
                OperatorCodeWholesale = "WHS",
                OrderCodeWholesale = "CODICE_ORDINE_WHS",
                NotificationId = "ID_NOTIFICA",
                NotificationDate = DateTime.Now,
                CorCode = "COR",
                EventType = "0",
                EventDay = DateTime.Now,
                EventTime = DateTime.Now,
                Note = "NOTE"
            };

            MessageBrokerRequest messageBrokerRequest = GetMessageBrokerRequest(whsEventNotice, "Aruba", "proxyapi-openfiber@aruba.it");
            var workflow = new WFProcessOFOutgoingMigrationWhsEventNotice(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFProcessOFOutgoingMigrationOlo2oloEventNotice_OK()
        {
            // Instantiate workflow
            var olo2oloEventNotice = new OFOutgoingMigrationOlo2oloEventNotice()
            {
                EventType = "1",
                Olo2oloOrderCode = "order_code",
                RecipientOperatorCode = "rec",
                RecipientName = "denominazione_recipient",
                RequestDate = DateTime.Now,
                CorCode = "cos",
                CosCode = "cor",
                DirectoryNumbers = new List<string> { "000000000", "000000000", "000000000", "000000000", "000000000", "000000000", "000000000", "000000000", "000000000", "000000000" },
                SessionCode = "codice_sessione",
                FormalErrorStatus = "Y",
                FormalErrorCode = "code",
                FormalErrorMessage = "descr_errore_formale",
                ManagementErrorStatus = "Y",
                ManagementErrorCode = "code",
                ManagementErrorMessage = "desc_errore_gestionale",
                AdditionalErrors = "additional_error_details",
                WaitingStartDate = DateTime.Now,
                DaysToSessionCodeValidity = 1,
                WaitingEndDate = DateTime.Now
            };

            MessageBrokerRequest messageBrokerRequest = GetMessageBrokerRequest(olo2oloEventNotice, "Aruba", "proxyapi-openfiber@aruba.it");
            var workflow = new WFProcessOFOutgoingMigrationOlo2oloEventNotice(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}