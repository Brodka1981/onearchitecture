using Aruba.Business.DTO;
using Aruba.Business.DTO.TECHNORAIL.ESecurity.Conventions;
using Aruba.WebApi.ESecurity.Controllers.Common;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Net.Http;

namespace UnitTestWebApi
{
    [TestClass]
    public class UnitTest_WebApi_Common : UnitTest_WebApi_Base<CommonController>
    {
        private UserAuthData _userAuthDataEsecurity;
        [TestInitialize]
        public void Init()
        {
            _userAuthDataEsecurity = new UserAuthData()
            {
                Login = "admin-cart@aruba.it",
                Password = "123aruba",
                CompanyCode = "Aruba",
                Provider = "",
                IncludePermissions = true,
            };
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void TestMethodIntegration_Email_NotPresent()
        {
            ConfigureController(HttpMethod.Get, "CheckUserEnabledToConvention");

            // Authenticate login & get token
            var respAuth = Authenticate(_userAuthDataEsecurity);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            var apiResponse = Controller.CheckUserEnabledToConvention(
                new UserEnabledConventionCheckRequest
                {
                    OwnerData = new OwnerData { },
                    ConventionCode = "PRYSMIAN20",
                    ServiceTypeId = 34
                });

            //SOLUZIONE FRAMEWORK COMMON.ASMX
            //Assert.IsTrue(apiResponse.Success);
            //Assert.IsFalse(apiResponse.Body.Success);
            //Assert.IsTrue(apiResponse.Body.Message.Contains("Email"));
        }

        [TestMethod]
        [ExpectedException(typeof(FormatException))]
        public void TestMethodIntegration_Email_NotValid()
        {
            ConfigureController(HttpMethod.Get, "CheckUserEnabledToConvention");

            // Authenticate login & get token
            var respAuth = Authenticate(_userAuthDataEsecurity);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            var apiResponse = Controller.CheckUserEnabledToConvention(
                new UserEnabledConventionCheckRequest
                {
                    OwnerData = new OwnerData
                    {
                        Email = "invalid-format"
                    },
                    ConventionCode = "PRYSMIAN20",
                    ServiceTypeId = 34
                });

            //SOLUZIONE FRAMEWORK COMMON.ASMX
            //Assert.IsTrue(apiResponse.Success);
            //Assert.IsFalse(apiResponse.Body.Success);
            //Assert.AreEqual("Formato della casella e-mail non valido", apiResponse.Body.Message);
        }

        [TestMethod]
        public void TestMethodIntegration_Email_Valid()
        {
            ConfigureController(HttpMethod.Get, "CheckUserEnabledToConvention");

            // Authenticate login & get token
            var respAuth = Authenticate(_userAuthDataEsecurity);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            var apiResponse = Controller.CheckUserEnabledToConvention(
                new UserEnabledConventionCheckRequest
                {
                    OwnerData = new OwnerData
                    {
                        Email = "test@prysmiangroup.com"
                    },
                    ConventionCode = "PRYSMIAN20",
                    ServiceTypeId = 34
                });

            Assert.IsTrue(apiResponse.Success);
            Assert.IsTrue(apiResponse.Body.Success);
            Assert.IsTrue(string.IsNullOrWhiteSpace(apiResponse.Body.Message));
        }

        //SOLUZIONE FRAMEWORK COMMON.ASMX
        //[TestMethod]
        //public void TestMethodIntegration_FiscalCode_NotPresent()
        //{
        //    ConfigureController(HttpMethod.Get, "CheckUserEnabledToConvention");

        //    // Authenticate login & get token
        //    var respAuth = Authenticate(_userAuthDataEsecurity);
        //    Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

        //    // Call WebAPI
        //    var apiResponse = Controller.CheckUserEnabledToConvention(
        //        new UserEnabledConventionCheckRequest
        //        {
        //            OwnerData = new OwnerData { },
        //            ConventionCode = "PEC_COMUNE_TORINO",
        //            ServiceTypeId = 1
        //        });

        //    Assert.IsTrue(apiResponse.Success);
        //    Assert.IsFalse(apiResponse.Body.Success);
        //    Assert.IsTrue(apiResponse.Body.Message.Contains("FiscalCode"));
        //}

        //[TestMethod]
        //public void TestMethodIntegration_FiscalCode_NotValid()
        //{
        //    ConfigureController(HttpMethod.Get, "CheckUserEnabledToConvention");

        //    // Authenticate login & get token
        //    var respAuth = Authenticate(_userAuthDataEsecurity);
        //    Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

        //    // Call WebAPI
        //    var apiResponse = Controller.CheckUserEnabledToConvention(
        //        new UserEnabledConventionCheckRequest
        //        {
        //            OwnerData = new OwnerData { FiscalCode = "PLMSCR88A08L219B" },
        //            ConventionCode = "PEC_COMUNE_TORINO",
        //            ServiceTypeId = 1
        //        });

        //    Assert.IsTrue(apiResponse.Success);
        //    Assert.IsFalse(apiResponse.Body.Success);
        //    Assert.AreEqual("Non è possibile procedere con il codice fiscale fornito", apiResponse.Body.Message);
        //}

        //[TestMethod]
        //public void TestMethodIntegration_FiscalCode_Valid()
        //{
        //    ConfigureController(HttpMethod.Get, "CheckUserEnabledToConvention");

        //    // Authenticate login & get token
        //    var respAuth = Authenticate(_userAuthDataEsecurity);
        //    Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

        //    // Call WebAPI
        //    var apiResponse = Controller.CheckUserEnabledToConvention(
        //        new UserEnabledConventionCheckRequest
        //        {
        //            OwnerData = new OwnerData { FiscalCode = "TSFFWN64M46Z315F" },
        //            ConventionCode = "PEC_COMUNE_TORINO",
        //            ServiceTypeId = 1
        //        });

        //    Assert.IsTrue(apiResponse.Success);
        //    Assert.IsTrue(apiResponse.Body.Success);
        //    Assert.IsTrue(string.IsNullOrWhiteSpace(apiResponse.Body.Message));
        //}

        [TestMethod]
        public void TestMethodIntegration_convention_KO()
        {
            ConfigureController(HttpMethod.Get, "CheckUserEnabledToConvention");

            // Authenticate login & get token
            var respAuth = Authenticate(_userAuthDataEsecurity);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            var apiResponse = Controller.CheckUserEnabledToConvention(
                new UserEnabledConventionCheckRequest
                {
                    OwnerData = new OwnerData
                    {
                        Email = "test@test.com"
                    },
                    ConventionCode = "PRYSMIAN20",
                    ServiceTypeId = 1
                });

            Assert.IsTrue(apiResponse.Success);
            Assert.IsFalse(apiResponse.Body.Success);
            Assert.AreEqual("Convenzione non attiva", apiResponse.Body.Message);
        }
    }
}
