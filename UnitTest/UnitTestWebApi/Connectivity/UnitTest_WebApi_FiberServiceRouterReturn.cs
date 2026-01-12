using Aruba.Business.DTO;
using Aruba.WebApi.Connectivity.Controllers.RouterDelivery;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Net.Http;
using DTO = Aruba.Business.DTO;

namespace UnitTestWebApi.Connectivity
{
    [TestClass]
    public class UnitTest_WebApi_FiberServiceRouterReturn : UnitTest_WebApi_Base<FiberRouterDeliveryController>
    {
        [TestMethod]
        public void Test_GetRouterReturns_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetRouterReturns");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var parameters = new FiberServiceRouterReturnParameters
            {
                OfResourceId = null,
                RouterReturnOrderId = 97666262,
                PickupCode = null,
                RouterReturnStatus = null,
                OrderCustomerType = null,
                SortBy = "ProcessingStartedOnUtc",
                SortMode = "ASC",
                CurrentPage = 1,
                PageSize = 20
            };

            // Call WebAPi
            var apiResponse = Controller.GetRouterReturns(parameters);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_UpdateRouterReturn_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "UpdateRouterReturn");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var parameters = new UpdateFiberRouterReturnRequest
            {
                RouterReturnId = 1,
                RouterReturnEventType = DTO.Enums.FiberServiceEventType.RouterReturnReservedPickup,
                PickupCode = "1234567890"
            };

            // Call WebAPi
            var apiResponse = Controller.UpdateRouterReturn(parameters);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }
    }
}
