using Aruba.WebApi.Office365.Controllers.Order;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Net.Http;

namespace UnitTestWebApi
{
    [TestClass]
    public class UnitTest_WebApi_Office365Order : UnitTest_WebApi_Base<OrderController>
    {
        [TestMethod]
        public void Test_CancelOrder()
        {
            // Configure controller
            ConfigureController(HttpMethod.Put, "PutCancelOrder");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest();
            var orderId = 53785362;

            // Call WebAPi
            var apiResponse = Controller.PutCancelOrder(orderId);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }        
    }
}
