using Aruba.Business.DTO;
using Aruba.WebApi.Connectivity.Controllers.FiberCart;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;
using System.Net.Http;

namespace UnitTestWebApi
{
    [TestClass]
    public class UnitTest_WebApi_FiberCart : UnitTest_WebApi_Base<FiberCartController>
    {
        [TestMethod]
        public void Test_GetPurchaseContext_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetPurchaseContext");

            // Authenticate login & get token
            var respAuth = Authenticate(new UserAuthData { CompanyCode = "ARUBA", Login = "login", Password = "password" });
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var apiResponse = Controller.GetPurchaseContext(new FiberServicePurchaseContextRequest());

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }
    
        [TestMethod]
        public void Test_GetSavedOfferConfiguration_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetSavedOfferConfiguration");

            string configurationCode = "763ce750-799e-42dd-827d-9cc6ff9bffb7";

            // Call WebAPi
            var apiResponse = Controller.GetSavedOfferConfiguration(configurationCode);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_SaveOfferConfiguration_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "SaveOfferConfiguration");

            // Authenticate login & get token
            var respAuth = Authenticate(new UserAuthData { CompanyCode = "ARUBA", Login = "login", Password = "password" });
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var request = new FiberCartOfferConfigurationSaveRequest
            {
                ConfigurationEntries = new List<FiberCartOfferConfigurationSaveRequest.ConfigurationEntry>
                {
                    new FiberCartOfferConfigurationSaveRequest.ConfigurationEntry
                    {
                        Key = "Key_1",
                        Value = "Value_1"
                    },
                    new FiberCartOfferConfigurationSaveRequest.ConfigurationEntry
                    {
                        Key = "Key_2",
                        Value = "Value_2"
                    }
                },

                NotificationPhoneNumber = "000000000",
                NotificationEmailAddress = "test@test.it"
            };

            // Call WebAPi
            var apiResponse = Controller.SaveOfferConfiguration(request);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }
    }
}
