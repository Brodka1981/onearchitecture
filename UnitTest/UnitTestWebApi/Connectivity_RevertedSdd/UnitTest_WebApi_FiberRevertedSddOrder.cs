using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.WebApi.Connectivity.Controllers.RevertedSdd;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Net.Http;

namespace UnitTestWebApi
{
    [TestClass]
    public class UnitTest_WebApi_FiberRevertedSddORder : UnitTest_WebApi_Base<FiberRevertedSddController>
    {
        [TestMethod]
        public void Test_GetOrders_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetOrders");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var filterParameters = new FiberServiceRevertedSddOrderFilterParameters
            {
                OrderId = 123456,
                OFResourceId = null,
                Login = "10769774@aruba.it",
                LineStatus = ConnectivityServiceStatus.Suspended,
                IsProcessed = false,
                SortBy = "DeactivationDateUtc",
                SortMode = "ASC",
                CurrentPage = 1,
                PageSize = 20
            };

            // Call WebAPi
            var apiResponse = Controller.GetOrders(filterParameters);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_UpdateRevertedSddStatus_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "UpdateRevertedSddStatus");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var request = new UpdateFiberRevertedSddStatusRequest
            {
                OrderId = 123456,
                IsProcessed = true
            };

            // Call WebAPi
            var apiResponse = Controller.UpdateRevertedSddStatus(request);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }
    }
}