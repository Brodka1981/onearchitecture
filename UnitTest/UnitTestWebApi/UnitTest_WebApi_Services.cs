using System;
using System.Net.Http;
using Aruba.WebApi.DcService.Controllers.Services;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Aruba.Interfaces.Common;

namespace UnitTestWebApi
{
    [TestClass]
    public class UnitTest_WebApi_Services : UnitTest_WebApi_Base<ServicesController>
    {
        [TestMethod]
        public void TestGetExpiringServices_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "GetServices");

            DefaultUserAuthData.Login = "7421815@aruba.it";
            DefaultUserAuthData.Password = "123aruba";

            var contex = ModelInterfaceBase.GetUserContext(DefaultCompanyCode, DefaultUserAuthData.Login);

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Validate parameter
            //var apiResponseValidate = ValidateParameter(apiRequest.Body);
            //Assert.IsTrue(apiResponseValidate.Success, "Web api validation error: {0} - ({1})", apiResponseValidate.ResultMessage, apiResponseValidate.GetValidationResultSummaryInfoDetails());

            // Call WebAPi
            var apiResponse = Controller.GetServices(Convert.ToInt32(contex.SubjectCode), 30, "1,2,3,9,11,12");
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

    }
}
