using System;
using Aruba.WebApi.Delivery.Controllers.SslCertificate;
using Aruba.Business.DTO.Voucher;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Net.Http;
using System.Collections.Generic;
using Aruba.Business.DTO.SslCertificate;
using Aruba.Business.DTO.Enums;

namespace UnitTestWebApi
{
    [TestClass]
    public class UnitTest_WebApi_SSL : UnitTest_WebApi_Base<SslCertificateController>
    {

        [TestMethod]
        public void PostSslCertificateRenewBulkAsync()
        {

            // Configure controller
            ConfigureController(HttpMethod.Post, "PostSslCertificateRenewBulk");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest();

            // -------------------------------------------------------
            // PostSslCertificateRenewBulk

            var sslCertificateRenewBulk = new SslCertificateRenewBulk()
            {
                FromExpiresOnUtc = new DateTime(2020, 2, 20, 0, 0, 0, 0, 0),
                ToExpiresOnUtc = new DateTime(2020, 2, 27, 23, 59, 59, 0, 0),
                SslCertificateServiceStatus = SslCertificateServiceStatus.Generated,
                UserIns = "Test " + Guid.NewGuid(),
                SkipCustomerEmailNotification = true,
                SkipUpdateExpireDate = false,
                MaxCount = null,
                ReportEmailAddress = "g.baroncelli@fastcode.it"
            };

            var apiResponse = Controller.PostSslCertificateRenewBulkAsync(sslCertificateRenewBulk);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }


        [TestMethod]
        public void GetSslCertificateRenewBulkPreviewPaged()
        {

            // Configure controller
            ConfigureController(HttpMethod.Get, "GetSslCertificateRenewBulkPreviewPaged");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest();

            // -------------------------------------------------------
            // GetSslCertificateRenewBulkPreviewPaged
            //	04/06/2018 03:18:59	03/07/2019 17:05:50
            var apiResponse = Controller.GetSslCertificateRenewBulkPreviewPaged(
                new DateTime(2018, 6, 3, 3, 18, 59, 0, 0), //  null, //
                new DateTime(2018, 8, 3, 3, 18, 59, 0, 0), //  null, // 
               null, //new DateTime(2019, 6, 3, 10, 17, 4, 50, 0), // 
               null,  // new DateTime(2019, 8, 3, 10, 17, 6, 50, 0), // 
                null, // SslCertificateServiceStatus.Generated,
                null,
                 null,
                 null,
                 true,
                 0, 50);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void GetSslCertificateInstallationBulkPreviewPaged()
        {

            // Configure controller
            ConfigureController(HttpMethod.Get, "GetSslCertificateInstallationBulkPreviewPaged");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest();

            // -------------------------------------------------------
            // GetSslCertificateRenewBulkPreviewPaged
            //	04/06/2018 03:18:59	03/07/2019 17:05:50
            var apiResponse = Controller.GetSslCertificateInstallationBulkPreviewPaged(
                new DateTime(2020, 6, 1, 3, 18, 59, 0, 0),
               new DateTime(2020, 6, 3, 3, 18, 59, 0, 0), 
                SslCertificateInstallServiceStatus.ProvisioningError , 
                 SslCertificateInstallServiceHostingType.LinuxNew,
                "ProvisioningOnUtc",
                 true,
                 0, 50);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }
    }
}