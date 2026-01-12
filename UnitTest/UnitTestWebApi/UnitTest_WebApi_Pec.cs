////using System;
////using System.Collections.Generic;
////using System.Linq;
////using System.Net.Http;
////using System.Text;
////using System.Threading.Tasks;
////using Aruba.Business.DTO;
////using Aruba.WebApi.ESec.Controllers.Pec;
////using Microsoft.VisualStudio.TestTools.UnitTesting;

////namespace UnitTestWebApi
////{
////    [TestClass]
////    public class UnitTest_WebApi_Pec : UnitTest_WebApi_Base<PecController>
////    {
////        #region GetDomainCertifiability

////        [TestMethod]
////        public void TestGetDomainCertifiability_Certifiability_KO()
////        {
////            // Configure controller
////            ConfigureController(HttpMethod.Post, "GetDomainCertifiability");

////            // Authenticate login & get token
////            var respAuth = Authenticate(DefaultUserAuthData);
////            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

////            // Validate parameter
////            //var apiResponseValidate = ValidateParameter(apiRequest.Body);
////            //Assert.IsTrue(apiResponseValidate.Success, "Web api validation error: {0} - ({1})", apiResponseValidate.ResultMessage, apiResponseValidate.GetValidationResultSummaryInfoDetails());

////            // Call WebAPi
////            var apiResponse = Controller.GetDomainCertifiability("pec123123.it");
////            Assert.IsFalse(!apiResponse.Success && apiResponse.Body, "Web api error: {0}", apiResponse.ResultMessage);
////        }

////        [TestMethod]
////        public void TestGetDomainCertifiability_NotCertifiability_OK()
////        {
////            // Configure controller
////            ConfigureController(HttpMethod.Post, "GetDomainCertifiability");

////            // Authenticate login & get token
////            var respAuth = Authenticate(DefaultUserAuthData);
////            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

////            // Validate parameter
////            //var apiResponseValidate = ValidateParameter(apiRequest.Body);
////            //Assert.IsTrue(apiResponseValidate.Success, "Web api validation error: {0} - ({1})", apiResponseValidate.ResultMessage, apiResponseValidate.GetValidationResultSummaryInfoDetails());

////            // Call WebAPi
////            var apiResponse = Controller.GetDomainCertifiability("google.com");
////            Assert.IsTrue(apiResponse.Success && !apiResponse.Body, "Web api error: {0}", apiResponse.ResultMessage);
////        }

////        [TestMethod]
////        public void TestGetDomainCertifiability_NotCertifiability2_OK()
////        {
////            // Configure controller
////            ConfigureController(HttpMethod.Post, "GetDomainCertifiability");

////            // Authenticate login & get token
////            var respAuth = Authenticate(DefaultUserAuthData);
////            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

////            // Validate parameter
////            //var apiResponseValidate = ValidateParameter(apiRequest.Body);
////            //Assert.IsTrue(apiResponseValidate.Success, "Web api validation error: {0} - ({1})", apiResponseValidate.ResultMessage, apiResponseValidate.GetValidationResultSummaryInfoDetails());

////            // Call WebAPi
////            var apiResponse = Controller.GetDomainCertifiability("interia.com");
////            Assert.IsTrue(apiResponse.Success && !apiResponse.Body, "Web api error: {0}", apiResponse.ResultMessage);
////        }

////        [TestMethod]
////        public void TestGetDomainCertifiability_NotAvailable_Local_OK()
////        {
////            // Configure controller
////            ConfigureController(HttpMethod.Post, "GetDomainCertifiability");

////            // Authenticate login & get token
////            var respAuth = Authenticate(DefaultUserAuthData);
////            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

////            // Validate parameter
////            //var apiResponseValidate = ValidateParameter(apiRequest.Body);
////            //Assert.IsTrue(apiResponseValidate.Success, "Web api validation error: {0} - ({1})", apiResponseValidate.ResultMessage, apiResponseValidate.GetValidationResultSummaryInfoDetails());

////            // Call WebAPi
////            var apiResponse = Controller.GetDomainCertifiability("interia.com");
////            Assert.IsTrue(apiResponse.Success && !apiResponse.Body, "Web api error: {0}", apiResponse.ResultMessage);
////        }

////        #endregion

////        #region GetPECMailboxAvailability

////        [TestMethod]
////        public void TestGetPECMailboxAvailability_Avaialble_OK()
////        {
////            // Configure controller
////            ConfigureController(HttpMethod.Post, "GetPECMailboxAvailability");

////            // Authenticate login & get token
////            var respAuth = Authenticate(DefaultUserAuthData);
////            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

////            // Validate parameter
////            //var apiResponseValidate = ValidateParameter(apiRequest.Body);
////            //Assert.IsTrue(apiResponseValidate.Success, "Web api validation error: {0} - ({1})", apiResponseValidate.ResultMessage, apiResponseValidate.GetValidationResultSummaryInfoDetails());

////            // Call WebAPi
////            var apiResponse = Controller.GetPECMailboxAvailability("threeplicate123@pec.it");
////            Assert.IsTrue(apiResponse.Success && apiResponse.Body, "Web api error: {0}", apiResponse.ResultMessage);
////        }

////        [TestMethod]
////        public void TestGetPECMailboxAvailability_NotAvaialbleInArubaDelivery_OK()
////        {
////            // Configure controller
////            ConfigureController(HttpMethod.Post, "GetPECMailboxAvailability");

////            // Authenticate login & get token
////            var respAuth = Authenticate(DefaultUserAuthData);
////            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

////            // Validate parameter
////            //var apiResponseValidate = ValidateParameter(apiRequest.Body);
////            //Assert.IsTrue(apiResponseValidate.Success, "Web api validation error: {0} - ({1})", apiResponseValidate.ResultMessage, apiResponseValidate.GetValidationResultSummaryInfoDetails());

////            // Call WebAPi
////            var apiResponse = Controller.GetPECMailboxAvailability("srututu@gmail.com");
////            Assert.IsTrue(apiResponse.Success && !apiResponse.Body, "Web api error: {0}", apiResponse.ResultMessage);
////        }

////        [TestMethod]
////        public void TestGetPECMailboxAvailability_NotAvaialbleInWS_OK()
////        {
////            // Configure controller
////            ConfigureController(HttpMethod.Post, "GetPECMailboxAvailability");

////            // Authenticate login & get token
////            var respAuth = Authenticate(DefaultUserAuthData);
////            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

////            // Validate parameter
////            //var apiResponseValidate = ValidateParameter(apiRequest.Body);
////            //Assert.IsTrue(apiResponseValidate.Success, "Web api validation error: {0} - ({1})", apiResponseValidate.ResultMessage, apiResponseValidate.GetValidationResultSummaryInfoDetails());

////            // Call WebAPi
////            var apiResponse = Controller.GetPECMailboxAvailability("threeplicate@pec.it");
////            Assert.IsTrue(apiResponse.Success && !apiResponse.Body, "Web api error: {0}", apiResponse.ResultMessage);
////        }

////        [TestMethod]
////        public void TestGetPECMailboxAvailability_KO()
////        {
////            // Configure controller
////            ConfigureController(HttpMethod.Post, "GetPECMailboxAvailability");

////            // Authenticate login & get token
////            var respAuth = Authenticate(DefaultUserAuthData);
////            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

////            // Validate parameter
////            //var apiResponseValidate = ValidateParameter(apiRequest.Body);
////            //Assert.IsTrue(apiResponseValidate.Success, "Web api validation error: {0} - ({1})", apiResponseValidate.ResultMessage, apiResponseValidate.GetValidationResultSummaryInfoDetails());

////            // Call WebAPi
////            var apiResponse = Controller.GetPECMailboxAvailability("srututuasdasdadgmail.com");
////            Assert.IsFalse(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
////        }

////        #endregion

////        #region GetAllDomains

////        [TestMethod]
////        public void TestGetAllDomains_OK()
////        {
////            // Configure controller
////            ConfigureController(HttpMethod.Post, "GetDomains");

////            // Authenticate login & get token
////            var respAuth = Authenticate(DefaultUserAuthDataWebSolOperator);
////            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

////            // Validate parameter
////            //var apiResponseValidate = ValidateParameter(apiRequest.Body);
////            //Assert.IsTrue(apiResponseValidate.Success, "Web api validation error: {0} - ({1})", apiResponseValidate.ResultMessage, apiResponseValidate.GetValidationResultSummaryInfoDetails());

////            // Call WebAPi
////            var apiResponse = Controller.GetDomains("SC-0000000039");
////            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
////        }

////        [TestMethod]
////        public void TestGetAllDomains_CertifiedOnly_OK()
////        {
////            // Configure controller
////            ConfigureController(HttpMethod.Post, "GetDomains");

////            // Authenticate login & get token
////            var respAuth = Authenticate(DefaultUserAuthData);
////            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

////            // Validate parameter
////            //var apiResponseValidate = ValidateParameter(apiRequest.Body);
////            //Assert.IsTrue(apiResponseValidate.Success, "Web api validation error: {0} - ({1})", apiResponseValidate.ResultMessage, apiResponseValidate.GetValidationResultSummaryInfoDetails());

////            // Call WebAPi
////            var apiResponse = Controller.GetDomains("SC-0000000039", true);
////            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
////        }

////        [TestMethod]
////        public void TestGetDomainsFirstPage_OK()
////        {
////            // Configure controller
////            ConfigureController(HttpMethod.Post, "GetDomains");

////            // Authenticate login & get token
////            var respAuth = Authenticate(DefaultUserAuthData);
////            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

////            // Validate parameter
////            //var apiResponseValidate = ValidateParameter(apiRequest.Body);
////            //Assert.IsTrue(apiResponseValidate.Success, "Web api validation error: {0} - ({1})", apiResponseValidate.ResultMessage, apiResponseValidate.GetValidationResultSummaryInfoDetails());

////            // Call WebAPi
////            var apiResponse = Controller.GetDomains("SC-0000000039", false, 1, 10);
////            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
////        }

////        #endregion
////    }
////}
