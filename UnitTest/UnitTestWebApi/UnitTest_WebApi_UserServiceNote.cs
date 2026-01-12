using System;
using System.Net.Http;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Aruba.Business.DTO;
using Aruba.Workflow.WebApi.Controllers.UserServiceNote;
using System.Linq;

namespace UnitTestWebApi
{
    [TestClass]
    public class UnitTest_WebApi_UserServiceNote : UnitTest_WebApi_Base<UserServiceNoteController>
    {
        [TestMethod]
        public void Test_GetUserServiceNote_OK()
        {
            ConfigureController(HttpMethod.Get, "GetUserServiceNote");
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            int request = 2;

            var apiResponse = Controller.GetUserServiceNote(request);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0} {1}", apiResponse.ResultMessage, apiResponse.ExceptionMessage);
            Assert.IsNotNull(apiResponse.Body);
            Assert.IsNotNull(apiResponse.Body.UserServiceNoteID != 0);
            Assert.IsNotNull(!string.IsNullOrEmpty(apiResponse.Body.ServiceType));
        }

        [TestMethod]
        public void Test_GetUserServiceNotes_OK()
        {
            ConfigureController(HttpMethod.Get, "GetUserServiceNotes");
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            int serviceID = 1564;
            string serviceType = "CloudComputing";
            string noteType = "LegalNote";

            var apiResponse = Controller.GetUserServiceNotes(serviceID, serviceType, noteType);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0} {1}", apiResponse.ResultMessage, apiResponse.ExceptionMessage);
            Assert.IsNotNull(apiResponse.Body);
            Assert.IsNotNull(!string.IsNullOrEmpty(apiResponse.Body.FirstOrDefault().ServiceType));
        }

        [TestMethod]
        public void Test_CreateUserServiceNotes_OK()
        {
            ConfigureController(HttpMethod.Post, "CreateUserServiceNote");
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            CreateUserServiceNoteRequest request = new CreateUserServiceNoteRequest()
            {
                Note = string.Format("Nota di Test del {0}", DateTime.Now.ToString("s")),
                NoteType = "LegalNote",
                ServiceID = 123,
                ServiceType = "CloudComputing",
                OperatorName = "giacomo.bertini"
            };

            var apiResponse = Controller.CreateUserServiceNote(request);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0} {1}", apiResponse.ResultMessage, apiResponse.ExceptionMessage);
            Assert.IsTrue(apiResponse.Body != -1);
        }

        [TestMethod]
        public void Test_UpdateUserServiceNotes_OK()
        {
            ConfigureController(HttpMethod.Post, "UpdateUserServiceNote");
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            UpdateUserServiceNoteRequest request = new UpdateUserServiceNoteRequest()
            {
                TextToAppend = string.Format("Nota di Test del {0}", DateTime.Now.ToString("s")),
                UserServiceNoteID = 3,
                OperatorName = "giacomo.bertini"
            };

            var apiResponse = Controller.UpdateUserServiceNote(request);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0} {1}", apiResponse.ResultMessage, apiResponse.ExceptionMessage);
            Assert.IsNotNull(apiResponse.Body);
        }

        [TestMethod]
        public void Test_DeleteUserServiceNotes_OK()
        {
            ConfigureController(HttpMethod.Post, "DeleteUserServiceNote");
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            DeleteUserServiceNoteRequest request = new DeleteUserServiceNoteRequest()
            {
                UserServiceNoteID = 1,
                TextToAppend = "Nota eliminata",
                OperatorName = "giacomo.bertini"
            };

            var apiResponse = Controller.DeleteUserServiceNote(request);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0} {1}", apiResponse.ResultMessage, apiResponse.ExceptionMessage);
            Assert.IsNotNull(apiResponse.Body);
        }
    }
}
