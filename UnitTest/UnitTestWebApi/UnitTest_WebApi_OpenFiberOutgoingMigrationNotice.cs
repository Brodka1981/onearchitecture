using Aruba.Business.DTO;
using Aruba.WebApi.Connectivity.Controllers.OpenFiber;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Net.Http;

namespace UnitTestWebApi
{
    [TestClass]
    public class UnitTest_WebApi_OpenFiberOutgoingMigrationNotice : UnitTest_WebApi_Base<OpenFiberOutgoingMigrationNoticeController>
    {
        UserAuthData OFGatewayDeliveryAuthData = new UserAuthData()
        {
            Login = "proxyapi-openfiber@aruba.it",
            Password = "123aruba",
            CompanyCode = DefaultCompanyCode
        };

        [TestMethod]
        public void Test_PostCheckSession_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "PostCheckSession");

            // Authenticate login & get token
            var respAuth = Authenticate(OFGatewayDeliveryAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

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

            // Call WebAPi
            var apiResponse = Controller.PostCheckSession(completionOrderNotice);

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

            // Call WebAPi
            var apiResponse = Controller.PostOlo2oloEvent(olo2oloEventNotice);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }
    }
}