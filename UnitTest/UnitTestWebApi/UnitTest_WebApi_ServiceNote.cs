using Aruba.Business.DTO;
using Aruba.WebApi.Delivery.Controllers.ServiceNote;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Net.Http;

namespace UnitTestWebApi
{
    [TestClass]
    public class UnitTest_WebApi_ServiceNote : UnitTest_WebApi_Base<ServiceNoteController>
    {
        [TestMethod]
        public void Test_GetNotes_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetNotes");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            int serviceId = 2157951;

            // Call WebAPi
            var apiResponse = Controller.GetNotes(serviceId);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_PostNote_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "PostNote");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var note = new DeliveryServiceNote
            {
                Content = $"test note ({DateTime.Now})",
                Priority = 1,
                ServiceId = 2157951
            };

            // Call WebAPi
            var apiResponse = Controller.PostNote(note);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }
    }
}