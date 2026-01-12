using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.WebApi.Connectivity.Controllers.PacPal;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Net.Http;

namespace UnitTestWebApi.Connectivity
{
    [TestClass]
    public class UnitTest_WebApi_FiberPacPal : UnitTest_WebApi_Base<FiberPacPalController>
    {
        [TestMethod]
        public void Test_CreateService_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "CreateService");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var request = new CreateFiberPacPalServiceRequest
            {
                RemoteId = "OF-SERVICE-ID",
                ProfileId = 100,
                Kit = "Test_1",
                Pop = "POP",
                Svlan = 1234,
                Cvlan = 835,
                Ipv4AddressMode = FiberServiceIpv4AddressMode.PublicStatic,
                ProvinceCode = "TO"
            };

            // Call WebAPi
            var apiResponse = Controller.CreateService(request);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }
    }
}
