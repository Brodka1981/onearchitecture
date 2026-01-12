using Aruba.ServiceReferences;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnitTest.Common
{
    [TestClass]
    public class ServiceManagerTests
    {
        ServiceManager serviceManager;
        [TestInitialize]
        public void TestInitialize()
        {
            serviceManager = new ServiceManager();
        }
        [TestMethod]
        public void TestAnAgraficaService_OK()
        {
            var anagraficaService = serviceManager.GetAnagraficaService();
            var anagraficaResult = anagraficaService.GetAnagraficaByIDAnagrafica(10843396);
            Assert.IsTrue(anagraficaResult.Success);
        }

        //[TestMethod]
        //public void TestLoginService_OK()
        //{
        //    var loginSoapClient = serviceManager.GetLoginService();
        //    var loginResult = loginSoapClient.GeneratePassword();
        //    Assert.IsTrue(loginResult.Success);
        //}

        [TestMethod]
        public void TestPrivacyService_OK()
        {
            var privacySoapClient = serviceManager.GetPrivacyService();
            var privacyResult = privacySoapClient.HasApproval("test@test.te");
            Assert.IsTrue(privacyResult.Success);
        }

        [TestMethod]
        public void TestAddebitiService_OK()
        {
            var addebitiSoapClient = serviceManager.GetAddebitiService();
            var addebitiResult = addebitiSoapClient.GetServiceByCard(1, 1, 1);
            Assert.IsTrue(addebitiResult.Success);
        }

        [TestMethod]
        public void TestGDPRService_OK()
        {
            var gdprSoapClient = serviceManager.GetGDPRService();
            var gdprResult = gdprSoapClient.GetContracts("IT-it", "SD");
            Assert.IsTrue(gdprResult.Success);
        }

        [TestMethod]
        public void TestCloudComputingService_OK()
        {
            var cloudComputingSoapClient = serviceManager.GetCloudComputingService();
            var cloudComputingResult = cloudComputingSoapClient.GetCloudCoupon("E3LB3D2PTD");
            Assert.IsTrue(cloudComputingResult.Success);
        }

        [TestMethod]
        public void TestDomainProviderService_OK()
        {
            var domainProviderSoapClient = serviceManager.GetDomainProviderService();
            var domainProviderResult = domainProviderSoapClient.BelongsToAruba("landscapeeurope.org");
            Assert.IsTrue(domainProviderResult.Success);
        }

        [TestMethod]
        public void TestServerDedicatiService_OK()
        {
            var serverDedicatiSoapClient = serviceManager.GetServerDedicatiService();
            var serverDedicatiResult = serverDedicatiSoapClient.GetGroupTypeList();
            Assert.IsTrue(serverDedicatiResult.Success);
        }

        [TestMethod]
        public void TestCommonService_OK()
        {
            var commonSoapClient = serviceManager.GetCommonService();
            var commonResult = commonSoapClient.GetVatRate();
            Assert.IsTrue(commonResult.Success);
        }

        [TestMethod]
        public void TestPECService_OK()
        {
            var pecSoapClient = serviceManager.GetPECService();
            var commonResult = pecSoapClient.GetDllVersion();
            Assert.IsTrue(commonResult.Success);
        }

        [TestMethod]
        public void TestGestionePagamentiService_OK()
        {
            var gestionePagamentiSoapClient = serviceManager.GetGestionePagamentiService();
            var commonResult = gestionePagamentiSoapClient.Get_Mail_Cliente("87121619", "");
            Assert.IsTrue(commonResult.ErrorNumber == "0");
        }
    }
}
