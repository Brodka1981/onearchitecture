using Aruba.Business.DTO.TECHNORAIL.NetworkUsage;
using Aruba.WebApi.DcService.Controllers.NetworkUsage;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Linq;
using System.Net.Http;

namespace UnitTestWebApi
{
    [TestClass]
    public class UnitTest_WebApi_NetworkUsage : UnitTest_WebApi_Base<NetworkUsageController>
    {
        [TestMethod]
        public void Test_GetNetworkUsageStatistics_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetNetworkUsageStatistics");

            DefaultUserAuthData.Login = "9222386@aruba.it";
            DefaultUserAuthData.Password = "a9rBv7cXE1";

            var param = new GetNetworkUsageStatisticsParameter
            {
                ServiceType = Aruba.Business.ReadModel.Enums.DcServiceType.DedicatedServer,
                ServerId = 45648,
                DataType = Aruba.Business.ReadModel.Enums.NetworkUsageDataType.Band,
                Density = Aruba.Business.ReadModel.Enums.NetworkUsageDensity.High,
                From = DateTime.Parse("2019-05-13T06:56:00.0000000Z"),
                To = DateTime.Parse("2019-05-14T06:56:00.0000000Z"),
            };
            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            var apiResponse = Controller.GetNetworkUsageStatistics(param);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);

            var result = apiResponse.Body.Inbound.All(p => p.Time >= param.From.ToUniversalTime() && p.Time <= param.To.ToUniversalTime());
            Assert.IsTrue(result, "Web api error: Invalid element with time out of Inbound range");

            result = apiResponse.Body.Outbound.All(p => p.Time >= param.From.ToUniversalTime() && p.Time <= param.To.ToUniversalTime());
            Assert.IsTrue(result, "Web api error: Invalid element with time out of Outbound range");
        }
    }
}