using Aruba.WebApi.Office365.Controllers.Domain;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Net.Http;
using System.Linq;
using DTO = Aruba.Business.DTO;
using Aruba.Business.ReadModel.Enums;

namespace UnitTestWebApi
{
    [TestClass]
    public class UnitTest_WebApi_Office365Domain : UnitTest_WebApi_Base<DomainController>
    {
        [TestMethod]
        public void Test_CheckDomainLoginMatch_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "CheckDomainLoginMatch");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var domainName = "esattoridelletasse.com";
            var login = "2860687@aruba.it";

            // Call WebAPi
            var apiResponse = Controller.GetDomainBelongsToLogin(domainName, login);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_IsArubaDomain_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "IsArubaDomain");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var domainName = "esattoridelletasse.com";

            // Call WebAPi
            var apiResponse = Controller.GetBelongsToAruba(domainName);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_PutServiceDomain_VariantAruba_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Put, "PutServiceDomain");

            DefaultUserAuthData.Login = "1523860@aruba.it";
            DefaultUserAuthData.Password = "123aruba";

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var domain = new DTO.ChangeServiceDomain {
                AdminName = "admin",
                Variant = Office365DomainTypes.Second_Level_Custom_Aruba,
                ServiceId = 2300,                
                SubDomainName = "poty",
                DomainId = 3                
            };

            // Call WebAPi
            var apiResponse = Controller.PutServiceDomain(domain);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_IsDomainUseExternalDns_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "IsDomainUseExternalDns");

            DefaultUserAuthData.Login = "2860687@aruba.it";
            DefaultUserAuthData.Password = "123aruba";

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            string domain = "aruba.it";
            // Call WebAPi
            var apiResponse = Controller.IsDomainUseExternalDns(domain);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_PutServiceDomain_Validator_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Put, "PutServiceDomain");

            DefaultUserAuthData.Login = "1523860@aruba.it";
            //DefaultUserAuthData.Login = "2577130@aruba.it";
            DefaultUserAuthData.Password = "123aruba";

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var domain = new DTO.ChangeServiceDomain
            {
                ServiceId = 2568,
                Variant = Office365DomainTypes.Second_Level_Custom_Aruba_External_Dns,
                AdminName = "dskdsfds",
                DomainId = null,
                DomainName = "google.com",
                SubDomainName = null
            };
            var response = Controller.ValidateParameter(domain);
            Assert.IsTrue(response.Success, "Validator error: {0}", response.ResultMessage);


            domain = new DTO.ChangeServiceDomain
            {
                AdminName = "admin",
                Variant = Office365DomainTypes.Second_Level_Custom_Aruba,
                ServiceId = 2300,                
                DomainId = 1,
                DomainName = null
            };

            response = Controller.ValidateParameter(domain);
            Assert.IsTrue(response.Success, "Validator error: {0}", response.ResultMessage);

            domain = new DTO.ChangeServiceDomain
            {
                AdminName = "admin",
                Variant = Office365DomainTypes.Second_Level_Custom_Aruba,
                ServiceId = 2300,
                DomainId = null,
                DomainName = "prop.pl"
            };

            response = Controller.ValidateParameter(domain);
            Assert.IsTrue(response.Success, "Validator error: {0}", response.ResultMessage);

            domain = new DTO.ChangeServiceDomain
            {
                AdminName = "admin",
                Variant = Office365DomainTypes.Second_Level_Custom_Aruba,
                ServiceId = 2300,
                DomainId = 1,
                DomainName = "prop.pl"
            };

            response = Controller.ValidateParameter(domain);
            Assert.IsFalse(response.Success, "Validator error: {0}", response.ResultMessage);
            Assert.IsTrue(response.ValidationResultSummary.Details.FirstOrDefault(v => v.ErrorCodeID == 26) != null, "Validator error: {0}", response.ResultMessage);

            domain = new DTO.ChangeServiceDomain
            {
                AdminName = "admin",
                Variant = Office365DomainTypes.Second_Level_Custom_Aruba,
                ServiceId = 2300,
                DomainId = 0,
                DomainName = "prop.pl"
            };

            response = Controller.ValidateParameter(domain);
            Assert.IsFalse(response.Success, "Validator error: {0}", response.ResultMessage);
            Assert.IsTrue(response.ValidationResultSummary.Details.FirstOrDefault(v => v.ErrorCodeID == 26) != null, "Validator error: {0}", response.ResultMessage);

            domain = new DTO.ChangeServiceDomain
            {
                AdminName = null,
                Variant = Office365DomainTypes.Second_Level_Custom_Aruba,
                ServiceId = 2300,
                DomainId = 0,
                DomainName = "prop"
            };

            response = Controller.ValidateParameter(domain);
            Assert.IsFalse(response.Success, "Validator error: {0}", response.ResultMessage);
            Assert.IsTrue(response.ValidationResultSummary.Details.FirstOrDefault(v => v.ErrorCodeID == 26) != null, "Validator error: {0}", response.ResultMessage);


            domain = new DTO.ChangeServiceDomain
            {
                AdminName = "123456789abcdefgh123456789abcdefgh",
                Variant = Office365DomainTypes.Second_Level_Custom_Aruba,
                ServiceId = 2300,
                DomainId = null,
                DomainName = "prop.pl"
            };

            response = Controller.ValidateParameter(domain);
            Assert.IsFalse(response.Success, "Validator error: {0}", response.ResultMessage);
            Assert.IsTrue(response.ValidationResultSummary.Details.FirstOrDefault(v => v.ErrorCodeID == 25) != null, "Validator error: {0}", response.ResultMessage);


            domain = new DTO.ChangeServiceDomain
            {
                AdminName = "12345678#$9abcdefgh",
                Variant = Office365DomainTypes.Second_Level_Custom_Aruba,
                ServiceId = 2300,
                DomainId = null,
                DomainName = "prop.pl"
            };

            response = Controller.ValidateParameter(domain);
            Assert.IsFalse(response.Success, "Validator error: {0}", response.ResultMessage);
            Assert.IsTrue(response.ValidationResultSummary.Details.FirstOrDefault(v => v.ErrorCodeID == 25) != null, "Validator error: {0}", response.ResultMessage);


            domain = new DTO.ChangeServiceDomain
            {
                AdminName = "123456789abcdefgh",
                Variant = Office365DomainTypes.Third_Level_Aruba,
                ServiceId = 2300,
                DomainId = 1,
                SubDomainName = "localhost"
            };

            response = Controller.ValidateParameter(domain);
            Assert.IsFalse(response.Success, "Validator error: {0}", response.ResultMessage);
            Assert.IsTrue(response.ValidationResultSummary.Details.FirstOrDefault(v => v.ErrorCodeID == 24) != null, "Validator error: {0}", response.ResultMessage);

        }

        [TestMethod]
        public void Test_PutServiceDomain_VariantExternal_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Put, "PutServiceDomain");

            DefaultUserAuthData.Login = "1523860@aruba.it";
            DefaultUserAuthData.Password = "123aruba";

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var domain = new DTO.ChangeServiceDomain
            {
                AdminName = "admin",
                Variant = Office365DomainTypes.Second_Level_Custom_Aruba_External_Dns,
                ServiceId = 2300,
                DomainName = "poty.wp1.pl"
            };

            // Call WebAPi
            var apiResponse = Controller.PutServiceDomain(domain);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }
    }
}
