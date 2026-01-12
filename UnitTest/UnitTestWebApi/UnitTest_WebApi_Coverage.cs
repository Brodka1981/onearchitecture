using Aruba.WebApi.Connectivity.Controllers.Coverage;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Net.Http;
using DTO = Aruba.Business.DTO;

namespace UnitTestWebApi
{
    [TestClass]
    public class UnitTest_WebApi_Coverage : UnitTest_WebApi_Base<CoverageController>
    {
        [TestMethod]
        public void Test_GetEoloAddressAvailability_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "GetEoloAddressAvailability");

            DefaultUserAuthData.Login = "admin-cart@aruba.it";
            DefaultUserAuthData.Password = "123aruba";

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var request = new DTO.ConnectivityEoloAddressAvailabilityRequest
            {
                ProvinceCode = "MS",
                ZipCode = "54035",
                CityName = "Fosdinovo",
                StreetName = "Via Isolone",
                HouseNumber = "10",
                HouseNumberExtension = "B"
            };

            // no coverage
            //var request = new DTO.ConnectivityEoloAddressAvailabilityRequest
            //{
            //    ProvinceCode = "VB",
            //    ZipCode = "28030",
            //    CityName = "Malesco",
            //    StreetName = "Via Roma",
            //    HouseNumber = "1"
            //};

            // Call WebAPi
            var apiResponse = Controller.GetEoloAddressAvailability(request);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetOpnetAddressAvailability_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "GetOpnetAddressAvailability");

            DefaultUserAuthData.Login = "admin-cart@aruba.it";
            DefaultUserAuthData.Password = "123aruba";

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var request = new DTO.ConnectivityOpnetAddressAvailabilityRequest
            {
                CityName = "Ciampino",
                StreetName = "Via Fratelli Wright",
                HouseNumber = "77",
                HouseNumberExtension = "B"
            };

            // Call WebAPi
            var apiResponse = Controller.GetOpnetAddressAvailability(request);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetOpnetAddressAvailability_KO()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "GetOpnetAddressAvailability");

            DefaultUserAuthData.Login = "admin-cart@aruba.it";
            DefaultUserAuthData.Password = "123aruba";

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var request = new DTO.ConnectivityOpnetAddressAvailabilityRequest
            {
                CityName = "Monsummano terme",
                StreetName = "Via sdflijdigjiofsd",
                HouseNumber = "567 E",
            };

            // Call WebAPi
            var apiResponse = Controller.GetOpnetAddressAvailability(request);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetProvinces_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetProvinces");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var apiResponse = Controller.GetProvinces();

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }
    }
}