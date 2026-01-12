using System.Net.Http;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Aruba.WebApi.CustArea.Controllers.Invoices;

namespace UnitTestWebApi
{
    [TestClass]
    public class UnitTest_WebApi_CustomerContractsController : UnitTest_WebApi_Base<CustomerContractsController>
    {
        [TestMethod]
        public void Test_GetCustomerContractConsensus_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetCustomerContractConsensus");
            DefaultUserAuthData.Login = "10852700@aruba.it";
            DefaultUserAuthData.Password = "Ciao1234@@";
            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            var apiResponse = Controller.GetCustomerContractConsensus("it");
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetCustomerActiveServicesCount_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetCustomerActiveServicesCount");
            DefaultUserAuthData.Login = "10767930@aruba.it";
            DefaultUserAuthData.Password = "Test12345!";
            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            var apiResponse = Controller.GetCustomerActiveServicesCount();
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetGdprPrivacy_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetGdprPrivacy");
            DefaultUserAuthData.Login = "10852700@aruba.it";
            DefaultUserAuthData.Password = "Ciao1234@@";
            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest();
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            var apiResponse = Controller.GetGdprPrivacy("it-IT");
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }
    }
}