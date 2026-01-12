using Aruba.Business.DTO;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_Connectivity_OFProvisioning_IncomingMigrationNotice_Workflow : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void WFProcessOFIncomingMigrationCompletionOrderNotice_OK()
        {
            // Instantiate workflow
            var completionOrderNotice = new OFIncomingMigrationCompletionOrderNotice
            {
                OperatorCodeRecipient = "REC",
                OrderCodeRecipient = "CODICE_ORDINE_REC",
                OperatorCodeWholesale = "WHS",
                OrderCodeWholesale = "CODICE_ORDINE_WHS",
                NotificationId = "ID_NOTIFICA",
                NotificationDate = DateTime.Now,
                CompletionResult = "0",
                ResultReasonCode = "COD",
                ResultReasonMessage = "MOTIVAZIONE",
                CorCode = "COR",
                CosCode = "COS",
                CompletionDay = DateTime.Now,
                CompletionTime = DateTime.Now,
                Note = "NOTE",
                FtthService = new OFIncomingMigrationCompletionOrderNoticeFtthService
                {
                    TransportDocument = "DDT",
                    OpticalParameters = "PARAMETRI_TRASMISSIVI_OTTICI",
                    SecondarySplitterId = "ID_SPLITTER_SECONDARIO",
                    SecondarySplitterPosition = "POSIZIONE_SPLITTER_SECONDARIO"
                },
                OptionalServices = new OFIncomingMigrationCompletionOrderNoticeOptionalServices
                {
                    AdditionalServiceDeliveries = new List<OFIncomingMigrationCompletionOrderNoticeAdditionalServiceDelivery>
                    {
                        new OFIncomingMigrationCompletionOrderNoticeAdditionalServiceDelivery
                        {
                            ServiceName = "0",
                            DeliveryResult = "0",
                            ResultReasonCode = "COD",
                            ResultReasonMessage = "MOTIVAZIONE_SERVIZIO",
                            SocketDistanceSlot = "ESTENSIONE IMP",
                            SocketDistanceMeters = "M_TOT"
                        }
                    },
                    DeviceDeliveries = new List<OFIncomingMigrationCompletionOrderNoticeDeviceDelivery>
                    {
                        new OFIncomingMigrationCompletionOrderNoticeDeviceDelivery
                        {
                            DeviceType = "TIPOLOGIA_APPARATO",
                            DeliveryResult = "0",
                            DeviceId = "ID_APPARATO_CONSEGNATO",
                            ResultReasonCode = "COD",
                            ResultReasonMessage = "MOTIVAZIONE_CONSEGNA"
                        }
                    }
                }
            };

            MessageBrokerRequest messageBrokerRequest = GetMessageBrokerRequest(completionOrderNotice, "Aruba", "proxyapi-openfiber@aruba.it");
            var workflow = new WFProcessOFIncomingMigrationCompletionOrderNotice(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFProcessOFIncomingMigrationRescheduleNotice_OK()
        {
            // Instantiate workflow
            var rescheduleNotice = new OFIncomingMigrationRescheduleNotice
            {
                OperatorCodeRecipient = "REC",
                OrderCodeRecipient = "CODICE_ORDINE_REC",
                OperatorCodeWholesale = "WHS",
                OrderCodeWholesale = "CODICE_ORDINE_WHS",
                NotificationId = "ID_NOTIFICA",
                NotificationDate = DateTime.Now,
                NewActivationAppointmentDay = DateTime.Now,
                NewActivationAppointmentTime = DateTime.Now,
                RescheduleReasonCode = "COD",
                RescheduleReasonMessage = "MOTIVAZIONE",
                Note = "NOTE",
                FtthService = new OFIncomingMigrationRescheduleNoticeFtthService(),
                OptionalServices = new OFIncomingMigrationRescheduleNoticeOptionalServices()
            };

            MessageBrokerRequest messageBrokerRequest = GetMessageBrokerRequest(rescheduleNotice, "Aruba", "proxyapi-openfiber@aruba.it");
            var workflow = new WFProcessOFIncomingMigrationRescheduleNotice(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFProcessOFIncomingMigrationStatusUpdateNotice_OK()
        {
            // Instantiate workflow
            var statusUpdateNotice = new OFIncomingMigrationStatusUpdateNotice
            {
                OperatorCodeRecipient = "REC",
                OrderCodeRecipient = "CODICE_ORDINE_REC",
                OperatorCodeWholesale = "WHS",
                OrderCodeWholesale = "CODICE_ORDINE_WHS",
                NotificationId = "ID_NOTIFICA",
                NotificationDate = DateTime.Now,
                NewStatus = "0",
                StatusReasonCode = "COD",
                StatusReasonMessage = "MOTIVAZIONE",
                NewActivationAppointmentDay = DateTime.Now,
                NewActivationAppointmentTime = DateTime.Now,
                BuildingId = "ID_BUILDING",
                UnsuspensionFlag = "SI",
                Note = "NOTE",
                FtthService = new OFIncomingMigrationStatusUpdateNoticeFtthService
                {
                    GponAttestation = "GPON_DI_ATTESTAZIONE",
                    ServiceId = "ID_SERVIZIO",
                    PinCode = "123456",
                    Vlans = new List<OFIncomingMigrationStatusUpdateNoticeVlanInfo>
                    {
                        new OFIncomingMigrationStatusUpdateNoticeVlanInfo
                        {
                            CustomerVlanId = "CUST",
                            ServiceVlanId = "SERV",
                            UserVlanId = "USER"
                        }
                    }
                },
                OptionalServices = new OFIncomingMigrationStatusUpdateNoticeOptionalServices()
            };

            MessageBrokerRequest messageBrokerRequest = GetMessageBrokerRequest(statusUpdateNotice, "Aruba", "proxyapi-openfiber@aruba.it");
            var workflow = new WFProcessOFIncomingMigrationStatusUpdateNotice(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFProcessOFIncomingMigrationWhsEventNotice_OK()
        {
            // Instantiate workflow
            var whsEventNotice = new OFIncomingMigrationWhsEventNotice
            {
                OperatorCodeRecipient = "REC",
                OrderCodeRecipient = "CODICE_ORDINE_REC",
                OperatorCodeWholesale = "WHS",
                OrderCodeWholesale = "CODICE_ORDINE_WHS",
                NotificationId = "ID_NOTIFICA",
                NotificationDate = DateTime.Now,
                FirstContactDate = DateTime.Now,
                EventType = "0",
                Note = "NOTE"
            };

            MessageBrokerRequest messageBrokerRequest = GetMessageBrokerRequest(whsEventNotice, "Aruba", "proxyapi-openfiber@aruba.it");
            var workflow = new WFProcessOFIncomingMigrationWhsEventNotice(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFProcessOFIncomingMigrationOlo2oloEventNotice_OK()
        {
            // Instantiate workflow
            var olo2oloEventNotice = new OFIncomingMigrationOlo2oloEventNotice()
            {
                Olo2oloOrderCode = "order_code",
                EventType = "2",
                RecipientOperatorCode = "rec",
                RecipientOrderCode = "codice_ordine_rec",
                DonatorOloCode = "don",
                DonatorName = "denominazione_donating",
                RecipientOloCode = "rec",
                RecipientName = "denominazione_recipient",
                CorCode = "cos",
                CosCode = "cor",
                RequestStatus = "0",
                StatusReasonCode = "co",
                StatusReasonMessage = "motivo_rifiuto",
                DaysToSessionCodeValidity = 1,
                SessionCode = "codice_sessione",
                RequestDate = DateTime.Now,
                DirectoryNumbers = new List<string> { "000000000", "000000000", "000000000", "000000000", "000000000", "000000000", "000000000", "000000000", "000000000", "000000000" },
                ProcessingDate = DateTime.Now,
                WaitingStartDate = DateTime.Now,
                WaitingEndDate = DateTime.Now
            };

            MessageBrokerRequest messageBrokerRequest = GetMessageBrokerRequest(olo2oloEventNotice, "Aruba", "proxyapi-openfiber@aruba.it");
            var workflow = new WFProcessOFIncomingMigrationOlo2oloEventNotice(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}