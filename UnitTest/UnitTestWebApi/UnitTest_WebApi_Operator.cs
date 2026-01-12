using Aruba.Business.Infrastructure.Model.ReadModel.Operator;
using Aruba.WebApi.Infrastructure.Controllers.Operator;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;
using System.Net.Http;
using DTO = Aruba.Business.Infrastructure.Model.DTO;

namespace UnitTestWebApi
{
    [TestClass]
    public class UnitTest_WebApi_Operator : UnitTest_WebApi_Base<OperatorController>
    {
        private string defaultUsername = "OperatorUser";
        private string defaultPassword = "operatorSecret1";

        [TestMethod]
        public void GetOperators()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetOperators");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var apiResponse = Controller.GetOperators(1, 10, null, null, null, "Username", "asc");
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void GetOperatorSubjects()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetOperatorSubjects");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);

            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var apiResponse = Controller.GetOperatorSubjects();
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void PostOperator()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "PostOperator");

            //  Authenticate login & get token for OneArea
            //  DefaultUserAuthData.Login = "admin-infrastructure@aruba.it";
            //  DefaultUserAuthData.Password = "123456Ab!";
            
            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var apiResponse = Controller.PostOperator(new DTO.Operator.PostOperator { Username = defaultUsername, Password = defaultPassword, SubjectId = 1, RoleIds = new List<int>() { 1, 2, 3 } });
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void PutOperatorRoles()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "PutOperatorRoles");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var apiResponse = Controller.PutOperatorRoles(new DTO.Operator.PutOperatorRoles { UserId = 1, RoleIds = new List<int>() { 1, 2, 3 } });
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void PutOperatorStatus()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "PutOperatorStatus");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage); 

            // Call WebAPi
            var apiResponse = Controller.PutOperatorStatus(new DTO.Operator.PutOperatorStatus { UserId = 1, StatusId = (int)OperatorStatuses.Active });
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

    }
}
