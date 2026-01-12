using System.Net.Http;
using Aruba.WebApi.DcService.Controllers.Offer;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestWebApi
{
    [TestClass]
    public class UnitTest_WebApi_Offer : UnitTest_WebApi_Base<OfferController>
    {
        [TestMethod]
        public void TestPostImportOffersRequest_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "PostImportOffersRequest");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            var apiResponse = Controller.PostImportOffersRequest();
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }
    }
}