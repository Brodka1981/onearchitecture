using Aruba;
using Aruba.Business.DTO;
using Aruba.Business.ReadModel.Enums;
using Aruba.WebApi.Connectivity.Controllers.MigrationKit;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Configuration;
using System.Net.Http;
using DTO = Aruba.Business.DTO;

namespace UnitTestWebApi
{
    [TestClass]
    public class UnitTest_WebApi_MigrationKit : UnitTest_WebApi_Base<MigrationKitController>
    {
        [TestMethod]
        public void Test_GetFilterData_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetFilterData");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var apiResponse = Controller.GetFilterData();

            string[] serviceStatusesIncludedInFilter = ConfigurationManager.AppSettings["FiberService.MigrationKit.ServiceStatusesFilter"].Split(';');
            string[] workOrderStatusesIncludedInFilter = ConfigurationManager.AppSettings["FiberService.MigrationKit.WorkOrderStatusesFilter"].Split(';');

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
            Assert.IsTrue(apiResponse.Body.Providers.Count == 1);
            Assert.IsTrue(apiResponse.Body.ServiceStatuses.Count > 0);
            Assert.IsTrue(apiResponse.Body.ServiceStatuses.Count == serviceStatusesIncludedInFilter.Length);
            Assert.IsTrue(apiResponse.Body.Regions.Count > 0);
            Assert.IsTrue(apiResponse.Body.MigrationStatuses.Count > 0);
            Assert.IsTrue(apiResponse.Body.MigrationStatuses.Count == workOrderStatusesIncludedInFilter.Length);
        }

        [TestMethod]
        public void Test_GetEligibleFiberServices_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetEligibleFiberServices");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var request = new MigrationKitEligibleFiberServicesParameters
            {
                ProviderId = 1,
                PopFilterType = MigrationKitPopFilterTypes.Contains
            };

            // Call WebAPi
            var apiResponse = Controller.GetEligibleFiberServices(request);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
            Assert.IsTrue(apiResponse.Body.Services.Count > 0);
            Assert.IsTrue(apiResponse.Body.TotalServices == apiResponse.Body.Services.Count);
        }

        [TestMethod]
        public void Test_GetEligibleFiberServices_ErroreProviderID()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetEligibleFiberServices");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var request = new MigrationKitEligibleFiberServicesParameters
            {
                ProviderId = 0,
                PopFilterType = MigrationKitPopFilterTypes.Contains
            };

            // Call WebAPi
            var apiResponse = Controller.GetEligibleFiberServices(request);

            Assert.IsFalse(apiResponse.Success);
            Assert.IsTrue(apiResponse.ResultCode == MessageCodesConnectivity.VLD_CONNECTIVITY_MIGRATIONKIT_PROVIDERIDNOTSPECIFIED.Code);
        }

        [TestMethod]
        public void Test_GetMigrationLists_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetMigrationLists");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var request = new MigrationKitGetListsParameters();

            // Call WebAPi
            var apiResponse = Controller.GetMigrationLists(request);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
            Assert.IsTrue(apiResponse.Body.TotalLists == apiResponse.Body.Lists.Count);
            Assert.IsTrue(apiResponse.Body.Lists.Count > 0);
        }

        [TestMethod]
        public void Test_GetMigrationList_ErroreListID()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetMigrationList");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var apiResponse = Controller.GetMigrationList(0);

            Assert.IsFalse(apiResponse.Success);
            Assert.IsTrue(apiResponse.ResultCode == MessageCodesConnectivity.VLD_CONNECTIVITY_MIGRATIONKIT_LISTIDNOTSPECIFIED.Code);
        }

        [TestMethod]
        public void Test_GetMigrationList_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetMigrationList");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            int listId = 1;
            // Call WebAPi
            var apiResponse = Controller.GetMigrationList(listId);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
            Assert.IsTrue(apiResponse.Body != null);
            Assert.IsTrue(apiResponse.Body.Id == listId);
        }

        [TestMethod]
        public void Test_GetMigrationLines_ErroreListID()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetMigrationLines");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var request = new MigrationKitGetLinesParameters
            {
                PageSize=1,
                CurrentPage=1,
                ListId = 0
            };
            // Call WebAPi
            var apiResponse = Controller.GetMigrationLines(request);

            Assert.IsFalse(apiResponse.Success);
            Assert.IsTrue(apiResponse.ResultCode == MessageCodesConnectivity.VLD_CONNECTIVITY_MIGRATIONKIT_LISTIDNOTSPECIFIED.Code);
        }

        [TestMethod]
        public void Test_GetMigrationLines_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetMigrationLines");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var request = new MigrationKitGetLinesParameters
            {
                PageSize = 1,
                CurrentPage = 1,
                ListId = 88,
                ServiceId = 2
            };
            // Call WebAPi
            var apiResponse = Controller.GetMigrationLines(request);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
            Assert.IsTrue(apiResponse.Body != null);
            Assert.IsTrue(apiResponse.Body.Lines.Count > 0);
        }

    }
}
