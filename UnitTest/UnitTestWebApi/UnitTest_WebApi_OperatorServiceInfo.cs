using System.Net.Http;
using Aruba.WebApi.Operator.Controllers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestWebApi
{
    [TestClass]
    public class UnitTest_WebApi_OperatorServiceInfo : UnitTest_WebApi_Base<OperatorServiceInfoController>
    {
        private void AuthenticateTest(string login = "op-admin@aruba.it", string password = "123aruba")
        {
            // Authenticate login & get token
            DefaultUserAuthData.Login = login;
            DefaultUserAuthData.Password = password;
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);
        }

        [TestMethod]
        public void Test_OperatorServiceInfo_GetDedicatedServerInfo_ByOrderId_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetDedicatedServerInfo");

            // Authenticate login & get token
            DefaultUserAuthData.Login = "op-admin@aruba.it";
            DefaultUserAuthData.Password = "123aruba";
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            var apiResponse = Controller.GetDedicatedServerInfo(null, 48264308);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_OperatorServiceInfo_GetDedicatedServerInfo_ByIpAddress_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetDedicatedServerInfo");

            // Authenticate login & get token
            DefaultUserAuthData.Login = "op-admin@aruba.it";
            DefaultUserAuthData.Password = "123aruba";
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            var apiResponse = Controller.GetDedicatedServerInfo("62.149.193.214");
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_OperatorServiceInfo_GetDedicatedServerInfo_ByServerName_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetDedicatedServerInfo");

            // Authenticate login & get token
            DefaultUserAuthData.Login = "op-admin@aruba.it";
            DefaultUserAuthData.Password = "123aruba";
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            var apiResponse = Controller.GetDedicatedServerInfo(null, null, "admin87260535");
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_OperatorServiceInfo_GetDedicatedServerInfo_NoParams_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetDedicatedServerInfo");

            // Authenticate login & get token
            DefaultUserAuthData.Login = "op-admin@aruba.it";
            DefaultUserAuthData.Password = "123aruba";
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            var apiResponse = Controller.GetDedicatedServerInfo(null, null, null);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_OperatorServiceInfo_GetDedicatedServerInfo_ByOrderIdAndIpAddress_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetDedicatedServerInfo");

            // Authenticate login & get token
            DefaultUserAuthData.Login = "op-admin@aruba.it";
            DefaultUserAuthData.Password = "123aruba";
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            var apiResponse = Controller.GetDedicatedServerInfo("62.149.207.138", 48264308);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_OperatorServiceInfo_GetDedicatedServerInfo_ByOrderIdAndIpAddress_KO()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetDedicatedServerInfo");

            // Authenticate login & get token
            DefaultUserAuthData.Login = "op-admin@aruba.it";
            DefaultUserAuthData.Password = "123aruba";
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            var apiResponse = Controller.GetDedicatedServerInfo("62.149.207.126", 48264308);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_OperatorServiceInfo_GetDedicatedServerInfo_DedicatedServer_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetDedicatedServerInfo");

            // Authenticate login & get token
            DefaultUserAuthData.Login = "op-admin@aruba.it";
            DefaultUserAuthData.Password = "123aruba";
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            var apiResponse = Controller.GetDedicatedServerInfo(null, 48264308);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_OperatorServiceInfo_GetDedicatedServerInfo_Housing_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetDedicatedServerInfo");

            // Authenticate login & get token
            DefaultUserAuthData.Login = "op-admin@aruba.it";
            DefaultUserAuthData.Password = "123aruba";
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            var apiResponse = Controller.GetDedicatedServerInfo(null, 45659260);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_OperatorServiceInfo_GetDedicatedServerInfo_VPS_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetDedicatedServerInfo");

            // Authenticate login & get token
            DefaultUserAuthData.Login = "op-admin@aruba.it";
            DefaultUserAuthData.Password = "123aruba";
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            var apiResponse = Controller.GetDedicatedServerInfo(null, 25715046);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }


        [TestMethod]
        public void Test_OperatorServiceInfo_GetDedicatedServerToActivate_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetDedicatedServerToActivate");

            // Authenticate login & get token
            DefaultUserAuthData.Login = "op-admin@aruba.it";
            DefaultUserAuthData.Password = "123aruba";
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            var apiResponse = Controller.GetDedicatedServerToActivate();
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_OperatorServiceInfo_GetServerListByRackPosition_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetServerListByRackPosition");

            AuthenticateTest();

            // Call WebAPI
            var apiResponse = Controller.GetServerListByRackPosition(1, 1, "C", "X");
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_OperatorServiceInfo_GetDedicatedServerReboot_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetDedicatedServerReboot");

            // Authenticate login & get token
            DefaultUserAuthData.Login = "op-admin@aruba.it";
            DefaultUserAuthData.Password = "123aruba";
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            var apiResponse = Controller.GetDedicatedServerReboot();
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_OperatorServiceInfo_GetDedicatedServerExpired_BylistType_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetDedicatedServerExpired");

            // Authenticate login & get token
            DefaultUserAuthData.Login = "op-admin@aruba.it";
            DefaultUserAuthData.Password = "123aruba";
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            var apiResponse = Controller.GetDedicatedServerExpired("LST07");
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_OperatorServiceInfo_GetDedicatedServerExpired_BylistType_KO()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetDedicatedServerExpired");

            // Authenticate login & get token
            DefaultUserAuthData.Login = "op-admin@aruba.it";
            DefaultUserAuthData.Password = "123aruba";
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            var apiResponse = Controller.GetDedicatedServerExpired("Test");
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }


        [TestMethod]
        public void Test_OperatorServiceInfo_GetDedicatedServerUpDowngrade_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetDedicatedServerUpDowngrade");

            // Authenticate login & get token
            DefaultUserAuthData.Login = "op-admin@aruba.it";
            DefaultUserAuthData.Password = "123aruba";
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            var apiResponse = Controller.GetDedicatedServerUpDowngrade();
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_OperatorServiceInfo_GetLoginServices_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetLoginServices");

            // Authenticate login & get token
            DefaultUserAuthData.Login = "op-admin@aruba.it";
            DefaultUserAuthData.Password = "123aruba";
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            var apiResponse = Controller.GetLoginServices("10777146@aruba.it");
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }
    }
}