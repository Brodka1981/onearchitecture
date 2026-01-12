using System.Net.Http;
using Aruba.WebApi.DcService.Controllers.ServerGroup;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestWebApi
{
    [TestClass]
    public class UnitTest_WebApi_ServersGroup : UnitTest_WebApi_Base<ServerGroupController>
    {
        [TestMethod]
        public void Test_IsRenewable_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetIsRenewable");

            DefaultUserAuthData.Login = "4256467@aruba.it";

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthDataWebSolOperator);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Validate parameter
            //var apiResponseValidate = ValidateParameter(apiRequest.Body);
            //Assert.IsTrue(apiResponseValidate.Success, "Web api validation error: {0} - ({1})", apiResponseValidate.ResultMessage, apiResponseValidate.GetValidationResultSummaryInfoDetails());

            // Call WebAPi
            var apiResponse = Controller.GetIsRenewable(424);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }


        [TestMethod]
        public void TestGetServerGroup_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetGroups");

            DefaultUserAuthData.Login = "445186@aruba.it";

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthDataWebSolOperator);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Validate parameter
            //var apiResponseValidate = ValidateParameter(apiRequest.Body);
            //Assert.IsTrue(apiResponseValidate.Success, "Web api validation error: {0} - ({1})", apiResponseValidate.ResultMessage, apiResponseValidate.GetValidationResultSummaryInfoDetails());

            // Call WebAPi
            var apiResponse = Controller.GetGroups(null, 1, 20, "Name", "asc");
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void TestGetServersInGroup_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetServers");

            DefaultUserAuthData.Login = "1086251@aruba.it";

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthDataWebSolOperator);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Validate parameter
            //var apiResponseValidate = ValidateParameter(apiRequest.Body);
            //Assert.IsTrue(apiResponseValidate.Success, "Web api validation error: {0} - ({1})", apiResponseValidate.ResultMessage, apiResponseValidate.GetValidationResultSummaryInfoDetails());

            // Call WebAPi
            var apiResponse = Controller.GetServers(176);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void TestGetServerGroupDetails_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetDetails");

            DefaultUserAuthData.Login = "1086251@aruba.it";

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthDataWebSolOperator);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Validate parameter
            //var apiResponseValidate = ValidateParameter(apiRequest.Body);
            //Assert.IsTrue(apiResponseValidate.Success, "Web api validation error: {0} - ({1})", apiResponseValidate.ResultMessage, apiResponseValidate.GetValidationResultSummaryInfoDetails());

            // Call WebAPi
            var apiResponse = Controller.GetDetails(817);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }
    }
}