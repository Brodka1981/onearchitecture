using Aruba.Business.DTO;
using Aruba.Business.DTO.ESecurity;
using Aruba.Business.ReadModel;
using Aruba.WebApi.ESecurity.Controllers.Spid;
using Aruba.Workflow.WebApi.Entities;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;

namespace UnitTestWebApi
{
    [TestClass]
    public class UnitTest_WebApi_SpidStatistiche : UnitTest_WebApi_Base<SpidStatisticsController>
    {

        private UserAuthData _userAuthDataEsecurity;
        [TestInitialize]
        public void Init()
        {
            _userAuthDataEsecurity = new UserAuthData()
            {
                Login = "admin-esecurity@aruba.it",
                Password = "123aruba",
                CompanyCode = "ARUBA",
                Provider = "",
                IncludePermissions = true,
            };
        }

        [TestMethod]
        public void Test_GetSpidOrderStatistics()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetSpidOrderStatistics");

            var auth = Authenticate(_userAuthDataEsecurity);
            SpidStatisticheResult request = new SpidStatisticheResult();
            // Call WebAPI
            DateTime d1 = DateTime.Parse("2019-01-01");
            DateTime d2 = DateTime.Parse("2019-01-30");
            var apiResponse = Controller.GetSpidOrderStatistics(d1,d2);

            Assert.IsFalse(apiResponse.Success);
            Assert.AreEqual(null, apiResponse.Body);
        }

        [TestMethod]
        public void Test_GetSpidIdentificationTypeStatisticsResult()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "SpidIdentificationTypeStatisticsResult");

            var auth = Authenticate(_userAuthDataEsecurity);
            SpidIdentificationTypeStatisticsResult request = new SpidIdentificationTypeStatisticsResult();
            // Call WebAPI
            DateTime d1 = DateTime.Parse("2019-01-01");
            DateTime d2 = DateTime.Parse("2019-01-30");
            var apiResponse = Controller.GetSpidIdentificationTypeStatistics(d1, d2);

            Assert.IsFalse(apiResponse.Success);
            Assert.AreEqual(null, apiResponse.Body);
        }

        [TestMethod]
        public void Test_GetSpidAidpOrdersStatisticsResult()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetSpidAidpOrdersStatistics");

            var auth = Authenticate(_userAuthDataEsecurity);
            List<SpidAidpOrderStat> request = new List<SpidAidpOrderStat>();
            // Call WebAPI
            DateTime d1 = DateTime.Parse("2019-01-01");
            DateTime d2 = DateTime.Parse("2019-01-30");
            var apiResponse = Controller.GetSpidAidpOrdersStatistics(d1, d2);

            Assert.IsFalse(apiResponse.Success);
            Assert.AreEqual(null, apiResponse.Body);
        }

        [TestMethod]
        public void Test_GetAllSpidConventions()
        {
            ConfigureController(HttpMethod.Get, "GetAllSpidConventions");
            //var auth = Authenticate(_userAuthDataEsecurity);

            var apiResponse = Controller.GetAllSpidConventions(null);

            Assert.IsTrue(apiResponse.Success);
            Assert.IsTrue(apiResponse.Body.Count() > 0);
        }
    }
}
