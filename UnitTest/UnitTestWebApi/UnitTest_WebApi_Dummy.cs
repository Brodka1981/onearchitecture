using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Net.Http;
using Aruba.Workflow.WebApi.Controllers.Dummy;
using DTO = Aruba.Business.DTO;

namespace UnitTestWebApi
{
    [TestClass]
    public class UnitTest_WebApi_Dummy : UnitTest_WebApi_Base<DummyController>
    {
        [TestMethod]
        public void Dummy_POST_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "Post");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest<DTO.Dummy>();
            apiRequest.Body.Name = "Unit Test New Dummy";

            // Validate parameter
            var apiResponseValidate = ValidateParameter(apiRequest.Body);
            Assert.IsTrue(apiResponseValidate.Success, "Web api validation error: {0} - ({1})", apiResponseValidate.ResultMessage, apiResponseValidate.GetValidationResultSummaryInfoDetails());

            // Call WebAPi
            var apiResponse = Controller.Post(apiRequest.Body);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

    }
}
