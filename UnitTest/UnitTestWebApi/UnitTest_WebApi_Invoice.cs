using Aruba.Workflow.WebApi.Controllers.Geography;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Net.Http;

namespace UnitTestWebApi
{
    [TestClass]
    public class UnitTest_WebApi_Invoice : UnitTest_WebApi_Base<InvoiceController>
    {
        [TestMethod]
        public void GET_REJECTED_DATA_IDS_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetRejectedInvoiceDataIDs");

            DefaultUserAuthData.Login = "2860687@aruba.it";
            //DefaultUserAuthData.Password = "77j4Xt40FA";

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var apiResponse = Controller.GetRejectedInvoiceDataIDs();

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void GET_REJECTED_INVOICE_DATA_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetRejectedInvoiceData");

            DefaultUserAuthData.Login = "4693195@aruba.it";
            DefaultUserAuthData.Password = "123aruba";

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            int idInvoiceData = 6789;
            var apiResponse = Controller.GetRejectedInvoiceData(idInvoiceData);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void SET_INVOICE_DATA_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "SetCustomerAreaInvoiceData");

            DefaultUserAuthData.Login = "1233779@aruba.it";
            //DefaultUserAuthData.Password = "77j4Xt40FA";

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            Aruba.Business.DTO.SetCustomerAreaInvoiceData invoiceData = new Aruba.Business.DTO.SetCustomerAreaInvoiceData
            {
                InvoiceId = 503,
                Address = "Via Trento e trieste",
                BusinessName = null,
                HouseNumber = "602342 2342324553",
                PostalCode = "21049",
                City = "Tradate",
                CountryCode = "IT",
                ProvinceCode = "VA",
                Phone = "+39345607574823423432234234234234234324234234324234",
                Mobile = "+393456075743",
                Fax = "+393456075733",
                Email = "thomas.camaran@staff.aruba.it",
                InvoiceType = Aruba.Business.DTO.Enums.InvoiceType.Nothing,
                InvoiceTypeValue = null,
                CustomerType = Aruba.Business.DTO.Enums.InvoiceCustomerType.Individual,
                Firstname = "ewrwer34534543$#%werw",
                FiscalCode = "31936938872",
                Surname = "werwerw 234234 45``'",
                VatCode = "80014780128"
            };

            var apiResponse = Controller.SetCustomerAreaInvoiceData(invoiceData);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void GET_CONSOLIDATE_INCOING_DATA_ORDER_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetConsolidateInvoicingDataOrder");

            DefaultUserAuthData.Login = "10768418@aruba.it";
            DefaultUserAuthData.Password = "123456789Ab!";

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            int idOrder = 87124326;
            var apiResponse = Controller.GetConsolidateInvoicingDataOrder(idOrder);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void GET_GETINVOICEDOCUMENT_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetInvoiceDocument");

            DefaultUserAuthData.Login = "10768418@aruba.it";
            DefaultUserAuthData.Password = "123456789Ab!";

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            int idOrder = 871243261;
            int externalReferenceID = 11231416;
            var apiResponse = Controller.GetInvoiceDocument(externalReferenceID, idOrder);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void GET_GETINVOICES_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetInvoices");

            DefaultUserAuthData.Login = "10769217@aruba.it";
            DefaultUserAuthData.Password = "Aruba_1234";

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            string orderIds = "89889843";
            var apiResponse = Controller.GetInvoices(orderIds);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void GET_DOWNLOADINVOICE_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetInvoices");

            DefaultUserAuthData.Login = "10769217@aruba.it";
            DefaultUserAuthData.Password = "Aruba_1234";

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            int documentId = 1;
            int userId = 47;
            var apiResponse = Controller.DownloadInvoice(documentId, userId);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }
    }
}