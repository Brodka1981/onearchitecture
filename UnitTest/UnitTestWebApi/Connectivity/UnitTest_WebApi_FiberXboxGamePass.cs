using Aruba.Business.DTO;
using Aruba.WebApi.Connectivity.Controllers.XboxGamePass;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Net.Http;

namespace UnitTestWebApi.Connectivity
{
    [TestClass]
    public class UnitTest_WebApi_FiberXboxGamePass : UnitTest_WebApi_Base<FiberXboxGamePassController>
    {
        [TestMethod]
        public void Test_GetVouchers_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetVouchers");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var parameters = new FiberXboxGamePassVoucherParameters
            {
                ServiceId = null,
                OfResourceId = null,
                SerialNumber = null,
                VoucherStatus = null,
                SortBy = "RequestedOnUtc",
                SortMode = "ASC",
                CurrentPage = 1,
                PageSize = 20
            };

            // Call WebAPi
            var apiResponse = Controller.GetVouchers(parameters);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetCurrentVoucher_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetCurrentVoucher");

            // Authenticate login & get token
            var respAuth = Authenticate(new UserAuthData { CompanyCode = "ARUBA", Login = "login", Password = "password" });
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            int serviceId = 123456;

            // Call WebAPi
            var apiResponse = Controller.GetCurrentVoucher(serviceId);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_OrderVoucher_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "OrderVoucher");

            // Authenticate login & get token
            var respAuth = Authenticate(new UserAuthData { CompanyCode = "ARUBA", Login = "login", Password = "password" });
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var request = new OrderFiberXboxGamePassVoucherRequest
            {
                ServiceId = 123456
            };

            // Call WebAPi
            var apiResponse = Controller.OrderVoucher(request);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_RevokeVoucher_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "RevokeVoucher");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var request = new RevokeFiberXboxGamePassVoucherRequest
            {
                VoucherId = 123456
            };

            // Call WebAPi
            var apiResponse = Controller.RevokeVoucher(request);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }
    }
}
