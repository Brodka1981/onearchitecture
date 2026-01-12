using Aruba.Business.DTO;
using Aruba.WebApi.Connectivity.Controllers.Sales;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Net.Http;

namespace UnitTestWebApi
{
    [TestClass]
    public class UnitTest_WebApi_FiberServiceOffer : UnitTest_WebApi_Base<FiberServiceOfferController>
    {
        [TestMethod]
        public void Test_GetAppliedDiscounts_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetAppliedDiscounts");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            int serviceId = 123456;

            // Call WebAPi
            var apiResponse = Controller.GetAppliedDiscounts(serviceId);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetVoucherCampaigns_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetVoucherCampaigns");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            string code = null;

            // Call WebAPi
            var apiResponse = Controller.GetVoucherCampaigns(code);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetVouchersUsageSummary_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetVouchersUsageSummary");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var request = new FiberServiceVoucherUsageSummaryParameters
            {
                CampaignId = 1,
                VoucherCode = "FIBRA1EURO",
                SortBy = "OrderId",
                SortMode = "ASC",
                CurrentPage = 1,
                PageSize = 20
            };

            // Call WebAPi
            var apiResponse = Controller.GetVouchersUsageSummary(request);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetVoucherDiscount_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetVoucherDiscount");

            DefaultUserAuthData.Login = "";
            DefaultUserAuthData.Password = "";

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var apiResponse1 = Controller.GetVoucherDiscount("P1A-058KP");
            var apiResponse2 = Controller.GetVoucherDiscount("p1a-058kp");
            var apiResponse3 = Controller.GetVoucherDiscount("P1A-WDZAJ");
            var apiResponse4 = Controller.GetVoucherDiscount("ASDSAFASF");
            var apiResponse5 = Controller.GetVoucherDiscount("FIBRA1EURO_TEST");

            //Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetBillingRates_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetBillingRates");

            DefaultUserAuthData.Login = "";
            DefaultUserAuthData.Password = "";

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var apiResponse = Controller.GetBillingRates();

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_ChangeBillingRate_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "ChangeBillingRate");

            DefaultUserAuthData.Login = "";
            DefaultUserAuthData.Password = "";

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var request = new ChangeFiberBillingRateRequest
            {
                ServiceId = 123456,
                IsSimulated = true
            };

            // Call WebAPi
            var apiResponse = Controller.ChangeBillingRate(request);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }
    }
}