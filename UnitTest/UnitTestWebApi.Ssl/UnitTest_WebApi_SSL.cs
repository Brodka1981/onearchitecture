using Aruba.Business.DTO.SslCertificate;
using Aruba.Managment.DAL.ReadDAL;
using Aruba.WebApi.Delivery.Controllers.SslCertificate;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using UnitTest.Common;

namespace UnitTestWebApi
{
    [TestClass]
    public class UnitTest_WebApi_Delivery : UnitTest_WebApi_Base<SslCertificateController>
    {
        [TestMethod]
        public void Test_GetSslCertificate_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetSslCertificateStored");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var apiResponse = Controller.GetSslCertificateStored("testbasekitssl2.com");
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetSslCertificateService_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetSslCertificateService");

            //Parameters
            var serviceId = 52;

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var apiResponse = Controller.GetSslCertificateService(serviceId);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetSslCertificateService_IncludeAborted_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetSslCertificateService");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            //Parameters
            var serviceId = 52;
            var includeAborted = true;

            // Call WebAPi
            var apiResponse = Controller.GetSslCertificateService(serviceId, includeAborted);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetSslCertificateServicesByDomainName_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetSslCertificateServicesByDomainName");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            //Parameters
            var domainName = "foxarubadrivecheck3092925.com";

            // Call WebAPi
            var apiResponse = Controller.GetSslCertificateServicesByDomainName(domainName);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetSslCertificateInstallServices_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetSslCertificateInstallServices");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            //Parameters
            int? serviceId = null;
            var parentServiceId = 5323;

            // Call WebAPi
            var apiResponse = Controller.GetSslCertificateInstallServices(serviceId, parentServiceId);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetSslMonthlyReport_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetSslMonthlyReport");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            //Parameters
            var companyCode = "ARUBA";
            var utcMin = DateTime.Now.AddMonths(-2);
            var utcMax = DateTime.Now.AddDays(30);

            // Call WebAPi
            var apiResponse = Controller.GetSslMonthlyReport(companyCode, utcMin, utcMax);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetSslInstallationsOnDomain_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetSslInstallationsOnDomain");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            //Parameters
            var domainName = "saladonati.it";

            // Call WebAPi
            var apiResponse = Controller.GetSslInstallationsOnDomain(domainName);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetSslCertificateGeneratedOnDomain_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetSslCertificateGeneratedOnDomain");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            //Parameters
            var utcMin = DateTime.Now.AddMonths(-2);
            var utcMax = DateTime.Now.AddDays(30);

            // Call WebAPi
            var apiResponse = Controller.GetSslCertificateGeneratedOnDomain(utcMin, utcMax);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetSslCertificateInstalledReport_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetSslCertificateInstalledReport");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            //Parameters
            var utcMin = DateTime.Now.AddMonths(-2);
            var utcMax = DateTime.Now.AddDays(30);

            // Call WebAPi
            var apiResponse = Controller.GetSslCertificateInstalledReport(utcMin, utcMax);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetSslReportInstalledByProduct_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetSslReportInstalledByProduct");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            //Parameters
            var utcMin = DateTime.Now.AddMonths(-2);
            var utcMax = DateTime.Now.AddDays(30);

            // Call WebAPi
            var apiResponse = Controller.GetSslReportInstalledByProduct(utcMin, utcMax);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetSslCertificateNotes_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetSslCertificateNotes");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            //Parameters
            var serviceID = 255;
            var serviceInstallIds = "1,2,3,5";
            var pageIndex = 0;
            var pageSize = 1000;

            // Call WebAPi
            var apiResponse = Controller.GetSslCertificateNotes(serviceID, serviceInstallIds, pageIndex, pageSize);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetSslCertificateServiceHistory_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetSslCertificateServiceHistory");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            //Parameters
            var serviceID = 1000;
            var pageIndex = 0;
            var pageSize = 1000;

            // Call WebAPi
            var apiResponse = Controller.GetSslCertificateServiceHistory(serviceID, pageIndex, pageSize);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetSslCertificateInstallServicesHistory_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetSslCertificateInstallServicesHistory");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            //Parameters
            var parentServiceID = 1000;
            var pageIndex = 0;
            var pageSize = 1000;

            // Call WebAPi
            var apiResponse = Controller.GetSslCertificateInstallServicesHistory(parentServiceID, pageIndex, pageSize);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetSslCertificateServicesWithItemSearch_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetSslCertificateServicesWithItemSearch");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            //Parameters
            var companyCode = "ARUBA";
            string domainName = null;
            var generatingUtcMin = new Nullable<DateTime>();
            var generatingUtcMax = new Nullable<DateTime>();
            var generatedUtcMin = new Nullable<DateTime>();
            var generatedUtcMax = new Nullable<DateTime>();
            var disableUtcMin = new Nullable<DateTime>();
            var disableUtcMax = new Nullable<DateTime>();
            string generatingBy = null;
            var sslCertificateServiceStatusID = new Nullable<int>();
            var currentPage = 0;
            var pageSize = 1000;

            // Call WebAPi
            var apiResponse = Controller.GetSslCertificateServicesWithItemSearch(companyCode,
                domainName,
                generatingUtcMin,
                generatingUtcMax,
                generatedUtcMin,
                generatedUtcMax,
                disableUtcMin,
                disableUtcMax,
                generatingBy,
                sslCertificateServiceStatusID,
                currentPage,
                pageSize);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetSslCertificateServicesReport_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetSslCertificateServicesReport");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            //Parameters
            var companyCode = "ARUBA";
            var generatingDateMin = new Nullable<DateTime>();
            var generatingDateMax = new Nullable<DateTime>();
            string sslCertificateServiceStatusesList = null;
            var currentPage = 0;
            var pageSize = 1000;

            // Call WebAPi
            var apiResponse = Controller.GetSslCertificateServicesReport(companyCode, generatingDateMin, generatingDateMax, sslCertificateServiceStatusesList, currentPage, pageSize);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetSslCertificateStored_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetSslCertificateStored");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            //Parameters
            var domainName = "saladonati.it";

            // Call WebAPi
            var apiResponse = Controller.GetSslCertificateStored(domainName);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void PostSslCertificateInstallationBulkFromFileAsync_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "PostSslCertificateInstallationBulkFromFileAsync");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            //Parameters
            var sslCertificateInstallationBulkFromFile = new SslCertificateInstallationBulkFromFile()
            {
                DomainsNames = new string[]
                {
                    "experisflaziosite17102024.com",
                    "tl-1.giorgio-fastcode-20200506-1.eu"
                },
                SkipCustomerEmailNotification = false,
                UserIns = "Test " + Guid.NewGuid()
            };

            // Call WebAPi
            var apiResponse = Controller.PostSslCertificateInstallationBulkFromFileAsync(sslCertificateInstallationBulkFromFile);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void PostSslCertificateInstallationConversion_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "PostSslCertificateInstallationConversion");

            // Authenticate login & get token
            var respAuth = Authenticate(new Aruba.Business.DTO.UserAuthData
            {
                Login = "4345472@aruba.it",
                Password = DefaultPassword,
                CompanyCode = DefaultCompanyCode,
            });

            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var domainName_Install = "staging.giorgio-fastcode-20200316-1.com";

            //Parameters
            var sslCertificateInstallationConversion = new SslCertificateInstallationConversion()
            {
                ServiceID_Install = 2192430,
                DomainName_Install = domainName_Install + ".",
                Notes = "Test " + Guid.NewGuid(),
                UserIns = "Test " + Guid.NewGuid(),
            };

            // Call WebAPi
            var apiResponse = Controller.PostSslCertificateInstallationConversion(sslCertificateInstallationConversion);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void PostSslCertificateRenewBulkFromFileAsync_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "PostSslCertificatesRenewBulkFromFileAsync");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            //Parameters
            var sslCertificatesRenewBulkFromFile = new SslCertificatesRenewBulkFromFile()
            {
                DomainsNames = new string[]
                {
                    "giorgio-fastcode-20200124-1.com",
                },
                SkipUpdateExpireDate = false,
                SkipCustomerEmailNotification = true,
                UserIns = "Test " + Guid.NewGuid()
            };

            // Call WebAPi
            var apiResponse = Controller.PostSslCertificatesRenewBulkFromFileAsync(sslCertificatesRenewBulkFromFile);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

    }
}
