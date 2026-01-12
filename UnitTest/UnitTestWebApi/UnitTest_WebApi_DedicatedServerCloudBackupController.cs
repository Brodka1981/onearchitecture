using Aruba.WebApi.DcService.Controllers;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Net.Http;

namespace UnitTestWebApi
{
    class UnitTest_WebApi_DedicatedServerCloudBackupController : UnitTest_WebApi_Base<DedicatedServerCloudBackupController>
    {
        [TestMethod]
        public void Test_GetBackupAccountById_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetCloudBackupAccountById");

            DefaultUserAuthData.Login = "5219271@aruba.it";
            DefaultUserAuthData.Password = "Password1_";

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthDataWebSolOperator);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Validate parameter
            //var apiResponseValidate = ValidateParameter(apiRequest.Body);
            //Assert.IsTrue(apiResponseValidate.Success, "Web api validation error: {0} - ({1})", apiResponseValidate.ResultMessage, apiResponseValidate.GetValidationResultSummaryInfoDetails());

            // Call WebAPi
            var apiResponse = Controller.GetCloudBackupAccountById(1234);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }
    }
}