using Aruba.Business.DTO;
using Aruba.WebApi.Cloud.Controllers.Customer;
using Aruba.Workflow.WebApi.Controllers.Geography;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Net.Http;

namespace UnitTestWebApi
{
    [TestClass]
    public class UnitTest_WebApi_CustomerAreaConnectivity : UnitTest_WebApi_Base<CustomerAreaConnectivityController>
    {
        [TestMethod]
        public void GET_CONNECTIVITY_SERVICES_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetServices");

            DefaultUserAuthData.Login = "10770351@aruba.it";
            DefaultUserAuthData.Password = "123456Ab!!";
            DefaultUserAuthData.Provider = "Aruba";

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            CustomerConnectivityServiceParameters parameters = new CustomerConnectivityServiceParameters
            {
                CurrentPage = 1,
                ConnectivityStatusIds = null,
                PageSize = 10,
                SortBy = "ServiceStatus",
                SortMode = "Asc"
            };
            // Call WebAPi
            var apiResponse = Controller.GetServices(parameters);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void GET_ADSL_SERVICE_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetService");

            DefaultUserAuthData.Login = "10765523@aruba.it";
            DefaultUserAuthData.Password = "123456Ab";
            DefaultUserAuthData.Provider = "Aruba";

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var apiResponse = Controller.GetService(45117, Aruba.Business.ReadModel.Enums.ServiceTypes.ADSL);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void GET_FIBER_SERVICE_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetService");

            DefaultUserAuthData.Login = "10770351@aruba.it";
            DefaultUserAuthData.Password = "123456Ab!!";
            DefaultUserAuthData.Provider = "Aruba";

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var apiResponse = Controller.GetService(2216989, Aruba.Business.ReadModel.Enums.ServiceTypes.Fiber);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }
    }
}