using Aruba.Business.DTO;
using Aruba.WebApi.Connectivity.Controllers.Connectivity;
using Aruba.Workflow.WebApi.Controllers.Geography;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Linq;
using System.Net.Http;
using ReadModel = Aruba.Business.ReadModel;

namespace UnitTestWebApi
{
    [TestClass]
    public class UnitTest_WebApi_Connectivity : UnitTest_WebApi_Base<ConnectivityController>
    {
        UserAuthData AdminAuthData = new UserAuthData()
        {
            Login = "admin-cart@aruba.it",
            Password = "123aruba",
            CompanyCode = DefaultCompanyCode
        };

        [TestMethod]
        public void GET_CONNECTIVITY_SERVICE_DETAIL_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetConnectivityServiceDetail");
            DefaultUserAuthData.Login = "10765038@aruba.it";
            DefaultUserAuthData.Password = "1234567890Ab";

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            int serviceId = 2211359;

            // Call WebAPi
            var apiResponse = Controller.GetConnectivityServiceDetail(Aruba.Business.ReadModel.Enums.ConnectivityType.Fiber, serviceId);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void SET_CONTACT_DATA()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "PostUpdateFiberServiceContactData");
            DefaultUserAuthData.Login = "admin-cart@aruba.it";
            DefaultUserAuthData.Password = "123aruba";

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var apiResponse = Controller.PostUpdateFiberServiceContactData(new Aruba.Business.DTO.CONNECTIVITY.UpdateFiberServiceContactDataRequest()
            {
                ServiceID = 2157579,
                FirstName = "unit test name",
                LastName = "unit test last name",
                IpAddress = "127.0.0.1",
                Login = "2885025",
                PhoneNumber = "3887984808",
                PhoneNumberCountryCode = "+39",
                NotifyToCustomer = true

            });
        }

        [TestMethod]
        public void GET_ADDRESS_NUMBER_AVAILABILITY()
        {
            // WARNING!!! don't rely on the below asserts - they are depending on the external coverage data which can change over time!

            // Configure controller
            ConfigureController(HttpMethod.Get, "GetAddressNumberAvailability");
            DefaultUserAuthData.Login = "admin-cart@aruba.it";
            DefaultUserAuthData.Password = "123aruba";

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);

            //Controller.GetAddressNumberAvailability("380100000001429", null, "38000030999", "48", true);

            //Call WebAPI(Non-existing address)
            var apiResponse = Controller.GetAddressNumberAvailability(null, null, "1", "1");
            Assert.IsTrue(apiResponse.Success, "Web api error (non-existing address): {0}", apiResponse.ResultMessage);
            Assert.AreEqual(0, apiResponse.Body.Count());

            //Call WebAPI(Open Fiber address)
            apiResponse = Controller.GetAddressNumberAvailability(null, null, "38000567793", "1");
            Assert.IsTrue(apiResponse.Success, "Web api error (Open Fiber address): {0}", apiResponse.ResultMessage);
            Assert.AreEqual(1, apiResponse.Body.Count());
            Assert.AreEqual(ReadModel.Enums.FiberServiceProvider.OpenFiber, apiResponse.Body.First().Provider);
            Assert.AreEqual(ReadModel.Enums.FiberServiceConnectionType.OpenFiberFtth, apiResponse.Body.First().ConnectionType);

            // Call WebAPI (Fastweb Gpon address)
            apiResponse = Controller.GetAddressNumberAvailability(null, null, "38000036442", "1");
            Assert.IsTrue(apiResponse.Success, "Web api error (Fastweb address): {0}", apiResponse.ResultMessage);
            Assert.AreEqual(1, apiResponse.Body.Count());
            Assert.AreEqual(ReadModel.Enums.FiberServiceProvider.Fastweb, apiResponse.Body.First().Provider);
            Assert.AreEqual(ReadModel.Enums.FiberServiceConnectionType.FastwebFtthGpon, apiResponse.Body.First().ConnectionType);

            // Call WebAPI (VulaTi address)
            apiResponse = Controller.GetAddressNumberAvailability(
                "380100000993541",
                "'City': 'BRESCIA', Address: 'VICOLO SAN GIUSEPPE', Number: '13'",
                "38000036442",
                "13");
            Assert.IsTrue(apiResponse.Success, "Web api error (Fastweb address): {0}", apiResponse.ResultMessage);
            Assert.AreEqual(1, apiResponse.Body.Count());
            Assert.AreEqual(ReadModel.Enums.FiberServiceProvider.Fastweb, apiResponse.Body.First().Provider);
            Assert.AreEqual(ReadModel.Enums.FiberServiceConnectionType.FastwebFtthVulaTi, apiResponse.Body.First().ConnectionType);
        }

        [TestMethod]
        public void GET_USER_REFERENT_HISTORY()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetServiceUserReferentHistory");
            DefaultUserAuthData.Login = "admin-cart@aruba.it";
            DefaultUserAuthData.Password = "123aruba";

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);



            // Call WebAPi
            var apiResponse = Controller.GetServiceUserReferentHistory(2157579);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void GetAddressCoverageData_OK()
        {
            ConfigureController(HttpMethod.Get, "GetAddressCoverageData");

            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var apiResponse = Controller.GetAddressCoverageData(Aruba.Business.DTO.Enums.FiberServiceConnectionType.OpenFiberFtth, egonAddressNumberId: 380100007255273, buildingId: "09_050_050026_8000066574_1", resolveAddress: true);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }
    }
}
