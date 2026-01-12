using System.Net.Http;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Aruba.WebApi.CustArea.Controllers.Invoices;

namespace UnitTestWebApi
{
    [TestClass]
    public class UnitTest_WebApi_CustomerInvoices : UnitTest_WebApi_Base<CustomerInvoicesController>
    {
        [TestMethod]
        public void Test_GetInvoices_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetInvoices");
            DefaultUserAuthData.Login = "6901925@aruba.it"; //"2823075@aruba.it";
            DefaultUserAuthData.Password = "pippo123";//"123aruba";
            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            //var idAnagrafica = 1998920;
            string fiscalCode = null; //"07130390961";
            string vatNumber = null; //"07130390961";
            var sortBy = "documentNumber";
            var sortMode = "Desc";
            var currentPage = 1;
            var pageSize = 5;
            var apiResponse = Controller.GetInvoices(fiscalCode, vatNumber, sortBy, sortMode, currentPage, pageSize);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetFiscalCodesAndVatNumbers_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetFiscalCodesAndVatNumbers");
            DefaultUserAuthData.Login = "2823075@aruba.it";
            DefaultUserAuthData.Password = "123aruba";
            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            //var idAnagrafica = 1998920;
            var apiResponse = Controller.GetFiscalCodesAndVatNumbers();
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetInvoiceAsPDF_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetInvoiceAsPDF");

            DefaultUserAuthData.Login = "2883959@aruba.it";
            DefaultUserAuthData.Password = "LRblcQzFc3";
            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            var documantId = 145279032;
            var fiscalCode = "GNISLU66S06B996B";
            var vatNumber = "GNISLU66S06B996B";
            var apiResponse = Controller.GetInvoiceAsPDF(documantId, fiscalCode, vatNumber);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }               
    }
}