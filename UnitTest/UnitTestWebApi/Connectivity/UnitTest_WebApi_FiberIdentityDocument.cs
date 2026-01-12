using Aruba;
using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.WebApi.Connectivity.Controllers.IdentityDocument;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Net.Http;

namespace UnitTestWebApi.Connectivity
{
    [TestClass]
    public class UnitTest_WebApi_FiberIdentityDocument : UnitTest_WebApi_Base<FiberIdentityDocumentController>
    {
        [TestMethod]
        public void Test_GetSelfVerificationDocument_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetSelfVerificationDocument");

            // Authenticate login & get token
            var respAuth = Authenticate(new UserAuthData { CompanyCode = "ARUBA", Login = "login", Password = "password" });
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            string sessionId = "SessId-0-6546-4ebf-9df6-79382ece900e";

            // Call WebAPi
            var apiResponse = Controller.GetSelfVerificationDocument(sessionId);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_RequestSelfVerification_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "RequestSelfVerification");

            // Authenticate login & get token
            var respAuth = Authenticate(new UserAuthData { CompanyCode = "ARUBA", Login = "login", Password = "password" });
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var request = new FiberIdentityDocumentSelfVerificationRequest
            {
                SessionId = "SessId-0-6546-4ebf-9df6-79382ece900e",
                DocumentType = FiberServiceIdentityDocumentType.IdentityCard,
                DocumentNumber = new SecureString("1234567890"),
                IssueDate = new SecureString(DateTime.Today.AddYears(-5).ToString("yyyy-MM-dd")),
                ExpirationDate = new SecureString(DateTime.Today.AddYears(5).ToString("yyyy-MM-dd")),
                FirstName = new SecureString("John"),
                LastName = new SecureString("Smith"),
                PhoneNumber = new SecureString("+380000000000")
            };

            // Call WebAPi
            var apiResponse = Controller.RequestSelfVerification(request);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_CompleteSelfVerification_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "CompleteSelfVerification");

            // Authenticate login & get token
            var respAuth = Authenticate(new UserAuthData { CompanyCode = "ARUBA", Login = "login", Password = "password" });
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var request = new FiberIdentityDocumentSelfVerificationCompletionRequest
            {
                SessionId = "SessId-0-6546-4ebf-9df6-79382ece900e",
                VerificationId = "VeriId-0-6546-4ebf-9df6-79382ece900e",
                VerificationCode = new SecureString("123456")
            };

            // Call WebAPi
            var apiResponse = Controller.CompleteSelfVerification(request);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetServiceDocument_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetServiceDocument");

            // Authenticate login & get token
            var respAuth = Authenticate(new UserAuthData { CompanyCode = "ARUBA", Login = "login", Password = "password" });
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            int serviceId = 123456;

            // Call WebAPi
            var apiResponse = Controller.GetServiceDocument(serviceId);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }
    }
}
