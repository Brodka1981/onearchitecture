using Aruba.Business.DTO;
using Aruba.WebApi.Connectivity.Controllers.FiberYolo;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;
using System.Net.Http;

namespace UnitTestWebApi.Connectivity
{
    [TestClass]
    public class UnitTest_WebApi_FiberYolo : UnitTest_WebApi_Base<FiberYoloController>
    {
        [TestMethod]
        public void Test_GetNormalizedAddress_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetNormalizedAddress");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            string address = "via Napoli 10 Pisa";
            //string address = "via Napoli 1011 Pisa";
            //string address = "via Napoli 10/xxxxx Pisa";
            //string address = "via Napoli 10";
            //string address = "Pisa Napoli 10";
            //string address = "Pisa via Napoli 10";

            // Call WebAPi
            var apiResponse = Controller.GetNormalizedAddress(address);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetCurrentServices_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetCurrentServices");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            int fiberServiceId = 123456;

            // Call WebAPi
            var apiResponse = Controller.GetCurrentServices(fiberServiceId);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_RequestCyberSecurityActivation_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "RequestCyberSecurityActivation");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var request = new FiberYoloCyberSecurityActivationRequest
            {
                FiberServiceId = 123456,
                SerialNumber1 = "WebApi_UTSerialNumber1",
                ContractSignatures = new List<LegalContractSignature>()
            };

            // Call WebAPi
            var apiResponse = Controller.RequestCyberSecurityActivation(request);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_RequestCyberSecurityDeactivation_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "RequestCyberSecurityDeactivation");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var request = new FiberYoloCyberSecurityDeactivationRequest
            {
                FiberServiceId = 123456,
                Operator = "WebApi_UTUser"
            };

            // Call WebAPi
            var apiResponse = Controller.RequestCyberSecurityDeactivation(request);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_RequestHomeAssistanceActivation_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "RequestHomeAssistanceActivation");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var request = new FiberYoloHomeAssistanceActivationRequest
            {
                FiberServiceId = 123456,
                EgonAddressId = 380200331756419,
                ProvinceCode = "PI",
                ZipCode = "56123",
                CityName = "PISA",
                AddressName = "VIA NAPOLI",
                AddressNumber = "1",
                ContractSignatures = new List<LegalContractSignature>()
            };

            // Call WebAPi
            var apiResponse = Controller.RequestHomeAssistanceActivation(request);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_RequestHomeAssistanceDeactivation_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "RequestHomeAssistanceDeactivation");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var request = new FiberYoloHomeAssistanceDeactivationRequest
            {
                FiberServiceId = 123456,
                Operator = "WebApi_UTUser"
            };

            // Call WebAPi
            var apiResponse = Controller.RequestHomeAssistanceDeactivation(request);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }
    }
}