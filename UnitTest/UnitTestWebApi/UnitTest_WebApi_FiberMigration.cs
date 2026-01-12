using Aruba.Business.DTO;
using Aruba.WebApi.Connectivity.Controllers.FiberMigration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Net.Http;

namespace UnitTestWebApi
{
    [TestClass]
    public class UnitTest_WebApi_FiberMigration : UnitTest_WebApi_Base<FiberMigrationController>
    {
        [TestMethod]
        public void Test_GetMigrations_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetMigrations");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var filterParameters = new FiberServiceMigrationFilterParameters
            {
                //MigrationType = FiberServiceMigrationType.OutgoingOlo2oloPhase,
                //RequestOrderCode = "123456789",
                //OrderId = 12345,
                //RequestedOnUtcFrom = DateTime.Now.AddDays(-5),
                //RequestedOnUtcTo = DateTime.Now.AddDays(5),
                //ResourceId = "123456",
                //Status = FiberServiceWorkOrderStatus.ActivationAccepted,
                SortBy = "RequestedOnUtc",
                SortMode = "DESC",
                CurrentPage = 1,
                PageSize = 10
            };

            // Call WebAPi
            var apiResponse = Controller.GetMigrations(filterParameters);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetMigrationCodeInfo_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetMigrationCodeInfo");

            // Authenticate login & get token
            var respAuth = Authenticate(new UserAuthData
            {
                Login = "10765038@aruba.it",
                Password = "123456Ab",
                CompanyCode = "ARUBA"
            });

            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            string migrationCode = "ACQ0961772405OFAG";

            // Call WebAPi
            var apiResponse = Controller.GetMigrationCodeInfo(migrationCode);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetIncomingMigrationOlo2OloInfo_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetIncomingMigrationOlo2OloInfo");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            string olo2oloOrderCode = "1234567890";

            // Call WebAPi
            var apiResponse = Controller.GetIncomingMigrationOlo2OloInfo(olo2oloOrderCode);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetOutgoingMigrationOlo2OloInfo_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetOutgoingMigrationOlo2OloInfo");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            string olo2oloOrderCode = "1234567890";

            // Call WebAPi
            var apiResponse = Controller.GetOutgoingMigrationOlo2OloInfo(olo2oloOrderCode);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_StartIncomingMigration_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "StartIncomingMigration");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);

            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var request = new StartIncomingFiberMigrationRequest
            {
                ActivationOrderId = 87116209,
                Operator = "WF_UTUser"
            };

            // Call WebAPi
            var apiResponse = Controller.StartIncomingMigration(request);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }


        [TestMethod]
        public void Test_ResolveOutgoingMigrationSessionCodeCheck_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "ResolveOutgoingMigrationSessionCodeCheck");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);

            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var request = new ResolveOutgoingFiberMigrationSessionCodeCheckRequest
            {
                MigrationId = 123456,
                Result = true,
                Operator = "WF_UTUser"
            };

            // Call WebAPi
            var apiResponse = Controller.ResolveOutgoingMigrationSessionCodeCheck(request);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }


        [TestMethod]
        public void Test_ResolveOutgoingMigrationManagementCheck_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "ResolveOutgoingMigrationManagementCheck");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);

            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var request = new ResolveOutgoingFiberMigrationManagementCheckRequest
            {
                MigrationId = 123456,
                Result = true,
                Operator = "WF_UTUser"
            };

            // Call WebAPi
            var apiResponse = Controller.ResolveOutgoingMigrationManagementCheck(request);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }


        [TestMethod]
        public void Test_CancelIncomingMigration_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "CancelIncomingMigration");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);

            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var request = new CancelIncomingFiberMigrationRequest
            {
                MigrationId = 123456,
                Operator = "WF_UTUser"
            };

            // Call WebAPi
            var apiResponse = Controller.CancelIncomingMigration(request);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }
    }
}