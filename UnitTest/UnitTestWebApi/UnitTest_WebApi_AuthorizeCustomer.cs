using Aruba.Workflow.WebApi.Controllers.Dummy;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Net.Http;

namespace UnitTestWebApi
{
    [TestClass]
    public class UnitTest_WebApi_AuthorizeCustomer : UnitTest_WebApi_Base<DummyController>
    {
        [TestMethod]
        public void Auth_PostAuthorize_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "Post");

            var apiResponse = AuthenticateLoginOnly(DefaultUserAuthData);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
            Assert.IsTrue(!string.IsNullOrEmpty(apiResponse.Body.SsoToken), "SsoToken is null");
        }

        [TestMethod]
        public void Auth_PostAuthorize_WebSol_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "Post");

            var apiResponse = AuthenticateLoginOnly(DefaultUserAuthDataWebSol);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
            Assert.IsTrue(!string.IsNullOrEmpty(apiResponse.Body.SsoToken), "SsoToken is null");
        }

        [TestMethod]
        public void Auth_PostAuthorize_Aruba_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "Post");

            // This data is not a valid login
            //DefaultUserAuthData.Login = "1001004@aruba.it";
            //DefaultUserAuthData.Password = "123aruba";
            //DefaultUserAuthData.CompanyCode = "ARUBA";

            //DefaultUserAuthData.Login = "admin-intranet@aruba.it";
            DefaultUserAuthData.Login = "op-admin@aruba.it";
            DefaultUserAuthData.Password = "123aruba";
            DefaultUserAuthData.CompanyCode = "ARUBA";
            DefaultUserAuthData.IncludePermissions = true;


            var apiResponse = AuthenticateLoginOnly(DefaultUserAuthData);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
            Assert.IsTrue(!string.IsNullOrEmpty(apiResponse.Body.SsoToken), "SsoToken is null");
        }

        [TestMethod]
        public void Auth_PostAuthorize_KO()
        {
            DefaultUserAuthData.Login = "Unit Test Invalid Login";
            var apiResponse = AuthenticateLoginOnly(DefaultUserAuthData, false);

            Assert.IsTrue(!apiResponse.Success, "Invalid authorization passed!");
        }

    }
}
