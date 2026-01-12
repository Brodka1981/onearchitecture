using Aruba.WebApi.Infrastructure.Controllers.Permission;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;
using System.Net.Http;
using DTO = Aruba.Business.Infrastructure.Model.DTO;

namespace UnitTestWebApi
{
    [TestClass]
    public class UnitTest_WebApi_Permission : UnitTest_WebApi_Base<PermissionController>
    {
        private string defaultDescription = "UnitTest";

        [TestMethod]
        public void GetOperations()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetOperations");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var apiResponse = Controller.GetOperations(1, 10, null, null, null, null, null, "OperationName", "asc");
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void GetPermissions()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetPermissions");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var apiResponse = Controller.GetPermissions(1, 10, null, null, null, null, "Description", "asc");
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void GetRoles()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetRoles");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var apiResponse = Controller.GetRoles(1, 10, null, null, "Description", "asc");
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void PostPermission()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "PostPermission");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var apiResponse = Controller.PostPermission(new DTO.Permission.PostPermission { Description = defaultDescription, OperationIds = new List<int>() { 1, 2, 3 } });
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void PostRole()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "PostRole");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var apiResponse = Controller.PostRole(new DTO.Permission.PostRole { Description = defaultDescription, PermissionIds = new List<int>() { 1, 2, 3 } });
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void PutPermission()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "PutPermission");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var apiResponse = Controller.PutPermission(new DTO.Permission.PutPermission { PermissionID = 1, Description = defaultDescription, OperationIds = new List<int>() { 1, 2, 3 } });
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void PutRole()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "PutRole");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var apiResponse = Controller.PutRole(new DTO.Permission.PutRole { RoleID = 1, Description = defaultDescription, PermissionIds = new List<int>() { 1, 2, 3 } });
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void PutOperationPermissions()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "PutOperationPermissions");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var apiResponse = Controller.PutOperationPermissions(new DTO.Permission.PutOperationPermissions { OperationID = 1, PermissionIds = new List<int> { 1, 2, 3 } });
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }
    }
}
