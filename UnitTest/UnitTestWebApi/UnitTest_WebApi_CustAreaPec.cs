using Aruba.WebApi.CustAreaPec.Controllers;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Net.Http;

namespace UnitTestWebApi
{
    [TestClass]
    public class UnitTest_WebApi_CustAreaPec : UnitTest_WebApi_Base<SpidController>
    {
        private Aruba.Business.DTO.UserAuthData GetInfrastructureAdminUser()
        {
            return GetUser("admin-custarea@aruba.it");
        }

        private Aruba.Business.DTO.UserAuthData GetEsecurityUser()
        {
            return GetUser("admin-esecurity@aruba.it");            
        }

        private Aruba.Business.DTO.UserAuthData GetUser(string userLogin)
        {
            return new Aruba.Business.DTO.UserAuthData()
            {
                Login = userLogin,
                Password = "123aruba",
                //Password = "123aruba",
                CompanyCode = "ARUBA",
                RequiredBrandCodes = DefaultRequiredBrandCodes,
                RequiredSubjectTypes = DefaultRequiredSubjectTypes,
                RequiredRoles = DefaultRequiredRoles,
            };
        }

        [TestMethod]
        public void CheckInfrastructureAdminUser_Auth_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetSpidService");

            // Authenticate login & get token
            var respAuth = Authenticate(GetInfrastructureAdminUser());
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var apiResponse = Controller.GetSpidService(6048207); //6479869 per SubConservation
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void GetSpidServiceAggregateInfo_test()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetSpidServiceAggregateInfo");
            // Authenticate login & get token
            var respAuth = Authenticate(GetInfrastructureAdminUser());
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi attivo
            var customerId = 10847573;//10847062;
            var login = "10769283@aruba.it";//10847062;

            var apiResponse = Controller.GetSpidServiceAggregateInfo(customerId,login);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);

        }

        //[TestMethod]
        //public void GetSpidInfoByFiscalCode_test()
        //{
        //    // Configure controller
        //    ConfigureController(HttpMethod.Get, "GetSpidInfoByFiscalCode");
        //    // Authenticate login & get token
        //    var respAuth = Authenticate(GetInfrastructureAdminUser());
        //    Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

        //    // CF FUNZIONANTI BTTLCU83H27C745H GBLRCR94D14Z133G AAAMRZ65A17H501S
        //    var result = Controller.GetSpidInfoByFiscalCode("BTTLCU83H27C745H");
        //    Assert.IsNotNull(result);
        //    Assert.IsTrue(result.Body.Count >= 1);

        //}

        [TestMethod]
        public void GetSpidServiceStatus_test()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetSpidServiceStatus");

            // Authenticate login & get token
            //var respAuth = Authenticate(GetInfrastructureAdminUser());
            //Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi attivo

            var apiResponse = Controller.GetSpidServiceStatus(2213496); 

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void CheckCancelUnpaidSpidOrder()
        {
            // Configure controller
            ConfigureController(HttpMethod.Put, "PutCancelUnpaidOrder");

            // Authenticate login & get token
            var respAuth = Authenticate(GetInfrastructureAdminUser());
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi attiva
            var apiResponse = Controller.PutCancelUnpaidOrder(53792638);
            Assert.IsTrue(apiResponse.Success, "Web Api error:", apiResponse.ResultMessage);
        }

    }

    [TestClass]
    public class UnitTest_WebApi_CustAreaPec_SubConservation : UnitTest_WebApi_Base<SubConservationController>
    {
        private Aruba.Business.DTO.UserAuthData GetInfrastructureAdminUser()
        {
            return new Aruba.Business.DTO.UserAuthData()
            {
                Login = "admin-custarea@aruba.it",
                Password = "123aruba",
                CompanyCode = "ARUBA",
                RequiredBrandCodes = DefaultRequiredBrandCodes,
                RequiredSubjectTypes = DefaultRequiredSubjectTypes,
                RequiredRoles = DefaultRequiredRoles,
            };
        }

        [TestMethod]
        public void CheckGetDocFlyPanelUrl_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetDocFlyPanelUrl");

            // Authenticate login & get token
            var respAuth = Authenticate(GetInfrastructureAdminUser());
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var apiResponse = Controller.GetDocFlyPanelUrl(10849246);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }
    }
}
