using Microsoft.VisualStudio.TestTools.UnitTesting;
using Aruba.WebApi.Operator.Controllers;
using System.Collections.Generic;
using Aruba.Business.DTO;
using System.Net.Http;
using System;

namespace UnitTestWebApi
{
    [TestClass]
    public class UnitTest_WebApi_ChangeDataNoAuthOnline : UnitTest_WebApi_Base<ChangeDataNoAuthOnlineController>
    {
        private static readonly List<ResponseChangeDataNoAuthOnline> DossierList = new List<ResponseChangeDataNoAuthOnline>();

        [TestMethod]
        public void TEST_GetDossier_ByDossierID_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetDossier");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);
            // Call WebAPi
            string DossierGuid = "4C0AAD90-9D95-4969-BB4F-6C92EA0FF36C";
            var apiResponse = Controller.GetDossier(DossierGuid);
            Assert.IsTrue(apiResponse.Success);
            Assert.IsTrue(apiResponse.Body.Dossiers.Count > 0);
        }

        [TestMethod]
        public void TEST_GetDossier_ByPEC_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetDossier");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);
            // Call WebAPi
            //string DossierGuid = "FBAC0393-D406-46A8-BC24-A88445B4BB40";
            var apiResponse = Controller.GetDossier(Pec: "dossier@pecmail.com");
            Assert.IsTrue(apiResponse.Success);
            Assert.IsTrue(apiResponse.Body.Dossiers.Count > 0);
        }

        [TestMethod]
        public void TEST_GetDossier_NotFound()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetDossier");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);
            // Call WebAPi
            string DossierGuid = "5da79a38-ad92-4361-a13d-50b19074992a";
            var apiResponse = Controller.GetDossier(DossierGuid);
            Assert.IsTrue(apiResponse.Success);
            Assert.IsTrue(apiResponse.ResultCode == "404");
        }
       [TestMethod]
        public void TEST_CreateDossier_GiaPresenteUnaPratica_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "CreateDossier");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);
            var newDossier = new RequestChangeDataNoAuthOnline
            {
                DossierType = "REM",
                Email = "13May_BEmail@example.com",
                MobilePhone = "1234567890",
                NewEmail = "dossierw@example.com",
                NewEmailValidationUtcDate = DateTime.UtcNow.AddDays(1),
                NewMobilePhone = "0987654321",
                NewMobilePhoneValidationUtcDate = DateTime.UtcNow.AddDays(2),
                Pec = "dossier@pecmail.com",
                PecHolderIdentified = true,
                SalesChannel = "Pannello Partner",
                Subject = new RequestChangeDataNoAuthOnlineSubject
                {
                    BusinessName = "new dossier business name",
                    FirstName = "Paolo",
                    FiscalCode = "WLTWHT34D87A851K",
                    LastName = "Borelli",
                    SubjectType = "DI",
                    VatCode = "VAT789"
                },
            };            
            var apiResponse = Controller.CreateDossier(newDossier);
            Microsoft.VisualStudio.TestTools.UnitTesting.Assert.IsTrue(apiResponse.ResultCode.Trim().Equals("400"));
        }

        [TestMethod]
        public void TEST_UpdateDossier_NotFound_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "UpdateDossier");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);
            var DossierGuid = Guid.Parse("3f7d7655-1840-4e66-aef9-d5d27d14d9c0");
            // Call WebAPi
            var apiResponse = Controller.UpdateDossier(new RequestChangeDataNoAuthOnlineUpdate { DossierGuid = DossierGuid.ToString(), SubmitDossier = true, NewOtpSerialNumber = "1234", NewOtpValidationUtcDate = DateTime.UtcNow });
            Assert.IsTrue(apiResponse.Success);
            Assert.IsTrue(apiResponse.ResultCode == "404");
        }

        [TestMethod]
        public void TEST_UpdateDossier_SubmitDossier_False_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "UpdateDossier");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);
            var DossierGuid = Guid.Parse("21714C55-73E4-4F41-B015-69D077F6D414");
            // Call WebAPi
            var apiResponse = Controller.UpdateDossier(new RequestChangeDataNoAuthOnlineUpdate { DossierGuid = DossierGuid.ToString(), SubmitDossier = false });
            Assert.IsTrue(apiResponse.Success);
            Assert.IsTrue(apiResponse.ResultCode == "404");
        }

        [TestMethod]
        public void TEST_UpdateDossier_GiaPresenteUnaPratica_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "UpdateDossier");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);
            var DossierGuid = Guid.Parse("66598C68-4FDD-4151-82DC-76006AC4DCB5");
            // Call WebAPi
            var apiResponse = Controller.UpdateDossier(new RequestChangeDataNoAuthOnlineUpdate { DossierGuid = DossierGuid.ToString(), SubmitDossier = true });
            Assert.IsTrue(apiResponse.Success == false);
            Assert.IsTrue(apiResponse.ResultCode == "400");
            Assert.IsTrue(apiResponse.ResultMessage.Trim() == "già presente una pratica");
        }

        [TestMethod]
        public void TEST_UpdateDossier_NewEmail_and_NewMobilePhone_ARE_NULL_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "UpdateDossier");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);
            var DossierGuid = Guid.Parse("4C0AAD90-9D95-4969-BB4F-6C92EA0FF36C");
            // Call WebAPi
            var apiResponse = Controller.UpdateDossier(new RequestChangeDataNoAuthOnlineUpdate { DossierGuid = DossierGuid.ToString(), SubmitDossier = true,NewEmail = null,NewMobilePhone = null });
            Assert.IsTrue(apiResponse.Success == false);
            Assert.IsTrue(apiResponse.ResultCode == "400");
            Assert.IsTrue(apiResponse.ResultMessage.Trim() == "Bad Request");
        }

        [TestMethod]
        public void TEST_UpdateDossier_NewEmail_NotNull_and_NewEmailValidationUtcDate_IS_NULL_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "UpdateDossier");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);
            var DossierGuid = Guid.Parse("4C0AAD90-9D95-4969-BB4F-6C92EA0FF36C");
            // Call WebAPi
            var request = new RequestChangeDataNoAuthOnlineUpdate { DossierGuid = DossierGuid.ToString(), SubmitDossier = true, NewEmail = "newemail@test.com", NewEmailValidationUtcDate = null };
            var apiResponse = Controller.UpdateDossier(request);
            Assert.IsTrue(apiResponse.Success == false);
            Assert.IsTrue(apiResponse.ResultCode == "400");
            Assert.IsTrue(apiResponse.ResultMessage.Trim() == "Bad Request");
        }

        [TestMethod]
        public void TEST_UpdateDossier_NewMobilePhone_NotNull_and_NewMobilePhoneValidationUtcDate_IS_NULL_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "UpdateDossier");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);
            var DossierGuid = Guid.Parse("4C0AAD90-9D95-4969-BB4F-6C92EA0FF36C");
            // Call WebAPi
            var request = new RequestChangeDataNoAuthOnlineUpdate { DossierGuid = DossierGuid.ToString(), SubmitDossier = true, NewMobilePhone = "3331234567", NewMobilePhoneValidationUtcDate= null };
            var apiResponse = Controller.UpdateDossier(request);
            Assert.IsTrue(apiResponse.Success == false);
            Assert.IsTrue(apiResponse.ResultCode == "400");
            Assert.IsTrue(apiResponse.ResultMessage.Trim() == "Bad Request");
        }

        [TestMethod]
        public void TEST_SetIdsTransactionStatus()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "TEST_SetIdsTransactionStatus");
            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);
            Controller.TEST_SetIdsTransactionStatus();
            Assert.IsTrue(1 == 1);
  
        }
    }
}