using Aruba.Business.DTO;
using Aruba.WebApi.Connectivity.Controllers.OpenFiber;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Net.Http;

namespace UnitTestWebApi
{
    [TestClass]
    public class UnitTest_WebApi_OpenFiberIncomingMigrationNotice : UnitTest_WebApi_Base<OpenFiberIncomingMigrationNoticeController>
    {
        UserAuthData OFGatewayDeliveryAuthData = new UserAuthData()
        {
            Login = "proxyapi-openfiber@aruba.it",
            Password = "123aruba",
            CompanyCode = DefaultCompanyCode
        };

        [TestMethod]
        public void Test_PostCompletionOrder_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "PostCompletionOrder");

            // Authenticate login & get token
            var respAuth = Authenticate(OFGatewayDeliveryAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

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

            // Call WebAPi
            var apiResponse = Controller.PostCompletionOrder(completionOrderNotice);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_PostReschedule_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "PostReschedule");

            // Authenticate login & get token
            var respAuth = Authenticate(OFGatewayDeliveryAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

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

            // Call WebAPi
            var apiResponse = Controller.PostReschedule(rescheduleNotice);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_PostStatusUpdate_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "PostStatusUpdate");

            // Authenticate login & get token
            var respAuth = Authenticate(OFGatewayDeliveryAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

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

            // Call WebAPi
            var apiResponse = Controller.PostStatusUpdate(statusUpdateNotice);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_PostWhsEvent_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "PostWhsEvent");

            // Authenticate login & get token
            var respAuth = Authenticate(OFGatewayDeliveryAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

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

            // Call WebAPi
            var apiResponse = Controller.PostWhsEvent(whsEventNotice);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_PostOlo2oloEvent_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "PostOlo2oloEvent");

            // Authenticate login & get token
            var respAuth = Authenticate(OFGatewayDeliveryAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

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

            // Call WebAPi
            var apiResponse = Controller.PostOlo2oloEvent(olo2oloEventNotice);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }
    }
}