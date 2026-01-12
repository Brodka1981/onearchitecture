using Microsoft.VisualStudio.TestTools.UnitTesting;
using Aruba.WebApi.Office365.Controllers.DNSLookup;
using System.Net.Http;

namespace UnitTestWebApi
{
    [TestClass]
    public class UnitTest_WebApi_DNSLookup : UnitTest_WebApi_Base<DNSLookupController>
    {
        [TestMethod]
        public void Get()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "Get");

            // Authenticate login & get token
            var respAuth = Authenticate( DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest();
            
            // Call WebAPi
            var apiResponse = Controller.Get("fsadfsdfsdfsd234567.myoffice.it");
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
            Assert.IsTrue(apiResponse.Body, "Web api not in error: {0}", "Body must be KO ");


            ////////////////////////////////////////////////////////////////////////////////
            apiResponse = Controller.Get("serverdedicati.aruba.it");
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
            Assert.IsTrue(apiResponse.Body, "Web api error: {0}", "Body must be OK ");

            apiResponse = Controller.Get("www.microsoft.it");
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
            Assert.IsTrue(apiResponse.Body, "Web api error: {0}", "Body must be OK ");

            apiResponse = Controller.Get("office.it");
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
            Assert.IsTrue(apiResponse.Body, "Web api error: {0}", "Body must be OK ");

            apiResponse = Controller.Get("giulianodoni.office.it");
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
            Assert.IsTrue(apiResponse.Body, "Web api error: {0}", "Body must be KO ");

            apiResponse = Controller.Get("giulianodoni.office.it");
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
            Assert.IsTrue(apiResponse.Body, "Web api error: {0}", "Body must be KO ");

            apiResponse = Controller.Get("giulianodoni.office.it");
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
            Assert.IsTrue(apiResponse.Body, "Web api error: {0}", "Body must be KO ");

            apiResponse = Controller.Get("giulianodoni.office.it");
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
            Assert.IsTrue(apiResponse.Body, "Web api error: {0}", "Body must be KO ");

            apiResponse = Controller.Get("giulianodoni.office.it");
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
            Assert.IsTrue(apiResponse.Body, "Web api error: {0}", "Body must be KO ");

            apiResponse = Controller.Get("giulianodoni.office.it");
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
            Assert.IsTrue(apiResponse.Body, "Web api error: {0}", "Body must be KO ");

            apiResponse = Controller.Get("giulianodoni.office.it");
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
            Assert.IsTrue(apiResponse.Body, "Web api error: {0}", "Body must be KO ");

            apiResponse = Controller.Get("falseaddressihopeoffice.it");
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
            Assert.IsTrue(!apiResponse.Body, "Web api error: {0}", "Body must be KO ");

            apiResponse = Controller.Get("falseaddressihope.office.it");
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
            Assert.IsTrue(!apiResponse.Body, "Web api error: {0}", "Body must be KO ");

            apiResponse = Controller.Get("falseaddressihope.office.it");
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
            Assert.IsTrue(!apiResponse.Body, "Web api error: {0}", "Body must be KO ");

            apiResponse = Controller.Get("falseaddressihope.office.it");
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
            Assert.IsTrue(!apiResponse.Body, "Web api error: {0}", "Body must be KO ");

            apiResponse = Controller.Get("falseaddressihope.office.it");
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
            Assert.IsTrue(!apiResponse.Body, "Web api error: {0}", "Body must be KO ");

            apiResponse = Controller.Get("falseaddressihope.office.it");
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
            Assert.IsTrue(!apiResponse.Body, "Web api error: {0}", "Body must be KO ");

            apiResponse = Controller.Get("falseaddressihope.office.it");
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
            Assert.IsTrue(!apiResponse.Body, "Web api error: {0}", "Body must be KO ");

            apiResponse = Controller.Get("falseaddressihope.microsoft.it");
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
            Assert.IsTrue(!apiResponse.Body, "Web api error: {0}", "Body must be KO ");

            apiResponse = Controller.Get("falseaddressihope.aruba.it");
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
            Assert.IsTrue(!apiResponse.Body, "Web api error: {0}", "Body must be KO ");
        }
    }
}
