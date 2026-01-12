using Aruba.Business.DTO;
using Aruba.WebApi.Connectivity.Controllers.OpenFiber;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Net.Http;

namespace UnitTestWebApi
{
    [TestClass]
    public class UnitTest_WebApi_OpenFiberDeliveryNotice : UnitTest_WebApi_Base<OpenFiberDeliveryNoticeController>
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

            var completionOrderNotice = new OFDeliveryCompletionOrderNotice
            {
                ActivationLineAddressNumberSecondary = "SCALA_PALAZZINA",
                AdditionalServiceDeliveries = new List<OFDeliveryCompletionOrderNoticeAdditionalServiceDelivery>
            {
                new OFDeliveryCompletionOrderNoticeAdditionalServiceDelivery
                {
                    SocketDistanceSlot = "ESTENSIONE_IMP",
                    SocketDistanceMeters = "METRI",
                    ServiceName = "NOME_SERVIZIO",
                    ResultReasonMessage = "MOTIVAZIONE_SERVIZIO",
                    ResultReasonCode = "COD",
                    DeliveryResult = "1"
                }
            },
                CompletionDate = DateTime.Now,
                ResultReasonMessage = "MOTIVAZIONE",
                ResultReasonCode = "COD",
                DeviceDeliveries = new List<OFDeliveryCompletionOrderNoticeDeviceDelivery>
            {
                new OFDeliveryCompletionOrderNoticeDeviceDelivery
                {
                    DeviceId = "ID_APPARATO_CONSEGNATO",
                    DeviceType = "TIPOLOGIA_APPARATO",
                    ResultReasonMessage = "MOTIVAZIONE_CONSEGNA",
                    ResultReasonCode = "COD",
                    DeliveryResult = "5"
                }
            },
                Note = "NOTE",
                NotificationDate = DateTime.Now,
                NotificationId = "ID_NOTIFICA",
                OperatorCode = "ARU",
                OrderCodeOF = "ARU_123123",
                OrderCodeOLO = "ARU_123123",
                CompletionResult = "1",
                ResourceId = "ID_RISORSA",
                TransportDocument = "DDT",
                ConnectionFo = "COLLEGAMENTO_FO",
                ExtraCost = "COSTO_EXTRA",
                BuildingId = "ID_BUILDING",
                CosCode = "COS"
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

            var rescheduleNotice = new OFDeliveryRescheduleNotice
            {
                CustomerName = "Matt",
                CustomerPhoneNumber = "39123456789",
                CustomerSecondaryPhoneNumber = "39987654321",
                CustomerSurname = "Hummels",
                RescheduleReasonMessage = "MOTIVAZIONE",
                RescheduleReasonCode = "COD",
                NewActivationAppointmentDay = DateTime.Now,
                NewActivationAppointmentTime = DateTime.Now,
                Note = "NOTE",
                NotificationDate = DateTime.Now,
                NotificationId = "ID_NOTIFICA",
                OperatorCode = "ARU",
                OrderCodeOF = "ARU_123456",
                OrderCodeOLO = "ARU_123456"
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

            var statusUpdateNotice = new OFDeliveryStatusUpdateNotice()
            {
                StatusReasonMessage = "MOTIVAZIONE",
                StatusReasonCode = "COD",
                CustomerName = "",
                CustomerPhoneNumber = "39123456789",
                CustomerSurname = "",
                DeviceReturns = new List<OFDeliveryStatusUpdateNoticeDeviceReturn>
                {
                    new OFDeliveryStatusUpdateNoticeDeviceReturn
                    {
                        DeviceId = "ID_APPARATO",
                        DeviceType = "TIPOLOGIA_APPARATO",
                        ResultReasonMessage = "MOTIVAZIONE_RITIRO",
                        ResultReasonCode = "COD",
                        ReturnResult = "1"
                    }
                },
                GponAttestation = "GPON_DI_ATTESTAZIONE",
                NewActivationAppointmentDay = DateTime.Now,
                NewActivationAppointmentTime = DateTime.Now,
                Note = "NOTE",
                NotificationDate = DateTime.Now,
                NotificationId = "ID_NOTIFICA",
                OperatorCode = "ARU",
                OrderCodeOF = "ARU_123123",
                OrderCodeOLO = "ARU_123123",
                NewStatus = "1",
                PinCode = "12345678",
                ServiceId = "ID_SERVIZIO",
                UnsuspensionFlag = "FLAG_DESOSP",
                ConnectionFo = "COLLEGAMENTO_FO",
                ExtraCost = "COSTO_EXTRA",
                Vlans = new List<OFDeliveryStatusUpdateNoticeVlanInfo>
                {
                    new OFDeliveryStatusUpdateNoticeVlanInfo
                    {
                        CustomerVlanId = "CUST",
                        ServiceVlanId = "SERV",
                        UserVlanId = "USER"
                    }
                }
            };

            // Call WebAPi
            var apiResponse = Controller.PostStatusUpdate(statusUpdateNotice);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_HealthCheck_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "HealthCheck");

            // Authenticate login & get token
            var respAuth = Authenticate(OFGatewayDeliveryAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var apiResponse = Controller.HealthCheck();

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }
    }
}