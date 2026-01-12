using System.Net.Http;
using Aruba.Workflow.WebApi.Controllers.Sales;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestWebApi
{
    [TestClass]
    public class UnitTest_WebApi_Sales : UnitTest_WebApi_Base<SalesController>
    {
        [TestMethod]
        public void TestGetCatalogProducts_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetCatalogProducts");

            // Authenticate login and get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            var apiResponse = Controller.GetCatalogProducts("4");
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void TestGetCatalog_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetCatalog");

            // Authenticate login and get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            var apiResponse = Controller.GetCatalog(null, "Aruba", "SPID");
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void TestGetCatalogWithProductsOfGetServerDetail_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetCatalog");

            // Authenticate login and get token
            var respAuth = Authenticate(DefaultUserAuthDataWebSolOperator);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            //Emulate a call of GetServerDetail ()
            string lstProd = "TS1,BASIC2_2,BF2bis-OLD,OSW1,DB1";

            // Call WebAPI
            var apiResponse = Controller.GetCatalog(null, "Aruba", "DED-SRV", lstProd);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }


        [TestMethod]
        public void GET_CURRENCIES_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetCurrencies");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest();

            // Call WebAPi
            var apiResponse = Controller.GetCurrencies();
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void TEST_GET_VATRATE_FOR_CUSTOMER_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetVatRateForCustomer");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest();

            // Call WebAPi
            var apiResponse = Controller.GetVatRateForCustomer();
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void GetVatRateForCustomerAdmin_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetVatRateForCustomerAdmin");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest();

            // Call WebAPi
            int customerCode = 1;
            var apiResponse = Controller.GetVatRateForCustomerAdmin(customerCode);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void GetProductPriceModified_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetProductPriceModified");

            // Authenticate login & get token
            var userData = DefaultUserAuthData;
            userData.Login = "admin-cart@aruba.it";
            var respAuth = Authenticate(userData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var apiResponse = Controller.GetProductPriceModified(
                brandCode: "Aruba",
                categoryCode: "MSO365",
                parentProductCode: null,
                price: 4.99M,
                pricingType: 3,
                productCode: "MSO365-ESS",
                quantity: 1);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void GetPriceListDiscounts_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetPriceListDiscounts");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            string brandCode = "Aruba";
            string priceListCode = "CONNECTIVITY_22A";

            // Call WebAPi
            var apiResponse = Controller.GetPriceListDiscounts(brandCode, priceListCode);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }
    }
}