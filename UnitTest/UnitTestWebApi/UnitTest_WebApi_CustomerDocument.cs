using System.Collections.Generic;
using Aruba;
using Aruba.Workflow.WebApi.Entities;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Net.Http;
using UnitTest.Common;
using Aruba.Workflow.WebApi.Controllers.Customer;
using DTO = Aruba.Business.DTO;
using System;
using System.IO;
using Aruba.Business.DTO;
using Aruba.Business.ReadModel.Enums;

namespace UnitTestWebApi
{
    [TestClass]
    public class UnitTest_WebApi_CustomerDocument : UnitTest_WebApi_Base<CustomerDocumentController>
    {

        [TestMethod]
        public void GET_CustomerDocuments_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetCustomerDocuments");

            DefaultUserAuthData.Login = "admin-intranet@aruba.it";
            DefaultUserAuthData.Password = "123Aruba";
            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            //var respAuth = Authenticate(DefaultLoginWebSol, DefaultPasswordWebSol, DefaultCompanyIDWebSol, DefaultContextUserNameWebSol, DefaultRequiredRoleWebSol);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest();

            // Call WebAPi
            var apiResponse = Controller.GetCustomerDocuments(conservationStatus: Aruba.Business.ReadModel.Enums.CustomerDocumentConservationStatus.Preserved, MISEStatus: Aruba.Business.ReadModel.Enums.CustomerDocumentMISEStatus.MissingDocument);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void GET_CustomerDocumentAttachment_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetCustomerDocumentAttachment");

            DefaultUserAuthData.Login = "admin-intranet@aruba.it";
            DefaultUserAuthData.Password = "123Aruba";
            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            //var respAuth = Authenticate(DefaultLoginWebSol, DefaultPasswordWebSol, DefaultCompanyIDWebSol, DefaultContextUserNameWebSol, DefaultRequiredRoleWebSol);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest();

            var customerDocumentId = 414;
            var customerDocumentFileId = 455;
            var username = "operator";

            // Call WebAPi
            var apiResponse = Controller.GetCustomerDocumentAttachment(customerDocumentId, customerDocumentFileId, username);
            File.WriteAllBytes(@"c:\tmp\re1.png", apiResponse.Body.Content.GetClearValue());
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void GET_CustomerDocumentById_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetCustomerDocumentById");

            DefaultUserAuthData.Login = "admin-intranet@aruba.it";
            DefaultUserAuthData.Password = "123Aruba";
            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            //var respAuth = Authenticate(DefaultLoginWebSol, DefaultPasswordWebSol, DefaultCompanyIDWebSol, DefaultContextUserNameWebSol, DefaultRequiredRoleWebSol);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest();

            var customerDocumentId = 345;
            var username = "operator";

            // Call WebAPi
            var apiResponse = Controller.GetCustomerDocumentById(customerDocumentId, username);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void GET_CustomerDocumentStatus_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetCustomerDocumentStatus");

            DefaultUserAuthData.Login = "admin-intranet@aruba.it";
            DefaultUserAuthData.Password = "123Aruba";
            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            //var respAuth = Authenticate(DefaultLoginWebSol, DefaultPasswordWebSol, DefaultCompanyIDWebSol, DefaultContextUserNameWebSol, DefaultRequiredRoleWebSol);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest();

            var customerDocumentId = 235;
            var username = "operator";

            // Call WebAPi
            var apiResponse = Controller.GetCustomerDocumentStatus(customerDocumentId, null, username);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void GET_CustomerDocument_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetCustomerDocument");

            DefaultUserAuthData.Login = "10769249@aruba.it";
            DefaultUserAuthData.Password = "123456Aruba!";
            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            //var respAuth = Authenticate(DefaultLoginWebSol, DefaultPasswordWebSol, DefaultCompanyIDWebSol, DefaultContextUserNameWebSol, DefaultRequiredRoleWebSol);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest();

            var serviceId = 2215421;
            var serviceType = ServiceType.Fiber;
            
            // Call WebAPi
            var apiResponse = Controller.GetCustomerDocumentByServiceId(serviceId, serviceType);            
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void POST_CreateCustomerDocument_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "PostCustomerDocument");

            DefaultUserAuthData.Login = "10766666@aruba.it";
            DefaultUserAuthData.Password = "123aruba";
            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            //var respAuth = Authenticate(DefaultLoginWebSol, DefaultPasswordWebSol, DefaultCompanyIDWebSol, DefaultContextUserNameWebSol, DefaultRequiredRoleWebSol);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest();

            CreateCustomerDocumentRequest request = new CreateCustomerDocumentRequest
            {
                DocumentType = DTO.Enums.CustomerDocumentType.DrivingLicense,                
                ExpiringDate = DateTime.UtcNow.AddDays(9),
                IssueDate = new SecureString(DateTime.UtcNow.AddDays(-11).ToString("yyyy'-'MM'-'dd'T'HH':'mm':'ss'.'fff'Z'")),
                IssuingBody = new SecureString("sdfsdffsdfsdfds"),
                Number = new SecureString("sdfsdffsdfsdfds"),
                Name = new SecureString("Test"),
                Surname = new SecureString("Test"),
                ServiceType = DTO.Enums.ServiceType.Fiber
            };

            // Call WebAPi
            var apiResponse = Controller.PostCustomerDocument(request);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void GET_GetPDDByCustomerDocumentId_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetConservationDocumentPDD");

            DefaultUserAuthData.Login = "admin-intranet@aruba.it";
            DefaultUserAuthData.Password = "123Aruba";
            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            //var respAuth = Authenticate(DefaultLoginWebSol, DefaultPasswordWebSol, DefaultCompanyIDWebSol, DefaultContextUserNameWebSol, DefaultRequiredRoleWebSol);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest();

            var customerDocumentId = 1329;
            var operatorName = "operator";

            // Call WebAPi
            var apiResponse = Controller.GetConservationDocumentPDD(customerDocumentId, operatorName);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void GET_CustomerControl_Report_Documents_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetCustomerDocumentsControlReport");

            DefaultUserAuthData.Login = "admin-intranet@aruba.it";
            DefaultUserAuthData.Password = "123Aruba";
            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest();
            var initDate = new DateTime(2021, 5, 1);
            var endDate = new DateTime(2021, 6, 1);

            // Call WebAPi
            var apiResponse = Controller.GetCustomerDocumentsControlReport(initDate, endDate);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }
    }
}