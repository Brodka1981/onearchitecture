using DTO= Aruba.Business.DTO;
using Aruba.WebApi.DcService.Controllers.LicensePlesk;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Net.Http;

namespace UnitTestWebApi
{
    [TestClass]
    public class UnitTest_WebApi_LicensePlesk: UnitTest_WebApi_Base<LicensePleskController>
    {
        [TestMethod]
        public void Test_GetKeyPleskProcess_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetKeyPleskProcess");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

           int  IdCreatePleskLicense = 20;
            
            // Call WebAPI
            var apiResponse = Controller.GetKeyPleskProcess(IdCreatePleskLicense);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }
        [TestMethod]
        public void Test_CreatePleskProcess()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "PostCreateLicensePlesk");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            List<int> addon = new List<int>();

            addon.Add(880);
            addon.Add(875);
            addon.Add(871);

            DTO.RequestCreateKey requestCreateKey = new DTO.RequestCreateKey()
            {
                IdTypeLicense = 870,
                IdTypeLicenseAddon = addon,
                NameTabService = "SD",
                OperatorAssignment = "mauro.arduini",
                AssignedTo = "Aruba"
            };

            // Call WebAPI
            var apiResponse = Controller.PostCreateLicensePlesk(requestCreateKey);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_TerminatePleskProcess()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "PostTerminateLicensePlesk");

            // Authenticate login & get token
            DefaultUserAuthData.Login = "10768108@aruba.it";
            DefaultUserAuthData.Password = "123456Aruba!";
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);



            DTO.RequestTerminateKey requestCreateKey = new DTO.RequestTerminateKey()
            {
                IsCustomerRequest = true,
                LicenseCode = "PLSK.11167352.0000",
                ServiceID= 49945

            };

            // Call WebAPI
            var apiResponse = Controller.PostTerminateLicensePlesk(requestCreateKey);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetCodAndDescrByIDServer_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetCodAndDescrByIDServer");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            int idServer = 49927;

            // Call WebAPI
            var apiResponse = Controller.GetCodAndDescrByIDServer(idServer);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetPleskLicenseInfoWithAddsOn_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetPleskLicenseInfoWithAddsOn");
            DefaultUserAuthData.Login = "10768042@aruba.it";
            DefaultUserAuthData.Password = "Test12345!";
            // Authenticate login & get token
           var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            string licenseCode = "PLSK.11152277.0000";

            // Call WebAPI
            var apiResponse = Controller.GetPleskLicenseInfoWithAddsOn(licenseCode);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }
    }
}
