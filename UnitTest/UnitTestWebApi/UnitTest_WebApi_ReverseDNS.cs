using System.Net.Http;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using DTO = Aruba.Business.DTO;
using Aruba.WebApi.DNS.Controllers.ReverseDNS;

namespace UnitTestWebApi
{
    [TestClass]
    public class UnitTest_WebApi_ReverseDNS : UnitTest_WebApi_Base<ReverseDNSController>
    {
        [TestMethod]
        public void GetReverseDnsByIps_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetReverseDnsByIps");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var apiResponse = Controller.GetReverseDNSByIps("95.110.231.17");

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void PostReset_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "PostReset");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            //var apiRequest = GetDefaultApiRequest();

            // Call WebAPi
            var apiResponse = Controller.PostReset(new DTO.ReverseDNS.Reset { IPAddresses = { "192.168.0.1, 192.168.0.2" } });

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
		}

        [TestMethod]
        public void GetMySQLDnsDomainID_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetMySQLDnsDomainID");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var apiResponse = Controller.GetMySQLDnsDomainID("testespana12345.eu");

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }
    }
}