using Aruba.Business.Infrastructure.Model.ReadModel.WebApiLog;
using Aruba.Workflow.WebApi.Controllers.WebApiLog;
using Aruba.Workflow.WebApi.Entities;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using DTO = Aruba.Business.DTO;
using Aruba.Interfaces.Common;

namespace UnitTestWebApi
{
    [TestClass]
    public class UnitTest_WebApi_Infrastructure_WebApiLog : UnitTest_WebApi_Base<WebApiLogController>
    {
        private DTO.UserAuthData GetInfrastructureAdminUser()
        {
            return new DTO.UserAuthData()
            {
                Login = "admin-infrastructure@aruba.it",
                Password = "123456Ab",
                CompanyCode = "ARUBA",
                RequiredBrandCodes = DefaultRequiredBrandCodes,
                RequiredSubjectTypes = DefaultRequiredSubjectTypes,
                RequiredRoles = DefaultRequiredRoles,
            };
        }

        private List<Tuple<string, string>> GetOrderingTuples(Type type)
        {
            List<Tuple<string, string>> obys = new List<Tuple<string, string>>();
            obys.Add(new Tuple<string, string>(null, null));
            obys.Add(new Tuple<string, string>("", ""));

            var obyFields = type.GetProperties().Select(p => p.Name);
            foreach (var obyField in obyFields)
            {
                obys.Add(new Tuple<string, string>(obyField, "ASC"));
                obys.Add(new Tuple<string, string>(obyField, "DESC"));
            }
            return obys;
        }


        [TestMethod]
        public void CheckInfrastructureAdminUser_Auth_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetWebApiExecStats");

            // Authenticate login & get token
            var respAuth = Authenticate(GetInfrastructureAdminUser());
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var apiResponse = Controller.GetWebApiExecStats(1, 10, 60, null, null);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }


        [TestMethod]
        public void GetWebApiExecStats_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetWebApiExecStats");

            // Authenticate login & get token
            var respAuth = Authenticate(GetInfrastructureAdminUser());
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            ApiResponse<PaginatedResult<WebApiExecStat>> apiResponse;
            foreach (var oby in GetOrderingTuples(typeof(WebApiExecStat)))
            {
                // Call WebAPi
                apiResponse = Controller.GetWebApiExecStats(1, 10, 60, oby.Item1, oby.Item2);
                Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
                Assert.IsTrue(apiResponse.Body != null && apiResponse.Body.TotalItems > 0, "Web api error: {0}", apiResponse.ResultMessage);
            }
        }

        [TestMethod]
        public void GetSlowWebAPIs_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetSlowWebAPIs");

            // Authenticate login & get token
            var respAuth = Authenticate(GetInfrastructureAdminUser());
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var apiResponse = Controller.GetSlowWebAPIs(1, 10, 1, 0, 0);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void GetFailedWebAPIs_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetFailedWebAPIs");

            // Authenticate login & get token
            var respAuth = Authenticate(GetInfrastructureAdminUser());
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var apiResponse = Controller.GetFailedWebAPIs(1, 10, 1, null, null);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }
    }
}
