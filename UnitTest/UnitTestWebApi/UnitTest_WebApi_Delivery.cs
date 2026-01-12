using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Net.Http;
using Aruba.WebApi.Delivery.Controllers.SslCertificate;

namespace UnitTestWebApi
{
    [TestClass]
    public class UnitTest_WebApi_Delivery : UnitTest_WebApi_Base<SslCertificateController>
    {
        [TestMethod]
        public void Test_GetSslCertificate_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetSslCertificateStored");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var apiResponse = Controller.GetSslCertificateStored("testbasekitssl2.com");
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetSslCertificateService_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetSslCertificateService");

            //Parameters
            var serviceId = 52;

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var apiResponse = Controller.GetSslCertificateService(serviceId);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetSslCertificateService_IncludeAborted_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetSslCertificateService");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            //Parameters
            var serviceId = 52;
            var includeAborted = true;

            // Call WebAPi
            var apiResponse = Controller.GetSslCertificateService(serviceId, includeAborted);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetSslCertificateServicesByDomainName_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetSslCertificateServicesByDomainName");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            //Parameters
            var domainName = "8684sslwin.eu";

            // Call WebAPi
            var apiResponse = Controller.GetSslCertificateServicesByDomainName(domainName);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }
    }
}
