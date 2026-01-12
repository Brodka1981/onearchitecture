using Aruba.WebApi.Cloud.Controllers.Invoice;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Net.Http;
using DTO = Aruba.Business.DTO;

namespace UnitTestWebApi
{
    [TestClass]
    public class UnitTest_WebApi_CloudInvoice : UnitTest_WebApi_Base<InvoiceController>
    {
        [TestMethod]
        public void Test_SetOrderDetails_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "SetOrderDetails");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var apiResponse = Controller.SetOrderDetails(new DTO.SetOrderDetailsRequest
            {
                OrderID = 89942331,
                UserID = 22718,
                BeginPeriod = new DateTime(2019, 12, 28),
                EndPeriod = new DateTime(2020, 01, 28),
                ExpectedAmount = 363.6M
            });

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);

            Assert.IsNotNull(apiResponse.Body, "Web api : Body is null");
        }
    }
}
