using System.Net.Http;
using Aruba.Business.ReadModel;
using Aruba.Workflow.WebApi.Controllers.Sales;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Aruba.Workflow.WebApi.Controllers.Payment;
using DTO = Aruba.Business.DTO;
using UnitTest.Common;
using System;
using Aruba.Business.DTO;
using System.Collections.Generic;
using System.IO;
using Aruba.WebApi.Delivery.Controllers.SslCertificate;
using System.Text;

namespace UnitTestWebApi
{
    [TestClass]
    public class UnitTest_WebApi_SSLCertificate : UnitTest_WebApi_Base<SslCertificateController>
    {


        [TestMethod]
        public void GetSslMonthlyReport_All()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetSslMonthlyReport");

            // Authenticate login & get token
            var respAuth = Authenticate(new UserAuthData
            {
                CompanyCode = "ARUBA",
                Login = "admin-cart@aruba.it",
                Password = "123aruba"
            });
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            //var apiRequest = GetDefaultApiRequest();

            // Call WebAPi
            var apiResponse = Controller.GetSslMonthlyReport("ARUBA", null, null);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }
      

        [TestMethod]
        public void GetSslMonthlyReport_Last_Two_Months()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetSslMonthlyReport");

            // Authenticate login & get token
            var respAuth = Authenticate(new UserAuthData 
            {
                 CompanyCode = "ARUBA",
                  Login = "admin-cart@aruba.it",
                   Password = "123aruba"
            });
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            //var apiRequest = GetDefaultApiRequest();

            // Call WebAPi
            var apiResponse = Controller.GetSslMonthlyReport("ARUBA", DateTime.Now.AddMonths(-2).Date, DateTime.Now.Date.AddDays(1).Subtract(new TimeSpan(1)));

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }


        [TestMethod]
        public void PostSslCertificateGeneration()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "PostSslCertificateGeneration");

            // Authenticate login & get token
            var respAuth = Authenticate(new UserAuthData
            {
                CompanyCode = "ARUBA",
                Login = "admin-cart@aruba.it",
                Password = "123aruba"
            });
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            //var apiRequest = GetDefaultApiRequest();

            var domainName_Random = RandomString(8)  + ".com";

            // Call WebAPi
            var apiResponse = Controller.PostSslCertificateGeneration(new DTO.SslCertificate.SslCertificateGeneration
            {
                CompanyCode = "ARUBA",
                CustomerCode = "1400414",
                DomainName = domainName_Random,
                Installations = new DTO.SslCertificate.SslCertificateGeneration.Installation[]
                {
                    new DTO.SslCertificate.SslCertificateGeneration.Installation 
                    {
                        DomainName = "www." + domainName_Random,
                        HostingType = DTO.Enums.SslCertificateInstallServiceHostingType.Windows,
                    },
                    new DTO.SslCertificate.SslCertificateGeneration.Installation 
                    {
                        DomainName = "lnx." + domainName_Random,
                        HostingType = DTO.Enums.SslCertificateInstallServiceHostingType.Windows,
                    },
                    new DTO.SslCertificate.SslCertificateGeneration.Installation 
                    {
                        DomainName = "tl-win." + domainName_Random ,
                        HostingType = DTO.Enums.SslCertificateInstallServiceHostingType.Windows,
                    },
                    new DTO.SslCertificate.SslCertificateGeneration.Installation 
                    {
                        DomainName = "tl-lnx." + domainName_Random,
                        HostingType = DTO.Enums.SslCertificateInstallServiceHostingType.Linux,
                    }
                }
            });

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        internal static string RandomString(int size)
        {
            var random = new Random();
            var builder = new StringBuilder();
            char ch;

            for (int i = 0; i < size; i++)
            {
                ch = Convert.ToChar(Convert.ToInt32(Math.Floor(26 * random.NextDouble() + 65)));
                builder.Append(ch);
            }

            return builder.ToString();
        }
    }
}