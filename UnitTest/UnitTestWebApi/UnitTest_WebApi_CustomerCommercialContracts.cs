using System.Net.Http;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Aruba.WebApi.CustArea.Controllers.CommercialContract;
using Aruba.Business.DTO;

namespace UnitTestWebApi
{
    [TestClass]
    public class UnitTest_WebApi_CustomerCommercialContracts : UnitTest_WebApi_Base<CustomerCommercialContractController>
    {
        [TestMethod]
        public void Test_GetCommercialContracts_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetCommercialContracts");
            DefaultUserAuthData.Login = "24884@aruba.it";
            DefaultUserAuthData.Password = "123aruba";
            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            var apiResponse = Controller.GetCommercialContracts("24884@aruba.it", 20, 1);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetCommercialContract_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetCommercialContract");

            DefaultUserAuthData.Login = "10775458@aruba.it";
            DefaultUserAuthData.Password = "B:kd(u{7cZ";
            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            var contractId = 1497;
            var apiResponse = Controller.GetCommercialContract(contractId);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_PutCommercialContractAutomaticRenewal_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Put, "PutCommercialContractAutomaticRenewal");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            // Call WebAPI
            var autoRenewal = new CommercialContractAutomaticRenewal
            {
                ContractId = 61,
                IsAutomaticRenewalEnabled = false
            };

            var apiResponse = Controller.PutCommercialContractAutomaticRenewal(autoRenewal);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetFlexibleCommercialContracts_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetFlexibleCommercialContracts");
            DefaultUserAuthData.Login = "10766281@aruba.it";
            DefaultUserAuthData.Password = "123aruba";
            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            var apiResponse = Controller.GetFlexibleCommercialContracts(20, 1);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetFlexibleCommercialContract_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetFlexibleCommercialContract");

            DefaultUserAuthData.Login = "10771089@aruba.it";
            DefaultUserAuthData.Password = "12345678Ab!.";
            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            var contractId = 54;
            var apiResponse = Controller.GetFlexibleCommercialContract(contractId);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetFlexibleCommercialContractProductSheets_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetFlexibleCommercialContractProductSheets");

            DefaultUserAuthData.Login = "10771089@aruba.it";
            DefaultUserAuthData.Password = "12345678Ab!.";
            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            var langCode = "IT";
            var apiResponse = Controller.GetFlexibleCommercialContractProductSheets(langCode, 5, 2, "FileName", "DESC");
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetFlexibleCommercialContractProductSheetContent_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetFlexibleCommercialContractProductSheetContent");

            DefaultUserAuthData.Login = "10766281@aruba.it";
            DefaultUserAuthData.Password = "123aruba";
            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            var fileName = "IT_Enterprise_Actalis_Condizioni_FornituraServizi_Firma Elettronica v.2.0.pdf";
            var objectId = "KSHQ59_GE8EdCNrJGKAVvy5TiGH2m5XTCBOEBLUmPgg";
            var apiResponse = Controller.GetFlexibleCommercialContractProductSheetContent(fileName, objectId);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetCustomerCommercialContractDocuments_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetCustomerCommercialContractDocuments");
            DefaultUserAuthData.Login = "24884@aruba.it";
            DefaultUserAuthData.Password = "123aruba";
            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            var apiResponse = Controller.GetCustomerCommercialContractDocuments(2007);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }
    }
}