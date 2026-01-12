using Aruba.Business.DTO;
using Aruba.WebApi.Connectivity.Controllers.Customer;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Net.Http;

namespace UnitTestWebApi.Connectivity
{
    [TestClass]
    public class UnitTest_WebApi_FiberCustomer : UnitTest_WebApi_Base<FiberCustomerController>
    {
        [TestMethod]
        public void Test_GetCustomerInfo_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetCustomerInfo");

            // Authenticate login & get token
            var respAuth = Authenticate(new UserAuthData { CompanyCode = "ARUBA", Login = "login", Password = "password" });
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var apiResponse = Controller.GetCustomerInfo(respAuth.Body.Login);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }
    }
}
